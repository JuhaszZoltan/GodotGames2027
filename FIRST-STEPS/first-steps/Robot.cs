using Godot;

public partial class Robot : Sprite2D
{
    [Export] private float _degreesPerSecond = 90f;
    [Export] private float _speed = 300f;

    public override void _Ready()
    {
        GD.Print("A robot elindult.");
    }

    public override void _Process(double delta)
    {
        RotationDegrees += _degreesPerSecond * (float)delta;

        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Position += direction * _speed * (float)delta;
    }
}
