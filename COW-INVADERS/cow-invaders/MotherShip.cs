using Godot;

/// <summary>Az anyahajó: egyszer átrepül a pálya tetején. Aki lelövi, visszaszerez egy tehenet.</summary>
public partial class MotherShip : Area2D, IHittable
{
    [Signal] public delegate void ShotDownEventHandler(int points, Vector2 position);

    [Export] private float _speed = 170f;
    [Export] private int _points = 200;

    public override void _Ready()
    {
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Vector2.Right * _speed * (float)delta;
    }

    public void TakeHit()
    {
        QueueFree();
        EmitSignal(SignalName.ShotDown, _points, GlobalPosition);
    }
}
