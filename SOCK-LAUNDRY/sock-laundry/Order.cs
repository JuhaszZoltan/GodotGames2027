using System.Collections.Generic;

/// <summary>Egy rendelés a mosodában.</summary>
/// <param name="Customer">A megrendelő neve.</param>
/// <param name="Image">A képe, kiterjesztés nélkül. A zoknis képe ugyanez, -happy végződéssel.</param>
/// <param name="Request">Amit kér.</param>
/// <param name="Thanks">Amit a végén mond.</param>
/// <param name="Wanted">Melyik mintából hány darab kell. Az any bármelyiket jelenti.</param>
/// <param name="Drum">A dobban lévő minták.</param>
/// <param name="Minutes">Ennyi perc a mosás. Egy csere egy perc.</param>
public record Order(
    string Customer, string Image, string Request, string Thanks,
    Dictionary<string, int> Wanted, string[] Drum, int Minutes)
{
    public static Order[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<Order[]>("res://orders.json");
    }
}
