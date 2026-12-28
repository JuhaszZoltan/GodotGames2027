using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Két robot végigmossa az összes rendelést, és kiírja, hányszor készültek el időben.</summary>
public partial class Balance : Node
{
    [Export] private int _washes = 200;

    private Random _random;

    public override void _Ready()
    {
        Order.Load();

        foreach (Order order in Order.All)
        {
            double hasty = GetPercent(order, PickAny);
            double careful = GetPercent(order, PickBest);
            GD.Print($"{order.Customer}: kapkodó {hasty:F0}%, figyelmes {careful:F0}%");
        }

        GetTree().Quit();
    }

    private double GetPercent(Order order, Func<Board, Basket, Move> pick)
    {
        _random = new Random(1);
        int successes = Enumerable.Range(0, _washes).Count(_ => Wash(order, pick));
        return 100.0 * successes / _washes;
    }

    /// <summary>Egy teljes mosás. Igazat ad, ha a kosár időben megtelt.</summary>
    private bool Wash(Order order, Func<Board, Basket, Move> pick)
    {
        Board board = new(Drum.BoardSize, order.Drum, _random);
        Basket basket = new(order);

        for (int minute = 0; minute < order.Minutes && !basket.IsFull; minute++)
        {
            board.Swap(pick(board, basket));

            while (board.FindLines() is { Count: > 0 } lines)
            {
                basket.Add(board.Remove(lines));
                board.Fall();
            }

            if (board.FindMoves().Count == 0)
            {
                board.Shuffle();
            }
        }

        return basket.IsFull;
    }

    /// <summary>A kapkodó robot az első cserét választja, ami a szeme elé kerül.</summary>
    private Move PickAny(Board board, Basket basket)
    {
        List<Move> moves = board.FindMoves();
        return moves[_random.Next(moves.Count)];
    }

    /// <summary>A figyelmes robot azt, amelyik a legtöbb hiányzó zoknit mossa ki.</summary>
    private Move PickBest(Board board, Basket basket)
    {
        return board.FindMoves().MaxBy(move => CountNeeded(board, basket, move));
    }

    private static int CountNeeded(Board board, Basket basket, Move move)
    {
        board.Swap(move);
        int count = board.FindLines().Sum(line => line.Count(place => basket.Needs(board[place])));
        board.Swap(move);
        return count;
    }
}
