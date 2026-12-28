using Godot;

/// <summary>A hős: a kasztja, és amit abból ki lehet számolni.</summary>
public class Hero(string className)
{
    public string ClassName { get; } = className;

    public HeroClass Class { get; } = HeroClass.All[className];

    /// <summary>A képesség módosítója: 10-nél nulla, onnan kettőnként eggyel több vagy kevesebb.</summary>
    public int GetModifier(string ability)
    {
        return Mathf.FloorToInt((Class.Abilities[ability] - 10) / 2f);
    }
}
