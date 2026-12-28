using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A tábla: a rács, a kígyó és az alma. Hogy mikor kell lépni, azt a Game mondja meg.</summary>
public partial class Board : Node2D
{
    [Signal] public delegate void AteEventHandler();
    [Signal] public delegate void EndedEventHandler();

    private const int Columns = 30;
    private const int Rows = 15;
    private const int CellSize = 36;
    private const int StartLength = 4;
    private const int MaxTurns = 2;

    private readonly List<Vector2I> _body = [];
    private readonly Queue<Vector2I> _turns = [];

    private Vector2I _direction;
    private Vector2I _food;
    private BoardSkin _skin;

    public override void _Ready()
    {
        Reset();
    }

    /// <summary>Kezdőállás: rövid kígyó a tábla bal oldalán, és egy alma valahol.</summary>
    public void Reset()
    {
        _body.Clear();
        _turns.Clear();
        _direction = Vector2I.Right;

        for (int i = 0; i < StartLength; i++)
        {
            _body.Add(new Vector2I(8 - i, Rows / 2));
        }

        PlaceFood();
        QueueRedraw();
    }

    /// <summary>Átöltözteti a táblát. A játék állása nem változik.</summary>
    public void SetSkin(BoardSkin skin)
    {
        _skin = skin;
        QueueRedraw();
    }

    /// <summary>Megjegyez egy fordulást egy későbbi lépésre. Hátraarc nincs.</summary>
    public void Turn(Vector2I direction)
    {
        Vector2I lastDirection = _turns.Count > 0 ? _turns.Last() : _direction;

        if (_turns.Count < MaxTurns && direction != lastDirection && direction != -lastDirection)
        {
            _turns.Enqueue(direction);
        }
    }

    /// <summary>Egy lépés: elöl új fej, hátul eggyel rövidebb, kivéve ha evett.</summary>
    public void Step()
    {
        if (_turns.Count > 0)
        {
            _direction = _turns.Dequeue();
        }

        Vector2I head = _body[0] + _direction;
        bool hasEaten = head == _food;

        if (!hasEaten)
        {
            _body.RemoveAt(_body.Count - 1);
        }

        if (!IsInside(head) || _body.Contains(head))
        {
            EmitSignal(SignalName.Ended);
            return;
        }

        _body.Insert(0, head);

        if (hasEaten)
        {
            EmitSignal(SignalName.Ate);
            PlaceFood();
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                DrawRect(GetCellRect(new Vector2I(x, y)).Grow(-1), _skin.CellColor);
            }
        }

        Rect2 frame = new(0, 0, Columns * CellSize, Rows * CellSize);
        DrawRect(frame.Grow(4), _skin.InkColor, false, 4);

        if (_skin.BodyTexture is null)
        {
            DrawSnake();
        }
        else
        {
            DrawDucks();
        }
    }

    private void DrawSnake()
    {
        DrawSetTransform(new Vector2(4, 4));
        DrawPieces(_skin.ShadowColor);
        DrawSetTransform(Vector2.Zero);
        DrawPieces(_skin.InkColor);
        DrawEyes();
    }

    private void DrawPieces(Color color)
    {
        DrawTextureRect(_skin.FoodTexture, GetCellRect(_food), false, color);

        for (int i = 1; i < _body.Count; i++)
        {
            Rect2 link = GetCellRect(_body[i - 1]).Merge(GetCellRect(_body[i]));
            DrawRect(link.Grow(-4), color);
        }
    }

    private void DrawEyes()
    {
        Vector2 forward = _direction;
        Vector2 center = GetCellRect(_body[0]).GetCenter() + forward * 5;
        Vector2 side = forward.Orthogonal() * 6;
        Vector2 eyeSize = new(6, 6);

        DrawRect(new Rect2(center + side - eyeSize / 2, eyeSize), _skin.BackgroundColor);
        DrawRect(new Rect2(center - side - eyeSize / 2, eyeSize), _skin.BackgroundColor);
    }

    private void DrawDucks()
    {
        DrawTextureRect(_skin.FoodTexture, GetCellRect(_food), false);

        // Hátulról előre, hogy a mama legyen legfelül.
        for (int i = _body.Count - 1; i > 0; i--)
        {
            DrawDuck(_skin.BodyTexture, _body[i], _body[i - 1] - _body[i]);
        }

        DrawDuck(_skin.HeadTexture, _body[0], _direction);
    }

    private void DrawDuck(Texture2D texture, Vector2I cell, Vector2 direction)
    {
        DrawSetTransform(GetCellRect(cell).GetCenter(), direction.Angle());
        DrawTexture(texture, -texture.GetSize() / 2);
    }

    private void PlaceFood()
    {
        List<Vector2I> freeCells = [];

        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                Vector2I cell = new(x, y);

                if (!_body.Contains(cell))
                {
                    freeCells.Add(cell);
                }
            }
        }

        // Nincs hová tenni: a kígyó betöltötte a táblát.
        if (freeCells.Count == 0)
        {
            EmitSignal(SignalName.Ended);
            return;
        }

        _food = freeCells[GD.RandRange(0, freeCells.Count - 1)];
    }

    private static bool IsInside(Vector2I cell)
    {
        return cell.X >= 0 && cell.X < Columns && cell.Y >= 0 && cell.Y < Rows;
    }

    private static Rect2 GetCellRect(Vector2I cell)
    {
        return new Rect2(cell * CellSize, CellSize, CellSize);
    }
}
