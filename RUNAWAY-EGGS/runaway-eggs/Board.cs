using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A játék szabályai: ki hol áll, ki hová léphet. A képernyőről semmit sem tud.</summary>
public class Board
{
    private record Snapshot(Vector2I Penguin, Vector2I[] Eggs);

    private readonly Level _level;
    private readonly Stack<Snapshot> _history = [];
    private Vector2I[] _eggs;

    public Vector2I Penguin { get; private set; }

    public IReadOnlyList<Vector2I> Eggs => _eggs;

    /// <summary>Az eddigi lépések száma. Amit visszavontál, az nem számít.</summary>
    public int Moves => _history.Count;

    public bool IsSolved => _eggs.All(_level.IsNest);

    public Board(Level level)
    {
        _level = level;
        _eggs = [.. level.EggStarts];
        Penguin = level.PenguinStart;
    }

    /// <summary>Egyet lép, és ha tojás van előtte, megtolja. Hamisat ad, ha nem lehet.</summary>
    public bool TryMove(Vector2I direction)
    {
        Vector2I target = Penguin + direction;
        int egg = Array.IndexOf(_eggs, target);

        if (_level.IsBank(target) || (egg >= 0 && IsBlocked(target + direction)))
        {
            return false;
        }

        _history.Push(new Snapshot(Penguin, [.. _eggs]));
        Penguin = target;

        if (egg >= 0)
        {
            _eggs[egg] = Slide(target + direction, direction);
        }

        return true;
    }

    /// <summary>Visszalép az előző állásra. Hamisat ad, ha nincs hová.</summary>
    public bool Undo()
    {
        if (_history.Count == 0)
        {
            return false;
        }

        (Penguin, _eggs) = _history.Pop();
        return true;
    }

    /// <summary>A jégen a tojás addig csúszik, amíg havat nem ér, vagy neki nem megy valaminek.</summary>
    private Vector2I Slide(Vector2I cell, Vector2I direction)
    {
        while (_level.IsIce(cell) && !IsBlocked(cell + direction))
        {
            cell += direction;
        }

        return cell;
    }

    private bool IsBlocked(Vector2I cell)
    {
        return _level.IsBank(cell) || _eggs.Contains(cell);
    }
}
