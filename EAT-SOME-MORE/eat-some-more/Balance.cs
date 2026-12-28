using System.Linq;
using Godot;

/// <summary>Az egyensúly papíron: mennyit érnek a nagymamák, és mennyit esznek a vendégek.</summary>
public partial class Balance : Node
{
    public override void _Ready()
    {
        GuestKind.Load();
        GrandmaKind.Load();
        Bus.Load();

        PrintGrandmas();
        PrintBuses();
        GetTree().Quit();
    }

    private static void PrintGrandmas()
    {
        foreach (GrandmaKind kind in GrandmaKind.All)
        {
            int paid = 0;

            foreach (GrandmaLevel level in kind.Levels)
            {
                paid += level.Price;
                double speed = level.Portion / level.Wait;
                GD.Print($"{kind.Name}: összesen {paid} dicséret, {speed:F1} falat másodpercenként, "
                    + $"100 dicséretért {100 * speed / paid:F1}");
            }
        }
    }

    private static void PrintBuses()
    {
        int earned = Game.StartPraise;

        for (int i = 0; i < Bus.All.Length; i++)
        {
            BusGroup[] groups = Bus.All[i].Groups;
            int hunger = groups.Sum(group => group.Count * GuestKind.Get(group.Guest).Hunger);
            GD.Print($"{i + 1}. busz: {hunger} falat, eddig összegyűlt {earned} dicséret");
            earned += groups.Sum(group => group.Count * GuestKind.Get(group.Guest).Praise);
        }
    }
}
