using Godot;

/// <summary>Egy ellenfél: a fény felé tart, és ha eléri a gyertyát, rágja.</summary>
public partial class Enemy : CharacterBody2D
{
    [Signal] public delegate void DiedEventHandler(int drops, Vector2 position);

    private AnimatedSprite2D _sprite;
    private int _health;

    public EnemyKind Kind { get; set; }
    public Node2D Target { get; set; }

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("Sprite");
        _sprite.SpriteFrames = Kind.Frames;
        _sprite.Play();
        GetNode<Sprite2D>("Eyes").Texture = Kind.Eyes;
        _health = Kind.Health;
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity = GetNextVelocity(delta);
        MoveAndSlide();
    }

    public void Hurt(int damage)
    {
        if (_health <= 0)
        {
            return;
        }

        _health -= damage;

        if (_health <= 0)
        {
            EmitSignal(SignalName.Died, Kind.Drops, GlobalPosition);
            QueueFree();
            return;
        }

        _sprite.Modulate = Colors.OrangeRed;
        CreateTween().TweenProperty(_sprite, "modulate", Colors.White, 0.2);
    }

    /// <summary>Megvirradt: elhalványul és eltűnik.</summary>
    public void Vanish()
    {
        SetPhysicsProcess(false);
        Tween tween = CreateTween();
        tween.TweenProperty(this, "modulate:a", 0f, 1.5);
        tween.Finished += QueueFree;
    }

    protected virtual Vector2 GetNextVelocity(double delta)
    {
        return GlobalPosition.DirectionTo(Target.GlobalPosition) * Kind.Speed;
    }
}
