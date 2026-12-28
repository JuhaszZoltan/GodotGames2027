/// <summary>Egy kupac avar, és ami alatta van.</summary>
public class Cell(int column, int row)
{
    public int Column { get; } = column;
    public int Row { get; } = row;
    public bool HasHedgehog { get; set; }
    public bool HasSign { get; set; }
    public bool IsRaked { get; set; }

    /// <summary>Hány sün alszik a szomszédos kupacokban.</summary>
    public int HedgehogsAround { get; set; }
}
