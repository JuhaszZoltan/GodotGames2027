using System.Collections.Generic;
using Godot;

/// <summary>Az asztal a képernyő alján: lekvár, dicséret, nagymamák, busz.</summary>
public partial class Kitchen : Control
{
    [Signal] public delegate void CardPressedEventHandler(int index);
    [Signal] public delegate void BusPressedEventHandler();
    [Signal] public delegate void LevelUpPressedEventHandler();
    [Signal] public delegate void RulePressedEventHandler();
    [Signal] public delegate void GoHomePressedEventHandler();

    private const float JarWidth = 22;

    [Export] private PackedScene _cardScene;

    private readonly Dictionary<GrandmaKind, GrandmaCard> _cards = [];
    private Control _jarRow;
    private Label _praiseLabel;
    private Label _busLabel;
    private Label _infoLabel;
    private Control _grandmaButtons;
    private Button _levelUpButton;
    private Button _ruleButton;
    private Button _goHomeButton;
    private Button _busButton;
    private Button _speedButton;
    private Grandma _grandma;
    private string _news;
    private string _about;
    private int _praise;

    public override void _Ready()
    {
        _jarRow = GetNode<Control>("%JarRow");
        _praiseLabel = GetNode<Label>("%PraiseLabel");
        _busLabel = GetNode<Label>("%BusLabel");
        _infoLabel = GetNode<Label>("%InfoLabel");
        _grandmaButtons = GetNode<Control>("%GrandmaButtons");
        _levelUpButton = GetNode<Button>("%LevelUpButton");
        _ruleButton = GetNode<Button>("%RuleButton");
        _goHomeButton = GetNode<Button>("%GoHomeButton");
        _busButton = GetNode<Button>("%BusButton");
        _speedButton = GetNode<Button>("%SpeedButton");

        _levelUpButton.Pressed += () => EmitSignal(SignalName.LevelUpPressed);
        _ruleButton.Pressed += () => EmitSignal(SignalName.RulePressed);
        _goHomeButton.Pressed += () => EmitSignal(SignalName.GoHomePressed);
        _busButton.Pressed += () => EmitSignal(SignalName.BusPressed);
        _speedButton.Pressed += ChangeSpeed;
        Engine.TimeScale = 1;
    }

    public void AddCards(GrandmaKind[] kinds)
    {
        for (int i = 0; i < kinds.Length; i++)
        {
            int index = i;
            GrandmaKind kind = kinds[i];
            GrandmaCard card = _cardScene.Instantiate<GrandmaCard>();
            card.SetUp(kind);
            card.Pressed += () => EmitSignal(SignalName.CardPressed, index);
            card.MouseEntered += () => ShowAbout(kind.About);
            card.MouseExited += () => ShowAbout(null);
            GetNode("%CardRow").AddChild(card);
            _cards[kind] = card;
            ShowPrice(kind, kind.Levels[0].Price);
        }
    }

    public void ShowJars(int jars)
    {
        _jarRow.Size = new Vector2(jars * JarWidth, _jarRow.Size.Y);
        CreateTween().TweenProperty(_jarRow, "modulate", Colors.White, 0.6).From(Colors.Red);
    }

    public void ShowPrice(GrandmaKind kind, int price)
    {
        _cards[kind].ShowPrice(price);
    }

    public void ShowPraise(int praise)
    {
        _praise = praise;
        _praiseLabel.Text = praise.ToString();
        ShowInfo();

        foreach (GrandmaCard card in _cards.Values)
        {
            card.ShowPraise(praise);
        }
    }

    /// <summary>Megmutatja, hányadik busz jön, és mit beszélnek róla.</summary>
    public void ShowNextBus(int index)
    {
        _busLabel.Text = $"{index + 1}. busz / {Bus.All.Length}";
        _busButton.Disabled = false;
        _news = Bus.All[index].News;
        ShowInfo();
    }

    public void ShowBusArrived()
    {
        _busButton.Disabled = true;
    }

    /// <summary>A kijelölt nagymama adatai és gombjai. Null: senki sincs kijelölve.</summary>
    public void ShowGrandma(Grandma grandma)
    {
        _grandma = grandma;
        ShowInfo();
    }

    /// <summary>Annak a kártyának a leírása, amelyik fölött az egér áll. Null: egyik fölött sem.</summary>
    private void ShowAbout(string about)
    {
        _about = about;
        ShowInfo();
    }

    private void ShowInfo()
    {
        _grandmaButtons.Visible = _grandma is not null && _about is null;

        if (!_grandmaButtons.Visible)
        {
            _infoLabel.Text = _about ?? _news;
            return;
        }

        GrandmaLevel next = _grandma.NextLevel;
        _infoLabel.Text = $"{_grandma.Kind.Name}, {_grandma.LevelNumber}. szint";
        _levelUpButton.Text = next is null ? "Mindent tud" : $"Megdicsérem ({next.Price})";
        _levelUpButton.Disabled = next is null || next.Price > _praise;
        _ruleButton.Text = _grandma.Rule switch
        {
            TargetRule.Hungriest => "A legéhesebbet",
            TargetRule.Nearest => "A legközelebbit",
            _ => "Aki elöl jár"
        };
        _ruleButton.Visible = _grandma.Level.Portion > 0;
        _goHomeButton.Text = $"Hazaküldöm (+{_grandma.Refund})";
    }

    private void ChangeSpeed()
    {
        Engine.TimeScale = Engine.TimeScale % 3 + 1;
        _speedButton.Text = $"{Engine.TimeScale}×";
    }
}
