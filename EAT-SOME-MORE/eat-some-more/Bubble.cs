using Godot;

/// <summary>Szövegbuborék: felbukkan, kicsit emelkedik, aztán eltűnik.</summary>
public partial class Bubble : PanelContainer
{
    private static PackedScene _scene;

    [Export] private double _time = 1.6;

    /// <summary>A beszélő feje fölött megjelenik valamelyik mondása.</summary>
    public static void Say(Node2D speaker, string[] sayings)
    {
        _scene ??= GD.Load<PackedScene>("res://bubble.tscn");
        Bubble bubble = _scene.Instantiate<Bubble>();
        bubble.GetNode<Label>("Label").Text = sayings[GD.RandRange(0, sayings.Length - 1)];
        speaker.AddChild(bubble);
    }

    public override void _Ready()
    {
        Position -= GetCombinedMinimumSize() * new Vector2(0.5f, 1);

        Tween tween = CreateTween();
        tween.TweenProperty(this, "position:y", Position.Y - 14, _time);
        tween.Parallel().TweenProperty(this, "modulate:a", 0f, 0.3).SetDelay(_time - 0.3);
        tween.Finished += QueueFree;
    }
}
