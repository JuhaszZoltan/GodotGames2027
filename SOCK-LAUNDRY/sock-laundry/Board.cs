using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A dob tartalma és a szabályok. A képernyőről semmit sem tud.</summary>
public class Board
{
    private static readonly Vector2I[] Directions = [Vector2I.Right, Vector2I.Down];

    private readonly Sock[,] _socks;
    private readonly string[] _patterns;
    private readonly Random _random;

    public Vector2I Size { get; }

    /// <summary>A dob összes helye, oszloponként, felülről lefelé.</summary>
    public Vector2I[] Places { get; }

    public Sock this[Vector2I place]
    {
        get => _socks[place.X, place.Y];
        private set => _socks[place.X, place.Y] = value;
    }

    public Board(Vector2I size, string[] patterns, Random random)
    {
        Size = size;
        Places = [.. from x in Enumerable.Range(0, size.X) from y in Enumerable.Range(0, size.Y) select new Vector2I(x, y)];

        _socks = new Sock[size.X, size.Y];
        _patterns = patterns;
        _random = random;

        Fall();
        Shuffle();
    }

    public bool IsInside(Vector2I place)
    {
        return new Rect2I(Vector2I.Zero, Size).HasPoint(place);
    }

    public void Swap(Move move)
    {
        (this[move.From], this[move.To]) = (this[move.To], this[move.From]);
    }

    /// <summary>Minden sor és oszlop, amelyben legalább három egyforma van egymás mellett.</summary>
    public List<Vector2I[]> FindLines()
    {
        List<Vector2I[]> lines = [];

        foreach (Vector2I start in Places)
        {
            foreach (Vector2I direction in Directions)
            {
                int length = CountSame(start, direction) + 1;

                if (length >= 3 && !AreSame(start, start - direction))
                {
                    lines.Add([.. Enumerable.Range(0, length).Select(i => start + direction * i)]);
                }
            }
        }

        return lines;
    }

    /// <summary>Kiveszi a sorokat, és mindent, amit egy buborék elér. Megadja, mi került ki.</summary>
    public List<Sock> Remove(List<Vector2I[]> lines)
    {
        Queue<Vector2I> waiting = [];
        List<Sock> bubbles = [];
        List<Sock> removed = [];

        foreach (Vector2I[] line in lines)
        {
            Sock middle = this[line[line.Length / 2]];
            bool leavesBubble = line.Length > 3 && !middle.HasBubble;

            if (leavesBubble)
            {
                bubbles.Add(middle);
            }

            foreach (Vector2I place in line.Where(place => !leavesBubble || this[place] != middle))
            {
                waiting.Enqueue(place);
            }
        }

        while (waiting.TryDequeue(out Vector2I place))
        {
            Sock sock = this[place];

            if (sock is null)
            {
                continue;
            }

            this[place] = null;
            removed.Add(sock);

            if (sock.HasBubble)
            {
                foreach (Vector2I neighbor in GetNeighbors(place))
                {
                    waiting.Enqueue(neighbor);
                }
            }
        }

        foreach (Sock sock in bubbles)
        {
            sock.HasBubble = true;
        }

        return removed;
    }

    /// <summary>Minden zokni leesik az alatta lévő lyukba, felülre pedig újak jönnek.</summary>
    public void Fall()
    {
        for (int x = 0; x < Size.X; x++)
        {
            List<Sock> column = [];

            for (int y = Size.Y - 1; y >= 0; y--)
            {
                if (_socks[x, y] is Sock sock)
                {
                    column.Add(sock);
                }
            }

            while (column.Count < Size.Y)
            {
                column.Add(new Sock(_patterns[_random.Next(_patterns.Length)]));
            }

            for (int i = 0; i < Size.Y; i++)
            {
                _socks[x, Size.Y - 1 - i] = column[i];
            }
        }
    }

    /// <summary>Minden csere, amelyből sor lesz.</summary>
    public List<Move> FindMoves()
    {
        List<Move> moves = [];

        foreach (Vector2I place in Places)
        {
            foreach (Vector2I direction in Directions)
            {
                Move move = new(place, place + direction);

                if (!IsInside(move.To))
                {
                    continue;
                }

                Swap(move);

                if (IsInLine(move.From) || IsInLine(move.To))
                {
                    moves.Add(move);
                }

                Swap(move);
            }
        }

        return moves;
    }

    /// <summary>Addig keveri a zoknikat, amíg nincs kész sor, de van mit cserélni.</summary>
    public void Shuffle()
    {
        Sock[] socks = [.. Places.Select(place => this[place])];

        do
        {
            _random.Shuffle(socks);

            for (int i = 0; i < socks.Length; i++)
            {
                this[Places[i]] = socks[i];
            }
        }
        while (FindLines().Count > 0 || FindMoves().Count == 0);
    }

    private bool IsInLine(Vector2I place)
    {
        return CountSame(place, Vector2I.Left) + CountSame(place, Vector2I.Right) >= 2
            || CountSame(place, Vector2I.Up) + CountSame(place, Vector2I.Down) >= 2;
    }

    /// <summary>Hány ugyanolyan zokni van közvetlenül egymás után az adott irányban.</summary>
    private int CountSame(Vector2I place, Vector2I direction)
    {
        int count = 0;

        while (AreSame(place, place + direction * (count + 1)))
        {
            count++;
        }

        return count;
    }

    private bool AreSame(Vector2I a, Vector2I b)
    {
        return IsInside(a) && IsInside(b) && this[a].Pattern == this[b].Pattern;
    }

    private IEnumerable<Vector2I> GetNeighbors(Vector2I place)
    {
        return Places.Where(other => (other - place).LengthSquared() is 1 or 2);
    }
}
