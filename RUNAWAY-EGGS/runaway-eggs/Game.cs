using System.Collections.Generic;
using Godot;

/// <summary>Egy pálya a képernyőn, a kezdő állástól a kikelésig.</summary>
public partial class Game : Node2D
{
    [Export] private PackedScene _eggScene;

    /// <summary>A tiles.svg képkockái, balról jobbra. A hóból és a hókupacból kétféle van.</summary>
    private enum Tile { Snow, OtherSnow, Ice, Nest, Bank, OtherBank }

    private const double FirstPause = 0.25;
    private const float HudHeight = 150;

    private static readonly Dictionary<string, Vector2I> Directions = new()
    {
        ["move_left"] = Vector2I.Left,
        ["move_right"] = Vector2I.Right,
        ["move_up"] = Vector2I.Up,
        ["move_down"] = Vector2I.Down
    };

    private readonly List<Egg> _eggs = [];

    private Progress _progress;
    private TileMapLayer _ground;
    private Penguin _penguin;
    private Camera2D _camera;
    private Label _movesLabel;
    private Label _solvedLabel;
    private PanelContainer _solvedPanel;
    private AudioStreamPlayer _undoSound;
    private AudioStreamPlayer _hatchSound;

    private Level _level;
    private Board _board;
    private double _pause;
    private bool _isSolved;

    public override void _Ready()
    {
        _progress = GetNode<Progress>("/root/Progress");
        _ground = GetNode<TileMapLayer>("Ground");
        _penguin = GetNode<Penguin>("Penguin");
        _camera = GetNode<Camera2D>("Camera2D");
        _movesLabel = GetNode<Label>("%MovesLabel");
        _solvedLabel = GetNode<Label>("%SolvedLabel");
        _solvedPanel = GetNode<PanelContainer>("%SolvedPanel");
        _undoSound = GetNode<AudioStreamPlayer>("UndoSound");
        _hatchSound = GetNode<AudioStreamPlayer>("HatchSound");

        _level = _progress.CurrentLevel;
        _board = new Board(_level);
        GetNode<Label>("%TitleLabel").Text = $"{_progress.CurrentIndex + 1}. {_level.Title}";

        DrawGround();
        PlacePieces();
        FitCamera();
        GetViewport().SizeChanged += FitCamera;
    }

    public override void _Process(double delta)
    {
        _pause -= delta;

        if (_isSolved)
        {
            return;
        }

        foreach ((string action, Vector2I direction) in Directions)
        {
            bool isFirst = Input.IsActionJustPressed(action);

            if (isFirst || (Input.IsActionPressed(action) && _pause <= 0))
            {
                _pause = isFirst ? FirstPause : Penguin.StepTime;
                Step(direction);
                return;
            }
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("menu"))
        {
            GetTree().ChangeSceneToFile("res://level_menu.tscn");
        }
        else if (_isSolved)
        {
            if (@event.IsActionPressed("next") && _solvedPanel.Visible)
            {
                GoToNextLevel();
            }
        }
        else if (@event.IsActionPressed("undo", allowEcho: true) && _board.Undo())
        {
            _undoSound.Play();
            ShowBoard();
        }
        else if (@event.IsActionPressed("restart"))
        {
            _board = new Board(_level);
            ShowBoard();
        }
    }

    private void Step(Vector2I direction)
    {
        _penguin.LookTowards(direction);

        if (!_board.TryMove(direction))
        {
            _penguin.Bump(direction);
            return;
        }

        ShowBoard();

        if (_board.IsSolved)
        {
            Finish();
        }
    }

    /// <summary>Minden kép oda megy, ahol a szabályok szerint lennie kell.</summary>
    private void ShowBoard()
    {
        _penguin.WalkTo(_ground.MapToLocal(_board.Penguin));

        for (int i = 0; i < _eggs.Count; i++)
        {
            Vector2I cell = _board.Eggs[i];
            _eggs[i].RollTo(_ground.MapToLocal(cell), _level.IsNest(cell));
        }

        _movesLabel.Text = $"{_board.Moves} lépés";
    }

    private void Finish()
    {
        _isSolved = true;
        _progress.FinishLevel(_board.Moves);
        _solvedLabel.Text = $"{_board.Moves} lépés, a legjobb: {_progress.GetBestMoves(_level)}";

        Tween tween = CreateTween();
        tween.TweenInterval(Egg.LongestRoll + 0.1);
        tween.TweenCallback(Callable.From(Hatch));
        tween.TweenInterval(1.6);
        tween.TweenCallback(Callable.From(_solvedPanel.Show));
    }

    private void Hatch()
    {
        _hatchSound.Play();
        _penguin.Cheer();

        for (int i = 0; i < _eggs.Count; i++)
        {
            _eggs[i].Hatch(i * 0.15);
        }
    }

    private void GoToNextLevel()
    {
        if (_progress.IsLastLevel)
        {
            GetTree().ChangeSceneToFile("res://level_menu.tscn");
            return;
        }

        _progress.CurrentIndex++;
        GetTree().ReloadCurrentScene();
    }

    private void DrawGround()
    {
        foreach (Vector2I cell in _level.GetCells())
        {
            if (!IsOpenSea(cell))
            {
                _ground.SetCell(cell, 0, new Vector2I((int)GetTile(cell), 0));
            }
        }
    }

    private Tile GetTile(Vector2I cell)
    {
        bool isOther = GD.Randf() < 0.5f;

        if (_level.IsBank(cell))
        {
            return isOther ? Tile.OtherBank : Tile.Bank;
        }

        if (_level.IsIce(cell))
        {
            return Tile.Ice;
        }

        if (_level.IsNest(cell))
        {
            return Tile.Nest;
        }

        return isOther ? Tile.OtherSnow : Tile.Snow;
    }

    /// <summary>Ahol a mező és mind a nyolc szomszédja hókupac, oda senki sem jut el: ott tenger van.</summary>
    private bool IsOpenSea(Vector2I cell)
    {
        for (int row = -1; row <= 1; row++)
        {
            for (int column = -1; column <= 1; column++)
            {
                if (!_level.IsBank(cell + new Vector2I(column, row)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void PlacePieces()
    {
        _penguin.PlaceAt(_ground.MapToLocal(_board.Penguin));

        foreach (Vector2I cell in _board.Eggs)
        {
            Egg egg = _eggScene.Instantiate<Egg>();
            GetNode("Eggs").AddChild(egg);
            egg.PlaceAt(_ground.MapToLocal(cell), _level.IsNest(cell));
            _eggs.Add(egg);
        }
    }

    /// <summary>A pálya közepére áll, és annyira közelít, hogy az egész beleférjen.</summary>
    private void FitCamera()
    {
        Vector2 size = _level.Size * _ground.TileSet.TileSize;
        Vector2 room = GetViewportRect().Size - new Vector2(0, HudHeight);

        _camera.Position = size / 2;
        _camera.Zoom = Vector2.One * Mathf.Min(1, Mathf.Min(room.X / size.X, room.Y / size.Y));
    }
}
