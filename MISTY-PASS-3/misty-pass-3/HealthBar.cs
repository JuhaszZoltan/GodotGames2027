using Godot;

/// <summary>Életerőcsík: lassan csúszik az új értékre, hogy látsszon, mennyi ment el.</summary>
public partial class HealthBar : ProgressBar
{
    private Label _label;

    public override void _Ready()
    {
        _label = GetNode<Label>("Label");
    }

    /// <summary>Új harc: megmutatja, kié a csík, és hogy tele van.</summary>
    public void SetUp(Combatant combatant)
    {
        MaxValue = combatant.Sheet.HitPoints;
        Value = combatant.HitPoints;
        WriteLabel(combatant);
    }

    public void ShowHitPoints(Combatant combatant)
    {
        WriteLabel(combatant);
        CreateTween().TweenProperty(this, "value", combatant.HitPoints, 0.4);
    }

    private void WriteLabel(Combatant combatant)
    {
        _label.Text = $"{combatant.Name}: {combatant.HitPoints} / {combatant.Sheet.HitPoints}";
    }
}
