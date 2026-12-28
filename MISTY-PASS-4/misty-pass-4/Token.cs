using Godot;

/// <summary>Egy figura vagy tárgy a barlang képén. Hogy hol a helye, azt nem ő dönti el.</summary>
public partial class Token : Node2D
{
    /// <summary>Ennyi ideig tart egy lépés, másodpercben.</summary>
    public const double StepTime = 0.16;

    private Sprite2D _picture;
    private Sprite2D _sleepSign;
    private Tween _tween;
    private float _tilt = 6;

    public Texture2D Picture
    {
        set => _picture.Texture = value;
    }

    public bool IsSleeping
    {
        set => _sleepSign.Visible = value;
    }

    public override void _Ready()
    {
        _picture = GetNode<Sprite2D>("Picture");
        _sleepSign = GetNode<Sprite2D>("SleepSign");
    }

    /// <summary>Átsétál az új helyére. Ha már ott van, marad.</summary>
    public void WalkTo(Vector2 place)
    {
        if (place == Position)
        {
            return;
        }

        _tilt = -_tilt;
        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenProperty(this, "position", place, StepTime);
        _tween.Parallel().TweenProperty(_picture, "rotation_degrees", _tilt, StepTime / 2);
        _tween.TweenProperty(_picture, "rotation_degrees", 0, StepTime / 2);
    }
}
