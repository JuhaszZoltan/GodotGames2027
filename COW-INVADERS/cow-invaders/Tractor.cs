using Godot;

/// <summary>A traktor: oldalra gurul, és kukoricát lő. Találat után rövid ideig sebezhetetlen.</summary>
public partial class Tractor : Area2D, IHittable
{
    [Signal] public delegate void FiredEventHandler(PackedScene shotScene, Vector2 position);
    [Signal] public delegate void HitEventHandler();

    [Export] private PackedScene _cornScene;
    [Export] private float _speed = 360f;
    [Export] private int _maxCorn = 2;

    private const float LeftEdge = 48f;
    private const float RightEdge = 1104f;

    private Sprite2D _sprite;
    private Marker2D _muzzle;
    private AudioStreamPlayer _cornSound;
    private bool _isSafe;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _muzzle = GetNode<Marker2D>("Muzzle");
        _cornSound = GetNode<AudioStreamPlayer>("CornSound");
    }

    public override void _PhysicsProcess(double delta)
    {
        float direction = Input.GetAxis("move_left", "move_right");
        float x = Position.X + direction * _speed * (float)delta;
        Position = new Vector2(Mathf.Clamp(x, LeftEdge, RightEdge), Position.Y);

        if (direction != 0f)
        {
            // Arra néz, amerre megy: balra a rajz tükörképe látszik.
            _sprite.Scale = new Vector2(Mathf.Sign(direction), 1f);
        }

        if (Input.IsActionJustPressed("shoot") && GetTree().GetNodeCountInGroup("corn") < _maxCorn)
        {
            _cornSound.Play();
            EmitSignal(SignalName.Fired, _cornScene, _muzzle.GlobalPosition);
        }
    }

    public void TakeHit()
    {
        if (_isSafe)
        {
            return;
        }

        _isSafe = true;
        EmitSignal(SignalName.Hit);

        // Hatszor elhalványul és visszajön. Amíg villog, nem érheti baj.
        Tween tween = CreateTween().SetLoops(6);
        tween.TweenProperty(this, "modulate:a", 0.2, 0.15);
        tween.TweenProperty(this, "modulate:a", 1.0, 0.15);
        tween.Finished += () => _isSafe = false;
    }
}
