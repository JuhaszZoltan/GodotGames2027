using System;
using Godot;

/// <summary>A barlang köde: egy kép, amelyen minden mező egyetlen képpont. Minél világosabb, annál sűrűbb ott a köd.</summary>
public partial class Mist : Sprite2D
{
    /// <summary>Ennyi mezővel lóg túl a köd a barlangon, hogy a szélén se lásson ki senki.</summary>
    private const int Margin = 12;

    private const byte Unknown = 255;
    private const byte Remembered = 150;
    private const byte Dim = 110;

    [Export] private double _speed = 900;

    private Rect2I _area;
    private byte[] _thickness = [];
    private byte[] _target = [];
    private Image _image;
    private ImageTexture _texture;

    /// <summary>Mindent betakar.</summary>
    public void Cover(Cave cave, Color color, int cellSize)
    {
        _area = cave.Bounds.Grow(Margin);
        _thickness = new byte[_area.Area];
        Array.Fill(_thickness, Unknown);
        _target = [.. _thickness];

        _image = Image.CreateFromData(_area.Size.X, _area.Size.Y, false, Image.Format.L8, _thickness);
        _texture = ImageTexture.CreateFromImage(_image);
        Texture = _texture;
        Position = _area.Position * cellSize;
        Scale = Vector2.One * cellSize;

        ShaderMaterial material = (ShaderMaterial)Material;
        material.SetShaderParameter("color", color);
        material.SetShaderParameter("cells", _area.Size);
    }

    /// <summary>Megadja, hol milyen sűrű legyen. A köd innen magától húzódik oda.</summary>
    public void Follow(Expedition expedition)
    {
        for (int i = 0; i < _target.Length; i++)
        {
            Vector2I cell = _area.Position + new Vector2I(i % _area.Size.X, i / _area.Size.X);
            float distance = cell.DistanceTo(expedition.Position) / expedition.Sight;

            _target[i] = expedition.Visible.Contains(cell) ? (byte)(Dim * Mathf.Min(1, distance * distance))
                : expedition.Known.Contains(cell) ? Remembered
                : Unknown;
        }
    }

    public override void _Process(double delta)
    {
        if (_image is null)
        {
            return;
        }

        for (int i = 0; i < _thickness.Length; i++)
        {
            _thickness[i] = (byte)Mathf.MoveToward(_thickness[i], _target[i], _speed * delta);
        }

        _image.SetData(_area.Size.X, _area.Size.Y, false, Image.Format.L8, _thickness);
        _texture.Update(_image);
    }
}
