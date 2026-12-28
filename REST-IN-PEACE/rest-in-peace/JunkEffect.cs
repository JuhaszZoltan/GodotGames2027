/// <summary>Használhatatlan lapot tesz a dobott lapok közé.</summary>
public record JunkEffect(string Card, int Count) : Effect
{
    public override string Name => CardKind.Get(Card).Name;
    public override string Icon => "junk";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Count}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        for (int i = 0; i < Count; i++)
        {
            battle.Deck.AddToDiscard(new Card(CardKind.Get(Card)));
        }
    }
}
