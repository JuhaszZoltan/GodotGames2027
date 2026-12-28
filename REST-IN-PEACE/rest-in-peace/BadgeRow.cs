using Godot;

/// <summary>Jelvények egymás mellett.</summary>
public partial class BadgeRow : HBoxContainer
{
    [Export] private PackedScene _badgeScene;

    public void Clear()
    {
        foreach (Node badge in GetChildren())
        {
            badge.QueueFree();
        }
    }

    public void Add(string icon, string text, string hint)
    {
        Badge badge = _badgeScene.Instantiate<Badge>();
        badge.Show(icon, text, hint);
        AddChild(badge);
    }
}
