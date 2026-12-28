using Godot;

/// <summary>A játék menete: adagolja a ceruzákat, és kezeli a kezdést, a véget és az újrakezdést.</summary>
public partial class Game : Node2D
{
    private enum GameState { Waiting, Flying, Crashed, Finished }

    [Export] private PackedScene _pencilPairScene;
    [Export] private float _highestGap = 160f;
    [Export] private float _lowestGap = 420f;

    private const float SpawnX = 1250f;

    // A static mező az újratöltést is túléli.
    private static int _bestScore;

    private Bee _bee;
    private Node2D _pencils;
    private Parallax2D _paper;
    private Parallax2D _ruler;
    private Timer _pencilTimer;
    private Timer _restartTimer;
    private Label _scoreLabel;
    private Label _messageLabel;
    private PanelContainer _note;
    private AudioStreamPlayer _pointSound;

    private GameState _state = GameState.Waiting;
    private int _score;

    public override void _Ready()
    {
        _bee = GetNode<Bee>("Bee");
        _pencils = GetNode<Node2D>("Pencils");
        _paper = GetNode<Parallax2D>("Paper");
        _ruler = GetNode<Parallax2D>("Ruler");
        _pencilTimer = GetNode<Timer>("PencilTimer");
        _restartTimer = GetNode<Timer>("RestartTimer");
        _scoreLabel = GetNode<Label>("%ScoreLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        _note = GetNode<PanelContainer>("%Note");
        _pointSound = GetNode<AudioStreamPlayer>("PointSound");

        _bee.Crashed += OnBeeCrashed;
        _pencilTimer.Timeout += AddPencilPair;
        _restartTimer.Timeout += OnRestartTimerTimeout;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Input.IsActionJustPressed("flap"))
        {
            return;
        }

        if (_state == GameState.Waiting)
        {
            StartFlying();
        }
        else if (_state == GameState.Finished)
        {
            GetTree().ReloadCurrentScene();
        }
    }

    private void StartFlying()
    {
        _state = GameState.Flying;
        _note.Hide();
        _bee.StartFlying();
        _pencilTimer.Start();
        AddPencilPair();
    }

    private void AddPencilPair()
    {
        PencilPair pair = _pencilPairScene.Instantiate<PencilPair>();
        pair.Position = new Vector2(SpawnX, (float)GD.RandRange(_highestGap, _lowestGap));
        pair.Passed += OnPencilPairPassed;
        _pencils.AddChild(pair);
    }

    private void OnPencilPairPassed()
    {
        _score++;
        _scoreLabel.Text = _score.ToString();
        _pointSound.Play();
    }

    private void OnBeeCrashed()
    {
        _state = GameState.Crashed;
        _pencilTimer.Stop();
        _restartTimer.Start();
        _paper.Autoscroll = Vector2.Zero;
        _ruler.Autoscroll = Vector2.Zero;

        foreach (Node pair in _pencils.GetChildren())
        {
            pair.SetPhysicsProcess(false);
        }
    }

    private void OnRestartTimerTimeout()
    {
        _state = GameState.Finished;
        _bestScore = Mathf.Max(_bestScore, _score);
        _messageLabel.Text = $"{_score} pont\nRekord: {_bestScore}\n\nSzóköz: újra";
        _note.Show();
    }
}
