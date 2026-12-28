using System.Collections.Generic;

/// <summary>Egy szint terve: mekkora legyen, mi legyen benne, és hogyan nézzen ki. A többi a vakondon múlik.</summary>
/// <param name="Tiles">A cave-tiles.svg hányadik sorából rakjuk ki.</param>
/// <param name="Rock">A szikla színe.</param>
/// <param name="Mist">A köd színe.</param>
/// <param name="Creatures">Az első a kijáratnál lakik, a második a ládánál, a többi bárhol.</param>
public record CavePlan(
    string Name, int Width, int Height, int Dens,
    int Tiles, string Rock, string Mist, string[] Creatures)
{
    public static Dictionary<string, CavePlan> All { get; private set; } = [];

    /// <summary>Beolvassa a terveket a caves.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, CavePlan>>("res://caves.json");
    }
}
