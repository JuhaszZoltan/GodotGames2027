using Godot;

/// <summary>Egy ellenfélfajta adatlapja.</summary>
[GlobalClass]
public partial class EnemyKind : Resource
{
    [Export] public SpriteFrames Frames { get; private set; }
    [Export] public Texture2D Eyes { get; private set; }
    [Export] public float Speed { get; private set; } = 90f;
    [Export] public int Health { get; private set; } = 10;

    /// <summary>Ennyit rág le a gyertyából másodpercenként.</summary>
    [Export] public float Damage { get; private set; } = 5f;

    /// <summary>Ennyi viaszcsepp marad utána.</summary>
    [Export] public int Drops { get; private set; } = 1;

    /// <summary>Az éjszaka hányadik órájától jön.</summary>
    [Export] public int FirstHour { get; private set; }
}
