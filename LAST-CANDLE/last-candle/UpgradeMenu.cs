using System.Collections.Generic;
using Godot;

/// <summary>Szintlépéskor megállítja a játékot, és kártyákat kínál.</summary>
public partial class UpgradeMenu : CanvasLayer
{
    [Signal] public delegate void ChosenEventHandler(Upgrade upgrade);

    [Export] private PackedScene _cardScene;

    private HBoxContainer _cards;

    public override void _Ready()
    {
        _cards = GetNode<HBoxContainer>("%Cards");
    }

    public void Open(IEnumerable<Upgrade> upgrades)
    {
        foreach (Upgrade upgrade in upgrades)
        {
            UpgradeCard card = _cardScene.Instantiate<UpgradeCard>();
            _cards.AddChild(card);
            card.ShowUpgrade(upgrade);
            card.Pressed += () => Choose(upgrade);
        }

        GetTree().Paused = true;
        Show();
        _cards.GetChild<Button>(0).GrabFocus();
    }

    private void Choose(Upgrade upgrade)
    {
        foreach (Node card in _cards.GetChildren())
        {
            card.QueueFree();
        }

        Hide();
        GetTree().Paused = false;
        EmitSignal(SignalName.Chosen, upgrade);
    }
}
