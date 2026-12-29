# 8. Túlélő aréna: Csonkig égve

A padláson kialudt a villany. Te vagy az utolsó gyertya. A sötétben szempárok gyúlnak ki, először kettő, aztán húsz, aztán száz, és mind a fényedhez tart. Este tíz van. Hajnali hatig kell kibírnod.

![A padlás hajnali fél hat után](img/game.png)

Az ilyen játékokat **survivors-like** néven szokták emlegetni, a 2022-es Vampire Survivors után. Egyetlen dolgod van: menni. A fegyverek maguktól lőnek, te csak azt döntöd el, merre van a kevésbé rossz irány. Cserébe egyszerre százötven ellenfél lehet a pályán, te pedig félpercenként választhatsz valami újat ellenük.

Ez a fejezet három dologról szól. Hogyan lesz a sötétség és a fény a játék része? Hogyan lehet egy játékot megállítani úgy, hogy a menü közben működjön? És hogyan írunk hat fejlesztést két osztállyal?

**C#-elemek, amelyek előkerülnek:**

- [absztrakt osztályok](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/abstract), [`virtual`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/virtual) és [`override`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/override)
- [`protected`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/protected)
- [`Dictionary`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/collections): `TryGetValue`, `GetValueOrDefault`
- [LINQ: `Where`, `OrderBy`, `Take`, `Cast`](https://learn.microsoft.com/dotnet/csharp/linq/get-started/introduction-to-linq-queries)
- [`switch` utasítás és kifejezés, `when` feltétellel](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/switch-expression)
- [lambda kifejezések](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **`CanvasModulate`** | Az egész képet beszínezi. Sötétkékkel ebből lesz az éjszaka. |
| **`PointLight2D`** | Lámpa: egy képet vetít a környezetére, és ott világosabb lesz. |
| **unshaded** (árnyalatlan) | Anyagbeállítás: erre a képre sem a sötét, sem a fény nem hat. |
| **`Camera2D`** | Megmondja, a világ melyik része látszik. Itt a gyertyával együtt mozog. |
| **`GetTree().Paused`** | Az egész játék megállítása egy sorral. |
| **Process Mode** | Node-onként megmondja, mi működjön szünetben. |
| **Top Level** | A node a fában gyerek marad, de nem mozog a szülőjével. |
| **inherited scene** (örökölt scene) | Scene, amely egy másikból indul ki, és csak a különbségeket tárolja. |

## 8.1. A terv

- A nyilakkal vagy a **WASD** gombokkal mész. A fegyver magától lő.
- A gyertya magassága az életed. Magától is fogy, az ellenfelek pedig rágják.
- A megégetett ellenfelek viaszcseppet hagynak. Attól visszanősz egy kicsit, és telik a sáv a képernyő tetején.
- Ha a sáv megtelt, három kártyából választasz egyet: új fegyver, erősebb fegyver vagy jobb gyertya.
- A játékban egy óra fél percig tart. Minden óraütéskor raj indul, és egyre sűrűbben jönnek.
- Hajnali négykor megérkezik a halálfejes lepke. Hatkor megvirrad, ha megéred.

![Ki kivel beszél?](img/roles.svg)

Az irány ugyanaz, mint az előző játékokban: lefelé hívunk, felfelé jelzünk. Az `Enemy` nem tud a pontszámról, a `Weapon` nem tud a kártyákról. Mindkettő csak a saját dolgát végzi, a `Game` rakja össze az egészet.

## 8.2. Új projekt és beállítások

1. **Project Name:** `LastCandle`, **Renderer:** **Compatibility**.
2. A [mintaprojektből](last-candle) másold át az `images`, a `fonts` és a `sounds` mappát, meg az [`attic_theme.tres`](last-candle/attic_theme.tres) fájlt.
3. **Project Settings > Display > Window**: a **Stretch > Mode** legyen **canvas_items**, a **Stretch > Aspect** **expand**.
4. **Project Settings > GUI > Theme**: a **Custom** mezőbe húzd be az `attic_theme.tres` fájlt. Alul megjelenik a **Save & Restart** gomb, kattints rá: a szerkesztő csak újraindítás után mér az új betűvel.
5. **Project Settings > Layer Names > 2D Physics**: az első három réteg neve `candle`, `enemies`, `drops`.
6. Az **Input Map** fülön hat művelet: `move_left`, `move_right`, `move_up`, `move_down` (nyilak és **WASD**), `start` (**Enter**), `pause` (**Escape**).
7. Új scene, a gyökere **2D Scene**, a neve `Game`. Mentsd el: `game.tscn`.
8. Alá egy `Parallax2D`, a neve `Floor`. A **Repeat Size** `512` és `512`, a **Repeat Times** `5`, a **Ordering > Z Index** `-2`.
9. A `Floor` alá egy `Sprite2D`, a **Texture** a `floor.svg`, a **Centered** kikapcsolva.

A Flappyban a `Parallax2D` lassabban mozgott, mint a többi, attól lett mélysége a képnek. Itt csak az ismétlés kell belőle: egyetlen 512 képpontos rajzból végtelen padlás lesz, akármerre mész.

## 8.3. Fény a sötétben

### A gyertya

Új scene, a gyökere `CharacterBody2D`, a neve `Candle`. Mentsd el: `candle.tscn`. A **Motion Mode** legyen **Floating**: felülről nézzük a padlót, itt nincs talaj és nincs esés. A **Collision > Layer** 1, a **Mask** üres.

Alá sorban:

| Node | Név | Beállítás |
|---|---|---|
| `Sprite2D` | `Holder` | **Texture:** `holder.svg`, **Position** `3` és `-2` |
| `Sprite2D` | `Wax` | **Texture:** `wax.svg`, **Offset > Offset** `0` és `-28` |
| `Node2D` | `Top` | **Position** `0` és `-56` |
| `CollisionShape2D` | | **CircleShape2D**, **Radius** `14`, **Position** `0` és `-8` |
| `Camera2D` | | **Position** `0` és `-24`, a **Position Smoothing** rész bekapcsolva: a jelölőnégyzet a rész fejlécében van, a jobb szélen |

A `Top` alá:

| Node | Név | Beállítás |
|---|---|---|
| `Sprite2D` | `Face` | **Texture:** `face.svg`, **Position** `0` és `12` |
| `AnimatedSprite2D` | `Flame` | három kép: `flame-1.svg`, `flame-2.svg`, `flame-3.svg`, `9` FPS, **Autoplay on Load**; **Position** `0` és `-24` |
| `PointLight2D` | `Light` | **Position** `0` és `-20`, **Color** `ffcc85`, **Energy** `1.4` |

A `Wax` képét az **Offset** tolja feljebb, nem a **Position**. Így a node a gyertya *alján* áll. Ha átméretezzük, az alja a helyén marad, és felfelé nő vagy fogy. A `Top` az, ami a tetején ül: láng, fény, arc. Ezt a kód mozgatja majd le-föl.

![A candle.tscn, készen](img/candle.png)

A képen már a későbbi pontok node-jai is ott vannak.

### A fény képe

A `PointLight2D` egy képet vetít ki. Ahol a kép fehér, ott erős a fény, ahol fekete, ott nincs. Ezt a képet nem kell megrajzolni:

1. A `Light` **Texture** mezőjében **New GradientTexture2D**, és kattints rá.
2. A **Width** és a **Height** `768`. Ekkora lesz a fénykör.
3. A **Fill** részben a **Fill** legyen **Radial**, a **From** `0.5` és `0.5`, a **To** `1` és `0.5`: középről indul, és a széléig ér.
4. A **Gradient** színei: a bal szélső pont fehér, a jobb szélső fekete. Közéjük, `0.35`-höz egy szürke: `737373`.

![A fény képe](img/light-texture.png)

A szürke pont miatt középen hirtelen, kijjebb lassan halványul. Ilyen egy valódi gyertya fénye is.

### A sötétség

A `game.tscn` scene-ben a `Floor` alá (testvérnek) egy `CanvasModulate`, a neve `Darkness`, a **Color** `1a172e`. Utána illeszd be a `candle.tscn` scene-t.

A lángot most ez is elsötétíti. A `Flame` **Material** mezőjében legyen **New CanvasItemMaterial**, és abban a **Light Mode** **Unshaded**.

![Négy lépés a sötétig](img/light.png)

1. Fény nélkül minden egyforma.
2. A `CanvasModulate` minden színt beszoroz a magáéval. Majdnem fekete lesz a kép.
3. A `PointLight2D` a saját körében visszaadja a színeket, melegebben.
4. Az **Unshaded** képekre egyik sem hat. A láng és a szempárok a legsötétebb sarokban is izzanak. Ebből lesz a játék hangulata, és egyben ez a figyelmeztetés: ott jön valaki.

### A kód

A `Candle` scriptje ([`Candle.cs`](last-candle/Candle.cs)) négy darabban jön. Az első a mezők és a `_Ready`:

```csharp
using Godot;

/// <summary>A gyertya: magától is fogy, rágják is, a viaszcseppektől viszont visszanő.</summary>
public partial class Candle : CharacterBody2D
{
    [Export] private float _speed = 170f;
    [Export] private float _maxWax = 100f;
    [Export] private float _burnRate = 0.6f;

    private const float ShortestHeight = 24f;
    private const float HeightPerWax = 0.4f;

    private Sprite2D _waxSprite;
    private Node2D _top;
    private AnimatedSprite2D _flame;
    private PointLight2D _light;

    private float _wax;
    private double _time;

    public override void _Ready()
    {
        _waxSprite = GetNode<Sprite2D>("Wax");
        _top = GetNode<Node2D>("Top");
        _flame = GetNode<AnimatedSprite2D>("Top/Flame");
        _light = GetNode<PointLight2D>("Top/Light");

        ChangeWax(_maxWax);
    }
}
```

**A lobogás.** A láng fénye két szinuszhullám összege. Egy hullám gépies lenne, kettő már összevissza, mint az igazi.

```csharp
public override void _Process(double delta)
{
    _time += delta;
    _light.Energy = 1.4f + 0.1f * Mathf.Sin((float)_time * 9) + 0.06f * Mathf.Sin((float)_time * 23);
}
```

**A mozgás.** Menet közben fogy a viasz is, és ha nulla lesz, vége:

```csharp
public override void _PhysicsProcess(double delta)
{
    Velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down") * _speed;
    MoveAndSlide();

    ChangeWax(-_burnRate * (float)delta);

    if (_wax <= 0)
    {
        GoOut();
    }
}
```

**A viasz.** A `ChangeWax` az egyetlen hely, ahol változik, akár fogy, akár nő. Itt igazodik hozzá a kép is: a viasz magassága, a láng helye és a fénykör mérete. Nem kell külön életcsík, a gyertya maga az.

```csharp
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
    ProcessMode = ProcessModeEnum.Disabled;
}
```

- **A `Clamp`** gondoskodik róla, hogy se nulla alá, se a maximum fölé ne menjen.
- **A `ProcessModeEnum.Disabled`** kikapcsolja a node-ot, minden gyerekével együtt. A 8.7. pontban lesz még szó róla.

Futtasd, és sétálj egyet. Nagyjából két és háromnegyed perc múlva elfogy a viasz, és sötét lesz. Ha nem bírod kivárni, írj a **Burn Rate** mezőbe `10`-et.

## 8.4. Szemek a sötétben

### Egy ellenfélfajta adatlapja

A moly, a denevér és a pók ugyanazt csinálja: jön. A képük és a számaik mások. Ezért egy scene lesz belőlük, és fajtánként egy adatlap, ahogy az űrlényeknél is ([`EnemyKind.cs`](last-candle/EnemyKind.cs)):

```csharp
using Godot;

/// <summary>Egy ellenfélfajta adatlapja.</summary>
[GlobalClass]
public partial class EnemyKind : Resource
{
    [Export] public SpriteFrames Frames { get; private set; }
    [Export] public Texture2D Eyes { get; private set; }
    [Export] public float Speed { get; private set; } = 90f;
    [Export] public int Health { get; private set; } = 10;

    /// <summary>Ennyit rág le a gyertyából másodpercenként.</summary>
    [Export] public float Damage { get; private set; } = 5f;
}
```

Fordíts. Utána új mappa, `kinds`, abban jobb gomb, **Create New > Resource…**, `EnemyKind`, a neve [`moth.tres`](last-candle/kinds/moth.tres):

- **Frames:** **New SpriteFrames**, benne a `moth-1.svg` és a `moth-2.svg`, `8` FPS
- **Eyes:** `moth-eyes.svg`
- **Speed** `105`, **Health** `10`, **Damage** `10`

![A moly adatlapja, készen](img/moth-tres.png)

A **Drops** és a **First Hour** mező később kerül bele.

### Az ellenfél

1. Új scene, a gyökere `CharacterBody2D`, a neve `Enemy`. Mentsd el: `enemy.tscn`. **Motion Mode:** **Floating**.
2. Alá egy `AnimatedSprite2D`, a neve `Sprite`, üresen. Egy `Sprite2D`, a neve `Eyes`, szintén üresen. És egy `CollisionShape2D`: **CircleShape2D**, **Radius** `14`.
3. Az `Eyes` is kapjon **CanvasItemMaterial** anyagot, **Unshaded** módban.
4. **Collision:** a **Layer** 2 (`enemies`), a **Mask** szintén 2.
5. Az `Enemy` node kerüljön az `enemies` csoportba.
6. A scriptje ([`Enemy.cs`](last-candle/Enemy.cs)):

```csharp
using Godot;

/// <summary>Egy ellenfél: a fény felé tart, és ha eléri a gyertyát, rágja.</summary>
public partial class Enemy : CharacterBody2D
{
    private AnimatedSprite2D _sprite;

    public EnemyKind Kind { get; set; }
    public Node2D Target { get; set; }

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("Sprite");
        _sprite.SpriteFrames = Kind.Frames;
        _sprite.Play();
        GetNode<Sprite2D>("Eyes").Texture = Kind.Eyes;
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity = GlobalPosition.DirectionTo(Target.GlobalPosition) * Kind.Speed;
        MoveAndSlide();
    }
}
```

A 4. lépés miatt az ellenfelek egymásnak is akadályok. Enélkül pár másodperc alatt mind ugyanarra a pontra csúsznának, és százan is egynek látszanának. Így viszont tömeg lesz belőlük.

### Honnan jönnek?

A `game.tscn` scene-ben a `Candle` alá (testvérnek) egy `Node2D`, a neve `EnemySpawner`, alá egy `Timer`: **Wait Time** `0.8`, **Autostart** bekapcsolva. A scriptje ([`EnemySpawner.cs`](last-candle/EnemySpawner.cs)), egyelőre az időzítővel. Minden jelzésére jön valaki, hacsak nincsenek már túl sokan:

```csharp
using System.Linq;
using Godot;

/// <summary>A sötétből küldi az ellenfeleket, óráról órára sűrűbben.</summary>
public partial class EnemySpawner : Node2D
{
    [Export] private PackedScene _enemyScene;
    [Export] private EnemyKind[] _kinds = [];
    [Export] private Node2D _target;
    [Export] private int _maxEnemies = 150;

    private const float SpawnDistance = 720f;
    private const float LostDistance = 1000f;

    public override void _Ready()
    {
        GetNode<Timer>("Timer").Timeout += OnTimerTimeout;
    }

    private void OnTimerTimeout()
    {
        BringBackLostEnemies();

        if (GetTree().GetNodeCountInGroup("enemies") < _maxEnemies)
        {
            Spawn(GetRandomKind());
        }
    }
}
```

Ki jöjjön, és hová?

```csharp
private EnemyKind GetRandomKind()
{
    return _kinds[GD.RandRange(0, _kinds.Length - 1)];
}

private void Spawn(EnemyKind kind)
{
    Enemy enemy = _enemyScene.Instantiate<Enemy>();
    enemy.Kind = kind;
    enemy.Target = _target;
    enemy.Position = GetPositionInDarkness();
    AddChild(enemy);
}
```

És a két metódus, amelyik a sötétben dolgozik:

```csharp
/// <summary>Aki nagyon lemaradt, az máshol bukkan elő a sötétből.</summary>
private void BringBackLostEnemies()
{
    foreach (Enemy enemy in GetTree().GetNodesInGroup("enemies").Cast<Enemy>())
    {
        if (enemy.GlobalPosition.DistanceTo(_target.GlobalPosition) > LostDistance)
        {
            enemy.GlobalPosition = GetPositionInDarkness();
        }
    }
}

private Vector2 GetPositionInDarkness()
{
    return _target.GlobalPosition + Vector2.FromAngle(GD.Randf() * Mathf.Tau) * SpawnDistance;
}
```

Fordíts, és töltsd ki: **Enemy Scene** az `enemy.tscn`, a **Kinds** listába a `moth.tres`, a **Target** a `Candle` node.

- **A `GetPositionInDarkness`** véletlen irányba mutat, és arra lép 720 képpontot. A `Vector2.FromAngle` egy egység hosszú nyilat ad a megadott irányba. A `Tau` a teljes kör. Az ablak sarka 661 képpontra van a közepétől, tehát a képen kívül születnek. (Ha a játékos szélesre húzza az ablakot, a kép is szélesebb lesz. Ahhoz nagyobb szám kell.)
- **A `BringBackLostEnemies`** azért kell, mert te gyorsabb vagy a molynál. Aki messze lemaradt, az többé nem érne utol, de a helyet foglalná. Áttesszük máshová. A sötétben úgysem tűnik fel, hogy ő az.
- **A `_maxEnemies`** a gépedet védi. Százötven körül a játék már tele van, több nem lenne se szebb, se nehezebb, csak lassabb.

### A harapás

A `candle.tscn` scene-be egy `Area2D`, a neve `HurtArea`, a **Position** `0` és `-16`, a **Layer** üres, a **Mask** 2. Alá egy `CollisionShape2D`: **CircleShape2D**, **Radius** `24`. A `Candle.cs`:

```csharp
private Area2D _hurtArea;
```

```csharp
_hurtArea = GetNode<Area2D>("HurtArea");
```

```csharp
public override void _PhysicsProcess(double delta)
{
    Velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down") * _speed;
    MoveAndSlide();

    float bites = GetBites();
    ChangeWax(-(_burnRate + bites) * (float)delta);
    Modulate = bites > 0 ? Colors.Salmon : Colors.White;

    if (_wax <= 0)
    {
        GoOut();
    }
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
```

Eddig mindig a jelzés szólt: valaki *hozzáért* valakihez. Itt viszont az a kérdés, ki van ott *most is*, mert a rágás folyamatos. A `GetOverlappingBodies` minden lépésben megmondja, kik érnek hozzá. Ha öt moly lóg rajtad, ötször olyan gyorsan fogysz.

Futtasd. Még nem tudsz védekezni, csak menekülni.

## 8.5. Az első fegyver

### Mi közös a fegyverekben?

Három fegyver lesz: szikra, szentjánosbogár, forró viasz. Egészen másképp működnek, de egy dolog közös bennük: van szintjük, és szintlépéskor jobbak lesznek. Ezt írja le a [`Weapon.cs`](last-candle/Weapon.cs):

```csharp
using Godot;

/// <summary>Minden fegyver közös része: a szintje.</summary>
public abstract partial class Weapon : Node2D
{
    protected int Level { get; private set; }

    public void LevelUp()
    {
        Level++;
        OnLevelUp();
    }

    protected abstract void OnLevelUp();
}
```

Az `abstract` osztályból nem lehet példányt készíteni: „csak úgy fegyver” nincs, csak szikra van, meg bogár. Az `abstract` metódusnak nincs törzse. Ez egy kötelező házi feladat: aki fegyver akar lenni, annak meg kell írnia, mi történik szintlépéskor.

### A szikra

1. Új scene, a gyökere `Area2D`, a neve `Spark`. Mentsd el: `spark.tscn`.
2. Alá egy `Sprite2D` (`spark.svg`, **Unshaded** anyag), egy `CollisionShape2D` (**CircleShape2D**, **Radius** `8`) és egy `VisibleOnScreenNotifier2D`.
3. A **Layer** üres, a **Mask** 2.
4. **Visibility > Top Level:** bekapcsolva.
5. A scriptje ([`Spark.cs`](last-candle/Spark.cs)):

```csharp
using Godot;

/// <summary>Egy szikra: egyenesen repül, és az első ellenfelet égeti meg.</summary>
public partial class Spark : Area2D
{
    [Export] private float _speed = 460f;
    [Export] private int _damage = 10;

    public Vector2 Direction { get; set; }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Direction * _speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!IsQueuedForDeletion() && body is Enemy enemy)
        {
            enemy.Hurt(_damage);
            QueueFree();
        }
    }
}
```

**Mi az a Top Level?** A szikra a fegyver gyereke lesz, a fegyver a gyertyáé. Ha a gyertya elindul balra, vinné magával az összes gyerekét, a már kilőtt szikrákat is. A 6. fejezetben ezért kerültek a lövések a `Game` alá. A **Top Level** a másik megoldás: a szikra a fában gyerek marad, de a helye a világhoz igazodik, nem a szülőjéhez.

> Az `IsQueuedForDeletion` azért kell, mert a szikra egyszerre két ellenfélhez is hozzáérhet. A `QueueFree` csak a képkocka végén töröl, addig a második találat is megérkezne.

### Akit eltalál

A `Spark.cs` már szól az ellenfélnek, hogy megégett, csak ő ezt még nem érti. Az `Enemy.cs` kap egy mezőt, a `_Ready` metódusba egy sort, és egy új metódust:

```csharp
private int _health;
```

```csharp
_health = Kind.Health;
```

```csharp
public void Hurt(int damage)
{
    if (_health <= 0)
    {
        return;
    }

    _health -= damage;

    if (_health <= 0)
    {
        QueueFree();
        return;
    }

    _sprite.Modulate = Colors.OrangeRed;
    CreateTween().TweenProperty(_sprite, "modulate", Colors.White, 0.2);
}
```

### Aki dobja

1. Új scene, a gyökere `Node2D`, a neve `SparkThrower`. Mentsd el: `spark_thrower.tscn`.
2. Alá egy `Timer`, **Autostart** bekapcsolva.
3. A scriptje ([`SparkThrower.cs`](last-candle/SparkThrower.cs)) az időzítővel kezdődik:

```csharp
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Szikrát dob a legközelebbi ellenfélre. Szintenként gyorsabb, a 3. és az 5. szinten eggyel több szikrát dob.</summary>
public partial class SparkThrower : Weapon
{
    [Export] private PackedScene _sparkScene;
    [Export] private float _pause = 0.9f;
    [Export] private float _range = 380f;

    private Timer _timer;

    public override void _Ready()
    {
        _timer = GetNode<Timer>("Timer");
        _timer.Timeout += Throw;
    }

    protected override void OnLevelUp()
    {
        _timer.WaitTime = _pause * Mathf.Pow(0.85f, Level - 1);
    }
}
```

Szintenként egyre gyorsabb: a várakozás mindig az előző 85%-a, tehát `0.9`, `0.77`, `0.65` másodperc.

A dobás:

```csharp
private void Throw()
{
    List<Enemy> targets =
    [
        .. GetTree().GetNodesInGroup("enemies").Cast<Enemy>()
            .Where(enemy => GetDistance(enemy) < _range)
            .OrderBy(GetDistance)
            .Take((Level + 1) / 2)
    ];

    foreach (Enemy target in targets)
    {
        Spark spark = _sparkScene.Instantiate<Spark>();
        spark.Position = GlobalPosition;
        spark.Direction = GlobalPosition.DirectionTo(target.GlobalPosition);
        AddChild(spark);
    }
}

private float GetDistance(Enemy enemy)
{
    return GlobalPosition.DistanceTo(enemy.GlobalPosition);
}
```

4. Fordíts, és a **Spark Scene** legyen a `spark.tscn`.

A `Throw` egy mondatban: vedd az összes ellenfelet, tartsd meg, aki elég közel van, állítsd őket sorba távolság szerint, és vedd le az elejéről, amennyi kell. A LINQ-ban pont ez a négy sor áll. A `(Level + 1) / 2` egész osztás: az 1. és a 2. szinten egy, a 3. szinttől kettő, az 5.-en három.

### Kapja meg a gyertya

A `candle.tscn` scene-be egy `Node2D`, a neve `Weapons`, a **Position** `0` és `-24`. A `Candle.cs` elejére egy `using`, bele két mező, a `_Ready` metódusba egy sor, és jön egy metódus:

```csharp
using System.Collections.Generic;
```

```csharp
private readonly Dictionary<PackedScene, Weapon> _weapons = [];
private Node2D _weaponPlace;
```

```csharp
_weaponPlace = GetNode<Node2D>("Weapons");
```

```csharp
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
```

A szótár a scene-hez jegyzi meg a fegyvert. Ha ebből a scene-ből még nincs fegyverünk, létrejön. Ha már van, csak szintet lép. A metódus egyetlen fegyvert sem ismer név szerint, ezért a következő kettő miatt nem kell majd hozzányúlni.

Végül valakinek oda is kell adnia. Script a `Game` node-ra ([`Game.cs`](last-candle/Game.cs)):

```csharp
using Godot;

/// <summary>Az éjszaka menete: egyelőre csak odaadja az első fegyvert.</summary>
public partial class Game : Node2D
{
    [Export] private PackedScene _firstWeapon;

    public override void _Ready()
    {
        GetNode<Candle>("Candle").LevelUpWeapon(_firstWeapon);
    }
}
```

Fordíts, a **First Weapon** legyen a `spark_thrower.tscn`, és futtasd. A gyertya visszalő.

## 8.6. Viaszcseppek

### Ki szól kinek?

Az ellenfél a helyén hagy egy cseppet. Csakhogy ő közben eltűnik, a cseppnek viszont maradnia kell. Ezért csak jelez, és a `Game` teszi le. Az `EnemyKind.cs` új sorai:

```csharp
/// <summary>Ennyi viaszcsepp marad utána.</summary>
[Export] public int Drops { get; private set; } = 1;
```

Az `Enemy.cs` signalja, és a `Hurt`, amelyik kiadja:

```csharp
[Signal] public delegate void DiedEventHandler(int drops, Vector2 position);
```

```csharp
public void Hurt(int damage)
{
    if (_health <= 0)
    {
        return;
    }

    _health -= damage;

    if (_health <= 0)
    {
        EmitSignal(SignalName.Died, Kind.Drops, GlobalPosition);
        QueueFree();
        return;
    }

    _sprite.Modulate = Colors.OrangeRed;
    CreateTween().TweenProperty(_sprite, "modulate", Colors.White, 0.2);
}
```

A `Game` nem ismeri az ellenfeleket, mert azok menet közben születnek. Az `EnemySpawner` viszont mindegyiket ő hozza létre, ezért továbbadja:

```csharp
[Signal] public delegate void EnemyDiedEventHandler(int drops, Vector2 position);
```

```csharp
private void Spawn(EnemyKind kind)
{
    Enemy enemy = _enemyScene.Instantiate<Enemy>();
    enemy.Kind = kind;
    enemy.Target = _target;
    enemy.Position = GetPositionInDarkness();
    enemy.Died += (drops, position) => EmitSignal(SignalName.EnemyDied, drops, position);
    AddChild(enemy);
}
```

### A csepp

1. Új scene, a gyökere `Area2D`, a neve `WaxDrop`. Mentsd el: `wax_drop.tscn`.
2. Alá egy `Sprite2D` (`drop.svg`, **Unshaded** anyag) és egy `CollisionShape2D` (**CircleShape2D**, **Radius** `8`).
3. **Collision:** a **Layer** 3 (`drops`), a **Mask** üres.
4. A scriptje ([`WaxDrop.cs`](last-candle/WaxDrop.cs)):

```csharp
using Godot;

/// <summary>Viaszcsepp: a földön vár, és ha a gyertya elég közel ér, odarepül.</summary>
public partial class WaxDrop : Area2D
{
    [Export] private float _acceleration = 900f;

    private const float CollectDistance = 12f;

    private Candle _candle;
    private float _speed;

    public override void _PhysicsProcess(double delta)
    {
        if (_candle is null)
        {
            return;
        }

        _speed += _acceleration * (float)delta;
        GlobalPosition = GlobalPosition.MoveToward(_candle.GlobalPosition, _speed * (float)delta);

        if (GlobalPosition.DistanceTo(_candle.GlobalPosition) < CollectDistance)
        {
            _candle.Collect();
            QueueFree();
        }
    }

    public void FlyTo(Candle candle)
    {
        _candle = candle;
    }
}
```

A csepp nem figyel semmit, csak vár. Amíg a `_candle` üres, a `_PhysicsProcess` az első sorban kilép. Ha valaki szól neki, gyorsulva odarepül. A gyorsulástól olyan, mintha beszippantanád.

A gyertyának kell észrevennie. A `candle.tscn` scene-be még egy `Area2D`, a neve `PickupArea`, a **Position** `0` és `-10`, a **Layer** üres, a **Mask** 3. Alá egy `CollisionShape2D`: **CircleShape2D**, **Radius** `75`. A `Candle.cs`:

```csharp
[Signal] public delegate void DropCollectedEventHandler();
```

```csharp
private Area2D _pickupArea;
```

```csharp
_pickupArea = GetNode<Area2D>("PickupArea");
_pickupArea.AreaEntered += OnPickupAreaEntered;
```

```csharp
public void Collect()
{
    ChangeWax(1);
    EmitSignal(SignalName.DropCollected);
}

private void OnPickupAreaEntered(Area2D area)
{
    if (area is WaxDrop drop)
    {
        drop.FlyTo(this);
    }
}
```

### A sáv és a számláló

A `game.tscn` scene-ben:

1. A `Darkness` alá (testvérnek) egy `Node2D`, a neve `Drops`. A fában a `Candle` *fölött* legyen, így a cseppek a gyertya mögött látszanak.
2. A legvégére egy `CanvasLayer`, a neve `Hud`.
3. A `Hud` alá egy `ProgressBar`, a neve `DropBar`: anchor **Top Wide**, majd az **Anchor Offsets** részben **Left** `16`, **Top** `12`, **Right** `-16`, **Bottom** `28`. (Ez a rész akkor látszik, ha a **Layout > Anchors Preset** értéke **Custom**, ahogy a 7.5. pontban.) A **Max Value** `5`, a **Show Percentage** kikapcsolva.
4. A `Hud` alá egy `Label`, a neve `KillsLabel`, a **Text** `0`, jobbra igazítva: anchor **Top Right**, **Anchor Offsets > Left** `-140`, **Top** `40`, **Right** `-20`, **Bottom** `80`.
5. A `DropBar` és a `KillsLabel` kapjon egyedi nevet.

A `Game.cs` eddig csak a fegyvert adta oda. Most új mezőket kap, és két jelzésre is feliratkozik:

```csharp
using Godot;

/// <summary>Az éjszaka menete: óra, viaszcseppek, szintlépés, és a vége.</summary>
public partial class Game : Node2D
{
    [Export] private PackedScene _dropScene;
    [Export] private PackedScene _firstWeapon;

    private Candle _candle;
    private Node2D _drops;
    private Label _killsLabel;
    private ProgressBar _dropBar;

    private int _kills;

    public override void _Ready()
    {
        _candle = GetNode<Candle>("Candle");
        _drops = GetNode<Node2D>("Drops");
        _killsLabel = GetNode<Label>("%KillsLabel");
        _dropBar = GetNode<ProgressBar>("%DropBar");

        _candle.DropCollected += OnDropCollected;
        GetNode<EnemySpawner>("EnemySpawner").EnemyDied += OnEnemyDied;

        _candle.LevelUpWeapon(_firstWeapon);
    }
}
```

Aki meghal, az cseppet hagy maga után:

```csharp
private void OnEnemyDied(int drops, Vector2 position)
{
    _kills++;
    _killsLabel.Text = _kills.ToString();

    for (int i = 0; i < drops; i++)
    {
        WaxDrop drop = _dropScene.Instantiate<WaxDrop>();
        drop.Position = position + Vector2.FromAngle(GD.Randf() * Mathf.Tau) * 6 * i;
        _drops.CallDeferred(Node.MethodName.AddChild, drop);
    }
}
```

- **A `CallDeferred`** egy kérés: „majd, ha végeztél”. Az ellenfél akkor hal meg, amikor a szikra eltalálja, tehát épp az ütközések számolása közben. Ilyenkor a Godot nem engedi, hogy új `Area2D` kerüljön a fába. A `CallDeferred` a lépés végére teszi a hívást.
- **A pókból három csepp lesz majd.** A `6 * i` miatt az első a helyére esik, a többi egyre messzebb tőle, hogy ne takarják egymást.

Aki felveszi, annak telik a sáv, és minden megteléskor hosszabb lesz. Az első szinthez öt csepp kell, a másodikhoz hét, aztán kilenc.

```csharp
private void OnDropCollected()
{
    _dropBar.Value++;

    if (_dropBar.Value >= _dropBar.MaxValue)
    {
        _dropBar.Value = 0;
        _dropBar.MaxValue += 2;
    }
}
```

Fordíts, és a **Drop Scene** legyen a `wax_drop.tscn`.

Futtasd. A sáv telik, kiürül, és hosszabb lesz. Már csak a jutalom hiányzik.

## 8.7. Megáll az idő

### Egy sor, és minden áll

```text
GetTree().Paused = true;
```

Ettől leáll minden node `_Process` és `_PhysicsProcess` metódusa, a fizika, az időzítők, az animációk és a hangok. Az összes. Az is, amelyik majd újraindítaná a játékot.

Ezért van minden node-on egy **Process > Mode** beállítás:

![Mi működik szünetben?](img/paused.svg)

Az **Inherit** azt jelenti: ahogy a szülőm. A gyökér alapból megáll, tehát az egész játék megáll. Elég azt az egy-két node-ot átállítani, amelyiknek szünetben is dolga van. A gyerekeik öröklik tőlük.

![A Process Mode](img/process-mode.png)

### A menü

1. Új scene, a gyökere `CanvasLayer`, a neve `Menu`. Mentsd el: `menu.tscn`. A **Layer** `3`, a **Process > Mode** **Always**.
2. Alá egy `ColorRect`, a neve `Shade`: **Full Rect**, a **Color** `080512`, az átlátszósága (**A**) `178`.
3. A gyökér alá egy `CenterContainer`, **Full Rect**, abba egy `VBoxContainer`, a **Separation** `18`.
4. A `VBoxContainer` alá két `Label`, mindkettő középre igazítva, egyedi névvel:
   - `TitleLabel`: a **Text** `Csonkig égve`, a **Font Size** `84`, a **Font Color** `ffc25c`
   - `MessageLabel`, a szövege:

```text
Te vagy a padláson az utolsó gyertya. Tarts ki hajnalig!

Nyilak vagy WASD: mozgás. Esc: szünet.
A többi megy magától.

Enter: indulás
```

5. A scriptje ([`Menu.cs`](last-candle/Menu.cs)):

```csharp
using Godot;

/// <summary>Az indulás, a szünet és a vége: amíg látszik, a játék áll.</summary>
public partial class Menu : CanvasLayer
{
    private Label _titleLabel;
    private Label _messageLabel;
    private bool _isOver;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("%TitleLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
        GetTree().Paused = true;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("start"))
        {
            Continue();
        }
        else if (@event.IsActionPressed("pause") && !GetTree().Paused)
        {
            Open("Szünet", "Enter: folytatás");
        }
    }
}
```

A `_Ready` rögtön megállít mindent, ezért indulás előtt a gyertya sem fogy. A többi metódus nyitja és csukja a menüt:

```csharp
public void ShowEnd(string title, string message)
{
    _isOver = true;
    Open(title, $"{message}\n\nEnter: új éjszaka");
}

private void Open(string title, string message)
{
    _titleLabel.Text = title;
    _messageLabel.Text = message;
    GetTree().Paused = true;
    Show();
}

private void Continue()
{
    if (_isOver)
    {
        GetTree().ReloadCurrentScene();
        return;
    }

    Hide();
    GetTree().Paused = false;
}
```

6. Illeszd be a `game.tscn` végére.

Egyetlen képernyő négy szerepben: indulás, szünet, győzelem, vereség. Mindig ugyanaz történik: kiír valamit, megállítja a játékot, és várja az Entert.

A `Paused` értéke **túléli a scene újratöltését**, mert nem a scene-hez tartozik, hanem a fához. Itt ez pont jó: az új éjszaka is a menüvel indul. Ha egy játékban nincs menü, az újratöltés előtt vissza kell állítani.

### A gyertya jelez

A `Candle.cs` új signalja, és a `GoOut` két új sora. A fegyverek eltűnnek, mert a leállított szikrák különben izzva a levegőben maradnának:

```csharp
[Signal] public delegate void BurnedDownEventHandler();
```

```csharp
private void GoOut()
{
    _flame.Hide();
    _light.Enabled = false;
    _weaponPlace.Hide();
    ProcessMode = ProcessModeEnum.Disabled;
    EmitSignal(SignalName.BurnedDown);
}
```

A `Game.cs`:

```csharp
private Menu _menu;
```

```csharp
_menu = GetNode<Menu>("Menu");
_candle.BurnedDown += OnCandleBurnedDown;
```

```csharp
private async void OnCandleBurnedDown()
{
    await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
    _menu.ShowEnd("Csonkig égtél", $"{_kills} támadót égettél meg.");
}
```

A két és fél másodperc itt nem a szünetben telik. A gyertya kialszik, a játék megy tovább, és a sötétben ott maradnak a szemek. Csak utána jön a felirat.

![Csonkig égtél](img/burned-out.png)

Az óra a 8.10. pontban kerül a képre.

## 8.8. Mi legyen a viaszból?

### Hat kártya, két osztály

![Két kis család](img/classes.svg)

A bal oldali család a pályán van: node-ok, mozognak, lőnek. A jobb oldali csak adat: ami a kártyán áll, és amit választáskor tenni kell. Az [`Upgrade.cs`](last-candle/Upgrade.cs):

```csharp
using Godot;

/// <summary>Egy fejlesztés: amit a kártyáján látsz, és amit a gyertyával tesz.</summary>
[GlobalClass]
public abstract partial class Upgrade : Resource
{
    [Export] public string Title { get; private set; }
    [Export(PropertyHint.MultilineText)] public string Description { get; private set; }
    [Export] public Texture2D Icon { get; private set; }
    [Export] public int MaxLevel { get; private set; } = 5;

    public abstract void Apply(Candle candle);
}
```

Kétféle hatás van. Az egyik fegyvert ad ([`WeaponUpgrade.cs`](last-candle/WeaponUpgrade.cs)):

```csharp
using Godot;

/// <summary>Új fegyver, vagy a meglévő következő szintje.</summary>
[GlobalClass]
public partial class WeaponUpgrade : Upgrade
{
    [Export] private PackedScene _weaponScene;

    public override void Apply(Candle candle)
    {
        candle.LevelUpWeapon(_weaponScene);
    }
}
```

A másik magát a gyertyát javítja ([`StatUpgrade.cs`](last-candle/StatUpgrade.cs)):

```csharp
using Godot;

/// <summary>Magát a gyertyát javítja.</summary>
[GlobalClass]
public partial class StatUpgrade : Upgrade
{
    [Export] private CandleStat _stat;
    [Export] private float _amount;

    public override void Apply(Candle candle)
    {
        candle.Improve(_stat, _amount);
    }
}
```

Hozzá a `Candle.cs`-ben az osztály fölé egy felsorolás, és bele egy metódus:

```csharp
public enum CandleStat { Wax, Speed, Reach }
```

```csharp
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
```

**Miért jó ez így?** A `Game` annyit mond majd: `upgrade.Apply(_candle)`. Nem kérdezi meg, melyik fajta. Ha kitalálsz egy harmadikat, például olyat, ami az összes viaszcseppet magához hívja, írsz egy új osztályt, és a többi kódhoz hozzá sem nyúlsz.

> **`PickupArea.Scale`, és nem a kör sugara?** A kör egy resource. Ha a sugarát kódból átírod, az az új éjszakára is úgy marad, mert a Godot a betöltött resource-ot megtartja. A node nagyítása viszont a scene-nel együtt elvész, és ez itt pont kell.

### A kártyák adatai

Fordíts. Új mappa, `upgrades`, benne egyelőre négy resource. Az első `WeaponUpgrade`, a többi `StatUpgrade`:

| Fájl | Title | Description | Icon | A többi mező |
|---|---|---|---|---|
| [`spark.tres`](last-candle/upgrades/spark.tres) | Szikra | Gyorsabban szórod a szikrákat. A 3. és az 5. szinten eggyel többet is. | `spark.svg` | **Weapon Scene:** `spark_thrower.tscn` |
| [`fresh-wax.tres`](last-candle/upgrades/fresh-wax.tres) | Friss viasz | Magasabbra nőhetsz, és most rögtön vissza is nősz egy jó darabot. | `icon-wax.svg` | **Stat** Wax, **Amount** `20` |
| [`tailwind.tres`](last-candle/upgrades/tailwind.tres) | Hátszél | Gyorsabban siklasz a padlón. | `icon-speed.svg` | **Stat** Speed, **Amount** `22` |
| [`long-wick.tres`](last-candle/upgrades/long-wick.tres) | Hosszú kanóc | Messzebbről is hozzád repülnek a viaszcseppek. | `icon-reach.svg` | **Stat** Reach, **Amount** `0.35` |

![A szikra kártyája](img/spark-tres.png)

Az Inspectorban felül a `WeaponUpgrade` saját mezője áll, alatta az, amit az `Upgrade` osztálytól örökölt.

### Egy kártya

1. Új scene, a gyökere `Button`, a neve `UpgradeCard`. Mentsd el: `upgrade_card.tscn`. A **Custom Minimum Size** `260` és `300`.
2. Alá egy `MarginContainer`, **Full Rect**, mind a négy margó `18`. Abba egy `VBoxContainer`, a **Separation** `12`.
3. A `VBoxContainer` alá, mindhárom egyedi névvel:
   - `TextureRect`, a neve `Icon`, **Custom Minimum Size** `0` és `84`, **Expand Mode** **Ignore Size**, **Stretch Mode** **Keep Aspect Centered**
   - `Label`, a neve `TitleLabel`, középre, **Font Size** `30`, **Font Color** `ffd68a`
   - `Label`, a neve `DescriptionLabel`, középre, **Font Size** `21`, **Autowrap Mode** **Word (Smart)**, **Custom Minimum Size** `224` és `0`
4. A scriptje ([`UpgradeCard.cs`](last-candle/UpgradeCard.cs)):

```csharp
using Godot;

/// <summary>Egy fejlesztés kártyája.</summary>
public partial class UpgradeCard : Button
{
    public void ShowUpgrade(Upgrade upgrade)
    {
        GetNode<TextureRect>("%Icon").Texture = upgrade.Icon;
        GetNode<Label>("%TitleLabel").Text = upgrade.Title;
        GetNode<Label>("%DescriptionLabel").Text = upgrade.Description;
    }
}
```

### A választás

1. Új scene, a gyökere `CanvasLayer`, a neve `UpgradeMenu`. Mentsd el: `upgrade_menu.tscn`. A **Layer** `2`, a **Visible** kikapcsolva, a **Process > Mode** **When Paused**.
2. Alá ugyanaz a `Shade`, `CenterContainer` és `VBoxContainer`, mint a menüben. A **Separation** itt `24`.
3. A `VBoxContainer` alá egy `Label`, a **Text** `Mi legyen a viaszból?`, a **Font Size** `44`, középen. Utána egy `HBoxContainer`, a neve `Cards`, egyedi névvel, a **Separation** `20`.
4. A scriptje ([`UpgradeMenu.cs`](last-candle/UpgradeMenu.cs)) minden fejlesztéshez készít egy kártyát, aztán megállítja a játékot:

```csharp
using System.Collections.Generic;
using Godot;

/// <summary>Szintlépéskor megállítja a játékot, és kártyákat kínál.</summary>
public partial class UpgradeMenu : CanvasLayer
{
    [Signal] public delegate void ChosenEventHandler(Upgrade upgrade);

    [Export] private PackedScene _cardScene;

    private HBoxContainer _cards;

    public override void _Ready()
    {
        _cards = GetNode<HBoxContainer>("%Cards");
    }

    public void Open(IEnumerable<Upgrade> upgrades)
    {
        foreach (Upgrade upgrade in upgrades)
        {
            UpgradeCard card = _cardScene.Instantiate<UpgradeCard>();
            _cards.AddChild(card);
            card.ShowUpgrade(upgrade);
            card.Pressed += () => Choose(upgrade);
        }

        GetTree().Paused = true;
        Show();
        _cards.GetChild<Button>(0).GrabFocus();
    }
}
```

A `GrabFocus` kijelöli az első kártyát. A nyilakkal lépkedhetsz, az Enter vagy a szóköz választ, és az egér is működik.

Választás után minden visszafelé történik, és a hír megy tovább a `Game` felé:

```csharp
private void Choose(Upgrade upgrade)
{
    foreach (Node card in _cards.GetChildren())
    {
        card.QueueFree();
    }

    Hide();
    GetTree().Paused = false;
    EmitSignal(SignalName.Chosen, upgrade);
}
```

5. Fordíts, a **Card Scene** legyen az `upgrade_card.tscn`. Illeszd be a scene-t a `game.tscn` végére, a `Menu` elé.

- **A `QueueFree`** itt nem ízlés dolga. A kártya épp a saját `Pressed` jelzését adja ki. Ha azonnal törölnénk, saját maga alól húznánk ki a talajt, és hibát kapnánk.
- **Két menü, két réteg.** A `Hud` az 1., a kártyák a 2., a `Menu` a 3. rétegen van. A nagyobb szám kerül felülre.

### A Game összeköti

![Egy viaszcsepptől egy fejlesztésig](img/level-up-flow.svg)

A `Game.cs` elejére:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
```

A `_firstWeapon` mező megy, helyette:

```csharp
[Export] private Upgrade[] _upgrades = [];
[Export] private Upgrade _firstUpgrade;
```

```csharp
private const int Choices = 3;

private readonly Dictionary<Upgrade, int> _levels = [];
```

```csharp
private UpgradeMenu _upgradeMenu;
private bool _isOver;
```

A `_Ready` végén a fegyver helyett az első fejlesztést adjuk oda. Nem kell külön ág az induláshoz: a `_firstUpgrade` ugyanazon az úton megy végig, mint a többi.

```csharp
public override void _Ready()
{
    _candle = GetNode<Candle>("Candle");
    _drops = GetNode<Node2D>("Drops");
    _killsLabel = GetNode<Label>("%KillsLabel");
    _dropBar = GetNode<ProgressBar>("%DropBar");
    _upgradeMenu = GetNode<UpgradeMenu>("UpgradeMenu");
    _menu = GetNode<Menu>("Menu");

    _candle.DropCollected += OnDropCollected;
    _candle.BurnedDown += OnCandleBurnedDown;
    GetNode<EnemySpawner>("EnemySpawner").EnemyDied += OnEnemyDied;
    _upgradeMenu.Chosen += OnUpgradeChosen;

    OnUpgradeChosen(_firstUpgrade);
}
```

Ha megtelt a sáv, jönnek a kártyák. Az `_isOver` azért kell, mert a már elindult cseppek a kialudt gyertyához is odaérnek. Enélkül egy kártya bukkanhatna fel a sötétben.

```csharp
private void OnDropCollected()
{
    if (_isOver)
    {
        return;
    }

    _dropBar.Value++;

    if (_dropBar.Value >= _dropBar.MaxValue)
    {
        _dropBar.Value = 0;
        _dropBar.MaxValue += 2;
        OfferUpgrades();
    }
}

private void OfferUpgrades()
{
    Upgrade[] available = [.. _upgrades.Where(upgrade => _levels.GetValueOrDefault(upgrade) < upgrade.MaxLevel)];

    if (available.Length == 0)
    {
        return;
    }

    Random.Shared.Shuffle(available);
    _upgradeMenu.Open(available.Take(Choices));
}
```

- **A szintek a `_levels` szótárban vannak**, nem az `Upgrade` resource-ban. Az csak adatlap, közös mindenkinek, és túlélné az éjszakát.
- **A `GetValueOrDefault`** nullát ad arra, ami még nincs a szótárban. Az a 0. szint.
- **A `Shuffle` és a `Take`** ismerős az aknakeresőből. Ugyanaz a kártya így nem jöhet kétszer.

A választott kártya szintet lép, és teszi a dolgát. A gyertya kialvása pedig mostantól az `_isOver` mezőt is beállítja:

```csharp
private void OnUpgradeChosen(Upgrade upgrade)
{
    _levels[upgrade] = _levels.GetValueOrDefault(upgrade) + 1;
    upgrade.Apply(_candle);
}

private async void OnCandleBurnedDown()
{
    _isOver = true;
    await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
    _menu.ShowEnd("Csonkig égtél", $"{_kills} támadót égettél meg.");
}
```

Fordíts. Az **Upgrades** listába a négy `.tres` kerül, a **First Upgrade** a `spark.tres`.

Futtasd, és gyűjts öt cseppet.

![Mi legyen a viaszból?](img/cards.png)

A képen már a következő pont fegyverei is ott vannak.

## 8.9. Még két fegyver

### Szentjánosbogarak

1. Új scene, a gyökere `Area2D`, a neve `Firefly`. Mentsd el: `firefly.tscn`. Alá egy `Sprite2D` (`firefly.svg`, **Unshaded** anyag) és egy `CollisionShape2D` (**CircleShape2D**, **Radius** `12`). A **Layer** üres, a **Mask** 2. Script nem kell rá.
2. Új scene, a gyökere `Node2D`, a neve `FireflyRing`. Mentsd el: `firefly_ring.tscn`. Gyereke nincs. A scriptje ([`FireflyRing.cs`](last-candle/FireflyRing.cs)):

```csharp
using Godot;

/// <summary>Szentjánosbogarak keringenek a gyertya körül. Szintenként eggyel többen.</summary>
public partial class FireflyRing : Weapon
{
    [Export] private PackedScene _fireflyScene;
    [Export] private float _radius = 95f;
    [Export] private float _turnSpeed = 2.4f;
    [Export] private int _damage = 8;

    public override void _PhysicsProcess(double delta)
    {
        Rotation += _turnSpeed * (float)delta;
    }

    protected override void OnLevelUp()
    {
        Area2D firefly = _fireflyScene.Instantiate<Area2D>();
        firefly.BodyEntered += OnBodyEntered;
        AddChild(firefly);

        int count = GetChildCount();

        for (int i = 0; i < count; i++)
        {
            GetChild<Area2D>(i).Position = Vector2.FromAngle(Mathf.Tau * i / count) * _radius;
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Enemy enemy)
        {
            enemy.Hurt(_damage);
        }
    }
}
```

3. Fordíts, és a **Firefly Scene** legyen a `firefly.tscn`.

A bogarak nem mozognak. A gyűrű forog, ők pedig a gyerekei, és viszi őket magával. Ez a szikra fordítottja: ott a **Top Level** kellett, hogy *ne* mozogjon a szülővel, itt pont az a jó, hogy igen.

Szintlépéskor az új bogár után mindenki új helyet kap, egyenlő távolságra. Két bogár szemben, három háromszögben, öt ötszögben.

### Forró viasz

1. Új scene, a gyökere `Area2D`, a neve `Puddle`. Mentsd el: `puddle.tscn`. Alá egy `Sprite2D` (`puddle.svg`), egy `CollisionShape2D` (**CircleShape2D**, **Radius** `26`) és egy `Timer` (**Wait Time** `0.4`, **Autostart**).
2. A **Layer** üres, a **Mask** 2. A **Top Level** bekapcsolva, a **Z Index** `-1`: a padló fölött, de mindenki más alatt.
3. A scriptje ([`Puddle.cs`](last-candle/Puddle.cs)):

```csharp
using Godot;

/// <summary>Forró viasz a padlón: aki belelép, azt égeti, amíg ki nem hűl.</summary>
public partial class Puddle : Area2D
{
    [Export] private int _damage = 5;
    [Export] private double _hotTime = 3.5;

    public override void _Ready()
    {
        GetNode<Timer>("Timer").Timeout += Burn;

        Tween tween = CreateTween();
        tween.TweenInterval(_hotTime);
        tween.TweenProperty(this, "modulate:a", 0f, 0.5);
        tween.Finished += QueueFree;
    }

    private void Burn()
    {
        foreach (Node2D body in GetOverlappingBodies())
        {
            if (body is Enemy enemy)
            {
                enemy.Hurt(_damage);
            }
        }
    }
}
```

4. Új scene, a gyökere `Node2D`, a neve `WaxTrail`. Mentsd el: `wax_trail.tscn`. Alá egy `Timer`, **Autostart** bekapcsolva. A scriptje ([`WaxTrail.cs`](last-candle/WaxTrail.cs)):

```csharp
using Godot;

/// <summary>Forró viasztócsát hagy a gyertya után. Szintenként sűrűbben és nagyobbat.</summary>
public partial class WaxTrail : Weapon
{
    [Export] private PackedScene _puddleScene;
    [Export] private float _pause = 1.2f;

    private Timer _timer;

    public override void _Ready()
    {
        _timer = GetNode<Timer>("Timer");
        _timer.Timeout += Drip;
    }

    protected override void OnLevelUp()
    {
        _timer.WaitTime = _pause * Mathf.Pow(0.85f, Level - 1);
    }

    private void Drip()
    {
        Puddle puddle = _puddleScene.Instantiate<Puddle>();
        puddle.Position = GlobalPosition;
        puddle.Scale = Vector2.One * (0.9f + 0.2f * Level);
        AddChild(puddle);
    }
}
```

5. Fordíts, és a **Puddle Scene** legyen a `puddle.tscn`.

A tócsa kétszer annyira a tiéd, ha körbe-körbe mész: aki követ, az végigsétál rajta.

### Két új kártya

| Fájl (`WeaponUpgrade`) | Title | Description | Icon | Weapon Scene |
|---|---|---|---|---|
| [`firefly.tres`](last-candle/upgrades/firefly.tres) | Szentjánosbogár | Körülötted kering, és megégeti, akihez hozzáér. Szintenként eggyel több. | `firefly.svg` | `firefly_ring.tscn` |
| [`hot-wax.tres`](last-candle/upgrades/hot-wax.tres) | Forró viasz | Tócsát hagysz magad után. Aki belelép, megbánja. | `puddle.svg` | `wax_trail.tscn` |

Tedd be mindkettőt a `Game` **Upgrades** listájába, és futtasd. A `Game.cs`, a `Candle.cs` és az `UpgradeMenu.cs` egyetlen betűvel sem változott.

## 8.10. Az éjszaka órái

![Ki mikor jön?](img/hours.svg)

### Még két fajta

Az `EnemyKind.cs` utolsó sorai:

```csharp
/// <summary>Az éjszaka hányadik órájától jön.</summary>
[Export] public int FirstHour { get; private set; }
```

Fordíts, és a `kinds` mappába még két `EnemyKind`:

| Fájl | Képek | Eyes | Speed | Health | Damage | Drops | First Hour |
|---|---|---|---|---|---|---|---|
| [`bat.tres`](last-candle/kinds/bat.tres) | `bat-1.svg`, `bat-2.svg`, `10` FPS | `bat-eyes.svg` | `155` | `10` | `8` | `1` | `2` |
| [`spider.tres`](last-candle/kinds/spider.tres) | `spider-1.svg`, `spider-2.svg`, `6` FPS | `spider-eyes.svg` | `75` | `40` | `20` | `3` | `4` |

A denevér majdnem olyan gyors, mint te. A pók lassú, de négyet kell belé égetni. Külön-külön egyik sem nagy ügy, együtt viszont szétszakítják a tömeget: elöl a denevérek, hátul a pókok, és közben nincs hová visszafordulni.

### Az óraütés

Az `EnemySpawner.cs` mostantól menet közben állítja az időzítőt, ezért meg is jegyzi. Az új beállítások és mezők:

```csharp
[Export] private int _swarmSize = 8;
[Export] private float _slowestPause = 0.8f;
[Export] private float _fastestPause = 0.2f;
```

```csharp
private const int LastHour = 7;
```

```csharp
private Timer _timer;
private int _hour;
```

A metódusok:

```csharp
public override void _Ready()
{
    _timer = GetNode<Timer>("Timer");
    _timer.Timeout += OnTimerTimeout;
}

/// <summary>Óraütéskor egyszerre többen indulnak, utána egyenként, egyre sűrűbben.</summary>
public void StartHour(int hour)
{
    _hour = hour;
    _timer.WaitTime = Mathf.Lerp(_slowestPause, _fastestPause, (float)hour / LastHour);

    for (int i = 0; i < _swarmSize + hour; i++)
    {
        Spawn(GetRandomKind());
    }
}

public void Stop()
{
    _timer.Stop();
}

private EnemyKind GetRandomKind()
{
    EnemyKind[] kinds = [.. _kinds.Where(kind => kind.FirstHour <= _hour)];
    return kinds[GD.RandRange(0, kinds.Length - 1)];
}
```

A **Kinds** listába kerüljön be a `bat.tres` és a `spider.tres` is.

A `Lerp` két érték között ad meg egy harmadikat: `0` az eleje, `1` a vége. Nullánál `0.8` másodpercet várunk, a hetedik órában `0.2`-et, köztük egyenletesen rövidülőt. A két végét állítod be, a többit kiszámolja.

**Miért kell raj is?** Ha csak egyre sűrűbben jönnének, észre sem vennéd, hogy nehezedik. Az óraütés figyelmeztet, a raj megijeszt, utána kicsit fellélegzel. A jó nehézség hullámzik.

### Hajnal

Az `Enemy.cs` és a `Candle.cs` is tudja, mi a dolga, ha megvirrad:

```csharp
/// <summary>Megvirradt: elhalványul és eltűnik.</summary>
public void Vanish()
{
    SetPhysicsProcess(false);
    Tween tween = CreateTween();
    tween.TweenProperty(this, "modulate:a", 0f, 1.5);
    tween.Finished += QueueFree;
}
```

```csharp
/// <summary>Megvirradt: megáll, és a fényére már nincs szükség.</summary>
public void Rest()
{
    SetPhysicsProcess(false);
    SetProcess(false);
    Modulate = Colors.White;
    CreateTween().TweenProperty(_light, "energy", 0f, 3);
}
```

A `game.tscn` scene-ben a `Hud` alá egy `Label`, a neve `ClockLabel`, egyedi névvel, a **Text** `22:00`, középre igazítva, a **Font Size** `46`: anchor **Center Top**, majd **Anchors Preset** **Custom**, **Anchor Offsets > Left** `-80`, **Top** `34`, **Right** `80`, **Bottom** `90`.

A `Game.cs` új sorai:

```csharp
[Export] private double _hourLength = 30;
```

```csharp
private const int StartHour = 22;
private const int HoursUntilDawn = 8;
```

```csharp
private EnemySpawner _spawner;
private CanvasModulate _darkness;
private Label _clockLabel;
private double _time;
private int _hour;
```

A `_Ready` a többi `GetNode` mellett megkeresi az új node-okat is. A spawner ezentúl mezőbe kerül, mert később is kell, és ő indítja az első órát:

```csharp
public override void _Ready()
{
    _candle = GetNode<Candle>("Candle");
    _spawner = GetNode<EnemySpawner>("EnemySpawner");
    _drops = GetNode<Node2D>("Drops");
    _darkness = GetNode<CanvasModulate>("Darkness");
    _clockLabel = GetNode<Label>("%ClockLabel");
    _killsLabel = GetNode<Label>("%KillsLabel");
    _dropBar = GetNode<ProgressBar>("%DropBar");
    _upgradeMenu = GetNode<UpgradeMenu>("UpgradeMenu");
    _menu = GetNode<Menu>("Menu");

    _candle.DropCollected += OnDropCollected;
    _candle.BurnedDown += OnCandleBurnedDown;
    _spawner.EnemyDied += OnEnemyDied;
    _upgradeMenu.Chosen += OnUpgradeChosen;

    OnUpgradeChosen(_firstUpgrade);
    _spawner.StartHour(0);
}
```

**Az óra** mindent percben számol. A `minutes / 60` az eltelt óra, a `minutes % 60` a perc. A `% 24` miatt jön a 23:59 után 0:00. Szünetben az óra is áll, mert a `_Process` is. Külön nem kellett rá gondolni.

```csharp
public override void _Process(double delta)
{
    if (_isOver)
    {
        return;
    }

    _time += delta;
    int minutes = (int)(_time / _hourLength * 60);
    _clockLabel.Text = $"{(StartHour + minutes / 60) % 24}:{minutes % 60:00}";

    if (minutes / 60 > _hour)
    {
        _hour++;
        StartNextHour();
    }
}

private void StartNextHour()
{
    if (_hour < HoursUntilDawn)
    {
        _spawner.StartHour(_hour);
    }
    else
    {
        EndNight();
    }
}
```

A vereség felirata mostantól azt is megmondja, meddig bírtad. Az `OnCandleBurnedDown` utolsó sora:

```csharp
_menu.ShowEnd("Csonkig égtél", $"{_clockLabel.Text}-ig bírtad.\n{_kills} támadót égettél meg.");
```

**A hajnal.** Az `EndNight` egyszerre szól minden ellenfélnek, és három másodperc alatt fehérre állítja a `Darkness` színét. A fehérrel való szorzás nem változtat semmit, vagyis nappal lesz.

```csharp
private async void EndNight()
{
    _isOver = true;
    _spawner.Stop();
    _candle.Rest();
    GetTree().CallGroup("enemies", Enemy.MethodName.Vanish);
    CreateTween().TweenProperty(_darkness, "color", Colors.White, 3);
    await ToSignal(GetTree().CreateTimer(3.5), SceneTreeTimer.SignalName.Timeout);
    _menu.ShowEnd("Megvirradt", $"Kitartottál hajnalig.\n{_kills} támadót égettél meg.");
}
```

![Megvirradt](img/dawn.png)

Fordíts, és futtasd. Ha gyorsan ki akarod próbálni a végét, előbb írj az **Hour Length** mezőbe `3`-at.

## 8.11. A halálfejes lepke

A főellenség négykor jön. Sok élete van, nagyot harap, és nem csak követ: megáll, céloz, aztán nekilendül. Egyébként ugyanolyan ellenfél, mint a többi. Meg lehet égetni, jelez, ha vége, hajnalban eltűnik. Kár lenne ezt még egyszer megírni.

### Ami közös, és ami nem

Az `Enemy` eddig a `_PhysicsProcess` metódusban döntötte el, merre megy. Ezt kivesszük egy külön metódusba:

```csharp
public override void _PhysicsProcess(double delta)
{
    Velocity = GetNextVelocity(delta);
    MoveAndSlide();
}

protected virtual Vector2 GetNextVelocity(double delta)
{
    return GlobalPosition.DirectionTo(Target.GlobalPosition) * Kind.Speed;
}
```

A `virtual` azt jelenti: így csinálja, aki nem tud jobbat. A `protected` pedig azt, hogy kívülről nem hívható, a leszármazottak viszont látják és átírhatják. A [`HawkMoth.cs`](last-candle/HawkMoth.cs) pont ezt az egy metódust írja át. Előbb az állapotok és a beállításaik:

```csharp
using Godot;

/// <summary>A halálfejes lepke: közeledik, megáll, céloz, aztán nekilendül.</summary>
public partial class HawkMoth : Enemy
{
    private enum MothState { Chasing, Aiming, Charging }

    [Export] private double _chaseTime = 3;
    [Export] private double _aimTime = 0.8;
    [Export] private double _chargeTime = 0.7;
    [Export] private float _chargeSpeed = 520f;

    private MothState _state = MothState.Chasing;
    private double _stateTime;
    private Vector2 _chargeDirection;

    private void ChangeState(MothState state)
    {
        _state = state;
        _stateTime = 0;
    }
}
```

![A halálfejes lepke állapotai](img/hawk-moth-states.svg)

```csharp
protected override Vector2 GetNextVelocity(double delta)
{
    _stateTime += delta;

    switch (_state)
    {
        case MothState.Chasing when _stateTime > _chaseTime:
            ChangeState(MothState.Aiming);
            break;
        case MothState.Aiming when _stateTime > _aimTime:
            _chargeDirection = GlobalPosition.DirectionTo(Target.GlobalPosition);
            ChangeState(MothState.Charging);
            break;
        case MothState.Charging when _stateTime > _chargeTime:
            ChangeState(MothState.Chasing);
            break;
    }

    return _state switch
    {
        MothState.Aiming => Vector2.Zero,
        MothState.Charging => _chargeDirection * _chargeSpeed,
        _ => base.GetNextVelocity(delta)
    };
}
```

Az első `switch` a váltásokról dönt, a második arról, mi a sebesség az adott állapotban. A `base.GetNextVelocity(delta)` az eredeti metódus: amikor csak közeledik, ugyanazt csinálja, mint egy moly.

A célzás a lényeg. Ha szó nélkül rontana rád, az igazságtalan lenne. Az a nyolctized másodperc azt üzeni: indulj el oldalra, és menj, amíg el nem suhan melletted. Aki közben megáll, azt eltalálja. A nagyobb játékok ezt **telegraph**-nak hívják: a veszély előre szól.

### Örökölt scene

A lepkének nagyobb kör kell és másik script, a többi maradhat. Ezért nem másoljuk az `enemy.tscn` fájlt, hanem örököltetjük:

1. A **FileSystem** ablakban jobb gomb az `enemy.tscn` fájlon, **New Inherited Scene**. A gyökér neve legyen `HawkMoth`, és mentsd el: `hawk_moth.tscn`.
2. Fordíts, és húzd a `HawkMoth.cs` fájlt a gyökér node-ra. Ez lecseréli az örökölt scriptet.
3. A `CollisionShape2D` **Shape** mezőjébe *új* **CircleShape2D** kerüljön, a **Radius** `44`.

A sárga nevű node-ok az örököltek. Ha holnap az `enemy.tscn` kap egy árnyékot, a lepkének is lesz.

> A 3. lépésben azért kell új kör, mert a régi az `enemy.tscn` része. Innen át sem írható, ott pedig minden moly akkora lenne.

A `kinds` mappába [`hawk-moth.tres`](last-candle/kinds/hawk-moth.tres): **Frames** a `hawk-moth-1.svg` és a `hawk-moth-2.svg`, `7` FPS, **Eyes** `hawk-moth-eyes.svg`, **Speed** `100`, **Health** `600`, **Damage** `45`, **Drops** `30`, **First Hour** `6`.

### Négyet üt az óra

A `Spawn` eddig mindig ugyanabból a scene-ből dolgozott. Mostantól ezt is paraméterben kapja. Az `EnemySpawner.cs`:

```csharp
[Export] private PackedScene _bossScene;
[Export] private EnemyKind _bossKind;
```

```csharp
/// <summary>Óraütéskor egyszerre többen indulnak, utána egyenként, egyre sűrűbben.</summary>
public void StartHour(int hour)
{
    _hour = hour;
    _timer.WaitTime = Mathf.Lerp(_slowestPause, _fastestPause, (float)hour / LastHour);

    for (int i = 0; i < _swarmSize + hour; i++)
    {
        Spawn(_enemyScene, GetRandomKind());
    }

    if (hour == _bossKind.FirstHour)
    {
        Spawn(_bossScene, _bossKind);
    }
}

private void OnTimerTimeout()
{
    BringBackLostEnemies();

    if (GetTree().GetNodeCountInGroup("enemies") < _maxEnemies)
    {
        Spawn(_enemyScene, GetRandomKind());
    }
}

private void Spawn(PackedScene scene, EnemyKind kind)
{
    Enemy enemy = scene.Instantiate<Enemy>();
    enemy.Kind = kind;
    enemy.Target = _target;
    enemy.Position = GetPositionInDarkness();
    enemy.Died += (drops, position) => EmitSignal(SignalName.EnemyDied, drops, position);
    AddChild(enemy);
}
```

Fordíts, és töltsd ki a **Boss Scene** és a **Boss Kind** mezőt.

A visszatérési típus is érdekes: a `scene.Instantiate<Enemy>()` a lepkénél is működik, mert a `HawkMoth` is `Enemy`. A spawner nem tudja, melyiket tartja a kezében, és nem is kell tudnia.

![Megérkezett](img/hawk-moth.png)

Ez a kész `game.tscn`, a 8.12. pont hangjaival együtt:

![A game.tscn és az EnemySpawner](img/game-scene.png)

## 8.12. Hang

Hét `AudioStreamPlayer`, három scene-ben:

| Scene | Node | Hang | Volume dB | Mikor szól? |
|---|---|---|---|---|
| `candle.tscn` | `HurtSound` | `sizzle.wav` | `0` | amíg rágják |
| `candle.tscn` | `DropSound` | `drop.wav` | `-8` | minden cseppnél |
| `spark_thrower.tscn` | `SparkSound` | `spark.wav` | `-10` | ha dobott valamit |
| `game.tscn` | `BellSound` | `bell.wav` | `-6` | óraütéskor |
| `game.tscn` | `LevelUpSound` | `level-up.wav` | `-4` | a kártyák előtt |
| `game.tscn` | `DawnSound` | `dawn.wav` | `0` | hajnalban |
| `game.tscn` | `GoOutSound` | `go-out.wav` | `0` | ha kialudtál |

A `LevelUpSound` **Process > Mode** értéke **Always**. Rögtön utána megáll a játék, és a hang is megállna, az első ezredmásodperc után.

A gyakori hangok halkabbak. Egy cseppet szívesen meghallgatsz, háromszázat nem.

A mezők és a `GetNode` sorok már mennek egyedül. Két metódus alakul át egy kicsit. A `SparkThrower.cs`:

```csharp
private void Throw()
{
    List<Enemy> targets =
    [
        .. GetTree().GetNodesInGroup("enemies").Cast<Enemy>()
            .Where(enemy => GetDistance(enemy) < _range)
            .OrderBy(GetDistance)
            .Take((Level + 1) / 2)
    ];

    foreach (Enemy target in targets)
    {
        Spark spark = _sparkScene.Instantiate<Spark>();
        spark.Position = GlobalPosition;
        spark.Direction = GlobalPosition.DirectionTo(target.GlobalPosition);
        AddChild(spark);
    }

    if (targets.Count > 0)
    {
        _sparkSound.Play();
    }
}
```

És a `Candle.cs`:

```csharp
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
```

A sercegés csak akkor indul el, ha épp nem szól. Enélkül másodpercenként hatvanszor kezdődne elölről, és csak kattogást hallanál.

A többi egy-egy sor: `_dropSound.Play();` a `Collect` metódusba, `_bellSound.Play();` a `StartNextHour` elejére, `_levelUpSound.Play();` az `OfferUpgrades` metódusba a `Shuffle` elé, `_dawnSound.Play();` az `EndNight`, `_goOutSound.Play();` az `OnCandleBurnedDown` metódusba.

Kapcsold fel a hangot, kapcsold le a lámpát, és tarts ki hajnalig.

## Próbáld ki

1. Vedd le az `enemy.tscn` maszkjáról a 2-es réteget. Mi lesz a tömegből fél perc múlva?
2. A `Darkness` színe legyen `000000`, aztán `4d4a73`. Melyik félelmetesebb, és melyikkel lehet jobban játszani?
3. A `LostDistance` legyen `100000`. Menj két percig mindig jobbra. Mi történik, és miért?
4. Írj negyedik ellenfélfajtát: egeret, amelyik gyorsabb nálad, de alig harap. Kell hozzá új C#-fájl?
5. Írj harmadik `Upgrade` osztályt: „Huzat”, amelyik az összes viaszcseppet magához hívja. A cseppeket csoportba is teheted.
6. Mi változik, ha a lepke már a célzás *elején* megjegyzi az irányt? Melyik változat ellen könnyebb?

## Ellenőrizd

- ☐ A gyertya egyre kisebb lesz, a cseppektől visszanő, és a fénykör vele együtt változik.
- ☐ A szemek és a láng a fénykörön kívül is világítanak.
- ☐ A szikra nem fordul a gyertya után.
- ☐ Szintlépéskor minden megáll, a kártyák mégis működnek, egérrel és billentyűvel is.
- ☐ Az Escape megállít, az Enter folytatja, és közben az óra is áll.
- ☐ Az új éjszakában a sebességed, a viaszod és a cseppek távolsága is az eredeti.
- ☐ El tudod mondani, mi a különbség az `abstract` és a `virtual` metódus között.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| Teljesen sötét a kép. | A `Light` **Texture** mezője üres, vagy a színátmenet fordítva van. | Középen fehér, a szélén fekete. |
| Négyzet alakú a fény. | A színátmenet nem ér le feketére a kép széléig. | **Fill: Radial**, a **To** `1` és `0.5`, a legszélső pont teljesen fekete. |
| Az Enter után semmi sem indul el. | A `Menu` is megállt. | A **Process > Mode** legyen **Always**. |
| Szintlépéskor megjelennek a kártyák, de nem lehet rájuk kattintani. | Az `UpgradeMenu` is áll. | **When Paused**. |
| `Object is locked and can't be freed` | `Free` áll a `QueueFree` helyén a `Choose` metódusban. | `card.QueueFree();` |
| `Can't change this state while flushing queries` | A csepp az ütközés közben kerül a fába. | `CallDeferred`, ahogy az `OnEnemyDied` metódusban. |
| `NullReferenceException` az `Enemy` `_Ready` metódusában | A `Kind` üres. | A `Kind` és a `Target` az `AddChild` *előtt* kapjon értéket. |
| `NullReferenceException` a `GetRandomKind` metódusban | Üres elem van a **Kinds** listában. | Töltsd ki, vagy töröld. |
| Az ellenfeleknek csak a szeme látszik, közelről is. | Üres a `.tres` **Frames** mezője. | Két kép, `default` nevű animációban. |
| Minden ellenfél hatalmas körrel lökdösődik. | A lepkének szánt sugár az `enemy.tscn` scene-be került. | Ott `14`, és új **CircleShape2D** a `hawk_moth.tscn` scene-ben. |
| Senkiből nem lesz csepp, a számláló is áll. | Az `EnemySpawner` nem adja tovább a jelzést. | Kell az `enemy.Died += …` sor a `Spawn` metódusba. |

## Ha tovább építenéd

- **Fegyverek párban:** ha a szikra és a bogár is ötös, nyíljon meg egy közös, hatodik kártya.
- **Ládák:** a lepke után maradjon egy, három fejlesztéssel.
- **Gyufa:** ritkán leesik egy, és aki a közeledben van, mind megég.
- **Rekord:** a legtöbb megégetett támadó, elmentve, ahogy a Snake-ben.
- **Második padlás:** más éjszaka, más fajták. A `kinds` mappa és a **First Hour** mezők már majdnem egy pályaleírás.

**A névadóról.** A halálfejes lepke (*Acherontia atropos*) tényleg létezik, Magyarországon is előfordul, és tényleg koponya van a hátán. Az ember számára teljesen ártalmatlan. Mézet lopni jár a kaptárakba, és ha megijesztik, cincog.

## Merre tovább?

- [2D lights and shadows](https://docs.godotengine.org/en/4.8/tutorials/2d/2d_lights_and_shadows.html): fények és árnyékok, `LightOccluder2D`
- [Pausing games and process mode](https://docs.godotengine.org/en/4.8/tutorials/scripting/pausing_games.html): a szünet minden részlete
- [Resources](https://docs.godotengine.org/en/4.8/tutorials/scripting/resources.html): saját adatlapok, és mikor osztoznak rajtuk
- A következő fejezet: **9. Sokoban: Elgurult a tojás!** Itt senki sem siet: egy jégtábla, huszonnégy tojás, és egy pingvin, aki csak tolni tud, húzni nem.
