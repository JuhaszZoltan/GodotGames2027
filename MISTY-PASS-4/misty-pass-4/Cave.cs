using System.Collections.Generic;
using System.Linq;
using System.Text;
using Godot;

/// <summary>Egy barlang: hol lehet járni benne, és mi hol van.</summary>
/// <param name="ground">A kivájt mezők. Minden más szikla.</param>
public class Cave(HashSet<Vector2I> ground)
{
    public static readonly Vector2I[] Directions = [Vector2I.Up, Vector2I.Right, Vector2I.Down, Vector2I.Left];

    public IReadOnlySet<Vector2I> Ground => ground;

    public Vector2I Start { get; init; }

    public Vector2I Exit { get; init; }

    public Vector2I Chest { get; init; }

    public Vector2I Spring { get; init; }

    /// <summary>Ahol a szörnyek alszanak.</summary>
    public Vector2I[] Lairs { get; init; } = [];

    /// <summary>Az a téglalap, amelybe minden kivájt mező belefér.</summary>
    public Rect2I Bounds { get; } = ground.Aggregate(
        new Rect2I(ground.First(), Vector2I.One), (bounds, cell) => bounds.Expand(cell).Expand(cell + Vector2I.One));

    public bool IsGround(Vector2I cell)
    {
        return ground.Contains(cell);
    }

    /// <summary>Hány lépésre van innen minden mező? Amelyik nincs benne, oda nem vezet út.</summary>
    public Dictionary<Vector2I, int> GetDistances(Vector2I start)
    {
        Dictionary<Vector2I, int> distances = new() { [start] = 0 };
        Queue<Vector2I> waiting = new([start]);

        while (waiting.TryDequeue(out Vector2I cell))
        {
            foreach (Vector2I direction in Directions)
            {
                Vector2I next = cell + direction;

                if (IsGround(next) && distances.TryAdd(next, distances[cell] + 1))
                {
                    waiting.Enqueue(next);
                }
            }
        }

        return distances;
    }

    /// <summary>Ellátni-e egyik mezőről a másikra? A cél maga lehet szikla is.</summary>
    public bool CanSee(Vector2I from, Vector2I to)
    {
        Vector2 way = to - from;
        int steps = Mathf.Max(Mathf.Abs(to.X - from.X), Mathf.Abs(to.Y - from.Y));

        for (int i = 1; i < steps; i++)
        {
            if (!IsGround(from + (Vector2I)(way * i / steps).Round()))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>A barlang térképe betűkkel, az Output ablaknak.</summary>
    public override string ToString()
    {
        StringBuilder map = new();

        for (int y = Bounds.Position.Y; y < Bounds.End.Y; y++)
        {
            for (int x = Bounds.Position.X; x < Bounds.End.X; x++)
            {
                map.Append(GetLetter(new Vector2I(x, y)));
            }

            map.AppendLine();
        }

        return map.ToString();
    }

    private char GetLetter(Vector2I cell)
    {
        return cell == Start ? 'S'
            : cell == Exit ? 'X'
            : cell == Chest ? 'L'
            : cell == Spring ? 'F'
            : Lairs.Contains(cell) ? 'z'
            : IsGround(cell) ? '.' : '#';
    }
}
