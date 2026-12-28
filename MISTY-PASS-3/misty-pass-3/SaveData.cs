using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>A könyvjelző: hol tart a játékos, ki ő, és mi van nála.</summary>
public record SaveData(string Page, string ClassName, int Experience, List<string> Items)
{
    private const string FilePath = "user://save.json";

    /// <summary>Beolvassa a könyvjelzőt. Null lesz, ha nincs, ha sérült, vagy ha már nincs ilyen oldal.</summary>
    public static SaveData Load()
    {
        if (!FileAccess.FileExists(FilePath))
        {
            return null;
        }

        try
        {
            SaveData save = JsonFile.Load<SaveData>(FilePath);
            return Story.Pages.ContainsKey(save.Page) ? save : null;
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
