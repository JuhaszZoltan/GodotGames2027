using Godot;

/// <summary>A meccs: figyeli a labdát, számolja a pontokat, és kezeli az adogatást.</summary>
public partial class Game : Node2D
{
    [Export] private int _pointsToWin = 5;

    private const float CourtWidth = 1152f;
    private const float CourtHeight = 648f;

    private Ball _ball;
    private Paddle _leftPaddle;
    private Paddle _rightPaddle;
    private Label _leftScoreLabel;
    private Label _rightScoreLabel;
    private Label _messageLabel;
    private AudioStreamPlayer _scoreSound;

    private int _leftScore;
    private int _rightScore;
    private float _serveDirection = 1f;
    private bool _isPlaying;

    public override void _Ready()
    {
        _ball = GetNode<Ball>("Ball");
        _leftPaddle = GetNode<Paddle>("LeftPaddle");
        _rightPaddle = GetNode<Paddle>("RightPaddle");
        _leftScoreLabel = GetNode<Label>("%LeftScoreLabel");
        _rightScoreLabel = GetNode<Label>("%RightScoreLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        _scoreSound = GetNode<AudioStreamPlayer>("ScoreSound");
    }

    public override void _Draw()
    {
        Vector2 top = new(CourtWidth / 2f, 0f);
        Vector2 bottom = new(CourtWidth / 2f, CourtHeight);
        DrawDashedLine(top, bottom, new Color(1f, 1f, 1f, 0.35f), 6f, 18f);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_isPlaying)
        {
            if (Input.IsActionJustPressed("serve"))
            {
                StartRound();
            }

            return;
        }

        if (_ball.Position.X < 0f)
        {
            _rightScore++;
            EndRound(-1f);
        }
        else if (_ball.Position.X > CourtWidth)
        {
            _leftScore++;
            EndRound(1f);
        }
    }

    private void StartRound()
    {
        if (_leftScore == _pointsToWin || _rightScore == _pointsToWin)
        {
            _leftScore = 0;
            _rightScore = 0;
            ShowScore();
            _leftPaddle.GiveToComputer();
            _rightPaddle.GiveToComputer();
        }

        _isPlaying = true;
        _messageLabel.Text = "";
        _ball.Serve(_serveDirection);
    }

    private void EndRound(float nextServeDirection)
    {
        _isPlaying = false;
        _serveDirection = nextServeDirection;
        _ball.Reset();
        _scoreSound.Play();
        ShowScore();

        if (_leftScore == _pointsToWin)
        {
            _messageLabel.Text = "A bal oldali játékos nyert!\n\nSzóköz: új meccs";
        }
        else if (_rightScore == _pointsToWin)
        {
            _messageLabel.Text = "A jobb oldali játékos nyert!\n\nSzóköz: új meccs";
        }
        else
        {
            _messageLabel.Text = "Szóköz: adogatás";
        }
    }

    private void ShowScore()
    {
        _leftScoreLabel.Text = _leftScore.ToString();
        _rightScoreLabel.Text = _rightScore.ToString();
    }
}
