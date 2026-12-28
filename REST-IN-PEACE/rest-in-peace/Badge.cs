using Godot;

/// <summary>Egy ikon, mellette egy szám. Ha fölé viszed az egeret, elmondja, mit jelent.</summary>
public partial class Badge : HBoxContainer
{
    public void Show(string icon, string text, string hint)
    {
        GetNode<TextureRect>("Icon").Texture = GD.Load<Texture2D>($"res://images/{icon}.svg");
        GetNode<Label>("Label").Text = text;
        TooltipText = hint;
    }
}
