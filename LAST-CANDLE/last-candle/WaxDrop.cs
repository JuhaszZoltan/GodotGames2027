using Godot;

/// <summary>Viaszcsepp: a földön vár, és ha a gyertya elég közel ér, odarepül.</summary>
public partial class WaxDrop : Area2D
{
    [Export] private float _acceleration = 900f;

    private const float CollectDistance = 12f;

    private Candle _candle;
    private float _speed;

    public override void _PhysicsProcess(double delta)
    {
        if (_candle is null)
        {
            return;
        }

        _speed += _acceleration * (float)delta;
        GlobalPosition = GlobalPosition.MoveToward(_candle.GlobalPosition, _speed * (float)delta);

        if (GlobalPosition.DistanceTo(_candle.GlobalPosition) < CollectDistance)
        {
            _candle.Collect();
            QueueFree();
        }
    }

    public void FlyTo(Candle candle)
    {
        _candle = candle;
    }
}
