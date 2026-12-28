/// <summary>Karakterlap: minden szám, amely a harchoz kell. Hősnek és ellenfélnek egyforma.</summary>
/// <param name="HitPoints">Életerő: ennyi sebzést bír ki.</param>
/// <param name="Armor">Páncél: legalább ekkora támadás kell, hogy eltalálják.</param>
/// <param name="Moves">A mozdulatok, a leggyengébbtől a legerősebbig.</param>
/// <param name="WeaponBonus">A tárgyak miatt ennyivel jobb a támadás és a sebzés.</param>
public record Sheet(int HitPoints, int Armor, Move[] Moves, int WeaponBonus = 0);
