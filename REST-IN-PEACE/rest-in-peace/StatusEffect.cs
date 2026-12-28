/// <summary>Állapotot ad: a másiknak, vagy annak, aki csinálja.</summary>
public record StatusEffect(Status Status, int Amount) : Effect
{
    public override string Name => Status.GetName();
    public override string Icon => Status.GetIcon();

    private bool IsForUser => Status is Status.Cozy or Status.Confident;

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Amount}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        (IsForUser ? user : target).Add(Status, Amount);
    }
}
