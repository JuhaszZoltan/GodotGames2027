using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A buszmegálló: a menetrend szerint leszállnak a vendégek.</summary>
public partial class BusStop : Sprite2D
{
    [Signal] public delegate void GuestArrivedEventHandler(Guest guest);

    [Export] private PackedScene _guestScene;

    private readonly Queue<Arrival> _arrivals = [];
    private double _time;

    public bool IsEmpty => _arrivals.Count == 0;

    public override void _PhysicsProcess(double delta)
    {
        _time += delta;

        while (_arrivals.TryPeek(out Arrival arrival) && arrival.Time <= _time)
        {
            _arrivals.Dequeue();
            Guest guest = _guestScene.Instantiate<Guest>();
            guest.Kind = arrival.Kind;
            EmitSignal(SignalName.GuestArrived, guest);
        }
    }

    public void Welcome(Bus bus)
    {
        _time = 0;
        GetNode<AudioStreamPlayer>("HornSound").Play();

        Tween tween = CreateTween();
        tween.TweenProperty(this, "scale", new Vector2(1.06f, 0.92f), 0.08);
        tween.TweenProperty(this, "scale", Vector2.One, 0.3)
            .SetTrans(Tween.TransitionType.Bounce)
            .SetEase(Tween.EaseType.Out);

        foreach (Arrival arrival in GetArrivals(bus))
        {
            _arrivals.Enqueue(arrival);
        }
    }

    /// <summary>Ki mikor száll le, időrendben.</summary>
    private static IEnumerable<Arrival> GetArrivals(Bus bus)
    {
        return bus.Groups
            .SelectMany(group => Enumerable.Range(0, group.Count)
                .Select(i => new Arrival(group.Start + i * group.Gap, GuestKind.Get(group.Guest))))
            .OrderBy(arrival => arrival.Time);
    }

    private record Arrival(double Time, GuestKind Kind);
}
