using System.Threading.Tasks;
using Godot;

/// <summary>A guruló húszoldalú kocka. Nem ő dob, csak megmutatja a dobást.</summary>
public partial class Die : TextureRect
{
    [Export] private int _numberChanges = 12;
    [Export] private double _changeTime = 0.06;

    private Label _numberLabel;
    private AudioStreamPlayer _rollSound;

    public override void _Ready()
    {
        _numberLabel = GetNode<Label>("NumberLabel");
        _rollSound = GetNode<AudioStreamPlayer>("RollSound");
        Hide();
    }

    /// <summary>Megpörgeti a kockát, és a megadott számmal felfelé állítja meg.</summary>
    public async Task ShowRoll(int result)
    {
        double rollTime = _numberChanges * _changeTime;

        Show();
        Rotation = -Mathf.Tau * 2;
        Scale = Vector2.One * 0.3f;
        _rollSound.Play();

        Tween tween = CreateTween().SetParallel();
        tween.SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "rotation", 0f, rollTime);
        tween.TweenProperty(this, "scale", Vector2.One, rollTime);

        for (int i = 0; i < _numberChanges; i++)
        {
            _numberLabel.Text = Dice.Roll(20).ToString();
            await ToSignal(GetTree().CreateTimer(_changeTime), SceneTreeTimer.SignalName.Timeout);
        }

        _numberLabel.Text = result.ToString();
    }
}
