using Godot;

/// <summary>Szalmabála: a lenti rajz szerint szalmacsomókból rakja össze magát.</summary>
public partial class Bale : Node2D
{
    [Export] private PackedScene _strawScene;

    private const int StrawSize = 16;

    private static readonly string[] Shape =
    [
        " #### ",
        "######",
        "######",
        "##  ##"
    ];

    public override void _Ready()
    {
        for (int row = 0; row < Shape.Length; row++)
        {
            for (int column = 0; column < Shape[row].Length; column++)
            {
                if (Shape[row][column] == '#')
                {
                    Straw straw = _strawScene.Instantiate<Straw>();
                    straw.Position = new Vector2(column, row) * StrawSize;
                    AddChild(straw);
                }
            }
        }
    }
}
