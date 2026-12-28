using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Egy csata szabályai. A képernyőről semmit sem tud.</summary>
public class Battle
{
    private const int OilPerTurn = 3;
    private const int HandSize = 5;

    private readonly Random _random;

    public Battle(EnemyKind enemyKind, int courage, int maxCourage, IEnumerable<Card> cards, Random random)
    {
        _random = random;
        EnemyKind = enemyKind;
        Guard = new Fighter(courage, maxCourage);
        Enemy = new Fighter(enemyKind.Stamina, enemyKind.Stamina);
        Deck = new Deck(cards, random);
    }

    public EnemyKind EnemyKind { get; }
    public Fighter Guard { get; }
    public Fighter Enemy { get; }
    public Deck Deck { get; }
    public int Oil { get; set; }

    /// <summary>Erre készül az ellenfél.</summary>
    public EnemyMove NextMove { get; private set; }

    public bool IsOver => Guard.IsOut || Enemy.IsOut;

    public bool CanPlay(Card card)
    {
        return !IsOver && card.Kind.Oil <= Oil;
    }

    public void Play(Card card)
    {
        Oil -= card.Kind.Oil ?? 0;
        Deck.Discard(card);
        Use(card.Kind.Effects, Guard, Enemy);
    }

    /// <summary>A te köröd: friss olaj, öt új lap, és kiderül, mire készül a másik.</summary>
    public void StartTurn()
    {
        Guard.StartTurn();
        Oil = OilPerTurn;
        Deck.Draw(HandSize);

        EnemyMove[] moves = [.. EnemyKind.Moves.Where(move => move != NextMove)];
        NextMove = moves[_random.Next(moves.Length)];
    }

    /// <summary>Vége a körödnek: eldobod, ami maradt, és hat az altatódal.</summary>
    public void EndTurn()
    {
        Deck.DiscardHand();
        Guard.EndTurn();
        Enemy.StartTurn();
    }

    /// <summary>Az ellenfél megteszi, amire készült, ha még ébren van.</summary>
    public void PlayEnemyTurn()
    {
        if (!IsOver)
        {
            Use(NextMove.Effects, Enemy, Guard);
            Enemy.EndTurn();
        }
    }

    private void Use(Effect[] effects, Fighter user, Fighter target)
    {
        foreach (Effect effect in effects)
        {
            effect.Apply(this, user, target);
        }
    }
}
