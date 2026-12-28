using Godot;

/// <summary>Forró viasztócsát hagy a gyertya után. Szintenként sűrűbben és nagyobbat.</summary>
public partial class WaxTrail : Weapon
{
    [Export] private PackedScene _puddleScene;
    [Export] private float _pause = 1.2f;

    private Timer _timer;

    public override void _Ready()
    {
        _timer = GetNode<Timer>("Timer");
        _timer.Timeout += Drip;
    }

    protected override void OnLevelUp()
    {
        _timer.WaitTime = _pause * Mathf.Pow(0.85f, Level - 1);
    }

    private void Drip()
    {
        Puddle puddle = _puddleScene.Instantiate<Puddle>();
        puddle.Position = GlobalPosition;
        puddle.Scale = Vector2.One * (0.9f + 0.2f * Level);
        AddChild(puddle);
    }
}
