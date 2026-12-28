using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>A temető térképe: balról jobbra telnek az órák.</summary>
public partial class MapScreen : Control
{
    private const float FirstX = 150;
    private const float HourWidth = 130;
    private const float MiddleY = 320;
    private const float RowHeight = 130;
    private const float HourLabelY = 590;
    private const double WalkTime = 0.6;

    [Export] private Color _pathColor;
    [Export] private Color _walkedColor;

    private Control _places;
    private TextureRect _guard;
    private Badge _courage;
    private Button _deckButton;
    private Night _night;

    public event Action DeckPressed;

    public override void _Ready()
    {
        _places = GetNode<Control>("Places");
        _guard = GetNode<TextureRect>("Guard");
        _courage = GetNode<Badge>("Courage");
        _deckButton = GetNode<Button>("DeckButton");
        _deckButton.Pressed += () => DeckPressed?.Invoke();
    }

    /// <summary>Az utak a pontok alá kerülnek, mert a szülő rajza mindig a gyerekei mögött van.</summary>
    public override void _Draw()
    {
        if (_night is null)
        {
            return;
        }

        foreach (Place place in _night.Places)
        {
            foreach (Place next in _night.Places.Where(next => place.Next.Contains(next.Id)))
            {
                bool isWalked = _night.Path.Contains(place) && _night.Path.Contains(next);
                DrawDashedLine(GetPoint(place), GetPoint(next), isWalked ? _walkedColor : _pathColor, isWalked ? 6 : 3, 10);
            }
        }

        foreach (IGrouping<int, Place> hour in _night.Places.GroupBy(place => place.Hour))
        {
            Vector2 position = new(GetPoint(hour.First()).X - HourWidth / 2, HourLabelY);
            DrawString(GetThemeDefaultFont(), position, $"{hour.Key}:00", HorizontalAlignment.Center, HourWidth, 22, _pathColor);
        }
    }

    /// <summary>Megvárja, amíg rákattintasz egy elérhető pontra, és odasétál az őrrel.</summary>
    public async Task<Place> Choose(Night night)
    {
        _night = night;
        QueueRedraw();
        TaskCompletionSource<Place> choice = new();

        foreach (Place place in night.Places)
        {
            AddButton(place).Pressed += () => choice.TrySetResult(place);
        }

        _guard.Position = GetGuardPosition(night.Place);
        _deckButton.Disabled = false;
        _courage.Show("courage", $"{night.Courage} / {Night.MaxCourage}", "A bátorságod. Csatáról csatára megmarad.");
        _deckButton.Text = $"A paklid: {night.Cards.Count} lap";
        Show();
        Place chosenPlace = await choice.Task;
        _deckButton.Disabled = true;

        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(_guard, "position", GetGuardPosition(chosenPlace), WalkTime);
        await ToSignal(tween, Tween.SignalName.Finished);
        Hide();

        foreach (Node button in _places.GetChildren())
        {
            button.QueueFree();
        }

        return chosenPlace;
    }

    private TextureButton AddButton(Place place)
    {
        bool isReachable = _night.NextPlaces.Contains(place);

        Texture2D picture = GD.Load<Texture2D>($"res://images/place-{place.Kind}.svg".ToLowerInvariant());

        TextureButton button = new()
        {
            TextureNormal = picture,
            Position = GetPoint(place) - picture.GetSize() / 2,
            Disabled = !isReachable,
            Modulate = isReachable ? Colors.White : Colors.DimGray,
            TooltipText = GetHint(place.Kind)
        };

        _places.AddChild(button);
        return button;
    }

    private Vector2 GetPoint(Place place)
    {
        int[] hours = [.. _night.Places.Select(other => other.Hour).Distinct()];
        Place[] sameHour = [.. _night.Places.Where(other => other.Hour == place.Hour)];
        float column = Array.IndexOf(hours, place.Hour);
        float row = Array.IndexOf(sameHour, place) - (sameHour.Length - 1) / 2f;
        return new Vector2(FirstX + column * HourWidth, MiddleY + row * RowHeight);
    }

    private Vector2 GetGuardPosition(Place place)
    {
        Vector2 point = place is null ? new Vector2(50, MiddleY) : GetPoint(place);
        return point - new Vector2(_guard.Size.X / 2, _guard.Size.Y);
    }

    private static string GetHint(PlaceKind kind)
    {
        return kind switch
        {
            PlaceKind.Grave => "Sír. Valaki motoszkál.",
            PlaceKind.Monument => "Díszes síremlék. Nehezebb ellenfél, ritkább lap.",
            PlaceKind.Bench => "Pad. Tea, vagy eggyel kevesebb lap.",
            _ => "A kripta."
        };
    }
}
