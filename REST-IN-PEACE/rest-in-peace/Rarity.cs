using System.Text.Json.Serialization;

/// <summary>Milyen gyakran kerül elő egy kártya jutalomként.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Rarity>))]
public enum Rarity
{
    /// <summary>Az induló pakli lapja, jutalomként nem jön.</summary>
    Basic,
    Common,
    Rare,

    /// <summary>Csak bajnak van, az ellenfél adja.</summary>
    Junk
}
