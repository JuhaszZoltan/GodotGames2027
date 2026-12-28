using Godot;

/// <summary>Új fegyver, vagy a meglévő következő szintje.</summary>
[GlobalClass]
public partial class WeaponUpgrade : Upgrade
{
    [Export] private PackedScene _weaponScene;

    public override void Apply(Candle candle)
    {
        candle.LevelUpWeapon(_weaponScene);
    }
}
