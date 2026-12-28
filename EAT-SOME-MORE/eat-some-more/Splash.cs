using Godot;

/// <summary>A kiloccsant leves: megmutatja, meddig jutott belőle.</summary>
public partial class Splash : Sprite2D
{
    public float Radius { get; set; }

    public override void _Ready()
    {
        Vector2 fullSize = Vector2.One * Radius * 2 / Texture.GetSize();

        Tween tween = CreateTween().SetParallel();
        tween.TweenProperty(this, "scale", fullSize, 0.25)
            .From(fullSize * 0.3f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "modulate:a", 0f, 0.35).SetDelay(0.1);
        tween.Finished += QueueFree;
    }
}
