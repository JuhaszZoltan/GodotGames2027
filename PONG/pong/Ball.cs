using Godot;

/// <summary>A labda: egyenesen repül, és visszapattan mindenről, aminek nekimegy.</summary>
public partial class Ball : CharacterBody2D
{
    [Export] private float _startSpeed = 450f;
    [Export] private float _speedUp = 1.05f;

    private const float HalfPaddleHeight = 60f;
    private const float DistanceFromPaddle = 21f;

    private Vector2 _startPosition;
    private AudioStreamPlayer _hitSound;

    public override void _Ready()
    {
        _startPosition = Position;
        _hitSound = GetNode<AudioStreamPlayer>("HitSound");
    }

    public override void _PhysicsProcess(double delta)
    {
        KinematicCollision2D collision = MoveAndCollide(Velocity * (float)delta);

        if (collision is null)
        {
            return;
        }

        if (collision.GetCollider() is Paddle paddle)
        {
            BounceFromPaddle(paddle);
        }
        else
        {
            Velocity = Velocity.Bounce(collision.GetNormal());
        }

        _hitSound.Play();
    }

    /// <summary>Középről elindítja a labdát. Az irány -1: balra, 1: jobbra.</summary>
    public void Serve(float directionX)
    {
        float directionY = (float)GD.RandRange(-0.6, 0.6);
        Velocity = new Vector2(directionX, directionY).Normalized() * _startSpeed;
    }

    /// <summary>Visszateszi a labdát középre, és megállítja.</summary>
    public void Reset()
    {
        Position = _startPosition;
        Velocity = Vector2.Zero;
    }

    private void BounceFromPaddle(Paddle paddle)
    {
        // Az ütő közepétől számítva hol talált el? -1: a tetején, 1: az alján.
        float offset = (Position.Y - paddle.Position.Y) / HalfPaddleHeight;
        float directionX = Mathf.Sign(Position.X - paddle.Position.X);

        Velocity = new Vector2(directionX, offset).Normalized() * Velocity.Length() * _speedUp;

        // Kitesszük az ütő elé, különben a mozgó ütő a szélével többször is eltalálná.
        Position = new Vector2(paddle.Position.X + directionX * DistanceFromPaddle, Position.Y);
    }
}
