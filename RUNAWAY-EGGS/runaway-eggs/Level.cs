using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy pálya, ahogy a szövegfájlban áll. Játék közben nem változik.</summary>
public class Level
{
    private readonly string[] _rows;

    public string Title { get; }
    public Vector2I Size { get; }
    public Vector2I PenguinStart { get; }
    public List<Vector2I> EggStarts { get; } = [];

    private Level(string title, string[] rows)
    {
        _rows = rows;
        Title = title;
        Size = new Vector2I(rows.Max(row => row.Length), rows.Length);

        foreach (Vector2I cell in GetCells())
        {
            if (GetMark(cell) is '@' or '+')
            {
                PenguinStart = cell;
            }
            else if (GetMark(cell) is '$' or '*')
            {
                EggStarts.Add(cell);
            }
        }

        int nests = GetCells().Count(IsNest);

        if (PenguinStart == Vector2I.Zero)
        {
            throw new FormatException($"„{title}”: nincs rajta pingvin (@).");
        }

        if (EggStarts.Count != nests)
        {
            throw new FormatException($"„{title}”: {EggStarts.Count} tojás van, de {nests} fészek.");
        }
    }

    /// <summary>Beolvassa az összes pályát. Az üres sor választja el őket, az első soruk a cím.</summary>
    public static List<Level> LoadAll(string path)
    {
        string text = FileAccess.GetFileAsString(path).ReplaceLineEndings("\n");
        string[] blocks = text.Split("\n\n", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        List<Level> levels = [];

        foreach (string block in blocks)
        {
            string[] lines = block.Split('\n');
            levels.Add(new Level(lines[0].TrimStart(';', ' '), lines[1..]));
        }

        return levels;
    }

    /// <summary>A pálya minden mezője, soronként balról jobbra.</summary>
    public IEnumerable<Vector2I> GetCells()
    {
        for (int row = 0; row < Size.Y; row++)
        {
            for (int column = 0; column < Size.X; column++)
            {
                yield return new Vector2I(column, row);
            }
        }
    }

    public bool IsBank(Vector2I cell)
    {
        return GetMark(cell) == '#';
    }

    public bool IsIce(Vector2I cell)
    {
        return GetMark(cell) == '~';
    }

    public bool IsNest(Vector2I cell)
    {
        return GetMark(cell) is '.' or '*' or '+';
    }

    private char GetMark(Vector2I cell)
    {
        bool isInside = cell.Y >= 0 && cell.Y < _rows.Length && cell.X >= 0 && cell.X < _rows[cell.Y].Length;
        return isInside ? _rows[cell.Y][cell.X] : '#';
    }
}
