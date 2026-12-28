using Godot;

/// <summary>Egy szikra: egyenesen repül, és az első ellenfelet égeti meg.</summary>
public partial class Spark : Area2D
{
    [Export] private float _speed = 460f;
    [Export] private int _damage = 10;

    public Vector2 Direction { get; set; }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Direction * _speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!IsQueuedForDeletion() && body is Enemy enemy)
        {
            enemy.Hurt(_damage);
            QueueFree();
        }
    }
}
