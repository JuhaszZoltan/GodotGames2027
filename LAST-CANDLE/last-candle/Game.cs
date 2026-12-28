using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Az éjszaka menete: óra, viaszcseppek, szintlépés, és a vége.</summary>
public partial class Game : Node2D
{
    [Export] private PackedScene _dropScene;
    [Export] private Upgrade[] _upgrades = [];
    [Export] private Upgrade _firstUpgrade;
    [Export] private double _hourLength = 30;

    private const int StartHour = 22;
    private const int HoursUntilDawn = 8;
    private const int Choices = 3;

    private readonly Dictionary<Upgrade, int> _levels = [];

    private Candle _candle;
    private EnemySpawner _spawner;
    private Node2D _drops;
    private CanvasModulate _darkness;
    private Label _clockLabel;
    private Label _killsLabel;
    private ProgressBar _dropBar;
    private UpgradeMenu _upgradeMenu;
    private Menu _menu;
    private AudioStreamPlayer _bellSound;
    private AudioStreamPlayer _levelUpSound;
    private AudioStreamPlayer _dawnSound;
    private AudioStreamPlayer _goOutSound;

    private double _time;
    private int _hour;
    private int _kills;
    private bool _isOver;

    public override void _Ready()
    {
        _candle = GetNode<Candle>("Candle");
        _spawner = GetNode<EnemySpawner>("EnemySpawner");
        _drops = GetNode<Node2D>("Drops");
        _darkness = GetNode<CanvasModulate>("Darkness");
        _clockLabel = GetNode<Label>("%ClockLabel");
        _killsLabel = GetNode<Label>("%KillsLabel");
        _dropBar = GetNode<ProgressBar>("%DropBar");
        _upgradeMenu = GetNode<UpgradeMenu>("UpgradeMenu");
        _menu = GetNode<Menu>("Menu");
        _bellSound = GetNode<AudioStreamPlayer>("BellSound");
        _levelUpSound = GetNode<AudioStreamPlayer>("LevelUpSound");
        _dawnSound = GetNode<AudioStreamPlayer>("DawnSound");
        _goOutSound = GetNode<AudioStreamPlayer>("GoOutSound");

        _candle.DropCollected += OnDropCollected;
        _candle.BurnedDown += OnCandleBurnedDown;
        _spawner.EnemyDied += OnEnemyDied;
        _upgradeMenu.Chosen += OnUpgradeChosen;

        OnUpgradeChosen(_firstUpgrade);
        _spawner.StartHour(0);
    }

    public override void _Process(double delta)
    {
        if (_isOver)
        {
            return;
        }

        _time += delta;
        int minutes = (int)(_time / _hourLength * 60);
        _clockLabel.Text = $"{(StartHour + minutes / 60) % 24}:{minutes % 60:00}";

        if (minutes / 60 > _hour)
        {
            _hour++;
            StartNextHour();
        }
    }

    private void StartNextHour()
    {
        _bellSound.Play();

        if (_hour < HoursUntilDawn)
        {
            _spawner.StartHour(_hour);
        }
        else
        {
            EndNight();
        }
    }

    private void OnEnemyDied(int drops, Vector2 position)
    {
        _kills++;
        _killsLabel.Text = _kills.ToString();

        for (int i = 0; i < drops; i++)
        {
            WaxDrop drop = _dropScene.Instantiate<WaxDrop>();
            drop.Position = position + Vector2.FromAngle(GD.Randf() * Mathf.Tau) * 6 * i;
            _drops.CallDeferred(Node.MethodName.AddChild, drop);
        }
    }

    private void OnDropCollected()
    {
        if (_isOver)
        {
            return;
        }

        _dropBar.Value++;

        if (_dropBar.Value >= _dropBar.MaxValue)
        {
            _dropBar.Value = 0;
            _dropBar.MaxValue += 2;
            OfferUpgrades();
        }
    }

    private void OfferUpgrades()
    {
        Upgrade[] available = [.. _upgrades.Where(upgrade => _levels.GetValueOrDefault(upgrade) < upgrade.MaxLevel)];

        if (available.Length == 0)
        {
            return;
        }

        _levelUpSound.Play();
        Random.Shared.Shuffle(available);
        _upgradeMenu.Open(available.Take(Choices));
    }

    private void OnUpgradeChosen(Upgrade upgrade)
    {
        _levels[upgrade] = _levels.GetValueOrDefault(upgrade) + 1;
        upgrade.Apply(_candle);
    }

    private async void OnCandleBurnedDown()
    {
        _isOver = true;
        _goOutSound.Play();
        await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
        _menu.ShowEnd("Csonkig égtél", $"{_clockLabel.Text}-ig bírtad.\n{_kills} támadót égettél meg.");
    }

    private async void EndNight()
    {
        _isOver = true;
        _spawner.Stop();
        _candle.Rest();
        _dawnSound.Play();
        GetTree().CallGroup("enemies", Enemy.MethodName.Vanish);
        CreateTween().TweenProperty(_darkness, "color", Colors.White, 3);
        await ToSignal(GetTree().CreateTimer(3.5), SceneTreeTimer.SignalName.Timeout);
        _menu.ShowEnd("Megvirradt", $"Kitartottál hajnalig.\n{_kills} támadót égettél meg.");
    }
}
