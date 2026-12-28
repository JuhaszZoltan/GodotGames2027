using System.Text.Json.Serialization;

/// <summary>Állapotok, amelyek az őrön és az ellenfelén is lehetnek.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Status>))]
public enum Status
{
    /// <summary>Ásít: másfélszer annyi fogy belőle.</summary>
    Yawning,

    /// <summary>Zavarban van: negyedével gyengébb, amit csinál.</summary>
    Confused,

    /// <summary>Szól neki az altatódal: a köre elején ennyi fogy belőle, aztán eggyel halkabb.</summary>
    Lullaby,

    /// <summary>Bekuckózott: a köre elején ennyi takarást kap.</summary>
    Cozy,

    /// <summary>Magabiztos: ennyivel erősebb, amit csinál.</summary>
    Confident
}
