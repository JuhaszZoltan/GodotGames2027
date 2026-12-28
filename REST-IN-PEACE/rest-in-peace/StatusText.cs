/// <summary>Az állapotok neve, képe és magyarázata.</summary>
public static class StatusText
{
    public static string GetName(this Status status)
    {
        return status switch
        {
            Status.Yawning => "Ásítás",
            Status.Confused => "Zavar",
            Status.Lullaby => "Altatódal",
            Status.Cozy => "Kuckó",
            _ => "Önbizalom"
        };
    }

    public static string GetHint(this Status status)
    {
        return status switch
        {
            Status.Yawning => "Másfélszer annyi fogy belőle. Körönként eggyel csökken.",
            Status.Confused => "Negyedével gyengébb, amit csinál. Körönként eggyel csökken.",
            Status.Lullaby => "A köre elején ennyi fogy belőle, aztán eggyel halkabb.",
            Status.Cozy => "A köre elején ennyi takarást kap, a csata végéig.",
            _ => "Ennyivel erősebb, amit csinál, a csata végéig."
        };
    }

    public static string GetIcon(this Status status)
    {
        return status.ToString().ToLowerInvariant();
    }
}
