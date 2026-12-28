using Godot;

/// <summary>Egy fejlesztés: amit a kártyáján látsz, és amit a gyertyával tesz.</summary>
[GlobalClass]
public abstract partial class Upgrade : Resource
{
    [Export] public string Title { get; private set; }
    [Export(PropertyHint.MultilineText)] public string Description { get; private set; }
    [Export] public Texture2D Icon { get; private set; }
    [Export] public int MaxLevel { get; private set; } = 5;

    public abstract void Apply(Candle candle);
}
