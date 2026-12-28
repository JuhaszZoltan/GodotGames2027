using System.Linq;
using Godot;

/// <summary>Egy nagymama: aki a közelébe ér, azt megeteti vagy kifaggatja.</summary>
public partial class Grandma : Node2D
{
    [Export] private PackedScene _dishScene;

    private Sprite2D _picture;
    private AudioStreamPlayer _sound;
    private int _levelIndex;
    private double _wait;

    public GrandmaKind Kind { get; set; }
    public TargetRule Rule { get; set; }

    public int LevelNumber => _levelIndex + 1;
    public GrandmaLevel Level => Kind.Levels[_levelIndex];
    public GrandmaLevel NextLevel => Kind.Levels.ElementAtOrDefault(_levelIndex + 1);

    /// <summary>Ha hazamegy, a rá költött dicséret háromnegyede visszajár.</summary>
    public int Refund => Kind.Levels.Take(LevelNumber).Sum(level => level.Price) * 3 / 4;

    public override void _Ready()
    {
        _picture = GetNode<Sprite2D>("Picture");
        _picture.Texture = GD.Load<Texture2D>($"res://images/{Kind.Id}.svg");
        _sound = GetNode<AudioStreamPlayer>("Sound");
        _sound.Stream = GD.Load<AudioStream>($"res://sounds/{Kind.Id}.wav");
        Hop();
    }

    public override void _PhysicsProcess(double delta)
    {
        _wait -= delta;
        Guest[] guests = [.. Guest.FindNear(this, Level.Range)];

        if (guests.Length == 0)
        {
            return;
        }

        foreach (Guest guest in guests)
        {
            guest.SlowDown(Level.Slowdown);
        }

        if (_wait <= 0)
        {
            _wait = Level.Wait;
            Hop();
            _sound.Play();

            if (Level.Portion > 0)
            {
                Throw(ChooseGuest(guests));
            }
            else
            {
                Bubble.Say(this, Kind.Sayings);
            }
        }
    }

    public void LevelUp()
    {
        _levelIndex++;
        GetNode<Sprite2D>($"Flower{_levelIndex}").Show();
        Hop();
    }

    private Guest ChooseGuest(Guest[] guests)
    {
        return Rule switch
        {
            TargetRule.Hungriest => guests.MaxBy(guest => guest.Hunger),
            TargetRule.Nearest => guests.MinBy(guest => guest.GlobalPosition.DistanceTo(GlobalPosition)),
            _ => guests.MaxBy(guest => guest.Progress)
        };
    }

    private void Throw(Guest guest)
    {
        Dish dish = _dishScene.Instantiate<Dish>();
        dish.SetUp(Kind.Dish, Level, guest);
        AddChild(dish);
    }

    private void Hop()
    {
        Tween tween = CreateTween();
        tween.TweenProperty(_picture, "scale", new Vector2(1.12f, 0.88f), 0.06);
        tween.TweenProperty(_picture, "scale", new Vector2(0.94f, 1.08f), 0.08);
        tween.TweenProperty(_picture, "scale", Vector2.One, 0.1);
    }
}
