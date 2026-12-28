using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;

/// <summary>Egy választás. Amelyik adat hiányzik a fájlból, annak az értéke null lesz.</summary>
/// <param name="Text">A gomb felirata.</param>
/// <param name="Target">Az oldal, ahová visz.</param>
/// <param name="Needs">A tárgy, amely nélkül nem választható.</param>
/// <param name="Gives">A tárgy, amelyet a játékos megszerez vele.</param>
/// <param name="Takes">A tárgy, amelyet a játékos elveszít. Enélkül nem is választható.</param>
public record Choice(string Text, string Target, string Needs, string Gives, string Takes)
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

    private static readonly JsonSerializerOptions StrictOptions = new(JsonSerializerOptions.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    public static Dictionary<string, Page> Pages { get; private set; } = [];

    /// <summary>Beolvassa a történetet a story.json fájlból.</summary>
    public static void Load()
    {
        string json = FileAccess.GetFileAsString("res://story.json");
        Pages = JsonSerializer.Deserialize<Dictionary<string, Page>>(json, StrictOptions);
    }

    /// <summary>Megkeresi a nem létező oldalakat és a megszerezhetetlen tárgyakat.</summary>
    public static List<string> FindProblems()
    {
        List<string> problems = [];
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
                if (!Pages.ContainsKey(choice.Target))
                {
                    problems.Add($"{entry.Key}: nincs ilyen oldal: {choice.Target}");
                }

                if (choice.RequiredItem is not null && !obtainableItems.Contains(choice.RequiredItem))
                {
                    problems.Add($"{entry.Key}: sehol nem szerezhető meg: {choice.RequiredItem}");
                }
            }
        }

        return problems;
    }
}
