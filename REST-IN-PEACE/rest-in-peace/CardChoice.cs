using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>Kiterített lapok, amelyekből egyet lehet választani.</summary>
public partial class CardChoice : Control
{
    [Export] private PackedScene _cardScene;

    private Label _titleLabel;
    private HFlowContainer _cardRow;
    private Button _skipButton;
    private TaskCompletionSource<Card> _choice;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("%TitleLabel");
        _cardRow = GetNode<HFlowContainer>("%CardRow");
        _skipButton = GetNode<Button>("%SkipButton");
        _skipButton.Pressed += () => _choice.TrySetResult(null);
    }

    /// <summary>A választott lap, vagy <c>null</c>, ha a gombra kattintottál.</summary>
    public async Task<Card> Choose(string title, IEnumerable<Card> cards, string skipText)
    {
        _titleLabel.Text = title;
        _skipButton.Text = skipText;
        _choice = new TaskCompletionSource<Card>();

        foreach (Card card in cards)
        {
            CardView view = _cardScene.Instantiate<CardView>();
            view.Show(card);
            view.Released += OnCardReleased;
            _cardRow.AddChild(view);
        }

        Show();
        Card chosenCard = await _choice.Task;
        Hide();

        foreach (Node view in _cardRow.GetChildren())
        {
            view.QueueFree();
        }

        return chosenCard;
    }

    /// <summary>Aki a kártya mellett engedi el az egeret, az meggondolta magát.</summary>
    private void OnCardReleased(CardView view)
    {
        if (view.GetGlobalRect().HasPoint(view.GetGlobalMousePosition()))
        {
            _choice.TrySetResult(view.Card);
        }
    }
}
