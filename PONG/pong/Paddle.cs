using Godot;

/// <summary>Egy ütő, amely fel és le mozog a pályán.</summary>
public partial class Paddle : CharacterBody2D
{
    [Export(PropertyHint.InputName)] private StringName _upAction = "left_up";
    [Export(PropertyHint.InputName)] private StringName _downAction = "left_down";
    [Export] private float _speed = 500f;
    [Export] private float _computerSpeed = 300f;
    [Export] private Ball _followedBall;

    private const float TopLimit = 112f;
    private const float BottomLimit = 536f;

    private bool _isHuman;

    public override void _PhysicsProcess(double delta)
    {
        float direction = Input.GetAxis(_upAction, _downAction);

        if (direction != 0f)
        {
            _isHuman = true;
        }

        float speed = _isHuman ? direction * _speed : GetComputerDirection() * _computerSpeed;
        float newY = Position.Y + speed * (float)delta;
        Position = new Vector2(Position.X, Mathf.Clamp(newY, TopLimit, BottomLimit));
    }

    /// <summary>Visszaadja az ütőt a gépnek, amíg valaki újra hozzá nem nyúl.</summary>
    public void GiveToComputer()
    {
        _isHuman = false;
    }

    /// <summary>-1: felfelé, 0: áll, 1: lefelé. A labda magasságát követi.</summary>
    private float GetComputerDirection()
    {
        float distance = _followedBall.Position.Y - Position.Y;
        return Mathf.Abs(distance) < 20f ? 0f : Mathf.Sign(distance);
    }
}
