using System.Collections.Generic;

/// <summary>Egy kaszt: a neve és a hat képessége.</summary>
public record HeroClass(string Name, Dictionary<string, int> Abilities)
{
    public static Dictionary<string, HeroClass> All { get; private set; } = [];

    /// <summary>Beolvassa a kasztokat a classes.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, HeroClass>>("res://classes.json");
    }
}
