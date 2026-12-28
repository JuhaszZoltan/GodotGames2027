using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Egy éjszaka: a bátorságod, a paklid, és hogy hol jársz.</summary>
public class Night(Random random)
{
    private const int CardChoices = 3;
    private const double RareChance = 0.15;

    public static readonly int MaxCourage = 50;
    public static readonly int TeaCourage = 18;

    private readonly Place[] _places = JsonFile.Load<Place[]>("res://night.json");
    private readonly List<EnemyKind> _metEnemies = [];

    public Random Random => random;
    public int Courage { get; private set; } = MaxCourage;
    public List<Card> Cards { get; } = [.. GetStartingCards()];
    public IReadOnlyList<Place> Places => _places;

    /// <summary>Ahol ma már jártál, sorrendben.</summary>
    public List<Place> Path { get; } = [];

    public Place Place => Path.LastOrDefault();

    /// <summary>Ahová most lehet menni.</summary>
    public IEnumerable<Place> NextPlaces => Place is null
        ? _places.Where(place => place.Hour == _places[0].Hour)
        : _places.Where(place => Place.Next.Contains(place.Id));

    public void GoTo(Place place)
    {
        Path.Add(place);
    }

    public void DrinkTea()
    {
        Courage = Math.Min(MaxCourage, Courage + TeaCourage);
    }

    /// <summary>Csata azzal, aki ezen a helyen lakik. Ha lehet, olyannal, akivel ma még nem találkoztál.</summary>
    public Battle StartBattle()
    {
        EnemyKind[] enemies = [.. EnemyKind.All.Where(enemy => enemy.Place == Place.Kind)];
        EnemyKind[] newEnemies = [.. enemies.Except(_metEnemies)];
        EnemyKind[] choices = newEnemies.Length > 0 ? newEnemies : enemies;
        EnemyKind enemy = choices[random.Next(choices.Length)];
        _metEnemies.Add(enemy);
        return new Battle(enemy, Courage, MaxCourage, Cards, random);
    }

    public void EndBattle(Battle battle)
    {
        Courage = battle.Guard.Stamina;
    }

    /// <summary>Három különböző lap, amelyekből egyet el lehet tenni.</summary>
    public CardKind[] GetReward()
    {
        List<CardKind> reward = [];

        while (reward.Count < CardChoices)
        {
            bool isRare = Place.Kind == PlaceKind.Monument || random.NextDouble() < RareChance;
            Rarity rarity = isRare ? Rarity.Rare : Rarity.Common;
            CardKind[] kinds = [.. CardKind.All.Where(kind => kind.Rarity == rarity).Except(reward)];
            reward.Add(kinds[random.Next(kinds.Length)]);
        }

        return [.. reward];
    }

    private static IEnumerable<Card> GetStartingCards()
    {
        string[] ids = ["hush", "hush", "hush", "hush", "hush", "blanket", "blanket", "blanket", "blanket", "big-yawn"];
        return ids.Select(id => new Card(CardKind.Get(id)));
    }
}
