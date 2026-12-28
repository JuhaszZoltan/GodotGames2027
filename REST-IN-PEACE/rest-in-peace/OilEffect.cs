/// <summary>Olajat tölt a lámpába.</summary>
public record OilEffect(int Amount) : Effect
{
    public override string Name => "Olaj";
    public override string Icon => "oil";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"+{Amount}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        battle.Oil += Amount;
    }
}
