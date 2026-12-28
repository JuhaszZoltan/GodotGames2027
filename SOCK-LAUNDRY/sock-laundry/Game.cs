using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>A mosoda: jönnek a rendelések, megy a mosás, telik az idő.</summary>
public partial class Game : Control
{
    private const int SpinMinutes = 3;

    /// <summary>Ugyanabból a magból mindig ugyanazok a zoknik jönnek. Nullánál minden játék más.</summary>
    [Export] private int _seed;

    private Drum _drum;
    private Counter _counter;
    private Label _timeLabel;
    private Button _spinButton;
    private Label _chainLabel;
    private Timer _hintTimer;
    private AudioStreamPlayer _swapSound;
    private AudioStreamPlayer _popSound;
    private AudioStreamPlayer _spinSound;
    private AudioStreamPlayer _doneSound;
    private AudioStreamPlayer _lateSound;
    private AudioStreamPlayer _burpSound;

    private Random _random;
    private Board _board;
    private Basket _basket;
    private int _orderIndex;
    private int _minutes;
    private int _washedCount;
    private bool _isBusy;

    public override void _Ready()
    {
        _drum = GetNode<Drum>("%Drum");
        _counter = GetNode<Counter>("Counter");
        _timeLabel = GetNode<Label>("%TimeLabel");
        _spinButton = GetNode<Button>("%SpinButton");
        _chainLabel = GetNode<Label>("%ChainLabel");
        _hintTimer = GetNode<Timer>("HintTimer");
        _swapSound = GetNode<AudioStreamPlayer>("SwapSound");
        _popSound = GetNode<AudioStreamPlayer>("PopSound");
        _spinSound = GetNode<AudioStreamPlayer>("SpinSound");
        _doneSound = GetNode<AudioStreamPlayer>("DoneSound");
        _lateSound = GetNode<AudioStreamPlayer>("LateSound");
        _burpSound = GetNode<AudioStreamPlayer>("BurpSound");

        _drum.Dragged += OnDrumDragged;
        _counter.NextPressed += OnCounterNextPressed;
        _hintTimer.Timeout += OnHintTimerTimeout;
        _spinButton.Pressed += OnSpinButtonPressed;

        Order.Load();

        int seed = _seed == 0 ? Random.Shared.Next() : _seed;
        GD.Print($"A mai mosás magja: {seed}");
        _random = new Random(seed);

        StartOrder();
    }

    private async void StartOrder()
    {
        Order order = Order.All[_orderIndex];
        _isBusy = true;
        _board = new Board(Drum.BoardSize, order.Drum, _random);
        _basket = new Basket(order);
        _minutes = order.Minutes;

        _counter.ShowCustomer(order.Image, order.Customer, order.Request);
        _counter.AddOrderRows(order.Wanted.Keys);
        ShowProgress();

        await _drum.Fill(_board);
        EndTurn();
    }

    private async void OnDrumDragged(Vector2I from, Vector2I to)
    {
        if (_isBusy || !_board.IsInside(to))
        {
            return;
        }

        _isBusy = true;
        _hintTimer.Stop();

        Move move = new(from, to);
        _swapSound.Play();
        _board.Swap(move);
        await _drum.MoveSocks();

        if (_board.FindLines().Count > 0)
        {
            _minutes--;
            await Wash();
        }
        else
        {
            _board.Swap(move);
            await _drum.MoveSocks();
        }

        EndTurn();
    }

    /// <summary>Kiveszi a kész sorokat, és újra megnézi, mert a leeső zoknikból is lehet sor.</summary>
    private async Task Wash()
    {
        int chain = 0;

        while (_board.FindLines() is { Count: > 0 } lines)
        {
            chain++;
            List<Sock> removed = _board.Remove(lines);
            _washedCount += removed.Count;
            _basket.Add(removed);
            ShowProgress();
            ShowChain(chain);

            _popSound.PitchScale = 1 + 0.15f * (chain - 1);
            _popSound.Play();

            await _drum.RemoveSocks(removed);
            _board.Fall();
            await _drum.MoveSocks();
        }

        if (_board.FindMoves().Count == 0)
        {
            await Spin();
        }
    }

    private async Task Spin()
    {
        _board.Shuffle();
        _spinSound.Play();
        await _drum.Spin();
    }

    /// <summary>Kész a rendelés? Letelt az idő? Ha egyik sem, jöhet a következő csere.</summary>
    private void EndTurn()
    {
        Order order = Order.All[_orderIndex];

        if (_basket.IsFull)
        {
            _doneSound.Play();
            _counter.ShowCustomer($"{order.Image}-happy", order.Customer, order.Thanks, "Következő!");
        }
        else if (_minutes == 0)
        {
            _lateSound.Play();
            string speech = "Lejárt a mosás, és még mindig fázik a lábam. Megvárom a következőt.";
            _counter.ShowCustomer(order.Image, order.Customer, speech, "Újra");
        }
        else
        {
            _isBusy = false;
            _hintTimer.Start();
        }
    }

    private async void OnSpinButtonPressed()
    {
        if (_isBusy)
        {
            return;
        }

        _isBusy = true;
        _hintTimer.Stop();
        _minutes -= SpinMinutes;
        ShowProgress();

        await Spin();
        EndTurn();
    }

    private void OnCounterNextPressed()
    {
        if (_orderIndex == Order.All.Length)
        {
            _orderIndex = 0;
            _washedCount = 0;
        }
        else if (_basket.IsFull)
        {
            _orderIndex++;
        }

        if (_orderIndex == Order.All.Length)
        {
            string speech = $"Ma {_washedCount} zoknit mostál ki. Egy hiányzik. "
                + "A mosógép böfög egyet, és úgy tesz, mintha aludna.";
            _burpSound.Play();
            _counter.ShowCustomer("closing", "Zárás", speech, "Elölről");
        }
        else
        {
            StartOrder();
        }
    }

    private void OnHintTimerTimeout()
    {
        _drum.ShowHint(_board.FindMoves()[0]);
        _hintTimer.Start();
    }

    private void ShowProgress()
    {
        _timeLabel.Text = $"0:{_minutes:00}";
        _spinButton.Disabled = _minutes <= SpinMinutes;
        _counter.ShowMissing(_basket.Missing);
    }

    private void ShowChain(int chain)
    {
        if (chain < 2)
        {
            return;
        }

        _chainLabel.Text = $"{chain}×";

        Tween tween = _chainLabel.CreateTween();
        tween.TweenProperty(_chainLabel, "modulate:a", 1.0, 0.05);
        tween.TweenProperty(_chainLabel, "scale", Vector2.One, 0.25)
            .From(Vector2.One * 0.4f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(_chainLabel, "modulate:a", 0.0, 0.4);
    }
}
