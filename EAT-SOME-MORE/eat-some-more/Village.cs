using System.Linq;
using Godot;

/// <summary>A falu: az út, és ami mellette van.</summary>
public partial class Village : Node2D
{
    private const float CellSize = 64;

    /// <summary>A mező közepe legalább ilyen messze legyen az út közepétől.</summary>
    private const float RoadDistance = 50;

    /// <summary>Olyan mező, ami biztosan nincs a pályán.</summary>
    public static readonly Vector2I Nowhere = new(-1, -1);

    private static readonly Rect2I Grid = new(0, 0, 18, 8);

    private Path2D _road;
    private Node2D _decorations;

    public override void _Ready()
    {
        _road = GetNode<Path2D>("Road");
        _decorations = GetNode<Node2D>("Decorations");

        Vector2[] points = _road.Curve.GetBakedPoints();
        GetNode<Line2D>("RoadEdge").Points = points;
        GetNode<Line2D>("RoadSurface").Points = points;
    }

    public void AddGuest(Guest guest)
    {
        _road.AddChild(guest);
    }

    public static Vector2I GetCell(Vector2 position)
    {
        return (Vector2I)(position / CellSize).Floor();
    }

    public static Vector2 GetCenter(Vector2I cell)
    {
        return ((Vector2)cell + new Vector2(0.5f, 0.5f)) * CellSize;
    }

    /// <summary>Az üres mezőre igaz: nincs rajta sem út, sem fa, sem más.</summary>
    public bool IsFree(Vector2I cell)
    {
        if (!Grid.HasPoint(cell))
        {
            return false;
        }

        Vector2 center = GetCenter(cell);
        Vector2 nearest = _road.Curve.GetClosestPoint(center);

        return nearest.DistanceTo(center) >= RoadDistance
            && !_decorations.GetChildren().Cast<Sprite2D>().Any(sprite => Covers(sprite, center));
    }

    private static bool Covers(Sprite2D sprite, Vector2 point)
    {
        return (sprite.Transform * sprite.GetRect()).HasPoint(point);
    }
}
