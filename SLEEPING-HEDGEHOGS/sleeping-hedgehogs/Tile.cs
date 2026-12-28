using Godot;

/// <summary>Egy mező a képernyőn: fű, szám, avar, tábla, sün. A szabályokról nem tud, csak mutatja, amit mondanak neki.</summary>
public partial class Tile : Control
{
    [Signal] public delegate void RakedEventHandler();
    [Signal] public delegate void SignToggledEventHandler();

    // Az 1-es, a 2-es és a többi szám színe, egészen nyolcig.
    private static readonly Color[] NumberColors =
    [
        new("295999"), new("1f6129"), new("ad291f"), new("522980"),
        new("80330d"), new("0d666b"), new("1f1f1f"), new("666666")
    ];

    [Export] private Texture2D[] _leafPiles = [];
    [Export] private Texture2D _asleep;
    [Export] private Texture2D _awake;

    private Label _numberLabel;
    private TextureRect _leaves;
    private TextureRect _hedgehog;
    private TextureRect _sign;

    public override void _Ready()
    {
        _numberLabel = GetNode<Label>("NumberLabel");
        _leaves = GetNode<TextureRect>("Leaves");
        _hedgehog = GetNode<TextureRect>("Hedgehog");
        _sign = GetNode<TextureRect>("Sign");

        _leaves.Texture = _leafPiles[GD.RandRange(0, _leafPiles.Length - 1)];
        _leaves.RotationDegrees = GD.RandRange(0, 3) * 90;

        MouseEntered += () => _leaves.SelfModulate = Colors.White * 1.2f;
        MouseExited += () => _leaves.SelfModulate = Colors.White;
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true } click)
        {
            return;
        }

        if (click.ButtonIndex == MouseButton.Left)
        {
            EmitSignal(SignalName.Raked);
        }
        else if (click.ButtonIndex == MouseButton.Right)
        {
            EmitSignal(SignalName.SignToggled);
        }
    }

    /// <summary>Az avar elszáll, és előkerül a szám.</summary>
    public void Clear(int hedgehogsAround, double delay)
    {
        if (hedgehogsAround > 0)
        {
            _numberLabel.Text = hedgehogsAround.ToString();
            _numberLabel.AddThemeColorOverride("font_color", NumberColors[hedgehogsAround - 1]);
        }

        Vector2 wind = new(GD.RandRange(-30, 30), -60);

        Tween tween = CreateTween().SetParallel();
        tween.TweenProperty(_leaves, "position", _leaves.Position + wind, 0.4).SetDelay(delay);
        tween.TweenProperty(_leaves, "rotation", _leaves.Rotation + 1.5f, 0.4).SetDelay(delay);
        tween.TweenProperty(_leaves, "modulate:a", 0f, 0.4).SetDelay(delay);
    }

    public void ShowSign(bool isVisible)
    {
        _sign.Visible = isVisible;
    }

    /// <summary>Előbújik a sün: a játék végén alszik tovább, vagy mérgesen néz.</summary>
    public void ShowHedgehog(bool isAwake, double delay)
    {
        _hedgehog.Texture = isAwake ? _awake : _asleep;
        _hedgehog.Scale = Vector2.Zero;
        _hedgehog.Show();

        Tween tween = CreateTween();
        tween.TweenInterval(delay);
        tween.TweenCallback(Callable.From(_sign.Hide));
        tween.TweenProperty(_hedgehog, "scale", Vector2.One, 0.3)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);
    }
}
