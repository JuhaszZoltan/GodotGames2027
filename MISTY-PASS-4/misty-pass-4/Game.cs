using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A könyv: megmutatja az aktuális oldalt, és lapoz, amikor a játékos választ.</summary>
public partial class Game : Control
{
    [Export] private float _charactersPerSecond = 80f;
    [Export] private string _firstPage = Story.FirstPage;

    private readonly List<string> _items = [];

    private TextureRect _illustration;
    private Label _titleLabel;
    private Label _pageLabel;
    private Label _itemsLabel;
    private Label _heroLabel;
    private ChoiceList _choiceList;
    private Die _die;
    private Battle _battle;
    private CaveScreen _caveScreen;
    private AudioStreamPlayer _levelUpSound;

    private Hero _hero;

    public override void _Ready()
    {
        _illustration = GetNode<TextureRect>("%Illustration");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _pageLabel = GetNode<Label>("%PageLabel");
        _itemsLabel = GetNode<Label>("%ItemsLabel");
        _heroLabel = GetNode<Label>("%HeroLabel");
        _choiceList = GetNode<ChoiceList>("%ChoiceList");
        _die = GetNode<Die>("%Die");
        _battle = GetNode<Battle>("Battle");
        _caveScreen = GetNode<CaveScreen>("CaveScreen");
        _levelUpSound = GetNode<AudioStreamPlayer>("LevelUpSound");

        HeroClass.Load();
        Enemy.Load();
        Item.Load();
        CavePlan.Load();
        Story.Load();

        foreach (string problem in Story.FindProblems())
        {
            GD.PushError(problem);
        }

        StartStory();
    }

    public override void _Process(double delta)
    {
        if (_pageLabel.VisibleRatio < 1f)
        {
            _pageLabel.VisibleRatio += _charactersPerSecond * (float)delta / _pageLabel.Text.Length;
        }
    }

    private void StartStory()
    {
        _items.Clear();
        _hero = null;
        ShowPage(_firstPage);
    }

    /// <summary>Kinyitja a könyvet ott, ahol a könyvjelző van.</summary>
    private void Continue(SaveData save)
    {
        _items.Clear();
        _items.AddRange(save.Items);
        _hero = save.ClassName is null ? null : new Hero(save.ClassName, _items, save.Experience);
        ShowPage(save.Page);
    }

    private void ShowPage(string pageName)
    {
        Page page = Story.Pages[pageName];

        _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
        _titleLabel.Text = page.Title;
        _itemsLabel.Text = GetItemsText();
        _heroLabel.Text = GetHeroText();
        _die.Hide();
        WriteText(GetText(page));
        _choiceList.Clear();

        if (pageName == Story.FirstPage && SaveData.Load() is SaveData save)
        {
            _choiceList.Add("Folytatod, ahol abbahagytad.", () => Continue(save));
        }

        foreach (Choice choice in page.Choices)
        {
            AddChoiceButton(choice);
        }

        if (page.Choices.Length == 0)
        {
            _choiceList.Add("Újrakezded.", StartStory);
        }
        else if (pageName != Story.FirstPage && !page.IsAside)
        {
            new SaveData(pageName, _hero?.ClassName, _hero?.Experience ?? 0, _items).Save();
        }
    }

    /// <summary>Az oldal szövege. A {loot} helyére az utoljára talált tárgy kerül.</summary>
    private string GetText(Page page)
    {
        return _items.Count == 0 ? page.Text : page.Text.Replace("{loot}", Item.Describe(_items[^1]));
    }

    private string GetItemsText()
    {
        return _items.Count == 0 ? "" : $"Nálad van: {string.Join(", ", _items.Select(Item.Describe))}";
    }

    private string GetHeroText()
    {
        if (_hero is null)
        {
            return "";
        }

        Sheet sheet = _hero.Sheet;
        string title = $"{_hero.Class.Name}, {_hero.Level}. szint";
        IEnumerable<string> abilities = _hero.Class.Abilities.Keys
            .Select(ability => $"{ability} {_hero.GetModifier(ability):+0;-0;0}");

        return $"""
            {title}. Életerő: {sheet.HitPoints}, páncél: {sheet.Armor}, tapasztalat: {_hero.Experience}
            {string.Join(", ", abilities)}
            """;
    }

    private void WriteText(string text)
    {
        _pageLabel.Text = text;
        _pageLabel.VisibleRatio = 0f;
    }

    private void AddChoiceButton(Choice choice)
    {
        bool isAlreadyOwned = choice.Gives is not null && _items.Contains(choice.Gives);
        bool isForOthers = choice.Only is not null && choice.Only != _hero.ClassName;

        if (isAlreadyOwned || isForOthers)
        {
            return;
        }

        Button button = _choiceList.Add(choice.Text, () => Choose(choice));

        if (choice.Check is not null)
        {
            button.Text += $" ({choice.Check.Ability}, {GetChance(choice.Check)}%)";
        }

        if (choice.Fight is not null)
        {
            button.Text += " (harc)";
        }

        if (choice.Descent is not null)
        {
            button.Text += " (barlang)";
        }

        if (choice.RequiredItem is not null && !_items.Contains(choice.RequiredItem))
        {
            button.Text += $" (kell hozzá: {choice.RequiredItem})";
            button.Disabled = true;
        }
    }

    /// <summary>Hány százalék az esély, hogy a húszoldalú kocka legalább annyit mutat, amennyi kell?</summary>
    private int GetChance(Check check)
    {
        int lowestGoodRoll = check.Difficulty - _hero.GetModifier(check.Ability);
        int goodRolls = Mathf.Clamp(21 - lowestGoodRoll, 0, 20);
        return goodRolls * 5;
    }

    private void Choose(Choice choice)
    {
        if (choice.Takes is not null)
        {
            _items.Remove(choice.Takes);
        }

        if (choice.Gives is not null)
        {
            _items.Add(choice.Gives);
        }

        if (choice.Becomes is not null)
        {
            _hero = new Hero(choice.Becomes, _items);
        }

        if (choice.Check is not null)
        {
            RollCheck(choice);
        }
        else if (choice.Fight is not null)
        {
            StartFight(choice);
        }
        else if (choice.Descent is not null)
        {
            StartDescent(choice);
        }
        else
        {
            Succeed(choice);
        }
    }

    /// <summary>Sikerült: jár érte a zsákmány és a tapasztalat, és jöhet a következő oldal.</summary>
    private void Succeed(Choice choice)
    {
        Sheet oldSheet = _hero?.Sheet;

        if (choice.HasLoot)
        {
            _hero.FindLoot();
        }

        if (choice.Experience == 0)
        {
            ShowPage(choice.Target);
            return;
        }

        int oldLevel = _hero.Level;
        _hero.Experience += choice.Experience;

        if (_hero.Level > oldLevel)
        {
            ShowLevelUp(oldSheet, choice.Target);
        }
        else
        {
            ShowPage(choice.Target);
        }
    }

    private void ShowLevelUp(Sheet oldSheet, string nextPage)
    {
        Sheet newSheet = _hero.Sheet;
        IEnumerable<string> betterMoves = newSheet.Moves.Except(oldSheet.Moves).Select(move => move.Name);

        _levelUpSound.Play();
        _titleLabel.Text = $"{_hero.Level}. szint!";
        _itemsLabel.Text = GetItemsText();
        _heroLabel.Text = GetHeroText();
        _die.Hide();
        WriteText($"""
            Valami megváltozott. Nem látszik, de te tudod.

            Életerő: {oldSheet.HitPoints} helyett {newSheet.HitPoints}
            Új vagy erősebb: {string.Join(", ", betterMoves)}
            """);

        _choiceList.Clear();
        _choiceList.Add("Tovább.", () => ShowPage(nextPage));
    }

    private async void StartFight(Choice choice)
    {
        Enemy enemy = Enemy.All[choice.Fight.Enemy];
        Texture2D picture = GD.Load<Texture2D>($"res://images/{enemy.Image}.svg");
        Combatant hero = new("Te", _hero.Sheet);

        _choiceList.Clear();

        if (await _battle.Fight(hero, new Combatant(enemy.Name, enemy.Sheet), picture))
        {
            Succeed(choice);
        }
        else
        {
            ShowPage(choice.Fight.FailTarget);
        }
    }

    private async void StartDescent(Choice choice)
    {
        _choiceList.Clear();
        CavePlan plan = CavePlan.All[choice.Descent.Plan];
        bool hasReachedExit = await _caveScreen.Explore(plan, _hero);

        if (hasReachedExit)
        {
            Succeed(choice);
        }
        else
        {
            ShowPage(choice.Descent.FailTarget);
        }
    }

    private async void RollCheck(Choice choice)
    {
        Check check = choice.Check;
        int roll = Dice.Roll(20);
        int modifier = _hero.GetModifier(check.Ability);
        int total = roll + modifier;
        bool hasSucceeded = total >= check.Difficulty;

        _choiceList.Clear();
        await _die.ShowRoll(roll);

        WriteText($"""
            {choice.Text}

            A kocka: {roll}
            Módosító ({check.Ability}): {modifier:+0;-0;0}
            Összesen {total}, és {check.Difficulty} kellett.

            {(hasSucceeded ? "Sikerült!" : "Nem sikerült.")}
            """);

        _choiceList.Add("Tovább.", () =>
        {
            if (hasSucceeded)
            {
                Succeed(choice);
            }
            else
            {
                ShowPage(check.FailTarget);
            }
        });
    }
}
