using Godot;

/// <summary>Egy zokni képe a dobban.</summary>
public partial class SockView : Sprite2D
{
    private Sprite2D _bubble;

    public override void _Ready()
    {
        _bubble = GetNode<Sprite2D>("Bubble");
    }

    public void ShowSock(Sock sock)
    {
        Texture = GD.Load<Texture2D>($"res://images/{sock.Pattern}.svg");
        _bubble.Visible = sock.HasBubble;
    }

    /// <summary>Összemegy, mint a gyapjú kilencven fokon, és eltűnik.</summary>
    public void Shrink()
    {
        Tween tween = CreateTween();
        tween.TweenProperty(this, "scale", Vector2.One * 1.2f, 0.08);
        tween.TweenProperty(this, "scale", Vector2.Zero, 0.16);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    /// <summary>Bukfencezik egyet, amíg a centrifuga átdobja a helyére.</summary>
    public void Tumble()
    {
        CreateTween().TweenProperty(this, "rotation", 0.0, 0.5).From(-Mathf.Tau);
    }

    /// <summary>Integet: vele érdemes cserélni.</summary>
    public void Wave()
    {
        Tween tween = CreateTween().SetLoops(3);
        tween.TweenProperty(this, "rotation", 0.25, 0.12);
        tween.TweenProperty(this, "rotation", -0.25, 0.24);
        tween.TweenProperty(this, "rotation", 0.0, 0.12);
    }
}
