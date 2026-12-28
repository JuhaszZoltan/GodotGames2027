using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Egy támadás eredménye.</summary>
/// <param name="Roll">Amit a húszoldalú kocka mutatott, vagy nulla, ha nem kellett dobni.</param>
/// <param name="Total">A dobás a módosítóval együtt.</param>
public record Attack(int Roll, int Total, bool IsHit, bool IsCritical, int Damage);

/// <summary>Valaki a harcban: a karakterlapja, és ami abból menet közben változik.</summary>
public class Combatant(string name, Sheet sheet)
{
    private readonly Dictionary<Move, int> _used = [];

    public string Name { get; } = name;

    public Sheet Sheet { get; set; } = sheet;

    public int HitPoints { get; private set; } = sheet.HitPoints;

    public bool HasAdvantage { get; set; }

    public bool IsDown => HitPoints == 0;

    /// <summary>Sérült, vagy elhasznált valamit. Ilyenkor van értelme pihenni.</summary>
    public bool IsTired => HitPoints < Sheet.HitPoints || _used.Keys.Any(move => move.Uses is not null);

    public int? GetUsesLeft(Move move)
    {
        return move.Uses - _used.GetValueOrDefault(move);
    }

    /// <summary>Van-e értelme most ennek a mozdulatnak?</summary>
    public bool CanUse(Move move)
    {
        bool isWasted = move.Damage is null
            && (move.Healing is not null ? HitPoints == Sheet.HitPoints : HasAdvantage);

        return !isWasted && (GetUsesLeft(move) is null or > 0);
    }

    /// <summary>Levonja a mozdulatot a készletből, és megadja, amit nem a támadás ad.</summary>
    public int Use(Move move)
    {
        _used[move] = _used.GetValueOrDefault(move) + 1;

        if (move.Damage is null)
        {
            HasAdvantage = HasAdvantage || move.GivesAdvantage;
        }

        if (move.Healing is null)
        {
            return 0;
        }

        int healing = Math.Min(Dice.Roll(move.Healing), Sheet.HitPoints - HitPoints);
        HitPoints += healing;
        return healing;
    }

    /// <summary>Kipiheni magát: újra teli az életereje, és minden mozdulata megvan.</summary>
    public void Rest()
    {
        HitPoints = Sheet.HitPoints;
        _used.Clear();
    }

    /// <summary>Egyetlen támadás: dobás, találat, sebzés.</summary>
    public Attack Attack(Combatant target, Move move)
    {
        bool hasAdvantage = HasAdvantage && move.Bonus is not null;
        int roll = 0;

        if (move.Bonus is not null)
        {
            roll = hasAdvantage ? Math.Max(Dice.Roll(20), Dice.Roll(20)) : Dice.Roll(20);
            HasAdvantage = false;
        }

        int total = roll + (move.Bonus ?? 0) + Sheet.WeaponBonus;
        bool isCritical = roll == 20;
        bool isHit = move.Bonus is null || isCritical || (roll > 1 && total >= target.Sheet.Armor);

        if (!isHit)
        {
            return new Attack(roll, total, false, false, 0);
        }

        int times = isCritical ? 2 : 1;
        int damage = Dice.Roll(move.Damage, times) + Sheet.WeaponBonus;

        if (hasAdvantage && move.SneakDamage is not null)
        {
            damage += Dice.Roll(move.SneakDamage, times);
        }

        target.HitPoints = Math.Max(0, target.HitPoints - damage);
        HasAdvantage = HasAdvantage || move.GivesAdvantage;
        return new Attack(roll, total, true, isCritical, damage);
    }

    /// <summary>Hány százalék az esély, hogy egy támadás talál?</summary>
    public int GetHitChance(Combatant target, Move move)
    {
        if (move.Bonus is null)
        {
            return 100;
        }

        int lowestGoodRoll = target.Sheet.Armor - move.Bonus.Value - Sheet.WeaponBonus;
        double chance = Math.Clamp(21 - lowestGoodRoll, 1, 19) / 20.0;

        if (HasAdvantage)
        {
            chance = 1 - (1 - chance) * (1 - chance);
        }

        return (int)Math.Round(chance * 100);
    }

    /// <summary>A gép a legerősebb mozdulatát választja, amelynek van értelme. Csak félholtan gyógyít.</summary>
    public Move PickMove()
    {
        bool isWeak = HitPoints * 2 <= Sheet.HitPoints;
        return Sheet.Moves.Last(move => CanUse(move) && (move.Healing is null || isWeak));
    }
}
