/// <summary>Egy busz: egyszerre ennyi vendég érkezik.</summary>
/// <param name="News">Amit a faluban beszélnek róla.</param>
/// <param name="Groups">Akik rajta ülnek.</param>
public record Bus(string News, BusGroup[] Groups)
{
    public static Bus[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<Bus[]>("res://buses.json");
    }
}
