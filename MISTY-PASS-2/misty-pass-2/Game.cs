using System;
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
    private VBoxContainer _choiceList;
    private Die _die;

    private Hero _hero;

    public override void _Ready()
    {
        _illustration = GetNode<TextureRect>("%Illustration");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _pageLabel = GetNode<Label>("%PageLabel");
        _itemsLabel = GetNode<Label>("%ItemsLabel");
        _heroLabel = GetNode<Label>("%HeroLabel");
        _choiceList = GetNode<VBoxContainer>("%ChoiceList");
        _die = GetNode<Die>("%Die");

        HeroClass.Load();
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

    private void ShowPage(string pageName)
    {
        Page page = Story.Pages[pageName];

        _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
        _titleLabel.Text = page.Title;
        _itemsLabel.Text = _items.Count == 0 ? "" : $"Nálad van: {string.Join(", ", _items)}";
        _heroLabel.Text = _hero is null ? "" : GetHeroText();
        _die.Hide();
        WriteText(page.Text);
        ClearButtons();

        foreach (Choice choice in page.Choices)
        {
            AddChoiceButton(choice);
        }

        if (page.Choices.Length == 0)
        {
            AddButton("Újrakezded.", StartStory);
        }
    }

    private string GetHeroText()
    {
        IEnumerable<string> abilities = _hero.Class.Abilities.Keys
            .Select(ability => $"{ability} {_hero.GetModifier(ability):+0;-0;0}");

        return $"{_hero.Class.Name}: {string.Join(", ", abilities)}";
    }

    private void WriteText(string text)
    {
        _pageLabel.Text = text;
        _pageLabel.VisibleRatio = 0f;
    }

    private void ClearButtons()
    {
        foreach (Node oldButton in _choiceList.GetChildren())
        {
            oldButton.QueueFree();
        }
    }

    private Button AddButton(string text, Action onPressed)
    {
        Button button = new()
        {
            Text = text,
            Alignment = HorizontalAlignment.Left
        };

        button.Pressed += onPressed;
        _choiceList.AddChild(button);
        return button;
    }

    private void AddChoiceButton(Choice choice)
    {
        bool isAlreadyOwned = choice.Gives is not null && _items.Contains(choice.Gives);
        bool isForOthers = choice.Only is not null && choice.Only != _hero.ClassName;

        if (isAlreadyOwned || isForOthers)
        {
            return;
        }

        Button button = AddButton(choice.Text, () => Choose(choice));

        if (choice.Check is not null)
        {
            button.Text += $" ({choice.Check.Ability}, {GetChance(choice.Check)}%)";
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
            _hero = new Hero(choice.Becomes);
        }

        if (choice.Check is null)
        {
            ShowPage(choice.Target);
        }
        else
        {
            RollCheck(choice);
        }
    }

    private async void RollCheck(Choice choice)
    {
        Check check = choice.Check;
        int roll = Dice.Roll(20);
        int modifier = _hero.GetModifier(check.Ability);
        int total = roll + modifier;
        bool hasSucceeded = total >= check.Difficulty;

        ClearButtons();
        await _die.ShowRoll(roll);

        WriteText($"""
            {choice.Text}

            A kocka: {roll}
            Módosító ({check.Ability}): {modifier:+0;-0;0}
            Összesen {total}, és {check.Difficulty} kellett.

            {(hasSucceeded ? "Sikerült!" : "Nem sikerült.")}
            """);

        AddButton("Tovább.", () => ShowPage(hasSucceeded ? choice.Target : check.FailTarget));
    }
}
