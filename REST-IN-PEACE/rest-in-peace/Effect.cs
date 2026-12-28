using System.Text.Json.Serialization;

/// <summary>Egy hatás: ezekből áll minden kártya, és minden, amit az ellenfél csinál.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(DrainEffect), "drain")]
[JsonDerivedType(typeof(CoverEffect), "cover")]
[JsonDerivedType(typeof(StatusEffect), "status")]
[JsonDerivedType(typeof(DrawEffect), "draw")]
[JsonDerivedType(typeof(OilEffect), "oil")]
[JsonDerivedType(typeof(JunkEffect), "junk")]
public abstract record Effect
{
    /// <summary>Ez áll a kártyán a szám előtt.</summary>
    public abstract string Name { get; }

    /// <summary>Az ikon képének a neve.</summary>
    public abstract string Icon { get; }

    /// <summary>A hatás száma, a két fél mostani állapotával kiszámolva.</summary>
    public abstract string GetValue(Fighter user, Fighter target);

    public abstract void Apply(Battle battle, Fighter user, Fighter target);
}
