using Godot;

/// <summary>Egy szalmacsomó. A lövés kiüti, az űrlény keresztülrágja magát rajta.</summary>
public partial class Straw : Area2D, IHittable
{
    public override void _Ready()
    {
        AreaEntered += _ => QueueFree();
    }

    public void TakeHit()
    {
        QueueFree();
    }
}
