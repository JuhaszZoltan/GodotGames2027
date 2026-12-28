using Godot;

/// <summary>Nagy üzenet a képernyő közepén: a játék eleje és vége.</summary>
public partial class MessagePanel : Control
{
    [Signal] public delegate void ButtonPressedEventHandler();

    public override void _Ready()
    {
        GetNode<Button>("%Button").Pressed += () => EmitSignal(SignalName.ButtonPressed);
    }

    public void ShowMessage(string title, string text, string buttonText)
    {
        GetNode<Label>("%TitleLabel").Text = title;
        GetNode<Label>("%TextLabel").Text = text;
        GetNode<Button>("%Button").Text = buttonText;
        Show();
    }
}
