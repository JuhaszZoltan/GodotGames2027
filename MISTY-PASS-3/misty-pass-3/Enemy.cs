using System.Collections.Generic;

/// <summary>Egy ellenfél: a neve, a képe és a karakterlapja.</summary>
public record Enemy(string Name, string Image, Sheet Sheet)
{
    public static Dictionary<string, Enemy> All { get; private set; } = [];

    /// <summary>Beolvassa az ellenfeleket az enemies.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, Enemy>>("res://enemies.json");
    }
}
