using Godot;

/// <summary>Forró viasz a padlón: aki belelép, azt égeti, amíg ki nem hűl.</summary>
public partial class Puddle : Area2D
{
    [Export] private int _damage = 5;
    [Export] private double _hotTime = 3.5;

    public override void _Ready()
    {
        GetNode<Timer>("Timer").Timeout += Burn;

        Tween tween = CreateTween();
        tween.TweenInterval(_hotTime);
        tween.TweenProperty(this, "modulate:a", 0f, 0.5);
        tween.Finished += QueueFree;
    }

    private void Burn()
    {
        foreach (Node2D body in GetOverlappingBodies())
        {
            if (body is Enemy enemy)
            {
                enemy.Hurt(_damage);
            }
        }
    }
}
