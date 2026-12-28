using System;
using System.Collections.Generic;

/// <summary>Három kupac: ahonnan húzol, ami a kezedben van, és amit már eldobtál.</summary>
public class Deck
{
    private readonly Random _random;
    private readonly List<Card> _drawPile;
    private readonly List<Card> _hand = [];
    private readonly List<Card> _discardPile = [];

    public Deck(IEnumerable<Card> cards, Random random)
    {
        _random = random;
        _drawPile = [.. cards];
        Shuffle(_drawPile);
    }

    public IReadOnlyList<Card> Hand => _hand;
    public int DrawCount => _drawPile.Count;
    public int DiscardCount => _discardPile.Count;

    public void Draw(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (_drawPile.Count == 0)
            {
                _drawPile.AddRange(_discardPile);
                _discardPile.Clear();
                Shuffle(_drawPile);
            }

            if (_drawPile.Count == 0)
            {
                return;
            }

            _hand.Add(_drawPile[^1]);
            _drawPile.RemoveAt(_drawPile.Count - 1);
        }
    }

    public void AddToDiscard(Card card)
    {
        _discardPile.Add(card);
    }

    /// <summary>Kivesz egy lapot a kézből. Az egyszeri lap a csata végéig nem jön vissza.</summary>
    public void Discard(Card card)
    {
        _hand.Remove(card);

        if (!card.Kind.IsOnce)
        {
            _discardPile.Add(card);
        }
    }

    public void DiscardHand()
    {
        _discardPile.AddRange(_hand);
        _hand.Clear();
    }

    private void Shuffle(List<Card> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int other = _random.Next(i + 1);
            (cards[i], cards[other]) = (cards[other], cards[i]);
        }
    }
}
