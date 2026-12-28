using Godot;

/// <summary>Magát a gyertyát javítja.</summary>
[GlobalClass]
public partial class StatUpgrade : Upgrade
{
    [Export] private CandleStat _stat;
    [Export] private float _amount;

    public override void Apply(Candle candle)
    {
        candle.Improve(_stat, _amount);
    }
}
