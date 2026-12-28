using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>A könyvjelző: hol tart a játékos, ki ő, és mi van nála.</summary>
public record SaveData(string Page, string ClassName, int Experience, List<string> Items)
{
    private const string FilePath = "user://save.json";

    /// <summary>Hiánytalan, és minden neve létezik még.</summary>
    private bool IsValid => Items is not null
        && Page is not null && Story.Pages.ContainsKey(Page)
        && (ClassName is null || HeroClass.All.ContainsKey(ClassName));

    /// <summary>Beolvassa a könyvjelzőt. Null lesz, ha nincs, vagy ha nem használható.</summary>
    public static SaveData Load()
    {
        if (!FileAccess.FileExists(FilePath))
        {
            return null;
        }

        try
        {
            SaveData save = JsonFile.Load<SaveData>(FilePath);
            return save is { IsValid: true } ? save : null;
        }
        catch (JsonException exception)
        {
            GD.PushWarning($"Sérült a mentés. {exception.Message}");
            return null;
        }
    }

    public void Save()
    {
        using FileAccess file = FileAccess.Open(FilePath, FileAccess.ModeFlags.Write);

        if (file is null)
        {
            GD.PushWarning($"Nem sikerült menteni: {FileAccess.GetOpenError()}");
            return;
        }

        file.StoreString(JsonSerializer.Serialize(this, JsonSerializerOptions.Web));
    }
}
