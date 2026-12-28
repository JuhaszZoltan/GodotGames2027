using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Felmérés: kirajzol egy barlangot betűkkel, aztán sokat megás, és megnézi, végig lehet-e menni rajtuk.</summary>
public partial class Survey : Node
{
    [Export] private int _seed = 1;
    [Export] private int _caves = 1000;

    public override void _Ready()
    {
        CavePlan.Load();

        foreach (CavePlan plan in CavePlan.All.Values)
        {
            GD.Print($"{plan.Name}, {_seed}. barlang");
            GD.Print(new Mole(_seed).Dig(plan));
            Measure(plan);
        }

        GetTree().Quit();
    }

    private void Measure(CavePlan plan)
    {
        List<int> lengths = [];

        for (int seed = 0; seed < _caves; seed++)
        {
            Cave cave = new Mole(seed).Dig(plan);
            Dictionary<Vector2I, int> distances = cave.GetDistances(cave.Start);

            if (distances.Count < cave.Ground.Count)
            {
                GD.PushError($"{plan.Name}, {seed}. barlang: nem lehet mindenhová eljutni!");
            }

            lengths.Add(distances[cave.Exit]);
        }

        GD.Print($"{_caves} barlang. A kijárat {lengths.Min()}–{lengths.Max()} lépésre van, átlagosan {lengths.Average():F0}-re.\n");
    }
}
