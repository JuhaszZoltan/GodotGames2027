using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Összeköti a kert szabályait a képernyővel.</summary>
public partial class Game : Control
{
    private static readonly GardenSize[] Sizes =
    [
        new("Virágágyás", 9, 9, 10),
        new("Hátsó kert", 14, 10, 22),
        new("Park", 20, 11, 40)
    ];

    [Export] private PackedScene _tileScene;
    [Export] private double _endTime = 2;

    private readonly Dictionary<Cell, Tile> _tiles = [];

    private GridContainer _tileGrid;
    private Label _hedgehogLabel;
    private Label _timeLabel;
    private Label _titleLabel;
    private Label _messageLabel;
    private CenterContainer _messageScreen;
    private ColorRect _night;
    private HBoxContainer _sizeButtons;
    private AudioStreamPlayer _rustleSound;
    private AudioStreamPlayer _signSound;
    private AudioStreamPlayer _wakeUpSound;
    private AudioStreamPlayer _lullabySound;

    private Garden _garden;
    private double _time;

    public override void _Ready()
    {
        _tileGrid = GetNode<GridContainer>("%TileGrid");
        _hedgehogLabel = GetNode<Label>("%HedgehogLabel");
        _timeLabel = GetNode<Label>("%TimeLabel");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        _messageScreen = GetNode<CenterContainer>("%MessageScreen");
        _night = GetNode<ColorRect>("%Night");
        _sizeButtons = GetNode<HBoxContainer>("%SizeButtons");
        _rustleSound = GetNode<AudioStreamPlayer>("RustleSound");
        _signSound = GetNode<AudioStreamPlayer>("SignSound");
        _wakeUpSound = GetNode<AudioStreamPlayer>("WakeUpSound");
        _lullabySound = GetNode<AudioStreamPlayer>("LullabySound");

        foreach (GardenSize size in Sizes)
        {
            Button button = new() { Text = size.Name };
            button.Pressed += () => StartGarden(size);
            _sizeButtons.AddChild(button);
        }

        CreateTiles(Sizes[0]);
    }

    public override void _Process(double delta)
    {
        if (_garden.State == GardenState.Raking)
        {
            _time += delta;
            _timeLabel.Text = $"{(int)_time / 60}:{(int)_time % 60:00}";
        }
    }

    private void StartGarden(GardenSize size)
    {
        _messageScreen.Hide();
        _night.Modulate = Colors.Transparent;
        CreateTiles(size);
    }

    private void CreateTiles(GardenSize size)
    {
        foreach (Tile tile in _tiles.Values)
        {
            tile.QueueFree();
        }

        _tiles.Clear();
        _garden = new Garden(size);
        _tileGrid.Columns = size.Columns;

        foreach (Cell cell in _garden.Cells)
        {
            Tile tile = _tileScene.Instantiate<Tile>();
            tile.Raked += () => OnTileRaked(cell);
            tile.SignToggled += () => OnTileSignToggled(cell);
            _tileGrid.AddChild(tile);
            _tiles[cell] = tile;
        }

        _time = 0;
        _timeLabel.Text = "0:00";
        ShowHedgehogCount();
    }

    private void OnTileRaked(Cell cell)
    {
        if (_garden.IsOver)
        {
            return;
        }

        List<Cell> raked = _garden.Rake(cell);

        foreach (Cell other in raked)
        {
            _tiles[other].Clear(other.HedgehogsAround, GetDelay(cell, other));
        }

        if (raked.Count > 0)
        {
            _rustleSound.Play();
        }

        if (_garden.IsOver)
        {
            EndGarden(cell);
        }
    }

    private void OnTileSignToggled(Cell cell)
    {
        if (_garden.ToggleSign(cell))
        {
            _tiles[cell].ShowSign(cell.HasSign);
            _signSound.Play();
            ShowHedgehogCount();
        }
    }

    private async void EndGarden(Cell lastCell)
    {
        bool isTidy = _garden.State == GardenState.Tidy;

        foreach (Cell cell in _garden.Cells.Where(cell => cell.HasHedgehog))
        {
            _tiles[cell].ShowHedgehog(!isTidy, GetDelay(lastCell, cell));
        }

        if (isTidy)
        {
            _lullabySound.Play();
            CreateTween().TweenProperty(_night, "modulate:a", 1f, _endTime);
        }
        else
        {
            _wakeUpSound.Play();
        }

        await ToSignal(GetTree().CreateTimer(_endTime), SceneTreeTimer.SignalName.Timeout);

        _titleLabel.Text = isTidy ? "Rend van" : "Felébredtek";
        _messageLabel.Text = isTidy
            ? $"A kert tiszta, és mindenki alszik.\nIdő: {_timeLabel.Text}"
            : "Most mindenki téged néz.";
        _messageScreen.Show();
    }

    private void ShowHedgehogCount()
    {
        _hedgehogLabel.Text = _garden.HedgehogsWithoutSign.ToString();
    }

    /// <summary>Minél messzebb van a két kupac, annál később ér oda a szél.</summary>
    private static double GetDelay(Cell from, Cell to)
    {
        return new Vector2(to.Column - from.Column, to.Row - from.Row).Length() * 0.04;
    }
}
