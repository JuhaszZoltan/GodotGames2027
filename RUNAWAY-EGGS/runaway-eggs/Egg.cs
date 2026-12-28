using Godot;

/// <summary>Egy tojás képe: gurul, csúszik, a fészekben megmelegszik, a végén kikel.</summary>
public partial class Egg : Node2D
{
    /// <summary>A leghosszabb csúszás sem tart tovább ennyi másodpercnél.</summary>
    public const double LongestRoll = 0.6;

    [Export] private Texture2D _cold;
    [Export] private Texture2D _warm;
    [Export] private Texture2D _chick;

    private Sprite2D _sprite;
    private AudioStreamPlayer _rollSound;
    private AudioStreamPlayer _slideSound;
    private AudioStreamPlayer _homeSound;
    private Tween _tween;
    private Vector2 _place;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _rollSound = GetNode<AudioStreamPlayer>("RollSound");
        _slideSound = GetNode<AudioStreamPlayer>("SlideSound");
        _homeSound = GetNode<AudioStreamPlayer>("HomeSound");
    }

    public void PlaceAt(Vector2 place, bool isHome)
    {
        _place = place;
        Position = place;
        _sprite.Texture = isHome ? _warm : _cold;
    }

    /// <summary>Átgurul az új helyére. Ha már ott van, nem csinál semmit.</summary>
    public void RollTo(Vector2 place, bool isHome)
    {
        if (place == _place)
        {
            return;
        }

        float distance = _place.DistanceTo(place);
        bool isSliding = distance > 100;
        _place = place;
        _sprite.Texture = _cold;
        _sprite.Rotation = 0;
        (isSliding ? _slideSound : _rollSound).Play();

        // Egy mező 0,15 másodperc, mint a pingvin lépése. A hosszú csúszás ennél gyorsabb.
        double time = Mathf.Min(LongestRoll, 0.07 + distance / 1200);

        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenProperty(this, "position", place, time);

        if (isSliding)
        {
            _tween.Parallel().TweenProperty(_sprite, "rotation", Mathf.Tau, time);
        }

        if (isHome)
        {
            _tween.TweenCallback(Callable.From(WarmUp));
        }
    }

    /// <summary>Kikel: a tojás helyén egy fióka ugrál.</summary>
    public void Hatch(double delay)
    {
        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenInterval(delay);
        _tween.TweenCallback(Callable.From(() => _sprite.Texture = _chick));

        for (int i = 0; i < 3; i++)
        {
            _tween.TweenProperty(this, "position", _place + Vector2.Up * 16, 0.12);
            _tween.TweenProperty(this, "position", _place, 0.12);
        }
    }

    private void WarmUp()
    {
        _sprite.Texture = _warm;
        _homeSound.Play();
    }
}
