using Godot;

/// <summary>Két ceruza egymás fölött. Balra csúszik, és jelez, ha a dongó átjutott a résen.</summary>
public partial class PencilPair : Node2D
{
    [Signal] public delegate void PassedEventHandler();

    [Export] private float _speed = 240f;
    [Export] private Texture2D[] _textures = [];

    private const float LeftLimit = -100f;

    public override void _Ready()
    {
        GetNode<Area2D>("TopPencil").BodyEntered += OnPencilBodyEntered;
        GetNode<Area2D>("BottomPencil").BodyEntered += OnPencilBodyEntered;
        GetNode<Area2D>("Gate").BodyEntered += OnGateBodyEntered;

        Texture2D texture = _textures[GD.RandRange(0, _textures.Length - 1)];
        GetNode<Sprite2D>("TopPencil/Sprite2D").Texture = texture;
        GetNode<Sprite2D>("BottomPencil/Sprite2D").Texture = texture;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Vector2.Left * _speed * (float)delta;

        if (Position.X < LeftLimit)
        {
            QueueFree();
        }
    }

    private void OnPencilBodyEntered(Node2D body)
    {
        if (body is Bee bee)
        {
            bee.Crash();
        }
    }

    private void OnGateBodyEntered(Node2D body)
    {
        if (body is Bee)
        {
            EmitSignal(SignalName.Passed);
        }
    }
}
