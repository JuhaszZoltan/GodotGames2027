using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy barlangjárás szabályai: ki hol áll, mit lát, és ki ébredt fel. A képernyőről semmit sem tud.</summary>
public class Expedition
{
    /// <summary>Ennél messzebbről a szörny már nem követi a hőst, inkább visszaalszik.</summary>
    private const int LosingDistance = 9;

    /// <summary>Aki most ébredt, az álmos: minden negyedik lépésnél megáll ásítani. Ezért lehet elfutni előle.</summary>
    private const int YawnEvery = 4;

    private readonly Hero _hero;
    private readonly HashSet<Vector2I> _known = [];

    private int _steps;

    public event Action<Creature> WokeUp;
    public event Action<Creature> FellAsleep;
    public event Action<string> ChestOpened;
    public event Action Rested;

    public Cave Cave { get; }

    /// <summary>A hős a harchoz. Az életereje és a készlete az egész szintre szól.</summary>
    public Combatant Fighter { get; }

    public Vector2I Position { get; private set; }

    public List<Creature> Creatures { get; }

    /// <summary>Akivel most meg kell küzdeni, vagy null.</summary>
    public Creature Opponent { get; private set; }

    /// <summary>Amit a hős most lát.</summary>
    public HashSet<Vector2I> Visible { get; private set; }

    /// <summary>Amit már látott valamikor.</summary>
    public IReadOnlySet<Vector2I> Known => _known;

    public bool IsChestOpen { get; private set; }

    public bool IsSpringUsed { get; private set; }

    public int Sight => _hero.Sight;

    public int Noise => _hero.Noise;

    public bool IsAtExit => Position == Cave.Exit;

    public Expedition(Cave cave, CavePlan plan, Hero hero)
    {
        _hero = hero;
        Cave = cave;
        Fighter = new Combatant("Te", hero.Sheet);
        Position = cave.Start;
        Creatures = [.. plan.Creatures.Zip(cave.Lairs, (name, lair) => new Creature(Enemy.All[name], lair))];
        LookAround();
    }

    /// <summary>A hős lép egyet, és utána mindenki más is. Hamisat ad, ha arra szikla van.</summary>
    public bool TryStep(Vector2I direction)
    {
        Vector2I target = Position + direction;

        if (Creatures.Find(creature => creature.Cell == target) is Creature inTheWay)
        {
            Meet(inTheWay);
            return true;
        }

        if (!Cave.IsGround(target))
        {
            return false;
        }

        Position = target;
        LookAround();
        UsePlace();

        if (!IsAtExit)
        {
            MoveCreatures();
        }

        return true;
    }

    /// <summary>Győzött a hős, az ellenfél odébbáll.</summary>
    public void SendAway()
    {
        Creatures.Remove(Opponent);
        Opponent = null;
    }

    /// <summary>Aki alvó szörnyre támad, az előnyben kezd.</summary>
    private void Meet(Creature creature)
    {
        Opponent = creature;
        Fighter.HasAdvantage = !creature.IsAwake;
    }

    private void LookAround()
    {
        Visible = [];

        for (int x = -Sight; x <= Sight; x++)
        {
            for (int y = -Sight; y <= Sight; y++)
            {
                Vector2I offset = new(x, y);

                if (offset.Length() < Sight + 0.5f && Cave.CanSee(Position, Position + offset))
                {
                    Visible.Add(Position + offset);
                }
            }
        }

        _known.UnionWith(Visible);
    }

    private void UsePlace()
    {
        if (Position == Cave.Chest && !IsChestOpen)
        {
            IsChestOpen = true;
            string loot = _hero.FindLoot();
            Fighter.Sheet = _hero.Sheet;
            LookAround();
            ChestOpened?.Invoke(loot);
        }

        if (Position == Cave.Spring && !IsSpringUsed && Fighter.IsTired)
        {
            IsSpringUsed = true;
            Fighter.Rest();
            Rested?.Invoke();
        }
    }

    /// <summary>Aki alszik, az felébredhet. Aki ébren van, az közelebb lép.</summary>
    private void MoveCreatures()
    {
        Dictionary<Vector2I, int> distances = Cave.GetDistances(Position);
        _steps++;

        foreach (Creature creature in Creatures)
        {
            int distance = distances[creature.Cell];

            if (!creature.IsAwake && distance <= Noise)
            {
                creature.IsAwake = true;
                WokeUp?.Invoke(creature);
            }
            else if (creature.IsAwake && distance > LosingDistance)
            {
                creature.IsAwake = false;
                FellAsleep?.Invoke(creature);
            }
            else if (creature.IsAwake && _steps % YawnEvery != 0)
            {
                Chase(creature, distances);
            }
        }
    }

    /// <summary>A szomszédos mezők közül arra lép, amelyik a legközelebb van a hőshöz.</summary>
    private void Chase(Creature creature, Dictionary<Vector2I, int> distances)
    {
        Vector2I next = Cave.Directions
            .Select(direction => creature.Cell + direction)
            .Where(cell => Cave.IsGround(cell) && Creatures.All(other => other.Cell != cell))
            .Append(creature.Cell)
            .MinBy(cell => distances[cell]);

        if (next == Position)
        {
            Meet(creature);
        }
        else
        {
            creature.Cell = next;
        }
    }
}
