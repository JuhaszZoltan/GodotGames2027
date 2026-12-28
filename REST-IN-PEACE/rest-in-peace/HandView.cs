using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A kezedben lévő lapok, legyezőben.</summary>
public partial class HandView : Control
{
    private const float MaxSpacing = 126;
    private const float MaxWidth = 700;
    private const float DegreesPerCard = 3;
    private const float DropPerCard = 5;
    private const float PlayHeight = 90;

    [Export] private PackedScene _cardScene;
    [Export] private Control _drawPile;
    [Export] private Control _discardPile;

    private readonly List<CardView> _views = [];
    private Battle _battle;

    public event Action<Card> CardPlayed;

    /// <summary>A képernyőt a szabályokhoz igazítja: ami nincs a kézben, elmegy, ami új, megjön, a többi odébb húzódik.</summary>
    public void Show(Battle battle)
    {
        _battle = battle;
        IReadOnlyList<Card> hand = battle.Deck.Hand;

        foreach (CardView view in _views.Where(view => !hand.Contains(view.Card)).ToArray())
        {
            _views.Remove(view);
            view.FlyAway(_discardPile.GlobalPosition - GlobalPosition);
        }

        foreach (Card card in hand.Except(_views.Select(view => view.Card)).ToArray())
        {
            AddView(card);
        }

        for (int i = 0; i < _views.Count; i++)
        {
            CardView view = _views[i];
            view.Show(view.Card, battle.Guard, battle.Enemy);
            view.Modulate = battle.CanPlay(view.Card) ? Colors.White : Colors.DarkGray;
            MoveHome(view, i);
        }
    }

    private void AddView(Card card)
    {
        CardView view = _cardScene.Instantiate<CardView>();
        view.Show(card);
        view.CanDrag = true;
        view.Released += OnCardReleased;
        view.Position = _drawPile.GlobalPosition - GlobalPosition;
        _views.Add(view);
        AddChild(view);
    }

    /// <summary>A középsőtől kifelé egyre lejjebb és egyre ferdébben.</summary>
    private void MoveHome(CardView view, int index)
    {
        float spacing = Mathf.Min(MaxSpacing, MaxWidth / _views.Count);
        float fromMiddle = index - (_views.Count - 1) / 2f;
        Vector2 middle = new((Size.X - view.Size.X) / 2, 0);
        Vector2 offset = new(fromMiddle * spacing, fromMiddle * fromMiddle * DropPerCard);
        view.MoveTo(middle + offset, fromMiddle * DegreesPerCard);
    }

    private void OnCardReleased(CardView view)
    {
        if (view.Position.Y < -PlayHeight && _battle.CanPlay(view.Card))
        {
            CardPlayed?.Invoke(view.Card);
        }
        else
        {
            MoveHome(view, _views.IndexOf(view));
        }
    }
}
