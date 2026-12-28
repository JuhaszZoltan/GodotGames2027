using Godot;

/// <summary>Az indulás, a szünet és a vége: amíg látszik, a játék áll.</summary>
public partial class Menu : CanvasLayer
{
    private Label _titleLabel;
    private Label _messageLabel;
    private bool _isOver;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("%TitleLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        GetTree().Paused = true;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("start"))
        {
            Continue();
        }
        else if (@event.IsActionPressed("pause") && !GetTree().Paused)
        {
            Open("Szünet", "Enter: folytatás");
        }
    }

    public void ShowEnd(string title, string message)
    {
        _isOver = true;
        Open(title, $"{message}\n\nEnter: új éjszaka");
    }

    private void Open(string title, string message)
    {
        _titleLabel.Text = title;
        _messageLabel.Text = message;
        GetTree().Paused = true;
        Show();
    }

    private void Continue()
    {
        if (_isOver)
        {
            GetTree().ReloadCurrentScene();
            return;
        }

        Hide();
        GetTree().Paused = false;
    }
}
