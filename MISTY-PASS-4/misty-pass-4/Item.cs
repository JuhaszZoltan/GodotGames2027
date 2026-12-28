using System.Collections.Generic;
using System.Linq;

/// <summary>Zsákmány: melyik kaszté, és miben segít. A lámpás nem ilyen, az csak a történethez kell.</summary>
public record Item(string ClassName, Dictionary<string, int> Bonuses)
{
    public static Dictionary<string, Item> All { get; private set; } = [];

    /// <summary>Amit egy tárgy növelhet: a harc három száma, vagy egy képesség.</summary>
    public static string[] BonusNames => ["támadás", "páncél", "életerő", .. HeroClass.All.Values.First().Abilities.Keys];

    /// <summary>Beolvassa a zsákmányt az items.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, Item>>("res://items.json");
    }

    /// <summary>A tárgy neve, és ha segít valamiben, az is, hogy miben.</summary>
    public static string Describe(string name)
    {
        return All.TryGetValue(name, out Item item)
            ? $"{name} ({string.Join(", ", item.Bonuses.Select(bonus => $"{bonus.Key} {bonus.Value:+0;-0}"))})"
            : name;
    }
}
