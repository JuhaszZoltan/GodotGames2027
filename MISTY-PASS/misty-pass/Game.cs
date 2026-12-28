using System.Collections.Generic;
using Godot;

/// <summary>A könyv: megmutatja az aktuális oldalt, és lapoz, amikor a játékos választ.</summary>
public partial class Game : Control
{
    [Export] private float _charactersPerSecond = 80f;

    private readonly List<string> _items = [];

    private TextureRect _illustration;
    private Label _titleLabel;
    private Label _pageLabel;
    private Label _itemsLabel;
    private VBoxContainer _choiceList;

    public override void _Ready()
    {
        _illustration = GetNode<TextureRect>("%Illustration");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _pageLabel = GetNode<Label>("%PageLabel");
        _itemsLabel = GetNode<Label>("%ItemsLabel");
        _choiceList = GetNode<VBoxContainer>("%ChoiceList");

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
        ShowPage(Story.FirstPage);
    }

    private void ShowPage(string pageName)
    {
        Page page = Story.Pages[pageName];

        _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
        _titleLabel.Text = page.Title;
        _pageLabel.Text = page.Text;
        _pageLabel.VisibleRatio = 0f;
        _itemsLabel.Text = _items.Count == 0 ? "" : $"Nálad van: {string.Join(", ", _items)}";

        foreach (Node oldButton in _choiceList.GetChildren())
        {
            oldButton.QueueFree();
        }

        foreach (Choice choice in page.Choices)
        {
            AddChoiceButton(choice);
        }

        if (page.Choices.Length == 0)
        {
            AddRestartButton();
        }
    }

    private void AddChoiceButton(Choice choice)
    {
        // Amit már megszereztél, azt nem ajánljuk fel újra.
        if (choice.Gives is not null && _items.Contains(choice.Gives))
        {
            return;
        }

        Button button = new()
        {
            Text = choice.Text,
            Alignment = HorizontalAlignment.Left
        };

        if (choice.RequiredItem is not null && !_items.Contains(choice.RequiredItem))
        {
            button.Text += $" (kell hozzá: {choice.RequiredItem})";
            button.Disabled = true;
        }

        button.Pressed += () => Choose(choice);
        _choiceList.AddChild(button);
    }

    private void AddRestartButton()
    {
        Button button = new()
        {
            Text = "Újrakezded.",
            Alignment = HorizontalAlignment.Left
        };

        button.Pressed += StartStory;
        _choiceList.AddChild(button);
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

        ShowPage(choice.Target);
    }
}
