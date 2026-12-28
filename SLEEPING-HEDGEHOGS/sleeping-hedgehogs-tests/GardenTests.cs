namespace SleepingHedgehogsTests;

public class GardenTests
{
    private static readonly GardenSize Size = new("Próbakert", 9, 9, 10);

    [Fact]
    public void FirstRakeNeverWakesAnyone()
    {
        for (int i = 0; i < 1000; i++)
        {
            Garden garden = new(Size);
            garden.Rake(garden.Cells[i % garden.Cells.Count]);
            Assert.NotEqual(GardenState.WokenUp, garden.State);
        }
    }

    [Fact]
    public void HidesAsManyHedgehogsAsPromised()
    {
        Garden garden = new(Size);
        garden.Rake(garden.Cells[0]);
        Assert.Equal(Size.Hedgehogs, garden.Cells.Count(cell => cell.HasHedgehog));
    }

    [Fact]
    public void GardenIsTidyWhenOnlyHedgehogsRemain()
    {
        Garden garden = new(Size);
        garden.Rake(garden.Cells[0]);

        foreach (Cell cell in garden.Cells.Where(cell => !cell.HasHedgehog))
        {
            garden.Rake(cell);
        }

        Assert.Equal(GardenState.Tidy, garden.State);
    }

    [Fact]
    public void SignProtectsTheHedgehog()
    {
        Garden garden = new(Size);
        garden.Rake(garden.Cells[0]);
        Cell hedgehog = garden.Cells.First(cell => cell.HasHedgehog);

        garden.ToggleSign(hedgehog);
        garden.Rake(hedgehog);

        Assert.NotEqual(GardenState.WokenUp, garden.State);
    }
}
