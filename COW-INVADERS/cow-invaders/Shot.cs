using Godot;

/// <summary>Lövedék: a kukorica felfelé, a sugár lefelé megy. Hogy kit találhat el, azt a Collision Mask mondja meg.</summary>
public partial class Shot : Area2D
{
    [Export] private Vector2 _velocity = new(0, -720);

    public override void _Ready()
    {
        AreaEntered += OnAreaEntered;
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += _velocity * (float)delta;
    }

    private void OnAreaEntered(Area2D area)
    {
        // Egy lövedék egyvalamit talál el, akkor is, ha egyszerre kettőhöz ér.
        if (IsQueuedForDeletion() || area.IsQueuedForDeletion())
        {
            return;
        }

        if (area is IHittable target)
        {
            target.TakeHit();
            QueueFree();
        }
    }
}
