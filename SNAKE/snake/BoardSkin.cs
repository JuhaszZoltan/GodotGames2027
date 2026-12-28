using Godot;

/// <summary>Egy kinézet: színek, képek és egy hang. A játék szabályaihoz semmi köze.</summary>
[GlobalClass]
public partial class BoardSkin : Resource
{
    [Export] public string Title { get; private set; } = "";

    [Export] public Color BackgroundColor { get; private set; } = Colors.White;
    [Export] public Color CellColor { get; private set; } = Colors.White;
    [Export] public Color InkColor { get; private set; } = Colors.White;
    [Export] public Color ShadowColor { get; private set; } = Colors.White;

    [Export] public Texture2D FoodTexture { get; private set; }
    [Export] public Texture2D HeadTexture { get; private set; }
    [Export] public Texture2D BodyTexture { get; private set; }

    [Export] public AudioStream EatSound { get; private set; }
}
