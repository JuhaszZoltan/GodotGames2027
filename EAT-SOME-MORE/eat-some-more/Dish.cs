using System;
using Godot;

/// <summary>Egy adag étel a levegőben. Mindig ugyanannyi idő alatt ér oda.</summary>
public partial class Dish : Sprite2D
{
    private const double FlightTime = 0.4;
    private const float ArcHeight = 46;

    [Export] private PackedScene _splashScene;

    private GrandmaLevel _level;
    private Guest _guest;
    private Vector2 _start;
    private Vector2 _goal;
    private double _time;

    public void SetUp(string image, GrandmaLevel level, Guest guest)
    {
        Texture = GD.Load<Texture2D>($"res://images/{image}.svg");
        _level = level;
        _guest = guest;
    }

    public override void _Ready()
    {
        _start = GlobalPosition + Vector2.Up * 30;
        _goal = _guest.Mouth;
        GlobalPosition = _start;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsInstanceValid(_guest))
        {
            _goal = _guest.Mouth;
        }

        _time = Math.Min(_time + delta, FlightTime);
        float progress = (float)(_time / FlightTime);
        float height = ArcHeight * MathF.Sin(MathF.PI * progress);
        GlobalPosition = _start.Lerp(_goal, progress) + Vector2.Up * height;

        if (progress >= 1)
        {
            Serve();
            QueueFree();
        }
    }

    private void Serve()
    {
        if (_level.Splash > 0)
        {
            Splash splash = _splashScene.Instantiate<Splash>();
            splash.Radius = _level.Splash;
            GetParent().AddChild(splash);
            splash.GlobalPosition = GlobalPosition;

            foreach (Guest guest in Guest.FindNear(this, _level.Splash))
            {
                guest.Eat(_level.Portion);
            }
        }
        else if (IsInstanceValid(_guest))
        {
            _guest.Eat(_level.Portion);
        }
    }
}
