using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>A csata képernyője: felváltva lépteti a két felet, és megmutatja, mi történt.</summary>
public partial class Battle : Control
{
    [Export] private double _pause = 0.6;

    private static readonly Color HitColor = new("ff6b5e");
    private static readonly Color EnemyDieColor = new("ffb3a6");

    private TextureRect _picture;
    private Label _titleLabel;
    private Label _logLabel;
    private HealthBar _enemyBar;
    private HealthBar _heroBar;
    private ChoiceList _moveList;
    private Die _die;
    private AudioStreamPlayer _hitSound;
    private AudioStreamPlayer _missSound;

    private Combatant _hero;
    private Combatant _enemy;

    public override void _Ready()
    {
        _picture = GetNode<TextureRect>("%Picture");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _logLabel = GetNode<Label>("%LogLabel");
        _enemyBar = GetNode<HealthBar>("%EnemyBar");
        _heroBar = GetNode<HealthBar>("%HeroBar");
        _moveList = GetNode<ChoiceList>("%MoveList");
        _die = GetNode<Die>("%Die");
        _hitSound = GetNode<AudioStreamPlayer>("HitSound");
        _missSound = GetNode<AudioStreamPlayer>("MissSound");
        Hide();
    }

    /// <summary>Lejátszik egy teljes harcot. Igazat ad, ha a hős győzött.</summary>
    public async Task<bool> Fight(Combatant hero, Combatant enemy, Texture2D picture)
    {
        _hero = hero;
        _enemy = enemy;
        _picture.Texture = picture;
        _titleLabel.Text = enemy.Name;
        _logLabel.Text = "Te kezdesz.";
        _enemyBar.SetUp(enemy);
        _heroBar.SetUp(hero);
        _die.Hide();
        Show();

        bool hasWon = await PlayRounds();

        _die.Hide();
        _logLabel.Text += hasWon ? "\n\nGyőztél!" : "\n\nElfogyott az életerőd.";
        await WaitForContinue();

        Hide();
        return hasWon;
    }

    private async Task<bool> PlayRounds()
    {
        while (true)
        {
            Move move = await ChooseMove();
            _logLabel.Text = "";
            await PlayMove(_hero, _enemy, move);

            if (_enemy.IsDown)
            {
                return true;
            }

            if (move.IsQuick)
            {
                continue;
            }

            await PlayEnemyTurn();

            if (_hero.IsDown)
            {
                return false;
            }
        }
    }

    /// <summary>Az ellenfél köre. A gyors mozdulata után ő is folytathatja.</summary>
    private async Task PlayEnemyTurn()
    {
        Move move;

        do
        {
            move = _enemy.PickMove();
            await PlayMove(_enemy, _hero, move);
        }
        while (move.IsQuick && !_hero.IsDown);
    }

    /// <summary>Kirakja a gombokat, és megvárja, amíg a játékos rákattint az egyikre.</summary>
    private async Task<Move> ChooseMove()
    {
        TaskCompletionSource<Move> choice = new();

        foreach (Move move in _hero.Sheet.Moves)
        {
            Button button = _moveList.Add(GetMoveText(move), () => choice.SetResult(move));
            button.Disabled = !_hero.CanUse(move);
        }

        Move chosenMove = await choice.Task;
        _moveList.Clear();
        return chosenMove;
    }

    private async Task WaitForContinue()
    {
        TaskCompletionSource click = new();
        _moveList.Add("Tovább.", click.SetResult);
        await click.Task;
        _moveList.Clear();
    }

    private string GetMoveText(Move move)
    {
        List<string> details = [];

        if (move.Damage is not null)
        {
            string count = move.Attacks > 1 ? $"{move.Attacks} × " : "";
            details.Add($"{_hero.GetHitChance(_enemy, move)}%");
            details.Add($"sebzés: {count}{move.Damage}");
        }

        if (move.Healing is not null)
        {
            details.Add($"életerő: {move.Healing}");
        }

        if (move.IsQuick)
        {
            details.Add("gyors");
        }

        if (move.Uses is not null)
        {
            details.Add($"még {_hero.GetUsesLeft(move)}");
        }

        return $"{move.Name} ({string.Join(", ", details)})";
    }

    private async Task PlayMove(Combatant attacker, Combatant target, Move move)
    {
        int healing = attacker.Use(move);
        WriteLine($"{attacker.Name}: {move.Name}");

        if (move.Damage is null)
        {
            WriteLine(healing > 0 ? $"+{healing} életerő." : "A következő támadás előnyben lesz.");
            ShowBars();
            await Wait();
            return;
        }

        for (int i = 0; i < move.Attacks && !target.IsDown; i++)
        {
            await PlayAttack(attacker, target, move);
        }
    }

    private async Task PlayAttack(Combatant attacker, Combatant target, Move move)
    {
        Attack attack = attacker.Attack(target, move);
        string text = "";

        if (attack.Roll > 0)
        {
            _die.SelfModulate = attacker == _enemy ? EnemyDieColor : Colors.White;
            await _die.ShowRoll(attack.Roll);
            int bonus = attack.Total - attack.Roll;
            text = $"{attack.Roll} + {bonus} = {attack.Total}, és {target.Sheet.Armor} kellett. ";
        }

        if (attack.IsHit)
        {
            text += $"{(attack.IsCritical ? "Telitalálat" : "Talált")}, {attack.Damage} sebzés.";
            Flash(target == _enemy ? _picture : _heroBar);
            _hitSound.Play();
        }
        else
        {
            text += "Mellé.";
            _missSound.Play();
        }

        WriteLine(text);
        ShowBars();
        await Wait();
    }

    private void WriteLine(string text)
    {
        _logLabel.Text += _logLabel.Text == "" ? text : $"\n{text}";
    }

    private void ShowBars()
    {
        _enemyBar.ShowHitPoints(_enemy);
        _heroBar.ShowHitPoints(_hero);
    }

    private void Flash(Control control)
    {
        Tween tween = control.CreateTween();
        tween.TweenProperty(control, "modulate", HitColor, 0.08);
        tween.TweenProperty(control, "modulate", Colors.White, 0.35);
    }

    private async Task Wait()
    {
        await ToSignal(GetTree().CreateTimer(_pause), SceneTreeTimer.SignalName.Timeout);
    }
}
