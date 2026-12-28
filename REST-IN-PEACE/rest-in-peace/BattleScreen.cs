using System.Threading.Tasks;
using Godot;

/// <summary>A csata képernyője: megmutatja, ami a szabályokban történik, és hagy időt megnézni.</summary>
public partial class BattleScreen : Control
{
    private const int OilDropWidth = 48;
    private const int MostOilDrops = 4;
    private const float LungeDistance = 50;
    private const float LightPerOil = 0.2f;

    private FighterView _guardView;
    private FighterView _enemyView;
    private HandView _handView;
    private Control _intent;
    private BadgeRow _moveRow;
    private Label _moveLabel;
    private Label _nameLabel;
    private Label _complaintLabel;
    private TextureRect _oilRow;
    private Label _oilLabel;
    private Badge _drawPile;
    private Badge _discardPile;
    private Button _endTurnButton;
    private TextureRect _lampLight;
    private AudioStreamPlayer _cardSound;
    private AudioStreamPlayer _scareSound;
    private AudioStreamPlayer _asleepSound;
    private AudioStreamPlayer _runAwaySound;

    private Battle _battle;
    private TaskCompletionSource _turnEnd;

    public override void _Ready()
    {
        _guardView = GetNode<FighterView>("GuardView");
        _enemyView = GetNode<FighterView>("EnemyView");
        _handView = GetNode<HandView>("HandView");
        _intent = GetNode<Control>("Intent");
        _moveRow = GetNode<BadgeRow>("%MoveRow");
        _moveLabel = GetNode<Label>("%MoveLabel");
        _nameLabel = GetNode<Label>("NameLabel");
        _complaintLabel = GetNode<Label>("ComplaintLabel");
        _oilRow = GetNode<TextureRect>("OilRow");
        _oilLabel = GetNode<Label>("OilLabel");
        _drawPile = GetNode<Badge>("DrawPile");
        _discardPile = GetNode<Badge>("DiscardPile");
        _endTurnButton = GetNode<Button>("EndTurnButton");
        _lampLight = GetNode<TextureRect>("LampLight");
        _cardSound = GetNode<AudioStreamPlayer>("CardSound");
        _scareSound = GetNode<AudioStreamPlayer>("ScareSound");
        _asleepSound = GetNode<AudioStreamPlayer>("AsleepSound");
        _runAwaySound = GetNode<AudioStreamPlayer>("RunAwaySound");

        _handView.CardPlayed += OnHandCardPlayed;
        _endTurnButton.Pressed += () => _turnEnd.TrySetResult();
    }

    /// <summary>Végigjátszik egy csatát, és csak akkor tér vissza, amikor vége.</summary>
    public async Task Play(Battle battle)
    {
        _battle = battle;
        EnemyKind enemyKind = battle.EnemyKind;
        _nameLabel.Text = enemyKind.Name;
        _complaintLabel.Text = enemyKind.Complaint;
        _guardView.Introduce(battle.Guard, "guard");
        _enemyView.Introduce(battle.Enemy, enemyKind.Id);
        Show();

        while (!battle.IsOver)
        {
            battle.StartTurn();
            ShowBattle();
            await WaitForPlayer();

            battle.EndTurn();
            ShowBattle();
            await Wait(0.5);

            if (!battle.IsOver)
            {
                _enemyView.Lunge(-LungeDistance);
                _scareSound.Play();
                await Wait(0.12);
                battle.PlayEnemyTurn();
                ShowBattle();
                await Wait(0.7);
            }
        }

        if (battle.Guard.IsOut)
        {
            _guardView.RunAway();
            _runAwaySound.Play();
        }
        else
        {
            _enemyView.FallAsleep(enemyKind.Id);
            _asleepSound.Play();
        }

        await Wait(1.5);
        Hide();
    }

    /// <summary>A te köröd addig tart, amíg meg nem nyomod a gombot, vagy el nem dől a csata.</summary>
    private async Task WaitForPlayer()
    {
        _turnEnd = new TaskCompletionSource();
        _endTurnButton.Disabled = false;
        await _turnEnd.Task;
        _endTurnButton.Disabled = true;
    }

    private void OnHandCardPlayed(Card card)
    {
        _battle.Play(card);
        _guardView.Lunge(LungeDistance);
        _cardSound.Play();
        ShowBattle();

        if (_battle.IsOver)
        {
            _turnEnd.TrySetResult();
        }
    }

    private void ShowBattle()
    {
        _guardView.Show(_battle.Guard);
        _enemyView.Show(_battle.Enemy);
        _handView.Show(_battle);

        _oilLabel.Text = $"{_battle.Oil} csepp";
        _oilRow.Size = new Vector2(OilDropWidth * Mathf.Min(_battle.Oil, MostOilDrops), _oilRow.Size.Y);
        _oilRow.Visible = _battle.Oil > 0;
        CreateTween().TweenProperty(_lampLight, "scale", Vector2.One * (0.5f + LightPerOil * _battle.Oil), 0.3);
        _drawPile.Show("draw-pile", $"{_battle.Deck.DrawCount}", "Innen húzol. Ha elfogy, az eldobott lapokból lesz új.");
        _discardPile.Show("discard-pile", $"{_battle.Deck.DiscardCount}", "Az eldobott lapok.");

        _intent.Visible = !_battle.IsOver;
        _moveLabel.Text = _battle.NextMove.Name;
        _moveRow.Clear();

        foreach (Effect effect in _battle.NextMove.Effects)
        {
            string hint = effect is StatusEffect statusEffect ? statusEffect.Status.GetHint() : "Erre készül.";
            _moveRow.Add(effect.Icon, effect.GetValue(_battle.Enemy, _battle.Guard), hint);
        }
    }

    private async Task Wait(double seconds)
    {
        await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
    }
}
