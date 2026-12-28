using System.Collections.Generic;
using Godot;

public enum CandleStat { Wax, Speed, Reach }

/// <summary>A gyertya: magától is fogy, rágják is, a viaszcseppektől viszont visszanő.</summary>
public partial class Candle : CharacterBody2D
{
    [Signal] public delegate void BurnedDownEventHandler();
    [Signal] public delegate void DropCollectedEventHandler();

    [Export] private float _speed = 170f;
    [Export] private float _maxWax = 100f;
    [Export] private float _burnRate = 0.6f;

    private const float ShortestHeight = 24f;
    private const float HeightPerWax = 0.4f;

    private readonly Dictionary<PackedScene, Weapon> _weapons = [];

    private Sprite2D _waxSprite;
    private Node2D _top;
    private AnimatedSprite2D _flame;
    private PointLight2D _light;
    private Area2D _hurtArea;
    private Area2D _pickupArea;
    private Node2D _weaponPlace;
    private AudioStreamPlayer _hurtSound;
    private AudioStreamPlayer _dropSound;

    private float _wax;
    private double _time;

    public override void _Ready()
    {
        _waxSprite = GetNode<Sprite2D>("Wax");
        _top = GetNode<Node2D>("Top");
        _flame = GetNode<AnimatedSprite2D>("Top/Flame");
        _light = GetNode<PointLight2D>("Top/Light");
        _hurtArea = GetNode<Area2D>("HurtArea");
        _pickupArea = GetNode<Area2D>("PickupArea");
        _weaponPlace = GetNode<Node2D>("Weapons");
        _hurtSound = GetNode<AudioStreamPlayer>("HurtSound");
        _dropSound = GetNode<AudioStreamPlayer>("DropSound");

        _pickupArea.AreaEntered += OnPickupAreaEntered;
        ChangeWax(_maxWax);
    }

    public override void _Process(double delta)
    {
        _time += delta;
        _light.Energy = 1.4f + 0.1f * Mathf.Sin((float)_time * 9) + 0.06f * Mathf.Sin((float)_time * 23);
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down") * _speed;
        MoveAndSlide();

        float bites = GetBites();
        ChangeWax(-(_burnRate + bites) * (float)delta);
        Modulate = bites > 0 ? Colors.Salmon : Colors.White;

        if (bites > 0 && !_hurtSound.Playing)
        {
            _hurtSound.Play();
        }

        if (_wax <= 0)
        {
            GoOut();
        }
    }

    public void Collect()
    {
        ChangeWax(1);
        _dropSound.Play();
        EmitSignal(SignalName.DropCollected);
    }

    /// <summary>Új fegyver, vagy a meglévő eggyel magasabb szintje.</summary>
    public void LevelUpWeapon(PackedScene scene)
    {
        if (!_weapons.TryGetValue(scene, out Weapon weapon))
        {
            weapon = scene.Instantiate<Weapon>();
            _weapons[scene] = weapon;
            _weaponPlace.AddChild(weapon);
        }

        weapon.LevelUp();
    }

    public void Improve(CandleStat stat, float amount)
    {
        switch (stat)
        {
            case CandleStat.Wax:
                _maxWax += amount;
                ChangeWax(_maxWax / 2);
                break;
            case CandleStat.Speed:
                _speed += amount;
                break;
            case CandleStat.Reach:
                _pickupArea.Scale += Vector2.One * amount;
                break;
        }
    }

    /// <summary>Megvirradt: megáll, és a fényére már nincs szükség.</summary>
    public void Rest()
    {
        SetPhysicsProcess(false);
        SetProcess(false);
        Modulate = Colors.White;
        CreateTween().TweenProperty(_light, "energy", 0f, 3);
    }

    private float GetBites()
    {
        float bites = 0;

        foreach (Node2D body in _hurtArea.GetOverlappingBodies())
        {
            if (body is Enemy enemy)
            {
                bites += enemy.Kind.Damage;
            }
        }

        return bites;
    }

    private void ChangeWax(float amount)
    {
        _wax = Mathf.Clamp(_wax + amount, 0, _maxWax);

        float height = ShortestHeight + _wax * HeightPerWax;
        _waxSprite.Scale = new Vector2(1, height / _waxSprite.Texture.GetHeight());
        _top.Position = new Vector2(0, -height);
        _light.TextureScale = Mathf.Lerp(0.7f, 1.2f, _wax / _maxWax);
    }

    private void GoOut()
    {
        _flame.Hide();
        _light.Enabled = false;
        _weaponPlace.Hide();
        ProcessMode = ProcessModeEnum.Disabled;
        EmitSignal(SignalName.BurnedDown);
    }

    private void OnPickupAreaEntered(Area2D area)
    {
        if (area is WaxDrop drop)
        {
            drop.FlyTo(this);
        }
    }
}
