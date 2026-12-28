using Godot;

/// <summary>A halálfejes lepke: közeledik, megáll, céloz, aztán nekilendül.</summary>
public partial class HawkMoth : Enemy
{
    private enum MothState { Chasing, Aiming, Charging }

    [Export] private double _chaseTime = 3;
    [Export] private double _aimTime = 0.8;
    [Export] private double _chargeTime = 0.7;
    [Export] private float _chargeSpeed = 520f;

    private MothState _state = MothState.Chasing;
    private double _stateTime;
    private Vector2 _chargeDirection;

    protected override Vector2 GetNextVelocity(double delta)
    {
        _stateTime += delta;

        switch (_state)
        {
            case MothState.Chasing when _stateTime > _chaseTime:
                ChangeState(MothState.Aiming);
                break;
            case MothState.Aiming when _stateTime > _aimTime:
                _chargeDirection = GlobalPosition.DirectionTo(Target.GlobalPosition);
                ChangeState(MothState.Charging);
                break;
            case MothState.Charging when _stateTime > _chargeTime:
                ChangeState(MothState.Chasing);
                break;
        }

        return _state switch
        {
            MothState.Aiming => Vector2.Zero,
            MothState.Charging => _chargeDirection * _chargeSpeed,
            _ => base.GetNextVelocity(delta)
        };
    }

    private void ChangeState(MothState state)
    {
        _state = state;
        _stateTime = 0;
    }
}
