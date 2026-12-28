using Godot;

/// <summary>Szentjánosbogarak keringenek a gyertya körül. Szintenként eggyel többen.</summary>
public partial class FireflyRing : Weapon
{
    [Export] private PackedScene _fireflyScene;
    [Export] private float _radius = 95f;
    [Export] private float _turnSpeed = 2.4f;
    [Export] private int _damage = 8;

    public override void _PhysicsProcess(double delta)
    {
        Rotation += _turnSpeed * (float)delta;
    }

    protected override void OnLevelUp()
    {
        Area2D firefly = _fireflyScene.Instantiate<Area2D>();
        firefly.BodyEntered += OnBodyEntered;
        AddChild(firefly);

        int count = GetChildCount();

        for (int i = 0; i < count; i++)
        {
            GetChild<Area2D>(i).Position = Vector2.FromAngle(Mathf.Tau * i / count) * _radius;
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Enemy enemy)
        {
            enemy.Hurt(_damage);
        }
    }
}
