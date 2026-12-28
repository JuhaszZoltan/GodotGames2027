using System;
using System.Collections.Generic;
using System.Linq;

public enum GardenState { Untouched, Raking, Tidy, WokenUp }

/// <summary>A kert szabályai. Nem tud a Godotról, ezért játék nélkül is ki lehet próbálni.</summary>
public class Garden
{
    private readonly Cell[,] _cells;
    private readonly int _columns;
    private readonly int _rows;
    private readonly int _hedgehogs;

    public GardenState State { get; private set; } = GardenState.Untouched;

    public bool IsOver => State is GardenState.Tidy or GardenState.WokenUp;

    /// <summary>Minden kupac, soronként balról jobbra.</summary>
    public List<Cell> Cells { get; } = [];

    /// <summary>Ennyi sünnek nincs még táblája, ha minden tábla jó helyen áll.</summary>
    public int HedgehogsWithoutSign => _hedgehogs - Cells.Count(cell => cell.HasSign);

    public Garden(GardenSize size)
    {
        _columns = size.Columns;
        _rows = size.Rows;
        _hedgehogs = size.Hedgehogs;
        _cells = new Cell[_columns, _rows];

        for (int row = 0; row < _rows; row++)
        {
            for (int column = 0; column < _columns; column++)
            {
                Cell cell = new(column, row);
                _cells[column, row] = cell;
                Cells.Add(cell);
            }
        }
    }

    /// <summary>Elgereblyézi a kupacot, és visszaadja az összes mezőt, amely előkerült.</summary>
    public List<Cell> Rake(Cell cell)
    {
        List<Cell> raked = [];

        if (IsOver || cell.HasSign)
        {
            return raked;
        }

        if (State == GardenState.Untouched)
        {
            HideHedgehogs(cell);
            State = GardenState.Raking;
        }

        if (cell.HasHedgehog)
        {
            State = GardenState.WokenUp;
            return raked;
        }

        Clear(cell, raked);

        if (Cells.All(other => other.IsRaked || other.HasHedgehog))
        {
            State = GardenState.Tidy;
        }

        return raked;
    }

    /// <summary>Kiteszi vagy elveszi a táblát. Igazat ad, ha ez sikerült.</summary>
    public bool ToggleSign(Cell cell)
    {
        if (IsOver || cell.IsRaked)
        {
            return false;
        }

        cell.HasSign = !cell.HasSign;
        return true;
    }

    private void Clear(Cell cell, List<Cell> raked)
    {
        if (cell.IsRaked || cell.HasSign)
        {
            return;
        }

        cell.IsRaked = true;
        raked.Add(cell);

        if (cell.HedgehogsAround > 0)
        {
            return;
        }

        foreach (Cell neighbour in GetNeighbours(cell))
        {
            Clear(neighbour, raked);
        }
    }

    private void HideHedgehogs(Cell firstCell)
    {
        Cell[] places = [.. Cells.Except(GetNeighbours(firstCell)).Where(cell => cell != firstCell)];
        Random.Shared.Shuffle(places);

        foreach (Cell cell in places.Take(_hedgehogs))
        {
            cell.HasHedgehog = true;
        }

        foreach (Cell cell in Cells)
        {
            cell.HedgehogsAround = GetNeighbours(cell).Count(neighbour => neighbour.HasHedgehog);
        }
    }

    private List<Cell> GetNeighbours(Cell cell)
    {
        List<Cell> neighbours = [];

        for (int row = Math.Max(cell.Row - 1, 0); row <= Math.Min(cell.Row + 1, _rows - 1); row++)
        {
            for (int column = Math.Max(cell.Column - 1, 0); column <= Math.Min(cell.Column + 1, _columns - 1); column++)
            {
                if (_cells[column, row] != cell)
                {
                    neighbours.Add(_cells[column, row]);
                }
            }
        }

        return neighbours;
    }
}
