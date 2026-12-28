using System.Text.Json.Serialization;

/// <summary>Mi van a temető egyik pontján.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PlaceKind>))]
public enum PlaceKind
{
    /// <summary>Egy sír, könnyebb ellenféllel.</summary>
    Grave,

    /// <summary>Egy díszes síremlék: nehezebb ellenfél, ritka lap.</summary>
    Monument,

    /// <summary>Pad: tea vagy selejtezés.</summary>
    Bench,

    /// <summary>A kripta, az éjszaka végén.</summary>
    Crypt
}
