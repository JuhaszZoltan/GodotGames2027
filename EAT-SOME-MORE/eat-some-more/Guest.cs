using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy vendég: végigmegy az úton, és közben eszik.</summary>
public partial class Guest : PathFollow2D
{
    [Signal] public delegate void SatisfiedEventHandler();
    [Signal] public delegate void ReachedPantryEventHandler();

    private const string GroupName = "guests";

    private Sprite2D _picture;
    private HungerBar _hungerBar;
    private int _eaten;
    private float _slowdown;

    public GuestKind Kind { get; set; }

    /// <summary>Ennyi falat fér még belé.</summary>
    public int Hunger => Kind.Hunger - _eaten;

    /// <summary>Ide érkezik az étel: a szájához.</summary>
    public Vector2 Mouth => GlobalPosition + Vector2.Up * 40;

    public override void _Ready()
    {
        AddToGroup(GroupName);
        _picture = GetNode<Sprite2D>("Picture");
        _picture.Texture = GD.Load<Texture2D>($"res://images/{Kind.Id}.svg");
        _hungerBar = GetNode<HungerBar>("HungerBar");

        float height = _picture.Texture.GetHeight();
        _picture.Offset = Vector2.Up * height / 2;
        _hungerBar.Position = Vector2.Up * (height + 6);
    }

    public override void _PhysicsProcess(double delta)
    {
        Progress += Kind.Speed * (1 - _slowdown) * (float)delta;
        _slowdown = 0;

        if (ProgressRatio >= 1)
        {
            RemoveFromGroup(GroupName);
            EmitSignal(SignalName.ReachedPantry);
            QueueFree();
        }
    }

    /// <summary>A közelben lévő éhes vendégek.</summary>
    public static IEnumerable<Guest> FindNear(Node2D center, float distance)
    {
        return center.GetTree().GetNodesInGroup(GroupName)
            .Cast<Guest>()
            .Where(guest => guest.GlobalPosition.DistanceTo(center.GlobalPosition) <= distance);
    }

    public void Eat(int portion)
    {
        if (Hunger <= 0)
        {
            return;
        }

        _eaten += Math.Max(1, portion - Kind.Leftover);
        float fullness = Math.Min(1, (float)_eaten / Kind.Hunger);
        _hungerBar.ShowFullness(fullness);
        CreateTween().TweenProperty(_picture, "scale:x", 1 + 0.4 * fullness, 0.15);

        if (Hunger <= 0)
        {
            Leave();
        }
    }

    /// <summary>Lassít a következő lépésig. Ha többen lassítják, a legerősebb számít.</summary>
    public void SlowDown(float slowdown)
    {
        _slowdown = Math.Max(_slowdown, slowdown);
    }

    /// <summary>Jóllakott: kiszáll a sorból, és boldogan eltűnik.</summary>
    private void Leave()
    {
        RemoveFromGroup(GroupName);
        SetPhysicsProcess(false);
        _hungerBar.Hide();
        Bubble.Say(this, Kind.Thanks);
        GetNode<AudioStreamPlayer>("ThanksSound").Play();
        EmitSignal(SignalName.Satisfied);

        Tween tween = CreateTween();
        tween.TweenProperty(this, "modulate:a", 0f, 0.5).SetDelay(0.9);
        tween.Finished += QueueFree;
    }
}
