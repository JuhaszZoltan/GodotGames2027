using System.Collections.Generic;
using Godot;

/// <summary>A pult: ki áll ott, mit mond, és mennyi zokni hiányzik még a kosarából.</summary>
public partial class Counter : Control
{
    [Signal] public delegate void NextPressedEventHandler();

    [Export] private PackedScene _orderRowScene;

    private readonly Dictionary<string, OrderRow> _orderRows = [];
    private TextureRect _picture;
    private Label _nameLabel;
    private Label _speechLabel;
    private VBoxContainer _orderList;
    private Button _nextButton;

    public override void _Ready()
    {
        _picture = GetNode<TextureRect>("%Picture");
        _nameLabel = GetNode<Label>("%NameLabel");
        _speechLabel = GetNode<Label>("%SpeechLabel");
        _orderList = GetNode<VBoxContainer>("%OrderList");
        _nextButton = GetNode<Button>("%NextButton");
        _nextButton.Pressed += () => EmitSignal(SignalName.NextPressed);
    }

    /// <summary>Megmutatja, ki áll a pultnál, és mit mond. Ha nincs gombfelirat, a gomb eltűnik.</summary>
    public void ShowCustomer(string image, string name, string speech, string buttonText = null)
    {
        _picture.Texture = GD.Load<Texture2D>($"res://images/{image}.svg");
        _nameLabel.Text = name;
        _speechLabel.Text = speech;
        _nextButton.Text = buttonText;
        _nextButton.Visible = buttonText is not null;
    }

    /// <summary>Új cédula: mintánként egy sor.</summary>
    public void AddOrderRows(IEnumerable<string> patterns)
    {
        foreach (OrderRow row in _orderRows.Values)
        {
            row.QueueFree();
        }

        _orderRows.Clear();

        foreach (string pattern in patterns)
        {
            OrderRow row = _orderRowScene.Instantiate<OrderRow>();
            row.SetUp(pattern);
            _orderList.AddChild(row);
            _orderRows[pattern] = row;
        }
    }

    public void ShowMissing(IReadOnlyDictionary<string, int> missing)
    {
        foreach ((string pattern, int count) in missing)
        {
            _orderRows[pattern].ShowMissing(count);
        }
    }
}
