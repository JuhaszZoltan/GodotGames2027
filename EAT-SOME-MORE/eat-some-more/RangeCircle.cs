using Godot;

/// <summary>Kör, ami megmutatja, meddig ér el egy nagymama.</summary>
public partial class RangeCircle : Node2D
{
    [Export] private Color _color = Colors.White;

    private float _radius;

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, _radius, new Color(_color, 0.18f));
        DrawArc(Vector2.Zero, _radius, 0, Mathf.Tau, 64, _color, 2, true);
    }

    public void ShowRange(float radius)
    {
        _radius = radius;
        Show();
        QueueRedraw();
    }
}
