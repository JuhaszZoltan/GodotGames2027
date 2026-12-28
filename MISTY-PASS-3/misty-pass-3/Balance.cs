using System.Collections.Generic;
using Godot;

/// <summary>Mérleg: rengeteg harcot lejátszik képernyő nélkül, és kiírja, ki hányszor győzött.</summary>
public partial class Balance : Node
{
    [Export] private int _fights = 10000;

    private int _rounds;

    public override void _Ready()
    {
        HeroClass.Load();
        Enemy.Load();

        int level = 0;

        foreach (Enemy enemy in Enemy.All.Values)
        {
            foreach (HeroClass heroClass in HeroClass.All.Values)
            {
                int wins = 0;
                _rounds = 0;

                for (int i = 0; i < _fights; i++)
                {
                    Combatant hero = new(heroClass.Name, heroClass.Levels[level]);

                    if (HasWon(hero, new Combatant(enemy.Name, enemy.Sheet)))
                    {
                        wins++;
                    }
                }

                double percent = 100.0 * wins / _fights;
                double averageRounds = (double)_rounds / _fights;
                GD.Print($"{enemy.Name}, {heroClass.Name}: {percent:F0}%, {averageRounds:F1} kör");
            }

            level++;
        }

        GetTree().Quit();
    }

    private bool HasWon(Combatant hero, Combatant enemy)
    {
        while (true)
        {
            _rounds++;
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
