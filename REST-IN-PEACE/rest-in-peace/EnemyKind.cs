/// <summary>Egy nyughatatlan halott adatai.</summary>
/// <param name="Id">A képe neve.</param>
/// <param name="Name">A sírkövén is ez áll.</param>
/// <param name="Complaint">Miért nem tud aludni.</param>
/// <param name="Stamina">Ennyire éber.</param>
/// <param name="Place">Milyen helyen lehet vele találkozni.</param>
/// <param name="Moves">Amiket csinálni szokott.</param>
public record EnemyKind(string Id, string Name, string Complaint, int Stamina, PlaceKind Place, EnemyMove[] Moves)
{
    public static EnemyKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<EnemyKind[]>("res://enemies.json");
    }
}
