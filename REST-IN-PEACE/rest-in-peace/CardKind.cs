using System.Linq;

/// <summary>Egy kártyafajta adatai.</summary>
/// <param name="Id">A képe neve.</param>
/// <param name="Name">A kártya felső sora.</param>
/// <param name="Oil">Ennyi olajba kerül. Ha nincs megadva, nem lehet kijátszani.</param>
/// <param name="Note">Megjegyzés a kártya alján.</param>
/// <param name="Effects">Amit csinál, sorrendben.</param>
/// <param name="Rarity">Milyen ritka. A kezdőlapokat nem lehet jutalomként kapni.</param>
/// <param name="IsOnce">Csatánként csak egyszer játszható ki.</param>
public record CardKind(
    string Id, string Name, int? Oil, string Note, Effect[] Effects, Rarity Rarity = Rarity.Common, bool IsOnce = false)
{
    public static CardKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<CardKind[]>("res://cards.json");
    }

    public static CardKind Get(string id)
    {
        return All.Single(kind => kind.Id == id);
    }
}
