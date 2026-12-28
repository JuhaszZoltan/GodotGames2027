using System.Linq;

/// <summary>Egy vendégfajta adatai.</summary>
/// <param name="Id">Erre hivatkozik a buszok listája, és ez a képe neve is.</param>
/// <param name="Name">Így hívjuk.</param>
/// <param name="Thanks">Amiket mondani szokott, ha jóllakott.</param>
/// <param name="Hunger">Ennyi falattól lakik jól.</param>
/// <param name="Speed">A sebessége, képpont másodpercenként.</param>
/// <param name="Praise">Ennyi dicséretet hagy itt, ha jóllakott.</param>
/// <param name="Jars">Ennyi üveg lekvárt eszik meg, ha éhesen ér a spájzig.</param>
/// <param name="Leftover">Ennyi falatot hagy ott minden adagból.</param>
public record GuestKind(
    string Id, string Name, string[] Thanks,
    int Hunger, float Speed, int Praise, int Jars = 1, int Leftover = 0)
{
    public static GuestKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<GuestKind[]>("res://guests.json");
    }

    public static GuestKind Get(string id)
    {
        return All.Single(kind => kind.Id == id);
    }
}
