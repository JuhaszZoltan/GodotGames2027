using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A hős: a kasztja, a tárgyai és a tapasztalata, és amit ezekből ki lehet számolni.</summary>
public class Hero(string className, List<string> items, int experience = 0)
{
    /// <summary>Ennyi tapasztalat kell az első, a második és a harmadik szinthez.</summary>
    private static readonly int[] LevelThresholds = [0, 100, 200];

    public string ClassName { get; } = className;

    public HeroClass Class { get; } = HeroClass.All[className];

    public int Experience { get; set; } = experience;

    /// <summary>Ennyi mezőre világít a lámpása. Aki bölcs, az a homályban is észrevesz ezt-azt.</summary>
    public int Sight => 4 + GetModifier("bölcsesség");

    /// <summary>Ennyi lépésről hallják meg a szörnyek. Aki ügyes, az halkabban jár.</summary>
    public int Noise => Mathf.Max(1, 5 - GetModifier("ügyesség"));

    public int Level => LevelThresholds.Count(threshold => Experience >= threshold);

    /// <summary>A mostani szint karakterlapja, a tárgyakkal együtt.</summary>
    public Sheet Sheet
    {
        get
        {
            Sheet sheet = Class.Levels[Level - 1];

            return sheet with
            {
                HitPoints = sheet.HitPoints + GetBonus("életerő"),
                Armor = sheet.Armor + GetBonus("páncél"),
                WeaponBonus = GetBonus("támadás")
            };
        }
    }

    /// <summary>A képesség módosítója: 10-nél nulla, onnan kettőnként eggyel több vagy kevesebb, plusz a tárgyak.</summary>
    public int GetModifier(string ability)
    {
        return Mathf.FloorToInt((Class.Abilities[ability] - 10) / 2f) + GetBonus(ability);
    }

    /// <summary>Véletlen tárgy a saját kasztja tárgyaiból, olyan, amilyen még nincs nála. Null, ha már mind megvan.</summary>
    public string FindLoot()
    {
        string[] candidates = [.. Item.All.Keys
            .Where(name => Item.All[name].ClassName == ClassName && !items.Contains(name))];

        if (candidates.Length == 0)
        {
            return null;
        }

        string loot = candidates[Dice.Roll(candidates.Length) - 1];
        items.Add(loot);
        return loot;
    }

    private int GetBonus(string name)
    {
        return items
            .Where(Item.All.ContainsKey)
            .Sum(item => Item.All[item].Bonuses.GetValueOrDefault(name));
    }
}
