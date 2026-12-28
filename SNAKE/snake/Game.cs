using System.Collections.Generic;
using Godot;

/// <summary>A játék menete: ütemezi a kígyót, figyeli a billentyűket, számol és ment.</summary>
public partial class Game : Node2D
{
    private enum GameState { Waiting, Playing, Paused, GameOver }

    [Export] private BoardSkin[] _skins = [];
    [Export] private double _shortestStepTime = 0.07;
    [Export] private double _speedUp = 0.002;

    private static readonly Dictionary<string, Vector2I> Turns = new()
    {
        ["turn_left"] = Vector2I.Left,
        ["turn_right"] = Vector2I.Right,
        ["turn_up"] = Vector2I.Up,
        ["turn_down"] = Vector2I.Down
    };

    private Board _board;
    private Timer _stepTimer;
    private ColorRect _background;
    private Label _scoreLabel;
    private Label _bestLabel;
    private Label _messageLabel;
    private PanelContainer _messagePanel;
    private AudioStreamPlayer _eatSound;
    private AudioStreamPlayer _crashSound;
    private AudioStreamPlayer _recordSound;

    private GameState _state = GameState.Waiting;
    private int _score;
    private double _firstStepTime;
    private SaveData _saveData;

    public override void _Ready()
    {
        _board = GetNode<Board>("Board");
        _stepTimer = GetNode<Timer>("StepTimer");
        _background = GetNode<ColorRect>("Background");
        _scoreLabel = GetNode<Label>("%ScoreLabel");
        _bestLabel = GetNode<Label>("%BestLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        _messagePanel = GetNode<PanelContainer>("%MessagePanel");
        _eatSound = GetNode<AudioStreamPlayer>("EatSound");
        _crashSound = GetNode<AudioStreamPlayer>("CrashSound");
        _recordSound = GetNode<AudioStreamPlayer>("RecordSound");

        _board.Ate += OnBoardAte;
        _board.Ended += OnBoardEnded;
        _stepTimer.Timeout += _board.Step;

        _firstStepTime = _stepTimer.WaitTime;
        _saveData = SaveData.Load();
        ShowScore();
        WearSkin(_saveData.SkinIndex);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("action"))
        {
            OnActionPressed();
        }
        else if (_state == GameState.Playing)
        {
            TurnSnake(@event);
        }
        else if (_state is GameState.Waiting or GameState.Paused)
        {
            ChooseSkin(@event);
        }
    }

    private void OnActionPressed()
    {
        switch (_state)
        {
            case GameState.Waiting:
                StartGame();
                break;
            case GameState.Playing:
                Pause();
                break;
            case GameState.Paused:
                Continue();
                break;
            case GameState.GameOver:
                _board.Reset();
                StartGame();
                break;
        }
    }

    private void StartGame()
    {
        _score = 0;
        ShowScore();
        _stepTimer.WaitTime = _firstStepTime;
        Continue();
    }

    private void Continue()
    {
        _state = GameState.Playing;
        _messagePanel.Hide();
        _stepTimer.Start();
    }

    private void Pause()
    {
        _state = GameState.Paused;
        _stepTimer.Stop();
        ShowMenu();
    }

    private void TurnSnake(InputEvent @event)
    {
        foreach ((string action, Vector2I direction) in Turns)
        {
            if (@event.IsActionPressed(action))
            {
                _board.Turn(direction);
            }
        }
    }

    private void ChooseSkin(InputEvent @event)
    {
        if (@event.IsActionPressed("turn_left"))
        {
            WearSkin(_saveData.SkinIndex - 1);
            _saveData.Save();
        }
        else if (@event.IsActionPressed("turn_right"))
        {
            WearSkin(_saveData.SkinIndex + 1);
            _saveData.Save();
        }
    }

    private void WearSkin(int index)
    {
        // Az utolsó után az első jön, az első előtt az utolsó.
        _saveData.SkinIndex = Mathf.PosMod(index, _skins.Length);
        BoardSkin skin = _skins[_saveData.SkinIndex];

        _board.SetSkin(skin);
        _background.Color = skin.BackgroundColor;
        _eatSound.Stream = skin.EatSound;

        foreach (Label label in new[] { _scoreLabel, _bestLabel, _messageLabel })
        {
            label.AddThemeColorOverride("font_color", skin.InkColor);
        }

        StyleBoxFlat panelStyle = (StyleBoxFlat)_messagePanel.GetThemeStylebox("panel");
        panelStyle.BgColor = skin.BackgroundColor;
        panelStyle.BorderColor = skin.InkColor;

        ShowMenu();
    }

    private void OnBoardAte()
    {
        _score++;
        ShowScore();
        _stepTimer.WaitTime = Mathf.Max(_stepTimer.WaitTime - _speedUp, _shortestStepTime);
        _eatSound.Play();
    }

    private void OnBoardEnded()
    {
        _state = GameState.GameOver;
        _stepTimer.Stop();

        if (_score > _saveData.BestScore)
        {
            _saveData.BestScore = _score;
            _saveData.Save();
            ShowScore();
            _recordSound.Play();
            ShowMessage($"Új rekord: {_score}\nSzóköz: új játék");
        }
        else
        {
            _crashSound.Play();
            ShowMessage($"Vége: {_score} pont\nSzóköz: új játék");
        }
    }

    private void ShowScore()
    {
        _scoreLabel.Text = $"PONT {_score:000}";
        _bestLabel.Text = $"REKORD {_saveData.BestScore:000}";
    }

    private void ShowMenu()
    {
        string title = _skins[_saveData.SkinIndex].Title;

        ShowMessage(_state == GameState.Paused
            ? $"Szünet\n< {title} >\nSzóköz: folytatás"
            : $"< {title} >\nNyilak: fordulás\nSzóköz: indulás");
    }

    private void ShowMessage(string text)
    {
        _messageLabel.Text = text;
        _messagePanel.Show();
    }
}
