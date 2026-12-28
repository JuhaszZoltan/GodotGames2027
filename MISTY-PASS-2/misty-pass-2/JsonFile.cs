using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;

/// <summary>A projekt adatfájljainak beolvasása. Elgépelt vagy ismétlődő névnél hibát dob.</summary>
public static class JsonFile
{
    private static readonly JsonSerializerOptions StrictOptions = new(JsonSerializerOptions.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    public static T Load<T>(string path)
    {
        string json = FileAccess.GetFileAsString(path);
        return JsonSerializer.Deserialize<T>(json, StrictOptions);
    }
}
