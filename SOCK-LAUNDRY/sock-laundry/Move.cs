using Godot;

/// <summary>Két szomszédos hely, amelyen a zoknik helyet cserélnek.</summary>
public record struct Move(Vector2I From, Vector2I To);
