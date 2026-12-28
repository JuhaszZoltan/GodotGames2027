/// <summary>Egy mozdulat a harcban: támadás, gyógyítás vagy csel.</summary>
/// <param name="Name">A gomb felirata.</param>
/// <param name="Bonus">Ennyi adódik a húszoldalú kockához. Ha hiányzik, mindig talál.</param>
/// <param name="Damage">A sebzés kockái, például „2d6+3”.</param>
/// <param name="SneakDamage">Ennyivel sebez többet, ha a támadó előnyben van.</param>
/// <param name="Healing">A gyógyítás kockái.</param>
/// <param name="Uses">Hányszor használható egy harcban. Ha hiányzik, akárhányszor.</param>
/// <param name="Attacks">Hány támadás fér bele.</param>
/// <param name="IsQuick">Gyors: utána még te jössz.</param>
/// <param name="GivesAdvantage">A következő támadásod előnyben lesz.</param>
public record Move(
    string Name, int? Bonus, string Damage, string SneakDamage, string Healing,
    int? Uses, int Attacks = 1, bool IsQuick = false, bool GivesAdvantage = false);
