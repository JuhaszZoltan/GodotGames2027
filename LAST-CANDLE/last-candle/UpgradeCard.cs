using Godot;

/// <summary>Egy fejlesztés kártyája.</summary>
public partial class UpgradeCard : Button
{
    public void ShowUpgrade(Upgrade upgrade)
    {
        GetNode<TextureRect>("%Icon").Texture = upgrade.Icon;
        GetNode<Label>("%TitleLabel").Text = upgrade.Title;
        GetNode<Label>("%DescriptionLabel").Text = upgrade.Description;
    }
}
