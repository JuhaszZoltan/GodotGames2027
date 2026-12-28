using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>A mosógép ablaka: megmutatja a dobot, és szól, ha a játékos elhúz egy zoknit.</summary>
public partial class Drum : Control
{
    [Signal] public delegate void DraggedEventHandler(Vector2I from, Vector2I to);

    public static readonly Vector2I BoardSize = new(8, 7);

    private const float CellSize = 68;

    [Export] private PackedScene _sockScene;
    [Export] private PackedScene _foamScene;

    private readonly Dictionary<Sock, SockView> _views = [];
    private Board _board;
    private Vector2I? _grabbed;

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            _grabbed = button.Pressed ? (Vector2I)(button.Position / CellSize) : null;
        }
        else if (@event is InputEventMouseMotion motion && _grabbed is Vector2I from)
        {
            Vector2 distance = motion.Position - GetCenter(from);

            if (distance.Length() > CellSize * 0.6f)
            {
                _grabbed = null;
                EmitSignal(SignalName.Dragged, from, from + GetDirection(distance));
            }
        }
    }

    /// <summary>Új mosás: kidobja a régi képeket, és beönti az új zoknikat.</summary>
    public async Task Fill(Board board)
    {
        foreach (SockView view in _views.Values)
        {
            view.QueueFree();
        }

        _views.Clear();
        _board = board;
        await MoveSocks();
    }

    /// <summary>Minden zoknit oda visz, ahol a táblán van. Aki új, az felülről esik be.</summary>
    public async Task MoveSocks()
    {
        Tween tween = CreateTween().SetParallel();
        tween.TweenInterval(0);     // ha senki sem mozdul, akkor is véget érjen

        for (int x = 0; x < _board.Size.X; x++)
        {
            int newCount = 0;

            for (int y = _board.Size.Y - 1; y >= 0; y--)
            {
                Sock sock = _board[new Vector2I(x, y)];

                if (!_views.TryGetValue(sock, out SockView view))
                {
                    newCount++;
                    view = AddView(sock, GetCenter(new Vector2I(x, -newCount)));
                }

                view.ShowSock(sock);
                Vector2 target = GetCenter(new Vector2I(x, y));

                if (view.Position != target)
                {
                    double time = 0.16 * Math.Sqrt(view.Position.DistanceTo(target) / CellSize);
                    tween.TweenProperty(view, "position", target, time)
                        .SetTrans(Tween.TransitionType.Quad)
                        .SetEase(Tween.EaseType.In);
                }
            }
        }

        await ToSignal(tween, Tween.SignalName.Finished);
    }

    /// <summary>Centrifuga: minden zokni bukfencezve repül az új helyére.</summary>
    public async Task Spin()
    {
        foreach (SockView view in _views.Values)
        {
            view.Tumble();
        }

        await MoveSocks();
    }

    public async Task RemoveSocks(List<Sock> socks)
    {
        foreach (Sock sock in socks)
        {
            _views.Remove(sock, out SockView view);
            view.Shrink();

            Foam foam = _foamScene.Instantiate<Foam>();
            foam.Position = view.Position;
            AddChild(foam);
        }

        await ToSignal(GetTree().CreateTimer(0.26), SceneTreeTimer.SignalName.Timeout);
    }

    public void ShowHint(Move move)
    {
        _views[_board[move.From]].Wave();
        _views[_board[move.To]].Wave();
    }

    private SockView AddView(Sock sock, Vector2 position)
    {
        SockView view = _sockScene.Instantiate<SockView>();
        view.Position = position;
        AddChild(view);
        _views[sock] = view;
        return view;
    }

    private static Vector2 GetCenter(Vector2I place)
    {
        return ((Vector2)place + new Vector2(0.5f, 0.5f)) * CellSize;
    }

    /// <summary>A négy irány közül az, amelyikre a húzás a leginkább hasonlít.</summary>
    private static Vector2I GetDirection(Vector2 distance)
    {
        return Math.Abs(distance.X) > Math.Abs(distance.Y)
            ? new Vector2I(Math.Sign(distance.X), 0)
            : new Vector2I(0, Math.Sign(distance.Y));
    }
}
