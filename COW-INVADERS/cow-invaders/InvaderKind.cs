using Godot;

/// <summary>Egy űrlényfajta: két képkocka és a lelövéséért járó pont.</summary>
[GlobalClass]
public partial class InvaderKind : Resource
{
    [Export] public Texture2D[] Frames { get; private set; } = [];
    [Export] public int Points { get; private set; } = 10;
}
