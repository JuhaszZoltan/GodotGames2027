using Godot;

/// <summary>Kis csík a vendég feje fölött: mennyire lakott már jól.</summary>
public partial class HungerBar : Node2D
{
    private static readonly Rect2 Frame = new(-20, -4, 40, 8);

    [Export] private Color _backColor = Colors.White;
    [Export] private Color _fillColor = Colors.Orange;

    private float _fullness;

    public override void _Draw()
    {
        DrawRect(Frame, _backColor);
        Rect2 fill = Frame.Grow(-2);
        fill.Size *= new Vector2(_fullness, 1);
        DrawRect(fill, _fillColor);
    }

    public void ShowFullness(float fullness)
    {
        _fullness = fullness;
        Show();
        QueueRedraw();
    }
}
