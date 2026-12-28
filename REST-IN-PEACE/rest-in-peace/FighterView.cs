using System;
using Godot;

/// <summary>A csata egyik résztvevője a képernyőn.</summary>
public partial class FighterView : Control
{
    [Export] private Texture2D _staminaIcon;

    private TextureRect _picture;
    private ProgressBar _staminaBar;
    private Label _staminaLabel;
    private Badge _cover;
    private BadgeRow _statusRow;
    private Label _lossLabel;
    private Vector2 _pictureHome;
    private int _shownStamina;

    public override void _Ready()
    {
        _picture = GetNode<TextureRect>("Picture");
        _staminaBar = GetNode<ProgressBar>("StaminaBar");
        _staminaLabel = GetNode<Label>("StaminaBar/Label");
        _cover = GetNode<Badge>("Cover");
        _statusRow = GetNode<BadgeRow>("StatusRow");
        _lossLabel = GetNode<Label>("LossLabel");
        _pictureHome = _picture.Position;
        GetNode<TextureRect>("StaminaIcon").Texture = _staminaIcon;
    }

    /// <summary>Új csata: új arc, és ami az előzőből maradt, eltűnik.</summary>
    public void Introduce(Fighter fighter, string picture)
    {
        _picture.Texture = GD.Load<Texture2D>($"res://images/{picture}.svg");
        _picture.Position = _pictureHome;
        _picture.Modulate = Colors.White;
        _shownStamina = fighter.Stamina;
        Show(fighter);
    }

    public void Show(Fighter fighter)
    {
        if (fighter.Stamina < _shownStamina)
        {
            ShowLoss(_shownStamina - fighter.Stamina);
        }

        _shownStamina = fighter.Stamina;
        _staminaBar.MaxValue = fighter.MaxStamina;
        _staminaBar.Value = fighter.Stamina;
        _staminaLabel.Text = $"{fighter.Stamina} / {fighter.MaxStamina}";

        _cover.Visible = fighter.Cover > 0;
        _cover.Show("cover", $"{fighter.Cover}", "Ennyit felfog. A köre elején lekerül.");

        _statusRow.Clear();

        foreach (Status status in Enum.GetValues<Status>())
        {
            if (fighter[status] > 0)
            {
                _statusRow.Add(status.GetIcon(), $"{fighter[status]}", $"{status.GetName()}: {status.GetHint()}");
            }
        }
    }

    /// <summary>Egyet lép a másik felé, aztán vissza.</summary>
    public void Lunge(float distance)
    {
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(_picture, "position:x", _pictureHome.X + distance, 0.12);
        tween.TweenProperty(_picture, "position:x", _pictureHome.X, 0.2);
    }

    public void FallAsleep(string picture)
    {
        _picture.Texture = GD.Load<Texture2D>($"res://images/{picture}-asleep.svg");
    }

    public void RunAway()
    {
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        tween.TweenProperty(_picture, "position:x", _pictureHome.X - 400, 0.7);
    }

    private void ShowLoss(int loss)
    {
        _lossLabel.Text = $"–{loss}";

        Tween tween = CreateTween();
        tween.TweenProperty(_lossLabel, "position:y", 40.0, 0.7).From(90.0);
        tween.Parallel().TweenProperty(_lossLabel, "modulate:a", 0.0, 0.7).From(1.0).SetEase(Tween.EaseType.In);

        Tween shake = CreateTween();
        shake.TweenProperty(_picture, "rotation_degrees", 5.0, 0.05);
        shake.TweenProperty(_picture, "rotation_degrees", -5.0, 0.08);
        shake.TweenProperty(_picture, "rotation_degrees", 0.0, 0.08);
    }
}
