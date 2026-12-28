using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A játék: ő köti össze a többieket.</summary>
public partial class Game : Node2D
{
    public const int StartPraise = 150;
    private const int StartJars = 10;

    /// <summary>Ennyivel drágább minden újabb ugyanolyan nagymama, mert féltékenyek egymásra.</summary>
    private const int Jealousy = 15;

    [Export] private PackedScene _grandmaScene;

    private readonly Dictionary<Vector2I, Grandma> _grandmas = [];
    private Village _village;
    private BusStop _busStop;
    private GrandmaGhost _ghost;
    private RangeCircle _circle;
    private Kitchen _kitchen;
    private MessagePanel _messagePanel;
    private AudioStreamPlayer _buildSound;
    private AudioStreamPlayer _levelUpSound;
    private AudioStreamPlayer _jarSound;
    private AudioStreamPlayer _winSound;
    private AudioStreamPlayer _loseSound;

    private int _praise = StartPraise;
    private int _jars = StartJars;
    private int _busIndex;
    private int _guestCount;
    private Vector2I _selectedCell;
    private bool _isOver;

    /// <summary>A kijelölt mezőn álló nagymama. Null, ha a mező üres.</summary>
    private Grandma Selected => _grandmas.GetValueOrDefault(_selectedCell);

    public override void _Ready()
    {
        GuestKind.Load();
        GrandmaKind.Load();
        Bus.Load();

        _village = GetNode<Village>("Village");
        _busStop = GetNode<BusStop>("Village/Decorations/BusStop");
        _ghost = GetNode<GrandmaGhost>("GrandmaGhost");
        _circle = GetNode<RangeCircle>("RangeCircle");
        _kitchen = GetNode<Kitchen>("%Kitchen");
        _messagePanel = GetNode<MessagePanel>("%MessagePanel");
        _buildSound = GetNode<AudioStreamPlayer>("BuildSound");
        _levelUpSound = GetNode<AudioStreamPlayer>("LevelUpSound");
        _jarSound = GetNode<AudioStreamPlayer>("JarSound");
        _winSound = GetNode<AudioStreamPlayer>("WinSound");
        _loseSound = GetNode<AudioStreamPlayer>("LoseSound");

        _busStop.GuestArrived += OnBusStopGuestArrived;
        _ghost.IsFree = IsFree;
        _kitchen.CardPressed += OnKitchenCardPressed;
        _kitchen.BusPressed += OnKitchenBusPressed;
        _kitchen.LevelUpPressed += OnKitchenLevelUpPressed;
        _kitchen.RulePressed += OnKitchenRulePressed;
        _kitchen.GoHomePressed += OnKitchenGoHomePressed;
        _messagePanel.ButtonPressed += OnMessagePanelButtonPressed;

        _kitchen.AddCards(GrandmaKind.All);
        _kitchen.ShowJars(_jars);
        _kitchen.ShowPraise(_praise);
        _kitchen.ShowNextBus(_busIndex);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right } click)
        {
            return;
        }

        Vector2I cell = Village.GetCell(GetGlobalMousePosition());

        if (click.ButtonIndex == MouseButton.Right)
        {
            _ghost.PutAway();
        }
        else if (_ghost.Kind is null)
        {
            Select(cell);
        }
        else if (IsFree(cell))
        {
            Build(_ghost.Kind, cell);
            _ghost.PutAway();
        }
    }

    private bool IsFree(Vector2I cell)
    {
        return _village.IsFree(cell) && !_grandmas.ContainsKey(cell);
    }

    private void Build(GrandmaKind kind, Vector2I cell)
    {
        int price = GetPrice(kind);
        Grandma grandma = _grandmaScene.Instantiate<Grandma>();
        grandma.Kind = kind;
        grandma.Position = Village.GetCenter(cell);
        _village.AddChild(grandma);
        _buildSound.Play();
        _grandmas[cell] = grandma;
        _kitchen.ShowPrice(kind, GetPrice(kind));
        AddPraise(-price);
    }

    private int GetPrice(GrandmaKind kind)
    {
        int count = _grandmas.Values.Count(grandma => grandma.Kind == kind);
        return kind.Levels[0].Price + count * Jealousy;
    }

    private void Select(Vector2I cell)
    {
        _selectedCell = cell;
        _kitchen.ShowGrandma(Selected);

        if (Selected is null)
        {
            _circle.Hide();
        }
        else
        {
            _circle.Position = Selected.Position;
            _circle.ShowRange(Selected.Level.Range);
        }
    }

    private void AddPraise(int amount)
    {
        _praise += amount;
        _kitchen.ShowPraise(_praise);
    }

    private void OnBusStopGuestArrived(Guest guest)
    {
        _guestCount++;
        guest.Satisfied += () => OnGuestSatisfied(guest.Kind);
        guest.ReachedPantry += () => OnGuestReachedPantry(guest.Kind);
        _village.AddGuest(guest);
    }

    private void OnGuestSatisfied(GuestKind kind)
    {
        AddPraise(kind.Praise);
        CountGuestOut();
    }

    private void OnGuestReachedPantry(GuestKind kind)
    {
        _jars = Math.Max(0, _jars - kind.Jars);
        _kitchen.ShowJars(_jars);
        _jarSound.Play();
        CountGuestOut();
    }

    /// <summary>Egy vendéggel kevesebb. Ha ő volt az utolsó, jöhet a következő busz.</summary>
    private void CountGuestOut()
    {
        _guestCount--;

        if (_jars == 0)
        {
            _loseSound.Play();
            End("Elfogyott a lekvár", $"Idáig bírtuk: {_busIndex + 1}. busz.\nJövőre több pogácsa kell.");
        }
        else if (_guestCount == 0 && _busStop.IsEmpty)
        {
            _busIndex++;

            if (_busIndex < Bus.All.Length)
            {
                _kitchen.ShowNextBus(_busIndex);
            }
            else
            {
                _winSound.Play();
                End("Mindenki jóllakott!", $"Télire {_jars} üveg lekvár maradt.\n"
                    + "Már csak a mosogatás van hátra.\nÉrdekes, most mindenki siet haza.");
            }
        }
    }

    private void End(string title, string text)
    {
        _isOver = true;
        _ghost.PutAway();
        _village.ProcessMode = ProcessModeEnum.Disabled;
        _messagePanel.ShowMessage(title, text, "Újra!");
    }

    private void OnKitchenCardPressed(int index)
    {
        Select(Village.Nowhere);
        _ghost.PickUp(GrandmaKind.All[index]);
    }

    private void OnKitchenBusPressed()
    {
        _kitchen.ShowBusArrived();
        _busStop.Welcome(Bus.All[_busIndex]);
    }

    private void OnKitchenLevelUpPressed()
    {
        Selected.LevelUp();
        _levelUpSound.Play();
        AddPraise(-Selected.Level.Price);
        Select(_selectedCell);
    }

    private void OnKitchenRulePressed()
    {
        Selected.Rule = (TargetRule)(((int)Selected.Rule + 1) % 3);
        Select(_selectedCell);
    }

    private void OnKitchenGoHomePressed()
    {
        Grandma grandma = Selected;
        _grandmas.Remove(_selectedCell);
        grandma.QueueFree();
        _kitchen.ShowPrice(grandma.Kind, GetPrice(grandma.Kind));
        AddPraise(grandma.Refund);
        Select(_selectedCell);
    }

    private void OnMessagePanelButtonPressed()
    {
        if (_isOver)
        {
            GetTree().ReloadCurrentScene();
        }
        else
        {
            _messagePanel.Hide();
        }
    }
}
