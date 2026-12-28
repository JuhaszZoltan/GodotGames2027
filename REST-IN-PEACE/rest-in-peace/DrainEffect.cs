/// <summary>Fogyaszt a másikból: az őr álmosít, a halott ijeszt.</summary>
public record DrainEffect(int Amount, int Times = 1) : Effect
{
    public override string Name => "Álmosítás";
    public override string Icon => "scare";

    public override string GetValue(Fighter user, Fighter target)
    {
        int drain = user.GetDrain(Amount, target);
        return Times == 1 ? $"{drain}" : $"{Times} × {drain}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        for (int i = 0; i < Times; i++)
        {
            target.Lose(user.GetDrain(Amount, target));
        }
    }
}
