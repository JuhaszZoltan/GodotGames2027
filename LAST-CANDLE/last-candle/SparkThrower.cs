using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Szikrát dob a legközelebbi ellenfélre. Szintenként gyorsabb, a 3. és az 5. szinten eggyel több szikrát dob.</summary>
public partial class SparkThrower : Weapon
{
    [Export] private PackedScene _sparkScene;
    [Export] private float _pause = 0.9f;
    [Export] private float _range = 380f;

    private Timer _timer;
    private AudioStreamPlayer _sparkSound;

    public override void _Ready()
    {
        _timer = GetNode<Timer>("Timer");
        _sparkSound = GetNode<AudioStreamPlayer>("SparkSound");
        _timer.Timeout += Throw;
    }

    protected override void OnLevelUp()
    {
        _timer.WaitTime = _pause * Mathf.Pow(0.85f, Level - 1);
    }

    private void Throw()
    {
        List<Enemy> targets =
        [
            .. GetTree().GetNodesInGroup("enemies").Cast<Enemy>()
                .Where(enemy => GetDistance(enemy) < _range)
                .OrderBy(GetDistance)
                .Take((Level + 1) / 2)
        ];

        foreach (Enemy target in targets)
        {
            Spark spark = _sparkScene.Instantiate<Spark>();
            spark.Position = GlobalPosition;
            spark.Direction = GlobalPosition.DirectionTo(target.GlobalPosition);
            AddChild(spark);
        }

        if (targets.Count > 0)
        {
            _sparkSound.Play();
        }
    }

    private float GetDistance(Enemy enemy)
    {
        return GlobalPosition.DistanceTo(enemy.GlobalPosition);
    }
}
