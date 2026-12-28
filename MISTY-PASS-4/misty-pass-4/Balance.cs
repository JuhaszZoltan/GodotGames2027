using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Mérleg: egy robot rengeteg barlangot végigjár képernyő nélkül, és kiírja, melyik kaszt mire jutott.</summary>
public partial class Balance : Node
{
    [Export] private int _caves = 100;

    private int _steps;

    public override void _Ready()
    {
        HeroClass.Load();
        Enemy.Load();
        Item.Load();
        CavePlan.Load();

        foreach (KeyValuePair<string, CavePlan> entry in CavePlan.All)
        {
            foreach (string className in HeroClass.All.Keys)
            {
                int wins = 0;
                int hitPoints = 0;
                _steps = 0;

                for (int seed = 0; seed < _caves; seed++)
                {
                    Hero hero = new(className, [], 200);
                    Expedition expedition = new(new Mole(seed).Dig(entry.Value), entry.Value, hero);

                    if (HasReachedExit(expedition))
                    {
                        wins++;
                        hitPoints += expedition.Fighter.HitPoints * 100 / expedition.Fighter.Sheet.HitPoints;
                    }
                }

                GD.Print($"{entry.Key}, {HeroClass.All[className].Name}: {100 * wins / _caves}%, "
                    + $"{_steps / _caves} lépés, a végén {hitPoints / Mathf.Max(1, wins)}% életerő");
            }
        }

        GetTree().Quit();
    }

    private bool HasReachedExit(Expedition expedition)
    {
        while (!expedition.IsAtExit)
        {
            _steps++;
            expedition.TryStep(ChooseStep(expedition));

            if (expedition.Opponent is not null)
            {
                Enemy enemy = expedition.Opponent.Kind;

                if (!HasWon(expedition.Fighter, new Combatant(enemy.Name, enemy.Sheet)))
                {
                    return false;
                }

                expedition.SendAway();
            }
        }

        return true;
    }

    /// <summary>A robot egyet lép arra, amerre menni akar.</summary>
    private static Vector2I ChooseStep(Expedition expedition)
    {
        Dictionary<Vector2I, int> distances = expedition.Cave.GetDistances(ChooseGoal(expedition));

        return Cave.Directions
            .Where(direction => expedition.Cave.IsGround(expedition.Position + direction))
            .MinBy(direction => distances[expedition.Position + direction]);
    }

    /// <summary>Ha gyenge, a forráshoz. Ha látta a ládát, oda. Ha megvan a kijárat is, kimegy. Különben felfedez.</summary>
    private static Vector2I ChooseGoal(Expedition expedition)
    {
        Cave cave = expedition.Cave;
        Combatant fighter = expedition.Fighter;
        bool isWeak = fighter.HitPoints * 2 < fighter.Sheet.HitPoints;

        if (isWeak && !expedition.IsSpringUsed && expedition.Known.Contains(cave.Spring))
        {
            return cave.Spring;
        }

        if (!expedition.IsChestOpen && expedition.Known.Contains(cave.Chest))
        {
            return cave.Chest;
        }

        if (expedition.IsChestOpen && expedition.Known.Contains(cave.Exit))
        {
            return cave.Exit;
        }

        Dictionary<Vector2I, int> distances = cave.GetDistances(expedition.Position);

        return cave.Ground
            .Where(cell => cell != cave.Exit && !expedition.Known.Contains(cell))
            .DefaultIfEmpty(cave.Exit)
            .MinBy(cell => distances[cell]);
    }

    private static bool HasWon(Combatant hero, Combatant enemy)
    {
        while (true)
        {
            TakeTurn(hero, enemy);

            if (enemy.IsDown)
            {
                return true;
            }

            TakeTurn(enemy, hero);

            if (hero.IsDown)
            {
                return false;
            }
        }
    }

    private static void TakeTurn(Combatant attacker, Combatant target)
    {
        Move move;

        do
        {
            move = attacker.PickMove();
            attacker.Use(move);

            for (int i = 0; i < move.Attacks && move.Damage is not null; i++)
            {
                attacker.Attack(target, move);
            }
        }
        while (move.IsQuick && !target.IsDown);
    }
}
