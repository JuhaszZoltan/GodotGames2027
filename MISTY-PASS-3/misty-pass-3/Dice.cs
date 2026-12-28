using System.Linq;
using Godot;

/// <summary>Kockadobások.</summary>
public static class Dice
{
    /// <summary>Egyetlen kocka: véletlen szám 1 és a lapok száma között.</summary>
    public static int Roll(int sides)
    {
        return GD.RandRange(1, sides);
    }

    /// <summary>Több kocka: a „2d6+3” két hatoldalú kocka, és a végén hozzáadunk hármat.</summary>
    /// <param name="times">Ennyiszer annyi kocka. A hozzáadott szám nem változik.</param>
    public static int Roll(string notation, int times = 1)
    {
        int[] numbers = [.. notation.Split('d', '+').Select(int.Parse)];
        int total = numbers.Length > 2 ? numbers[2] : 0;

        for (int i = 0; i < numbers[0] * times; i++)
        {
            total += Roll(numbers[1]);
        }

        return total;
    }
}
