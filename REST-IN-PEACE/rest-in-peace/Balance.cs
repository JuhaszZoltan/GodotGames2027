using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Robotok éjszakáznak a temetőben, hogy kiderüljön, melyik lap mennyit ér.</summary>
public partial class Balance : Node
{
    private const int NightCount = 2000;

    public override void _Ready()
    {
        CardKind.Load();
        EnemyKind.Load();
        PlayNights("Kapkodó", PickAnyCard);
        PlayNights("Figyelmes", PickBestCard);
        GetTree().Quit();
    }

    private static void PlayNights(string robotName, Func<Battle, Random, Card> pickCard)
    {
        int survivedCount = 0;
        List<(string CardName, bool IsSurvived)> results = [];

        for (int seed = 1; seed <= NightCount; seed++)
        {
            Night night = new(new Random(seed));
            PlayNight(night, pickCard);
            bool isSurvived = night.Courage > 0;
            survivedCount += isSurvived ? 1 : 0;
            results.AddRange(night.Cards.Select(card => (card.Kind.Name, isSurvived)).Distinct());
        }

        GD.Print($"{robotName}: {100.0 * survivedCount / NightCount:F0}%");

        var cards = results
            .GroupBy(result => result.CardName)
            .Select(group => (Name: group.Key, Percent: group.Average(result => result.IsSurvived ? 100 : 0)))
            .OrderByDescending(card => card.Percent);

        GD.Print(string.Join("\n", cards.Select(card => $"  {card.Percent:F0}% {card.Name}")));
    }

    private static void PlayNight(Night night, Func<Battle, Random, Card> pickCard)
    {
        while (night.Courage > 0 && night.NextPlaces.Any())
        {
            Place[] places = [.. night.NextPlaces];
            night.GoTo(places[night.Random.Next(places.Length)]);

            if (night.Place.Kind == PlaceKind.Bench)
            {
                night.DrinkTea();
                continue;
            }

            Battle battle = night.StartBattle();
            PlayBattle(battle, night.Random, pickCard);
            night.EndBattle(battle);

            if (night.Courage > 0 && night.Place.Kind != PlaceKind.Crypt)
            {
                CardKind[] reward = night.GetReward();
                night.Cards.Add(new Card(reward[night.Random.Next(reward.Length)]));
            }
        }
    }

    /// <summary>Ugyanaz a ciklus, mint a képernyőn, csak nem vár senkire.</summary>
    private static void PlayBattle(Battle battle, Random random, Func<Battle, Random, Card> pickCard)
    {
        while (!battle.IsOver)
        {
            battle.StartTurn();

            while (pickCard(battle, random) is { } card)
            {
                battle.Play(card);
            }

            battle.EndTurn();
            battle.PlayEnemyTurn();
        }
    }

    private static Card PickAnyCard(Battle battle, Random random)
    {
        Card[] cards = [.. battle.Deck.Hand.Where(battle.CanPlay)];
        return cards.Length == 0 ? null : cards[random.Next(cards.Length)];
    }

    /// <summary>Az a lap, amelyik a legtöbbet éri egy csepp olajért.</summary>
    private static Card PickBestCard(Battle battle, Random random)
    {
        return battle.Deck.Hand
            .Where(battle.CanPlay)
            .MaxBy(card => card.Kind.Effects.Sum(effect => Rate(effect, battle)) / (card.Kind.Oil + 0.3));
    }

    /// <summary>Durva becslés: nagyjából ennyi álmosítást ér a hatás.</summary>
    private static double Rate(Effect effect, Battle battle)
    {
        int scare = battle.NextMove.Effects
            .OfType<DrainEffect>()
            .Sum(drain => drain.Times * battle.Enemy.GetDrain(drain.Amount, battle.Guard));

        return effect switch
        {
            DrainEffect drain => drain.Times * battle.Guard.GetDrain(drain.Amount, battle.Enemy),
            CoverEffect cover => 1.3 * Math.Clamp(scare - battle.Guard.Cover, 0, cover.Amount),
            StatusEffect { Status: Status.Lullaby } lullaby => 2.5 * lullaby.Amount,
            StatusEffect { Status: Status.Confused } => 0.4 * scare,
            StatusEffect => 6,
            DrawEffect draw => 4 * draw.Count,
            OilEffect oil => 5 * oil.Amount,
            _ => 0
        };
    }
}
