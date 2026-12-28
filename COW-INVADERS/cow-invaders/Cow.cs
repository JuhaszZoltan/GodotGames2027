using Godot;

/// <summary>Egy tehén a réten, vagyis egy élet. Elrabolható, és ha szerencséje van, vissza is kerül.</summary>
public partial class Cow : Node2D
{
    private static readonly Vector2 HighAbove = new(0, -700);

    private Sprite2D _sprite;
    private Polygon2D _light;
    private Tween _tween;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _light = GetNode<Polygon2D>("Light");
    }

    public void Abduct()
    {
        RemoveFromGroup("cows");
        AddToGroup("abducted_cows");
        Fly(HighAbove);
    }

    public void Return()
    {
        RemoveFromGroup("abducted_cows");
        AddToGroup("cows");
        Fly(Vector2.Zero);
    }

    private void Fly(Vector2 target)
    {
        _light.Show();

        // Ha még az előző útja tart, az itt véget ér.
        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenProperty(_sprite, "position", target, 1.2).SetTrans(Tween.TransitionType.Sine);
        _tween.TweenCallback(Callable.From(_light.Hide));
    }
}
