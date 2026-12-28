/// <summary>Egy nagymama adatai.</summary>
/// <param name="Id">A képe neve.</param>
/// <param name="Name">Így szólítják.</param>
/// <param name="Dish">A képe annak, amit dob. A kíváncsi nagymama semmit sem dob.</param>
/// <param name="About">Egy mondat arról, hogy mit tud.</param>
/// <param name="Sayings">Amiket mondani szokott.</param>
/// <param name="Levels">A szintjei. Az elsőn kezd.</param>
public record GrandmaKind(
    string Id, string Name, string Dish, string About, string[] Sayings, GrandmaLevel[] Levels)
{
    public static GrandmaKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<GrandmaKind[]>("res://grandmas.json");
    }
}
