/// <summary>Takarás: ennyit felfog a következő ijesztésből.</summary>
public record CoverEffect(int Amount) : Effect
{
    public override string Name => "Takarás";
    public override string Icon => "cover";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Amount}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        user.AddCover(Amount);
    }
}
