using Godot;

/// <summary>Egy szörny a barlangban: ki ő, hol van, és ébren van-e.</summary>
public class Creature(Enemy kind, Vector2I cell)
{
    public Enemy Kind { get; } = kind;

    public Vector2I Cell { get; set; } = cell;

    public bool IsAwake { get; set; }
}
