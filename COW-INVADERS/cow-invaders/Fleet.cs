using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Az űrlények raja: együtt lépnek, együtt fordulnak, és minél kevesebben vannak, annál gyorsabbak.</summary>
public partial class Fleet : Node2D
{
    [Signal] public delegate void FiredEventHandler(PackedScene shotScene, Vector2 position);
    [Signal] public delegate void InvaderShotDownEventHandler(int points, Vector2 position);
    [Signal] public delegate void ClearedEventHandler();
    [Signal] public delegate void LandedEventHandler();

    [Export] private PackedScene _invaderScene;
    [Export] private PackedScene _beamScene;
    [Export] private InvaderKind[] _rows = [];
    [Export] private float _slowestStep = 0.7f;
    [Export] private float _fastestStep = 0.08f;
    [Export] private float _firePause = 0.9f;

    private const int Columns = 10;
    private const float LeftEdge = 48f;
    private const float RightEdge = 1104f;
    private const float GroundY = 520f;
    private const int MaxNightDrops = 4;

    private static readonly Vector2 Spacing = new(68, 48);
    private static readonly Vector2 SideStep = new(12, 0);
    private static readonly Vector2 Drop = new(0, 24);

    private Timer _stepTimer;
    private Timer _fireTimer;
    private AudioStreamPlayer _stepSound;
    private AudioStreamPlayer _beamSound;

    private Vector2 _home;
    private int _direction = 1;

    public override void _Ready()
    {
        _stepTimer = GetNode<Timer>("StepTimer");
        _fireTimer = GetNode<Timer>("FireTimer");
        _stepSound = GetNode<AudioStreamPlayer>("StepSound");
        _beamSound = GetNode<AudioStreamPlayer>("BeamSound");

        _stepTimer.Timeout += Step;
        _fireTimer.Timeout += Fire;
        _home = Position;
    }

    /// <summary>Új raj érkezik. Minden éjszaka egy lépéssel lejjebbről indul, legfeljebb néggyel.</summary>
    public void Arrive(int night)
    {
        Position = _home + Drop * Mathf.Min(night - 1, MaxNightDrops);
        _direction = 1;

        for (int row = 0; row < _rows.Length; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                AddInvader(_rows[row], new Vector2(column, row) * Spacing);
            }
        }

        // Minden éjszaka egy tizeddel sűrűbben lőnek.
        _fireTimer.WaitTime = _firePause * Mathf.Pow(0.9f, night - 1);
        UpdateStepTime();
        _stepTimer.Start();
        _fireTimer.Start();
    }

    /// <summary>A raj megáll, és nem lő többet.</summary>
    public void Halt()
    {
        _stepTimer.Stop();
        _fireTimer.Stop();
    }

    private void AddInvader(InvaderKind kind, Vector2 position)
    {
        Invader invader = _invaderScene.Instantiate<Invader>();
        invader.Kind = kind;
        invader.Position = position;
        invader.ShotDown += OnInvaderShotDown;
        AddChild(invader);
    }

    private void Step()
    {
        List<Invader> invaders = GetInvaders();

        if (IsAtEdge(invaders))
        {
            Position += Drop;
            _direction = -_direction;
        }
        else
        {
            Position += SideStep * _direction;
        }

        GetTree().CallGroup("invaders", Invader.MethodName.NextFrame);
        _stepSound.PitchScale = _stepSound.PitchScale == 1f ? 0.8f : 1f;
        _stepSound.Play();

        if (invaders.Max(invader => invader.GlobalPosition.Y) > GroundY)
        {
            EmitSignal(SignalName.Landed);
        }
    }

    private bool IsAtEdge(List<Invader> invaders)
    {
        return _direction > 0
            ? invaders.Max(invader => invader.GlobalPosition.X) + SideStep.X > RightEdge
            : invaders.Min(invader => invader.GlobalPosition.X) - SideStep.X < LeftEdge;
    }

    private void Fire()
    {
        List<Invader> invaders = GetInvaders();
        Invader chosen = invaders[GD.RandRange(0, invaders.Count - 1)];

        // Mindig az oszlop legalsó tagja lő, hogy ne egymást találják el.
        Invader shooter = invaders
            .Where(invader => invader.Position.X == chosen.Position.X)
            .MaxBy(invader => invader.Position.Y);

        _beamSound.Play();
        EmitSignal(SignalName.Fired, _beamScene, shooter.GlobalPosition);
    }

    private void OnInvaderShotDown(int points, Vector2 position)
    {
        EmitSignal(SignalName.InvaderShotDown, points, position);

        if (GetInvaders().Count > 0)
        {
            UpdateStepTime();
        }
        else
        {
            Halt();
            EmitSignal(SignalName.Cleared);
        }
    }

    private void UpdateStepTime()
    {
        float remaining = (float)GetInvaders().Count / (_rows.Length * Columns);
        _stepTimer.WaitTime = Mathf.Lerp(_fastestStep, _slowestStep, remaining);
    }

    private List<Invader> GetInvaders()
    {
        return [.. GetTree().GetNodesInGroup("invaders").Cast<Invader>()];
    }
}
