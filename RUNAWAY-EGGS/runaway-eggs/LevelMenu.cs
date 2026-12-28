using System.Linq;
using Godot;

/// <summary>A kezdőképernyő: pályánként egy gomb, és az összes fióka, aki már kikelt.</summary>
public partial class LevelMenu : Node2D
{
    [Export] private PackedScene _buttonScene;
    [Export] private Texture2D _chick;

    private const int ChicksInRow = 12;

    private Progress _progress;
    private GridContainer _buttons;
    private Label _levelLabel;

    public override void _Ready()
    {
        _progress = GetNode<Progress>("/root/Progress");
        _buttons = GetNode<GridContainer>("%Buttons");
        _levelLabel = GetNode<Label>("%LevelLabel");

        for (int i = 0; i < _progress.Levels.Count; i++)
        {
            AddButton(i);
        }

        _buttons.GetChild<Button>(_progress.CurrentIndex).GrabFocus();
        ShowChicks();

        if (_progress.Levels.All(_progress.IsSolved))
        {
            GetNode<Label>("%StoryLabel").Text = $"Mind a {_progress.Chicks} megvan.\nMost már csak tüsszenteni nem szabad.";
        }
    }

    private void AddButton(int index)
    {
        Level level = _progress.Levels[index];
        Button button = _buttonScene.Instantiate<Button>();

        button.Text = $"{index + 1}";
        button.Icon = _progress.IsSolved(level) ? _chick : null;
        button.Disabled = !_progress.IsOpen(level);
        button.FocusEntered += () => ShowLevel(level);
        button.MouseEntered += button.GrabFocus;
        button.Pressed += () => StartLevel(index);

        _buttons.AddChild(button);
    }

    private void ShowLevel(Level level)
    {
        int best = _progress.GetBestMoves(level);
        _levelLabel.Text = best > 0 ? $"{level.Title} (legjobb: {best} lépés)" : level.Title;
    }

    private void StartLevel(int index)
    {
        _progress.CurrentIndex = index;
        GetTree().ChangeSceneToFile("res://game.tscn");
    }

    /// <summary>A kikelt fiókák két sorban állnak a jégtáblán.</summary>
    private void ShowChicks()
    {
        Node2D chicks = GetNode<Node2D>("Chicks");

        for (int i = 0; i < _progress.Chicks; i++)
        {
            Vector2 place = new(i % ChicksInRow * 72, i / ChicksInRow * 46);
            Vector2 mess = new(GD.RandRange(-9, 9), GD.RandRange(-6, 6));
            chicks.AddChild(new Sprite2D { Texture = _chick, Position = place + mess });
        }
    }
}
