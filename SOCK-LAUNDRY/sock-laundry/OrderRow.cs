using Godot;

/// <summary>A cédula egy sora: melyik mintából mennyi hiányzik még.</summary>
public partial class OrderRow : HBoxContainer
{
    private Label _countLabel;

    public void SetUp(string pattern)
    {
        _countLabel = GetNode<Label>("CountLabel");
        GetNode<TextureRect>("Icon").Texture = GD.Load<Texture2D>($"res://images/{pattern}.svg");
    }

    public void ShowMissing(int count)
    {
        _countLabel.Text = count == 0 ? "kész" : count.ToString();
        Modulate = count == 0 ? new Color(1, 1, 1, 0.5f) : Colors.White;
    }
}
