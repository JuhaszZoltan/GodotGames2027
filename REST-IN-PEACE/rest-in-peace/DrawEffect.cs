/// <summary>Újabb lapokat húz.</summary>
public record DrawEffect(int Count) : Effect
{
    public override string Name => "Húzás";
    public override string Icon => "draw-pile";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Count}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        battle.Deck.Draw(Count);
    }
}
