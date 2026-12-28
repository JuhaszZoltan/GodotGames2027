using Godot;

/// <summary>Kockadobások.</summary>
public static class Dice
{
    /// <summary>Egyetlen kocka: véletlen szám 1 és a lapok száma között.</summary>
    public static int Roll(int sides)
    {
        return GD.RandRange(1, sides);
    }
}
