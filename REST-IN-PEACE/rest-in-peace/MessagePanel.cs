using System.Threading.Tasks;
using Godot;

/// <summary>Egy papírlap szöveggel és egy vagy több válasszal.</summary>
public partial class MessagePanel : Control
{
    private Label _titleLabel;
    private Label _textLabel;
    private HBoxContainer _answerRow;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("%TitleLabel");
        _textLabel = GetNode<Label>("%TextLabel");
        _answerRow = GetNode<HBoxContainer>("%AnswerRow");
    }

    /// <summary>Megvárja a választ, és visszaadja a sorszámát.</summary>
    public async Task<int> Ask(string title, string text, params string[] answers)
    {
        _titleLabel.Text = title;
        _textLabel.Text = text;
        TaskCompletionSource<int> choice = new();

        for (int i = 0; i < answers.Length; i++)
        {
            int index = i;
            Button button = new() { Text = answers[i] };
            button.Pressed += () => choice.TrySetResult(index);
            _answerRow.AddChild(button);
        }

        Show();
        int answer = await choice.Task;
        Hide();

        foreach (Node button in _answerRow.GetChildren())
        {
            button.QueueFree();
        }

        return answer;
    }
}
