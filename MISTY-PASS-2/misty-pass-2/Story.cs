using System.Collections.Generic;

/// <summary>Egy próba: kockadobás, amelyen múlik, melyik oldal jön.</summary>
/// <param name="Ability">A képesség, amelynek a módosítója a dobáshoz adódik.</param>
/// <param name="Difficulty">Legalább ennyi kell a sikerhez.</param>
/// <param name="FailTarget">Az oldal, ahová a kudarc visz.</param>
public record Check(string Ability, int Difficulty, string FailTarget);

/// <summary>Egy választás. Amelyik adat hiányzik a fájlból, annak az értéke null lesz.</summary>
/// <param name="Text">A gomb felirata.</param>
/// <param name="Target">Az oldal, ahová visz.</param>
/// <param name="Needs">A tárgy, amely nélkül nem választható.</param>
/// <param name="Gives">A tárgy, amelyet a játékos megszerez vele.</param>
/// <param name="Takes">A tárgy, amelyet a játékos elveszít. Enélkül nem is választható.</param>
/// <param name="Becomes">A kaszt, amellyé a hős ettől válik.</param>
/// <param name="Only">Csak ez a kaszt látja.</param>
/// <param name="Check">A próba, amelyen a siker múlik.</param>
public record Choice(
    string Text, string Target,
    string Needs, string Gives, string Takes,
    string Becomes, string Only, Check Check)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}

/// <summary>A könyv egy oldala. Ha nincs rajta választás, itt véget ér a történet.</summary>
public record Page(string Title, string Image, string Text, Choice[] Choices);

/// <summary>A teljes történet: minden oldal a nevével együtt.</summary>
public static class Story
{
    public const string FirstPage = "pass";

    public static Dictionary<string, Page> Pages { get; private set; } = [];

    /// <summary>Beolvassa a történetet a story.json fájlból.</summary>
    public static void Load()
    {
        Pages = JsonFile.Load<Dictionary<string, Page>>("res://story.json");
    }

    /// <summary>Megkeresi a történet elgépelt neveit: oldalt, tárgyat, kasztot, képességet.</summary>
    public static HashSet<string> FindProblems()
    {
        HashSet<string> problems = [];
        HashSet<string> obtainableItems = [];

        foreach (Page page in Pages.Values)
        {
            foreach (Choice choice in page.Choices)
            {
                obtainableItems.Add(choice.Gives);
            }
        }

        foreach (KeyValuePair<string, Page> entry in Pages)
        {
            foreach (Choice choice in entry.Value.Choices)
            {
                AddIfUnknown(problems, entry.Key, choice.Target, Pages.Keys);
                AddIfUnknown(problems, entry.Key, choice.RequiredItem, obtainableItems);
                AddIfUnknown(problems, entry.Key, choice.Becomes, HeroClass.All.Keys);
                AddIfUnknown(problems, entry.Key, choice.Only, HeroClass.All.Keys);
                AddIfUnknown(problems, entry.Key, choice.Check?.FailTarget, Pages.Keys);

                foreach (HeroClass heroClass in HeroClass.All.Values)
                {
                    AddIfUnknown(problems, entry.Key, choice.Check?.Ability, heroClass.Abilities.Keys);
                }
            }
        }

        return problems;
    }

    private static void AddIfUnknown(
        HashSet<string> problems, string pageName, string name, ICollection<string> knownNames)
    {
        if (name is not null && !knownNames.Contains(name))
        {
            problems.Add($"{pageName}: ismeretlen név: {name}");
        }
    }
}
