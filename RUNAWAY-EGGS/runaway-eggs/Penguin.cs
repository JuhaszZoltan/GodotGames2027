using Godot;

/// <summary>A pingvin képe: néz, totyog, nekimegy. Hogy hová léphet, azt nem ő dönti el.</summary>
public partial class Penguin : Node2D
{
    [Export] private Texture2D _front;
    [Export] private Texture2D _back;
    [Export] private Texture2D _side;

    /// <summary>Ennyi ideig tart egy lépés, másodpercben.</summary>
    public const double StepTime = 0.15;

    private Sprite2D _sprite;
    private AudioStreamPlayer _stepSound;
    private AudioStreamPlayer _bumpSound;
    private Tween _tween;
    private Vector2 _place;
    private float _tilt = 8;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _stepSound = GetNode<AudioStreamPlayer>("StepSound");
        _bumpSound = GetNode<AudioStreamPlayer>("BumpSound");
    }

    public void PlaceAt(Vector2 place)
    {
        _place = place;
        Position = place;
    }

    public void LookTowards(Vector2I direction)
    {
        _sprite.Texture = direction.Y switch
        {
            < 0 => _back,
            > 0 => _front,
            _ => _side
        };
        _sprite.FlipH = direction.X < 0;
    }

    public void WalkTo(Vector2 place)
    {
        _place = place;
        _tilt = -_tilt;
        _stepSound.Play();

        StartTween();
        _tween.TweenProperty(this, "position", place, StepTime);
        _tween.Parallel().TweenProperty(_sprite, "rotation_degrees", _tilt, StepTime / 2);
        _tween.TweenProperty(_sprite, "rotation_degrees", 0, StepTime / 2);
    }

    /// <summary>Nem fér el: nekidől, és visszalép.</summary>
    public void Bump(Vector2I direction)
    {
        _bumpSound.Play();
        StartTween();
        _tween.TweenProperty(this, "position", _place + (Vector2)direction * 10, StepTime / 3);
        _tween.TweenProperty(this, "position", _place, StepTime / 2);
        _tween.Parallel().TweenProperty(_sprite, "rotation_degrees", 0, StepTime / 2);
    }

    /// <summary>Örömében ugrál.</summary>
    public void Cheer()
    {
        LookTowards(Vector2I.Down);
        StartTween();
        _tween.SetLoops(4).SetTrans(Tween.TransitionType.Quad);
        _tween.TweenProperty(this, "position", _place + Vector2.Up * 22, 0.14).SetEase(Tween.EaseType.Out);
        _tween.TweenProperty(this, "position", _place, 0.14).SetEase(Tween.EaseType.In);
    }

    private void StartTween()
    {
        _tween?.Kill();
        _tween = CreateTween();
    }
}
