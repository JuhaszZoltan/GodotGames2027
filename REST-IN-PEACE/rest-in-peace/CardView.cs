using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy kártya a képernyőn. Rá lehet kattintani, és ha kézben van, húzni is lehet.</summary>
public partial class CardView : Control
{
    /// <summary>Csatán kívül nincs kire számolni: rajta nincs semmilyen állapot.</summary>
    private static readonly Fighter Nobody = new(1, 1);

    private const float LiftedScale = 1.3f;
    private const double LiftTime = 0.12;
    private const double MoveTime = 0.25;

    [Export] private Color _changedColor;

    private Control _front;
    private Tween _moveTween;
    private Vector2 _grabOffset;
    private bool _isHeld;

    public event Action<CardView> Released;

    public Card Card { get; private set; }
    public bool CanDrag { get; set; }

    public override void _Ready()
    {
        _front = GetNode<Control>("Front");
        MouseEntered += () => Lift(true);
        MouseExited += () => Lift(_isHeld);
    }

    public override void _GuiInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
        {
            _isHeld = click.Pressed;

            if (click.Pressed)
            {
                _moveTween?.Kill();
                RotationDegrees = 0;
                _grabOffset = GetGlobalMousePosition() - GlobalPosition;
            }
            else
            {
                Released?.Invoke(this);
            }
        }
        else if (inputEvent is InputEventMouseMotion && _isHeld && CanDrag)
        {
            GlobalPosition = GetGlobalMousePosition() - _grabOffset;
        }
    }

    /// <summary>Csatán kívül: a számok úgy, ahogy a kártyára nyomtatták.</summary>
    public void Show(Card card)
    {
        Show(card, Nobody, Nobody);
    }

    /// <summary>Csatában: a számok úgy, ahogy most hatnának.</summary>
    public void Show(Card card, Fighter user, Fighter target)
    {
        Card = card;
        CardKind kind = card.Kind;

        GetNode<TextureRect>("Front/Frame").Texture = GD.Load<Texture2D>($"res://cards/frame-{kind.Rarity}.svg".ToLowerInvariant());
        GetNode<TextureRect>("Front/Picture").Texture = GD.Load<Texture2D>($"res://cards/{kind.Id}.svg");
        GetNode<Label>("Front/NameLabel").Text = kind.Name;
        GetNode<Label>("Front/NoteLabel").Text = kind.Note;
        GetNode<Label>("Front/OilLabel").Text = $"{kind.Oil}";
        GetNode<Control>("Front/OilDrop").Visible = kind.Oil is not null;
        GetNode<RichTextLabel>("Front/EffectLabel").Text = GetEffectText(kind, user, target);
        TooltipText = string.Join("\n", kind.Effects.OfType<StatusEffect>().Select(effect => effect.Status.GetHint()));
    }

    public void MoveTo(Vector2 position, float degrees)
    {
        _moveTween?.Kill();
        _moveTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _moveTween.TweenProperty(this, "position", position, MoveTime);
        _moveTween.TweenProperty(this, "rotation_degrees", degrees, MoveTime);
    }

    /// <summary>Odarepül, közben összemegy, és eltűnik.</summary>
    public void FlyAway(Vector2 position)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        MoveTo(position, 0);
        _moveTween.TweenProperty(this, "scale", Vector2.One * 0.1f, MoveTime);
        _moveTween.Chain().TweenCallback(Callable.From(QueueFree));
    }

    /// <summary>Kiemeli a többi közül, vagy visszaengedi. Csak a kép mozdul, az egeret figyelő terület marad.</summary>
    private void Lift(bool isLifted)
    {
        ZIndex = isLifted ? 1 : 0;
        CreateTween().TweenProperty(_front, "scale", Vector2.One * (isLifted ? LiftedScale : 1), LiftTime);
    }

    private string GetEffectText(CardKind kind, Fighter user, Fighter target)
    {
        List<string> lines = [];

        foreach (Effect effect in kind.Effects)
        {
            string value = effect.GetValue(user, target);
            bool isChanged = value != effect.GetValue(Nobody, Nobody);
            string color = isChanged ? $"[color={_changedColor.ToHtml()}]" : "[color=black]";
            lines.Add($"{effect.Name}: {color}[b]{value}[/b][/color]");
        }

        if (kind.IsOnce)
        {
            lines.Add("[i]Egyszeri[/i]");
        }

        return string.Join("\n", lines);
    }
}
