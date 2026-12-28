/// <summary>Egy zokni a dobban.</summary>
public class Sock(string pattern)
{
    /// <summary>A minta neve. Az images mappában ugyanez a képfájl neve.</summary>
    public string Pattern { get; } = pattern;

    /// <summary>A buborékos zokni a szomszédait is magával viszi, amikor kimosódik.</summary>
    public bool HasBubble { get; set; }
}
