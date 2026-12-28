using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>Az éjszaka menete, elejétől a végéig, abban a sorrendben, ahogy történik.</summary>
public partial class Game : Control
{
    private const string AdText = "Könnyű munka, csendes környezet.\nA lakók nyugodtak.*\n\n* Többnyire.";

    private const string RulesText = "Egy lapot úgy játszol ki, hogy felfelé húzod. Olajba kerül, és egy körre három csepp jut.\n"
        + "Az ellenfél feje fölött látod, mire készül. A takaró felfogja, amit rád ijeszt.\n"
        + "Ha elálmosodik, nyertél. Ha elfogy a bátorságod, hazaszaladsz.";

    /// <summary>Ugyanabból a magból mindig ugyanaz az éjszaka lesz. Nullánál mindig más.</summary>
    [Export] private int _seed;

    private MapScreen _mapScreen;
    private BattleScreen _battleScreen;
    private CardChoice _cardChoice;
    private MessagePanel _messagePanel;
    private CanvasItem _dawn;
    private AudioStreamPlayer _bellSound;
    private AudioStreamPlayer _morningSound;
    private Night _night;

    public override async void _Ready()
    {
        _mapScreen = GetNode<MapScreen>("MapScreen");
        _battleScreen = GetNode<BattleScreen>("BattleScreen");
        _cardChoice = GetNode<CardChoice>("CardChoice");
        _messagePanel = GetNode<MessagePanel>("MessagePanel");
        _dawn = GetNode<CanvasItem>("Dawn");
        _bellSound = GetNode<AudioStreamPlayer>("BellSound");
        _morningSound = GetNode<AudioStreamPlayer>("MorningSound");
        _mapScreen.DeckPressed += OnMapDeckPressed;

        CardKind.Load();
        EnemyKind.Load();

        await _messagePanel.Ask("Éjszakai temetőőrt keresünk", AdText, "Jelentkezem");
        await _messagePanel.Ask("A műszak rendje", RulesText, "Értem");

        while (true)
        {
            await PlayNight();
        }
    }

    private async Task PlayNight()
    {
        int seed = _seed == 0 ? Random.Shared.Next() : _seed;
        GD.Print($"Az éjszaka magja: {seed}");
        _night = new Night(new Random(seed));
        _dawn.Hide();

        while (_night.NextPlaces.Any())
        {
            _night.GoTo(await _mapScreen.Choose(_night));
            _bellSound.Play();

            if (_night.Place.Kind == PlaceKind.Bench)
            {
                await Rest();
            }
            else if (!await Fight())
            {
                return;
            }
        }

        _dawn.Show();
        _morningSound.Play();
        await _messagePanel.Ask("Hajnalodik", "Csend van. Reggel megkérdezik, történt-e valami. „Semmi különös”, mondod.", "Holnap is jövök");
    }

    /// <summary>Igaz, ha az őr maradt talpon.</summary>
    private async Task<bool> Fight()
    {
        Battle battle = _night.StartBattle();
        await _battleScreen.Play(battle);
        _night.EndBattle(battle);
        string enemyName = battle.EnemyKind.Name;

        if (_night.Courage == 0)
        {
            string text = $"{enemyName} volt az utolsó csepp, {_night.Place.Hour} órakor. A hirdetés holnap megint megjelenik.";
            await _messagePanel.Ask("Hazaszaladtál", text, "Jelentkezem");
            return false;
        }

        if (_night.Place.Kind != PlaceKind.Crypt)
        {
            Card[] reward = [.. _night.GetReward().Select(kind => new Card(kind))];
            Card card = await _cardChoice.Choose($"{enemyName} elaludt. Mit tanultál tőle?", reward, "Semmit");

            if (card is not null)
            {
                _night.Cards.Add(card);
            }
        }

        return true;
    }

    private async Task Rest()
    {
        string text = "Valaki itt felejtett egy termosz teát. Még meleg.\nVagy rendet tehetsz a lapjaid között, és eggyel kevesebbet cipelsz tovább.";
        int answer = await _messagePanel.Ask("Pad", text, $"Megiszom (+{Night.TeaCourage})", "Kidobok egy lapot");

        if (answer == 0)
        {
            _night.DrinkTea();
            return;
        }

        Card card = await _cardChoice.Choose("Melyik lap nem kell többé?", _night.Cards, "Mind kell");
        _night.Cards.Remove(card);
    }

    private async void OnMapDeckPressed()
    {
        await _cardChoice.Choose("A paklid", _night.Cards, "Vissza");
    }
}
