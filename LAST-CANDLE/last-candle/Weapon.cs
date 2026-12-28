using Godot;

/// <summary>Minden fegyver közös része: a szintje.</summary>
public abstract partial class Weapon : Node2D
{
    protected int Level { get; private set; }

    public void LevelUp()
    {
        Level++;
        OnLevelUp();
    }

    protected abstract void OnLevelUp();
}
