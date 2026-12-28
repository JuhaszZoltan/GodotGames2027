using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>Ami két indítás között is megmarad. A lemezen egy JSON-fájl.</summary>
public class SaveData
{
    private const string FilePath = "user://save.json";

    /// <summary>A megoldott pályák címe, és hogy hány lépés volt a legkevesebb.</summary>
    public Dictionary<string, int> BestMoves { get; set; } = [];

    /// <summary>Beolvassa a mentést. Ha nincs, vagy sérült, tiszta lappal indul.</summary>
    public static SaveData Load()
    {
        if (!FileAccess.FileExists(FilePath))
        {
            return new SaveData();
        }

        try
        {
            string json = FileAccess.GetFileAsString(FilePath);
            return JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();
        }
        catch (JsonException exception)
        {
            GD.PushWarning($"Sérült a mentés, új kezdődik. {exception.Message}");
            return new SaveData();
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

        file.StoreString(JsonSerializer.Serialize(this));
    }
}
