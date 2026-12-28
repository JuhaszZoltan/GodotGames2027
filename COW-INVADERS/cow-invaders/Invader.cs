using Godot;

/// <summary>Egy űrlény. Magától nem mozdul, a raj viszi magával.</summary>
public partial class Invader : Area2D, IHittable
{
    [Signal] public delegate void ShotDownEventHandler(int points, Vector2 position);

    /// <summary>A fajtája. Mielőtt a pályára kerül, meg kell adni.</summary>
    public InvaderKind Kind { get; set; }

    private Sprite2D _sprite;
    private int _frame;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _sprite.Texture = Kind.Frames[0];
    }

    public void NextFrame()
    {
        _frame = (_frame + 1) % Kind.Frames.Length;
        _sprite.Texture = Kind.Frames[_frame];
    }

    public void TakeHit()
    {
        RemoveFromGroup("invaders");
        QueueFree();
        EmitSignal(SignalName.ShotDown, Kind.Points, GlobalPosition);
    }
}
