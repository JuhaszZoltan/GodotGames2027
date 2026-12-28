using Godot;

/// <summary>A játék menete: az éjszakák, a pontok, a tehenek és a vége.</summary>
public partial class Game : Node2D
{
    private enum GameState { Waiting, Playing, GameOver }

    [Export] private PackedScene _popcornScene;
    [Export] private PackedScene _motherShipScene;
    [Export] private double _nightTitleTime = 2;

    // A static mező az újratöltést is túléli.
    private static int _bestScore;

    private Tractor _tractor;
    private Fleet _fleet;
    private Node2D _shots;
    private Timer _motherShipTimer;
    private Marker2D _motherShipStart;
    private Label _scoreLabel;
    private Label _nightLabel;
    private Label _titleLabel;
    private Label _messageLabel;
    private PanelContainer _messagePanel;
    private AudioStreamPlayer _popSound;
    private AudioStreamPlayer _mooSound;
    private AudioStreamPlayer _rescueSound;
    private AudioStreamPlayer _gameOverSound;

    private GameState _state = GameState.Waiting;
    private int _score;
    private int _night;

    public override void _Ready()
    {
        _tractor = GetNode<Tractor>("Tractor");
        _fleet = GetNode<Fleet>("Fleet");
        _shots = GetNode<Node2D>("Shots");
        _motherShipTimer = GetNode<Timer>("MotherShipTimer");
        _motherShipStart = GetNode<Marker2D>("MotherShipStart");
        _scoreLabel = GetNode<Label>("%ScoreLabel");
        _nightLabel = GetNode<Label>("%NightLabel");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        _messagePanel = GetNode<PanelContainer>("%MessagePanel");
        _popSound = GetNode<AudioStreamPlayer>("PopSound");
        _mooSound = GetNode<AudioStreamPlayer>("MooSound");
        _rescueSound = GetNode<AudioStreamPlayer>("RescueSound");
        _gameOverSound = GetNode<AudioStreamPlayer>("GameOverSound");

        _tractor.Fired += OnFired;
        _tractor.Hit += OnTractorHit;
        _fleet.Fired += OnFired;
        _fleet.InvaderShotDown += OnInvaderShotDown;
        _fleet.Cleared += OnFleetCleared;
        _fleet.Landed += OnFleetLanded;
        _motherShipTimer.Timeout += OnMotherShipTimerTimeout;

        _tractor.SetPhysicsProcess(false);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed("start"))
        {
            return;
        }

        if (_state == GameState.Waiting)
        {
            _state = GameState.Playing;
            _tractor.SetPhysicsProcess(true);
            StartNextNight();
        }
        else if (_state == GameState.GameOver)
        {
            GetTree().ReloadCurrentScene();
        }
    }

    private async void StartNextNight()
    {
        _night++;
        _nightLabel.Text = $"{_night}. éjszaka";
        ShowMessage($"{_night}. éjszaka", "Jönnek!");
        await ToSignal(GetTree().CreateTimer(_nightTitleTime), SceneTreeTimer.SignalName.Timeout);
        _messagePanel.Hide();
        _fleet.Arrive(_night);
        _motherShipTimer.Start();
    }

    private void OnFired(PackedScene shotScene, Vector2 position)
    {
        Shot shot = shotScene.Instantiate<Shot>();
        shot.Position = position;
        _shots.AddChild(shot);
    }

    private void OnInvaderShotDown(int points, Vector2 position)
    {
        AddScore(points);
        Pop(position);
    }

    private void OnTractorHit()
    {
        Cow cow = (Cow)GetTree().GetNodesInGroup("cows").PickRandom();
        cow.Abduct();
        _mooSound.Play();

        if (GetTree().GetNodeCountInGroup("cows") == 0)
        {
            EndGame("Elvitték az összes tehenet.");
        }
    }

    private void OnFleetCleared()
    {
        GetTree().CallGroup("beams", Node.MethodName.QueueFree);
        StartNextNight();
    }

    private void OnFleetLanded()
    {
        EndGame("Leszálltak a réten.");
    }

    private void OnMotherShipTimerTimeout()
    {
        if (GetTree().GetNodeCountInGroup("abducted_cows") == 0)
        {
            return;
        }

        MotherShip ship = _motherShipScene.Instantiate<MotherShip>();
        ship.Position = _motherShipStart.Position;
        ship.ShotDown += OnMotherShipShotDown;
        AddChild(ship);
    }

    private void OnMotherShipShotDown(int points, Vector2 position)
    {
        AddScore(points);
        Pop(position);
        _rescueSound.Play();

        if (GetTree().GetFirstNodeInGroup("abducted_cows") is Cow cow)
        {
            cow.Return();
        }
    }

    private void EndGame(string reason)
    {
        _state = GameState.GameOver;
        _fleet.Halt();
        _motherShipTimer.Stop();
        _tractor.SetPhysicsProcess(false);
        GetTree().CallGroup("beams", Node.MethodName.QueueFree);
        GetTree().CallGroup("corn", Node.MethodName.QueueFree);
        _gameOverSound.Play();

        _bestScore = Mathf.Max(_bestScore, _score);
        ShowMessage("Vége", $"{reason}\n{_score} pont, rekord: {_bestScore}\n\nEnter: új játék");
    }

    private void AddScore(int points)
    {
        _score += points;
        _scoreLabel.Text = $"{_score:00000}";
    }

    private void Pop(Vector2 position)
    {
        CpuParticles2D popcorn = _popcornScene.Instantiate<CpuParticles2D>();
        popcorn.Position = position;
        popcorn.Finished += popcorn.QueueFree;
        AddChild(popcorn);
        popcorn.Emitting = true;
        _popSound.Play();
    }

    private void ShowMessage(string title, string text)
    {
        _titleLabel.Text = title;
        _messageLabel.Text = text;
        _messagePanel.Show();
    }
}
