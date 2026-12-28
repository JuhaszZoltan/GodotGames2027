using System;
using Godot;

/// <summary>A helyét kereső nagymama: az egeret követi, mezőről mezőre.</summary>
public partial class GrandmaGhost : Node2D
{
    [Export] private Color _freeColor = Colors.White;
    [Export] private Color _takenColor = Colors.Red;

    private Sprite2D _picture;

    /// <summary>Megmondja, szabad-e egy mező. A játék állítja be.</summary>
    public Func<Vector2I, bool> IsFree { get; set; }

    /// <summary>Aki épp a helyét keresi. Null, ha senki.</summary>
    public GrandmaKind Kind { get; private set; }

    public override void _Ready()
    {
        _picture = GetNode<Sprite2D>("Picture");
        PutAway();
    }

    public override void _Process(double delta)
    {
        Vector2I cell = Village.GetCell(GetGlobalMousePosition());
        Position = Village.GetCenter(cell);
        Modulate = IsFree(cell) ? _freeColor : _takenColor;
    }

    public void PickUp(GrandmaKind kind)
    {
        Kind = kind;
        _picture.Texture = GD.Load<Texture2D>($"res://images/{kind.Id}.svg");
        GetNode<RangeCircle>("RangeCircle").ShowRange(kind.Levels[0].Range);
        SetProcess(true);
        Show();
    }

    public void PutAway()
    {
        Kind = null;
        SetProcess(false);
        Hide();
    }
}
