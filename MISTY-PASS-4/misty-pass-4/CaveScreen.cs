using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>A barlang képernyője: lépked a játékossal, és megmutatja, mit lát a hős.</summary>
public partial class CaveScreen : Control
{
    [Export] private Battle _battle;
    [Export] private PackedScene _tokenScene;

    private const int LogLines = 8;
    private const int GroundVariants = 3;
    private const int FaceVariants = 2;
    private const float PlainGround = 0.8f;

    private static readonly Dictionary<string, Vector2I> StepDirections = new()
    {
        ["move_up"] = Vector2I.Up,
        ["move_right"] = Vector2I.Right,
        ["move_down"] = Vector2I.Down,
        ["move_left"] = Vector2I.Left
    };

    private readonly Dictionary<Creature, Token> _creatures = [];
    private readonly List<string> _log = [];

    private Control _view;
    private ColorRect _rock;
    private Node2D _world;
    private TileMapLayer _ground;
    private Node2D _tokens;
    private Mist _mist;
    private Label _titleLabel;
    private Label _statsLabel;
    private Label _logLabel;
    private HealthBar _heroBar;
    private AudioStreamPlayer _stepSound;
    private AudioStreamPlayer _wakeSound;
    private AudioStreamPlayer _chestSound;
    private AudioStreamPlayer _springSound;

    private Expedition _expedition;
    private Token _hero;
    private Token _chest;
    private Token _spring;
    private int _seed;

    public override void _Ready()
    {
        _view = GetNode<Control>("%View");
        _rock = GetNode<ColorRect>("%Rock");
        _world = GetNode<Node2D>("%World");
        _ground = GetNode<TileMapLayer>("%Ground");
        _tokens = GetNode<Node2D>("%Tokens");
        _mist = GetNode<Mist>("%Mist");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _statsLabel = GetNode<Label>("%StatsLabel");
        _logLabel = GetNode<Label>("%LogLabel");
        _heroBar = GetNode<HealthBar>("%HeroBar");
        _stepSound = GetNode<AudioStreamPlayer>("StepSound");
        _wakeSound = GetNode<AudioStreamPlayer>("WakeSound");
        _chestSound = GetNode<AudioStreamPlayer>("ChestSound");
        _springSound = GetNode<AudioStreamPlayer>("SpringSound");
        Hide();
    }

    public override void _Process(double delta)
    {
        if (_hero is not null)
        {
            _world.Position = (_view.Size / 2 - _hero.Position).Round();
        }
    }

    /// <summary>Lejátszik egy teljes barlangjárást. Igazat ad, ha a hős kijutott.</summary>
    public async Task<bool> Explore(CavePlan plan, Hero hero)
    {
        _seed = GD.RandRange(1, 99999);
        _expedition = new Expedition(new Mole(_seed).Dig(plan), plan, hero);
        _expedition.WokeUp += WakeCreature;
        _expedition.FellAsleep += creature => WriteLine($"{creature.Kind.Name}: visszaaludt.");
        _expedition.ChestOpened += OpenChest;
        _expedition.Rested += UseSpring;

        DrawGround(plan);
        PlaceTokens(hero.ClassName);
        _mist.Cover(_expedition.Cave, new Color(plan.Mist), _ground.TileSet.TileSize.X);
        _heroBar.SetUp(_expedition.Fighter);
        _titleLabel.Text = plan.Name;
        _log.Clear();
        WriteLine("Leértél. Nyilakkal vagy WASD-vel lépkedhetsz.");
        ShowStats();
        ShowSight();
        Show();

        bool hasReachedExit = await Walk();
        Hide();
        return hasReachedExit;
    }

    private async Task<bool> Walk()
    {
        while (!_expedition.IsAtExit)
        {
            Vector2I direction = await ReadDirection();

            if (!_expedition.TryStep(direction))
            {
                await Wait(Token.StepTime);
                continue;
            }

            _stepSound.PitchScale = (float)GD.RandRange(0.9, 1.1);
            _stepSound.Play();
            ShowSight();
            await Wait(Token.StepTime);

            if (_expedition.Opponent is Creature opponent && !await Fight(opponent))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Megvárja, amíg a játékos lenyomja valamelyik irányt.</summary>
    private async Task<Vector2I> ReadDirection()
    {
        while (true)
        {
            foreach (KeyValuePair<string, Vector2I> entry in StepDirections)
            {
                if (Input.IsActionPressed(entry.Key))
                {
                    return entry.Value;
                }
            }

            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }

    private async Task<bool> Fight(Creature creature)
    {
        Enemy enemy = creature.Kind;
        Texture2D picture = GD.Load<Texture2D>($"res://images/{enemy.Image}.svg");

        // A Z Index miatt a barlang a csata elé kerülne.
        Hide();
        bool hasWon = await _battle.Fight(_expedition.Fighter, new Combatant(enemy.Name, enemy.Sheet), picture);
        Show();

        if (hasWon)
        {
            _expedition.SendAway();
            _creatures[creature].QueueFree();
            _creatures.Remove(creature);
            _heroBar.ShowHitPoints(_expedition.Fighter);
            WriteLine($"{enemy.Name}: odébbállt.");
        }

        return hasWon;
    }

    /// <summary>Kirakja a barlangot csempékből. Szikla csak ott kell, ahol látszik a fala: a kivájt mezők fölött.</summary>
    private void DrawGround(CavePlan plan)
    {
        _rock.Color = new Color(plan.Rock);
        _ground.Clear();

        foreach (Vector2I cell in _expedition.Cave.Ground)
        {
            int variant = GD.Randf() < PlainGround ? 0 : GD.RandRange(1, GroundVariants - 1);
            _ground.SetCell(cell, 0, new Vector2I(variant, plan.Tiles));

            if (!_expedition.Cave.IsGround(cell + Vector2I.Up))
            {
                int face = GroundVariants + GD.RandRange(0, FaceVariants - 1);
                _ground.SetCell(cell + Vector2I.Up, 0, new Vector2I(face, plan.Tiles));
            }
        }
    }

    private void PlaceTokens(string heroClass)
    {
        foreach (Node oldToken in _tokens.GetChildren())
        {
            oldToken.QueueFree();
        }

        Cave cave = _expedition.Cave;
        AddToken("rope", cave.Start);
        AddToken("exit", cave.Exit);
        _chest = AddToken("chest", cave.Chest);
        _spring = AddToken("spring", cave.Spring);
        _creatures.Clear();

        foreach (Creature creature in _expedition.Creatures)
        {
            _creatures[creature] = AddToken(creature.Kind.Image, creature.Cell);
        }

        _hero = AddToken(heroClass, cave.Start);
    }

    private Token AddToken(string picture, Vector2I cell)
    {
        Token token = _tokenScene.Instantiate<Token>();
        _tokens.AddChild(token);
        token.Picture = LoadToken(picture);
        token.Position = _ground.MapToLocal(cell);
        return token;
    }

    private static Texture2D LoadToken(string name)
    {
        return GD.Load<Texture2D>($"res://images/tokens/{name}.svg");
    }

    /// <summary>Odateszi, ami elmozdult, és elhúzza a ködöt onnan, ahová a hős ellát.</summary>
    private void ShowSight()
    {
        _hero.WalkTo(_ground.MapToLocal(_expedition.Position));

        foreach ((Creature creature, Token token) in _creatures)
        {
            token.WalkTo(_ground.MapToLocal(creature.Cell));
            token.IsSleeping = !creature.IsAwake;
            token.Visible = _expedition.Visible.Contains(creature.Cell);
        }

        _mist.Follow(_expedition);
    }

    private void WakeCreature(Creature creature)
    {
        _wakeSound.Play();
        WriteLine($"{creature.Kind.Name}: felébredt.");
    }

    private void OpenChest(string loot)
    {
        _chestSound.Play();
        _chest.Picture = LoadToken("chest-open");
        _heroBar.SetUp(_expedition.Fighter);
        ShowStats();
        WriteLine(loot is null ? "A láda üres. Mindened megvan." : $"A ládában: {Item.Describe(loot)}.");
    }

    /// <summary>A láda után újra ki kell írni, mert a tárgyak ezeket a számokat is megváltoztatják.</summary>
    private void ShowStats()
    {
        _statsLabel.Text = $"{_seed}. barlang\nEllátsz: {_expedition.Sight} mezőre\n"
            + $"Hallanak: {_expedition.Noise} lépésről";
    }

    private void UseSpring()
    {
        _springSound.Play();
        _spring.Picture = LoadToken("spring-dry");
        _heroBar.ShowHitPoints(_expedition.Fighter);
        WriteLine("Meleg víz. Kipihented magad.");
    }

    private void WriteLine(string text)
    {
        _log.Add(text);
        _logLabel.Text = string.Join("\n", _log.TakeLast(LogLines));
    }

    private async Task Wait(double seconds)
    {
        await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
    }
}
