using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A vakond, aki a barlangot ássa. Ugyanarra a számra mindig ugyanazt.</summary>
public class Mole(int seed)
{
    /// <summary>Két üreg közepe legalább ennyi mezőre van egymástól.</summary>
    private const float MinimumGap = 7.5f;

    private const int Attempts = 500;

    /// <summary>A bejárathoz ennél közelebb nem alszik senki.</summary>
    private const int SafeDistance = 8;

    private readonly Random _random = new(seed);
    private readonly HashSet<Vector2I> _ground = [];

    public Cave Dig(CavePlan plan)
    {
        List<Vector2I> dens = ChooseDens(plan);

        for (int i = 0; i < dens.Count; i++)
        {
            DigDen(dens[i]);

            if (i > 0)
            {
                DigTunnel(dens[i], dens.Take(i).MinBy(den => den.DistanceSquaredTo(dens[i])));
            }
        }

        // Egy fölösleges járat: így körbe is lehet menni, nem csak ugyanott vissza.
        DigTunnel(dens[^1], dens[0]);
        return Furnish(dens, plan.Creatures.Length);
    }

    /// <summary>Találomra bök a papírra, és ha túl közel esne egy másik üreghez, máshová bök.</summary>
    private List<Vector2I> ChooseDens(CavePlan plan)
    {
        List<Vector2I> dens = [];

        for (int i = 0; i < Attempts && dens.Count < plan.Dens; i++)
        {
            Vector2I den = new(_random.Next(plan.Width), _random.Next(plan.Height));

            if (dens.All(other => other.DistanceTo(den) >= MinimumGap))
            {
                dens.Add(den);
            }
        }

        return dens;
    }

    /// <summary>Kerek, vagy legalábbis lapos üreg.</summary>
    private void DigDen(Vector2I center)
    {
        Vector2 radius = new(_random.Next(2, 4) + 0.4f, _random.Next(1, 3) + 0.4f);

        for (int x = -3; x <= 3; x++)
        {
            for (int y = -3; y <= 3; y++)
            {
                if ((new Vector2(x, y) / radius).Length() <= 1)
                {
                    _ground.Add(center + new Vector2I(x, y));
                }
            }
        }
    }

    /// <summary>Elindul, és addig ás, amíg oda nem ér. Néha meggondolja, merre kanyarodjon.</summary>
    private void DigTunnel(Vector2I from, Vector2I to)
    {
        Vector2I cell = from;
        bool isHorizontal = _random.Next(2) == 0;

        while (cell != to)
        {
            Vector2I way = (to - cell).Sign();

            if (_random.Next(4) == 0)
            {
                isHorizontal = !isHorizontal;
            }

            cell += way.Y == 0 || (isHorizontal && way.X != 0) ? new Vector2I(way.X, 0) : new Vector2I(0, way.Y);
            _ground.Add(cell);
        }
    }

    /// <summary>Kijelöli, mi hol legyen. A kijárat a legtávolabbi üregbe kerül.</summary>
    private Cave Furnish(List<Vector2I> dens, int creatures)
    {
        Dictionary<Vector2I, int> distances = new Cave(_ground).GetDistances(dens[0]);
        Vector2I exit = dens.MaxBy(den => distances[den]);
        Vector2I[] others = [.. dens.Where(den => den != dens[0] && den != exit)];
        _random.Shuffle(others);

        // A szörnyek közül az első a kijárat, a második a láda mellett alszik, a többi bárhol.
        Vector2I[] lairs = [.. _ground.Where(cell => distances[cell] >= SafeDistance && !dens.Contains(cell))];
        _random.Shuffle(lairs);
        lairs = [exit + Vector2I.Left, others[0] + Vector2I.Left, .. lairs];

        return new Cave(_ground)
        {
            Start = dens[0],
            Exit = exit,
            Chest = others[0],
            Spring = others[1],
            Lairs = [.. lairs.Distinct().Take(creatures)]
        };
    }
}
