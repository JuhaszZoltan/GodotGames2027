using Godot;

/// <summary>A dongó: zuhan, a szárnycsapástól fellendül, és jelez, ha nekiment valaminek.</summary>
public partial class Bee : CharacterBody2D
{
    [Signal] public delegate void CrashedEventHandler();

    [Export] private float _gravity = 1500f;
    [Export] private float _flapSpeed = 480f;

    private AnimatedSprite2D _sprite;
    private AudioStreamPlayer _flapSound;
    private AudioStreamPlayer _crashSound;
    private bool _hasCrashed;

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _flapSound = GetNode<AudioStreamPlayer>("FlapSound");
        _crashSound = GetNode<AudioStreamPlayer>("CrashSound");

        // A dongó az első szárnycsapásig egy helyben lebeg.
        SetPhysicsProcess(false);
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity += Vector2.Down * _gravity * (float)delta;

        if (!_hasCrashed && Input.IsActionJustPressed("flap"))
        {
            Flap();
        }

        MoveAndSlide();

        // Felfelé menet az orrát emeli, zuhanás közben lefelé fordul.
        _sprite.RotationDegrees = Mathf.Clamp(Velocity.Y * 0.08f, -25f, 60f);

        if (IsOnFloor())
        {
            Crash();
        }
    }

    /// <summary>Elindítja a repülést, rögtön egy szárnycsapással.</summary>
    public void StartFlying()
    {
        SetPhysicsProcess(true);
        Flap();
    }

    /// <summary>Vége a repülésnek: a dongó már csak zuhan. Másodszorra nem csinál semmit.</summary>
    public void Crash()
    {
        if (_hasCrashed)
        {
            return;
        }

        _hasCrashed = true;
        _sprite.Stop();
        _crashSound.Play();
        EmitSignal(SignalName.Crashed);
    }

    private void Flap()
    {
        Velocity = Vector2.Up * _flapSpeed;
        _flapSound.Play();
    }
}
