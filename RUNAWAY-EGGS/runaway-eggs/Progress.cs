using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A pályák, és hogy hol tartasz bennük. Autoload: minden scene eléri, és a váltásokat is túléli.</summary>
public partial class Progress : Node
{
    private SaveData _saveData;

    public List<Level> Levels { get; private set; }

    public int CurrentIndex { get; set; }

    public Level CurrentLevel => Levels[CurrentIndex];

    public bool IsLastLevel => CurrentIndex == Levels.Count - 1;

    /// <summary>Ennyi fióka kelt ki eddig.</summary>
    public int Chicks => Levels.Where(IsSolved).Sum(level => level.EggStarts.Count);

    public override void _Ready()
    {
        Levels = Level.LoadAll("res://levels.txt");
        _saveData = SaveData.Load();
    }

    public bool IsSolved(Level level)
    {
        return _saveData.BestMoves.ContainsKey(level.Title);
    }

    /// <summary>Mindig két megoldatlan pálya van nyitva: ha elakadsz az egyiken, ott a másik.</summary>
    public bool IsOpen(Level level)
    {
        return IsSolved(level) || Levels.Where(other => !IsSolved(other)).Take(2).Contains(level);
    }

    /// <summary>A legkevesebb lépés ezen a pályán, vagy nulla, ha még nem sikerült.</summary>
    public int GetBestMoves(Level level)
    {
        return _saveData.BestMoves.GetValueOrDefault(level.Title);
    }

    public void FinishLevel(int moves)
    {
        int best = GetBestMoves(CurrentLevel);

        if (best == 0 || moves < best)
        {
            _saveData.BestMoves[CurrentLevel.Title] = moves;
            _saveData.Save();
        }
    }
}
