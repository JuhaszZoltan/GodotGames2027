using System.Linq;
using Godot;

/// <summary>A sötétből küldi az ellenfeleket, óráról órára sűrűbben.</summary>
public partial class EnemySpawner : Node2D
{
    [Signal] public delegate void EnemyDiedEventHandler(int drops, Vector2 position);

    [Export] private PackedScene _enemyScene;
    [Export] private EnemyKind[] _kinds = [];
    [Export] private PackedScene _bossScene;
    [Export] private EnemyKind _bossKind;
    [Export] private Node2D _target;
    [Export] private int _maxEnemies = 150;
    [Export] private int _swarmSize = 8;
    [Export] private float _slowestPause = 0.8f;
    [Export] private float _fastestPause = 0.2f;

    private const int LastHour = 7;
    private const float SpawnDistance = 720f;
    private const float LostDistance = 1000f;

    private Timer _timer;
    private int _hour;

    public override void _Ready()
    {
        _timer = GetNode<Timer>("Timer");
        _timer.Timeout += OnTimerTimeout;
    }

    /// <summary>Óraütéskor egyszerre többen indulnak, utána egyenként, egyre sűrűbben.</summary>
    public void StartHour(int hour)
    {
        _hour = hour;
        _timer.WaitTime = Mathf.Lerp(_slowestPause, _fastestPause, (float)hour / LastHour);

        for (int i = 0; i < _swarmSize + hour; i++)
        {
            Spawn(_enemyScene, GetRandomKind());
        }

        if (hour == _bossKind.FirstHour)
        {
            Spawn(_bossScene, _bossKind);
        }
    }

    public void Stop()
    {
        _timer.Stop();
    }

    private void OnTimerTimeout()
    {
        BringBackLostEnemies();

        if (GetTree().GetNodeCountInGroup("enemies") < _maxEnemies)
        {
            Spawn(_enemyScene, GetRandomKind());
        }
    }

    private EnemyKind GetRandomKind()
    {
        EnemyKind[] kinds = [.. _kinds.Where(kind => kind.FirstHour <= _hour)];
        return kinds[GD.RandRange(0, kinds.Length - 1)];
    }

    private void Spawn(PackedScene scene, EnemyKind kind)
    {
        Enemy enemy = scene.Instantiate<Enemy>();
        enemy.Kind = kind;
        enemy.Target = _target;
        enemy.Position = GetPositionInDarkness();
        enemy.Died += (drops, position) => EmitSignal(SignalName.EnemyDied, drops, position);
        AddChild(enemy);
    }

    /// <summary>Aki nagyon lemaradt, az máshol bukkan elő a sötétből.</summary>
    private void BringBackLostEnemies()
    {
        foreach (Enemy enemy in GetTree().GetNodesInGroup("enemies").Cast<Enemy>())
        {
            if (enemy.GlobalPosition.DistanceTo(_target.GlobalPosition) > LostDistance)
            {
                enemy.GlobalPosition = GetPositionInDarkness();
            }
        }
    }

    private Vector2 GetPositionInDarkness()
    {
        return _target.GlobalPosition + Vector2.FromAngle(GD.Randf() * Mathf.Tau) * SpawnDistance;
    }
}
