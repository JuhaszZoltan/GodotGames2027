using Godot;

/// <summary>Egy nagymama gombja az asztalon.</summary>
public partial class GrandmaCard : Button
{
    private int _price;

    public void SetUp(GrandmaKind kind)
    {
        GetNode<TextureRect>("Picture").Texture = GD.Load<Texture2D>($"res://images/{kind.Id}.svg");
        GetNode<Label>("NameLabel").Text = kind.Name;
    }

    public void ShowPrice(int price)
    {
        _price = price;
        GetNode<Label>("PriceLabel").Text = price.ToString();
    }

    public void ShowPraise(int praise)
    {
        Disabled = praise < _price;
    }
}
