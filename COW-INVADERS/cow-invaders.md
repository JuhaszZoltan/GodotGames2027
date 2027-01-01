# 6. Space Invaders: Nem adjuk Riskát!

Csillagos éjszaka, csendes rét, három tehén. Aztán megjelennek fölöttük az űrlények, szépen sorban, és egyre lejjebb ereszkednek. Neked egy traktorod van és rengeteg kukoricád.

![A kész játék](img/game.png)

Az eredeti Space Invaders 1978-ban jelent meg a játéktermekben. Ötvenöt ellenség egyszerre, és egyik sem okos: együtt lépnek jobbra, a szélén lejjebb, aztán balra. Mégis lehet veszíteni. Ebben a fejezetben a sokaság a téma. Hogyan szólunk egyszerre ötven node-hoz? Honnan tudja egy lövedék, kit találhat el, és kit nem?

**C#-elemek, amelyek előkerülnek:**

- [interface](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces)
- [LINQ: `Where`, `Max`, `MaxBy`, `Cast`](https://learn.microsoft.com/dotnet/csharp/linq/get-started/introduction-to-linq-queries)
- [mintaillesztés: `is`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [lambda kifejezések](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions)
- [a `..` a gyűjteménykifejezésben](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [`?:` feltételes operátor](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/conditional-operator) és [`?.`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/member-access-operators)
- [`async` és `await`](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **group** (csoport) | Címke a node-okon. Az azonos címkéjűeket meg lehet számolni, és egyszerre lehet szólni nekik. |
| **collision layer** (réteg) | Az ütközésnél: ki vagyok én? |
| **collision mask** (maszk) | Az ütközésnél: kikre figyelek? |
| **`Marker2D`** | Láthatatlan pont a scene-ben, például a cső vége. |
| **`VisibleOnScreenNotifier2D`** | Szól, ha a node bejött a képernyőre, vagy kiment róla. |
| **particle** (részecske) | Sok apró kép, amely egyszerre röppen szét: szikra, füst, nálunk pattogatott kukorica. |
| **lövedék** (projectile) | Önálló scene, amely elindul, eltalál valamit vagy kirepül, és eltűnik. |

## 6.1. A terv

- A traktor oldalra gurul, és kukoricát lő. Egyszerre legfeljebb két szem lehet a levegőben.
- Ötven űrlény jön, három fajta. Együtt lépnek, és minél kevesebben vannak, annál gyorsabban.
- Ők is lőnek. Ha eltalálnak, nem a traktor bánja: egy tehenet visznek el.
- A szalmabálák mögé el lehet bújni, amíg tartanak.
- Aki minden tehenet elveszít, vagy hagyja, hogy leszálljanak, annak vége.
- Néha átrepül az anyahajó, fedélzetén egy elrabolt tehénnel. Ha lelövöd, visszakapod.

Sok szereplő, sok scene. A rend a Flappyból ismert szabályon múlik: **lefelé hívunk, felfelé jelzünk.**

![Ki kinek szól?](img/signals.svg)

A `Game` a karmester: ő ismer mindenkit, és ő teszi a pályára, ami játék közben születik. A raj (`Fleet`) a saját űrlényeiért felel. A traktor semmit nem tud az űrlényekről, az űrlények semmit a tehenekről.

**Mi nem kerül bele?** Fegyverek, fejlesztések, főellenség. A túlélő arénában mindebből kapsz.

## 6.2. Új projekt és beállítások

1. **Project Name:** `CowInvaders`, **Renderer:** **Compatibility**.
2. A [mintaprojektből](cow-invaders) másold át az `images`, a `fonts` és a `sounds` mappát.
3. **Project Settings > Display > Window**: az **Aspect** legyen **keep**.
4. **Project Settings > Rendering > Textures**: a **Default Texture Filter** legyen **Nearest**.
5. **Project Settings > Layer Names > 2D Physics**: az első három réteg neve `farm`, `invaders`, `straw`. A 6.7. pontban lesz rájuk szükség.
6. Az **Input Map** fülön négy művelet: `move_left` (**A** és **balra nyíl**), `move_right` (**D** és **jobbra nyíl**), `shoot` (**Szóköz**), `start` (**Enter**).

![A három réteg neve](img/layer-names.png)

A 4. lépés a pixeles rajzok miatt kell. Ha a képet nagyítani kell, a Godot alapból elmossa a képpontok határát (**Linear**). Fotónál ez szép, pixelrajznál viszont életlen lesz tőle a kép. A **Nearest** meghagyja az éles kockákat.

7. Új scene, a gyökere **2D Scene**, a neve `Game`. Mentsd el: `game.tscn`.
8. Alá egy `Sprite2D`, a neve `Meadow`, a **Texture** a `meadow.svg`, a **Centered** kikapcsolva.

## 6.3. A traktor

1. Új scene, a gyökere `Area2D`, a neve `Tractor`. Mentsd el: `tractor.tscn`.
2. Alá egy `Sprite2D`, a **Texture** a `tractor.svg`, az **Offset** `-10` és `0`.
3. És egy `CollisionShape2D`: **RectangleShape2D**, a **Size** `64` és `48`, a **Position** `0` és `12`.
4. Csatolj hozzá scriptet ([`Tractor.cs`](cow-invaders/Tractor.cs)):

```csharp
using Godot;

/// <summary>A traktor: oldalra gurul, és kukoricát lő. Találat után rövid ideig sebezhetetlen.</summary>
public partial class Tractor : Area2D
{
    [Export] private float _speed = 360f;

    private const float LeftEdge = 48f;
    private const float RightEdge = 1104f;

    private Sprite2D _sprite;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
    }

    public override void _PhysicsProcess(double delta)
    {
        float direction = Input.GetAxis("move_left", "move_right");
        float x = Position.X + direction * _speed * (float)delta;
        Position = new Vector2(Mathf.Clamp(x, LeftEdge, RightEdge), Position.Y);

        if (direction != 0f)
        {
            // Arra néz, amerre megy: balra a rajz tükörképe látszik.
            _sprite.Scale = new Vector2(Mathf.Sign(direction), 1f);
        }
    }
}
```

Illeszd be a `game.tscn` scene-be, a **Position** `576` és `548`. Futtasd (**F5**, **Select Current**), és gurulj végig a réten, oda és vissza.

**Egy rajz, két irány.** A `tractor.svg` jobbra néz, balra néző változata nincs. Nem is kell: a `Scale` a kép méretét szorozza, és a `-1` ugyanakkorára hagyja, csak vízszintesen átfordítja. A `Mathf.Sign` a szám előjelét adja, itt `1` vagy `-1` lesz belőle. Ha egyik gombot sem nyomod, a `direction` nulla, és a traktor arra néz tovább, amerre utoljára ment.

Az **Offset** a képet tolja odébb a node-on belül, hogy a kukoricaágyú csöve kerüljön pont középre. A traktor így a cső körül fordul meg. Enélkül minden forduláskor odébb ugrana az a pont, ahonnan lősz, és nehéz lenne célozni. A `Sprite2D`-nek van **Flip H** kapcsolója is, de az csak a rajzot tükrözi, az **Offset** értékét nem.

A Pong ütője `CharacterBody2D` volt, mert a labdának le kellett pattannia róla. A traktorról semmi nem pattan le. Elég, ha érzékeljük, hogy eltalálták, erre pedig az `Area2D` való. A pálya szélén a `Mathf.Clamp` állítja meg.

## 6.4. Kukorica

### A lövedék

1. Új scene, a gyökere `Area2D`, a neve `Corn`. Mentsd el: `corn.tscn`.
2. Alá egy `Sprite2D`, a **Texture** a `corn.svg`.
3. Egy `CollisionShape2D`: **RectangleShape2D**, a **Size** `12` és `28`.
4. Egy `VisibleOnScreenNotifier2D`, a **Rect** mezőiben `x: -6`, `y: -14`, `w: 12`, `h: 28`.
5. Csatolj a `Corn` node-hoz scriptet, de a neve ne `Corn.cs` legyen, hanem [`Shot.cs`](cow-invaders/Shot.cs):

```csharp
using Godot;

/// <summary>Lövedék: a kukorica felfelé, a sugár lefelé megy. Hogy kit találhat el, azt a Collision Mask mondja meg.</summary>
public partial class Shot : Area2D
{
    [Export] private Vector2 _velocity = new(0, -720);

    public override void _Ready()
    {
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += _velocity * (float)delta;
    }
}
```

Azért `Shot`, mert később az űrlények sugara is ugyanezt a scriptet kapja. Csak a sebessége lesz más, és azt az Inspectorban állítjuk.

A `VisibleOnScreenNotifier2D` figyeli, látszik-e még a lövedék. Ha kiment a képből, a `ScreenExited` jelzésre a `QueueFree` törli. A Flappy ceruzáinál ezt még egy `if` intézte.

### Group

Hány kukorica van most a levegőben? Számolhatnánk egy változóban, de akkor figyelni kellene, mikor tűnik el egy-egy. A Godot meg tudja számolni helyettünk, csak meg kell jelölni őket:

1. Jelöld ki a `Corn` node-ot.
2. A jobb oldali **Groups** fülön kattints a **+** gombra, a **Name** legyen `corn`, aztán **Create**.

![A corn group](img/groups.png)

A képen már a 6.7. pont ütközési beállításai is ott vannak.

Innentől a `corn.tscn` minden példánya benne van a `corn` csoportban, amíg él.

### Ki teszi a pályára?

A `Tractor.cs` elejére egy signal, és három új mező:

```csharp
[Signal] public delegate void FiredEventHandler(PackedScene shotScene, Vector2 position);
```

```csharp
[Export] private PackedScene _cornScene;
```

```csharp
[Export] private int _maxCorn = 2;
```

```csharp
private Marker2D _muzzle;
```

A `_Ready` végére egy sor:

```csharp
_muzzle = GetNode<Marker2D>("Muzzle");
```

A `_PhysicsProcess` végére pedig a lövés:

```csharp
if (Input.IsActionJustPressed("shoot") && GetTree().GetNodeCountInGroup("corn") < _maxCorn)
{
    EmitSignal(SignalName.Fired, _cornScene, _muzzle.GlobalPosition);
}
```

A traktor nem maga hozza létre a kukoricát, csak jelzi: ezt lőttem ki, innen. Miért ilyen körülményes? Ha a kukorica a traktor gyereke lenne, **együtt gurulna vele**. Elindulnál balra, és a kukorica a levegőben utánad fordulna. A lövedéknek a pályán a helye, a pályáért pedig a `Game` felel.

A signal most két dolgot visz magával: a kilőtt scene-t és a helyét. A zárójelben felsorolt értékeket az `EmitSignal` is ugyanebben a sorrendben várja.

A `tractor.tscn` scene-ben:

1. A `Tractor` alá kerüljön egy `Marker2D`, a neve `Muzzle`, a **Position** `0` és `-36`. Ez a cső vége.
2. Fordíts egyet, és húzd a `corn.tscn` fájlt a **Corn Scene** mezőre.

![A Muzzle a cső végén, alatta a node közepe](img/muzzle.png)

A két tengely a node közepén metszi egymást, ezért van a cső a függőleges vonalon. Az ütközési téglalap nem fordul együtt a képpel, de mivel középen áll, mindkét irányban jó helyen van. A hátsó kerék egy része kilóg belőle. Ez a játékosnak kedvez: amit a sugár épp csak súrol, az nem találat.

A `game.tscn` scene-ben a `Tractor` fölé tegyél egy `Node2D` node-ot, a neve `Shots`. Aztán csatolj scriptet a `Game` node-hoz ([`Game.cs`](cow-invaders/Game.cs)):

```csharp
using Godot;

/// <summary>A játék menete: az éjszakák, a pontok, a tehenek és a vége.</summary>
public partial class Game : Node2D
{
    private Tractor _tractor;
    private Node2D _shots;

    public override void _Ready()
    {
        _tractor = GetNode<Tractor>("Tractor");
        _shots = GetNode<Node2D>("Shots");

        _tractor.Fired += OnFired;
    }

    private void OnFired(PackedScene shotScene, Vector2 position)
    {
        Shot shot = shotScene.Instantiate<Shot>();
        shot.Position = position;
        _shots.AddChild(shot);
    }
}
```

Futtasd, és lőj! Hiába nyomkodod gyorsan a **Szóközt**, két kukoricánál több nincs a levegőben. Az eredetiben csak egy lövés lehetett kint egyszerre. Aki mellélőtt, az várhatott, amíg a lövedék kirepül. Ettől lett minden lövésnek súlya.

## 6.5. Az űrlények

![A három fajta](img/kinds.svg)

### Fajták

Három fajta van, és csak adatokban különböznek: két képkocka és egy pontszám. Ez pont olyan feladat, mint a Snake skinjei. Hozz létre egy osztályt [`InvaderKind.cs`](cow-invaders/InvaderKind.cs) néven:

```csharp
using Godot;

/// <summary>Egy űrlényfajta: két képkocka és a lelövéséért járó pont.</summary>
[GlobalClass]
public partial class InvaderKind : Resource
{
    [Export] public Texture2D[] Frames { get; private set; } = [];
    [Export] public int Points { get; private set; } = 10;
}
```

Fordíts, készíts egy `kinds` mappát, és abban három erőforrást (**Create New > Resource…**, `InvaderKind`):

| Fájl | **Frames** | **Points** |
|---|---|---|
| [`saucer.tres`](cow-invaders/kinds/saucer.tres) | `saucer-1.svg`, `saucer-2.svg` | `10` |
| [`catcher.tres`](cow-invaders/kinds/catcher.tres) | `catcher-1.svg`, `catcher-2.svg` | `20` |
| [`milker.tres`](cow-invaders/kinds/milker.tres) | `milker-1.svg`, `milker-2.svg` | `30` |

### Egy űrlény

1. Új scene, a gyökere `Area2D`, a neve `Invader`. Mentsd el: `invader.tscn`.
2. Alá egy `Sprite2D`. A **Texture** `saucer-1.svg`, de ez csak azért kell, hogy a szerkesztőben is láss valamit.
3. Egy `CollisionShape2D`: **RectangleShape2D**, a **Size** `44` és `32`.
4. Az `Invader` node kerüljön az `invaders` csoportba.
5. Csatolj hozzá scriptet ([`Invader.cs`](cow-invaders/Invader.cs)):

```csharp
using Godot;

/// <summary>Egy űrlény. Magától nem mozdul, a raj viszi magával.</summary>
public partial class Invader : Area2D
{
    /// <summary>A fajtája. Mielőtt a pályára kerül, meg kell adni.</summary>
    public InvaderKind Kind { get; set; }

    private Sprite2D _sprite;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _sprite.Texture = Kind.Frames[0];
    }
}
```

A `Kind` nem `[Export]`, mert nem az Inspectorban adjuk meg, hanem kódból. A `_Ready` már használja, ezért az `AddChild` **előtt** kell beállítani.

### A raj

A `game.tscn` scene-ben a `Shots` fölé tegyél egy `Node2D` node-ot, a neve `Fleet`, a **Position** `96` és `132`. A scriptje ([`Fleet.cs`](cow-invaders/Fleet.cs)):

```csharp
using Godot;

/// <summary>Az űrlények raja: együtt lépnek, együtt fordulnak, és minél kevesebben vannak, annál gyorsabbak.</summary>
public partial class Fleet : Node2D
{
    [Export] private PackedScene _invaderScene;
    [Export] private InvaderKind[] _rows = [];

    private const int Columns = 10;

    private static readonly Vector2 Spacing = new(68, 48);

    public override void _Ready()
    {
        Arrive();
    }

    /// <summary>Új raj érkezik.</summary>
    public void Arrive()
    {
        for (int row = 0; row < _rows.Length; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                AddInvader(_rows[row], new Vector2(column, row) * Spacing);
            }
        }
    }

    private void AddInvader(InvaderKind kind, Vector2 position)
    {
        Invader invader = _invaderScene.Instantiate<Invader>();
        invader.Kind = kind;
        invader.Position = position;
        AddChild(invader);
    }
}
```

Fordíts, és töltsd ki az Inspectorban:

- **Invader Scene:** `invader.tscn`
- **Rows:** öt elem, fentről lefelé `milker`, `catcher`, `catcher`, `saucer`, `saucer`

![A raj sorai](img/fleet-rows.png)

A képen már a 6.8. és a 6.9. pont mezői is ott vannak.

Két vektor szorzata tagonként számol: a `(3, 2) * (68, 48)` eredménye `(204, 96)`. Vagyis a 3-as oszlop és a 2-es sor helye képpontban, nullától számolva.

Futtasd. Ötven űrlény lebeg a rét fölött, mozdulatlanul.

## 6.6. A raj lép

![Két lépés oldalra, egy lefelé](img/step.svg)

Az űrlények nem külön-külön mozognak. A `Fleet` lép egyet, és mivel az űrlények a gyerekei, mindegyik vele megy. Ugyanaz a hatás, amelyet a kukoricánál el akartunk kerülni, itt pont kapóra jön.

A `Fleet` alá tegyél egy `Timer` node-ot, a neve `StepTimer`, a **Wait Time** `0.7`.

Az `Invader.cs` új mezője és metódusa:

```csharp
private int _frame;
```

```csharp
public void NextFrame()
{
    _frame = (_frame + 1) % Kind.Frames.Length;
    _sprite.Texture = Kind.Frames[_frame];
}
```

A `Fleet.cs` elejére két `using`:

```csharp
using System.Collections.Generic;
using System.Linq;
```

Új konstansok és mezők:

```csharp
private const float LeftEdge = 48f;
private const float RightEdge = 1104f;
```

```csharp
private static readonly Vector2 SideStep = new(12, 0);
private static readonly Vector2 Drop = new(0, 24);
```

```csharp
private Timer _stepTimer;
```

```csharp
private int _direction = 1;
```

A `_Ready` megkeresi az időzítőt, és feliratkozik rá: minden jelzésére lép egyet a raj.

```csharp
public override void _Ready()
{
    _stepTimer = GetNode<Timer>("StepTimer");

    _stepTimer.Timeout += Step;

    Arrive();
}
```

Az óra akkor indul, amikor már mindenki a helyén van. Az `Arrive` végére:

```csharp
_stepTimer.Start();
```

Egy lépés: ha a raj elérte a szélét, lejjebb megy, és visszafordul, különben oldalaz egyet. A `_direction` értéke `1` vagy `-1`, forduláskor elég az előjelét megváltoztatni.

```csharp
private void Step()
{
    List<Invader> invaders = GetInvaders();

    if (IsAtEdge(invaders))
    {
        Position += Drop;
        _direction = -_direction;
    }
    else
    {
        Position += SideStep * _direction;
    }

    GetTree().CallGroup("invaders", Invader.MethodName.NextFrame);
}
```

A **`CallGroup`** a csoport minden tagján meghívja ugyanazt a metódust. Egy sor, ötven űrlény, és mindegyik képet vált.

A `Step` két kérdést tesz fel, mindkettőnek jut egy metódus: a szélen vagyunk-e már, és kik vannak még meg?

```csharp
private bool IsAtEdge(List<Invader> invaders)
{
    return _direction > 0
        ? invaders.Max(invader => invader.GlobalPosition.X) + SideStep.X > RightEdge
        : invaders.Min(invader => invader.GlobalPosition.X) - SideStep.X < LeftEdge;
}

private List<Invader> GetInvaders()
{
    return [.. GetTree().GetNodesInGroup("invaders").Cast<Invader>()];
}
```

- **Az `IsAtEdge`** a legszélső űrlényt nézi. Jobbra menet a legnagyobb `X` számít, balra menet a legkisebb. Ha a jobb szélső oszlop elfogy, a raj magától messzebbre jut, mielőtt fordulna. Ez a Space Invaders egyik legrégebbi trükkje: érdemes a szélső oszlopokkal kezdeni.
- **A `GetInvaders`** listát készít a csoportból. A Godot `Node` típusú elemeket ad, a `Cast` alakítja őket `Invader` típusúvá, a `[.. ]` pedig listába rakja az egészet.

Futtasd. A raj oldalaz, a szélén lejjebb lép, és visszafordul. A kukorica egyelőre átrepül rajtuk.

## 6.7. Találat

### Ki kit találhat el?

A kukorica ne a traktort találja el, az űrlények sugara pedig ne az űrlényeket. Írhatnánk rá egy sor `if`-et, de a Godot fizikája tud jobbat. Minden területnek két beállítása van:

- **Layer:** ki vagyok én?
- **Mask:** kikre figyelek?

![Rétegek és maszkok](img/layers.svg)

A nyíl azt mutatja, ki kire figyel. A kukorica figyel az űrlényekre és a szalmára. A traktort észre sem veszi, nem kell külön kihagyni. Az űrlényeknek elég, ha rajta vannak a rétegükön: őket találják el, ők nem keresnek senkit.

Állítsd be az Inspector **Collision** részében. Alapból mindenkinél az 1-es van bekapcsolva, itt is, ott is. Ha a számra viszed az egeret, megjelenik a réteg neve.

![A kukorica maszkja](img/collision.png)

| Scene | **Layer** | **Mask** |
|---|---|---|
| `tractor.tscn` | 1 (`farm`) | *semmi* |
| `corn.tscn` | *semmi* | 2 (`invaders`), 3 (`straw`) |
| `invader.tscn` | 2 (`invaders`) | *semmi* |

### Akit el lehet találni

A lövedék most már csak azzal találkozik, akivel szabad. De mit csináljon vele? Az űrlény kipukkad, a szalma eltűnik, a traktor egy tehenet veszít. A lövedéknek ezt nem kell tudnia, elég annyi, hogy a másikat el lehet találni. Erre való az interface. Új fájl, [`IHittable.cs`](cow-invaders/IHittable.cs):

```csharp
/// <summary>Amit el lehet találni. A lövedéknek ennyit elég tudnia róla.</summary>
public interface IHittable
{
    void TakeHit();
}
```

A `Shot.cs` fájlban a `_Ready` elejére egy sor, az osztály végére egy metódus kerül:

```csharp
AreaEntered += OnAreaEntered;
```

```csharp
private void OnAreaEntered(Area2D area)
{
    // Egy lövedék egyvalamit talál el, akkor is, ha egyszerre kettőhöz ér.
    if (IsQueuedForDeletion() || area.IsQueuedForDeletion())
    {
        return;
    }

    if (area is IHittable target)
    {
        target.TakeHit();
        QueueFree();
    }
}
```

A `QueueFree` nem azonnal töröl, hanem a képkocka végén. Ha a kukorica két űrlény közé fúródik, addig mindkettőhöz hozzáér. Az `IsQueuedForDeletion` miatt csak az első számít.

Az `Invader` megvalósítja az interface-t. Változik az osztály első sora, lesz egy signalja és egy metódusa:

```csharp
public partial class Invader : Area2D, IHittable
```

```csharp
[Signal] public delegate void ShotDownEventHandler(int points, Vector2 position);
```

```csharp
public void TakeHit()
{
    RemoveFromGroup("invaders");
    QueueFree();
    EmitSignal(SignalName.ShotDown, Kind.Points, GlobalPosition);
}
```

A csoportból kézzel is kilép, mert a törlésig, a képkocka végéig, még beleszámolnánk. Ha ő volt az utolsó, a raj csak így veszi észre.

### A raj számol

A `Fleet.cs` signalja:

```csharp
[Signal] public delegate void InvaderShotDownEventHandler(int points, Vector2 position);
```

Az `AddInvader` egy sorral bővül, és két új metódus jön:

```csharp
private void AddInvader(InvaderKind kind, Vector2 position)
{
    Invader invader = _invaderScene.Instantiate<Invader>();
    invader.Kind = kind;
    invader.Position = position;
    invader.ShotDown += OnInvaderShotDown;
    AddChild(invader);
}

private void OnInvaderShotDown(int points, Vector2 position)
{
    EmitSignal(SignalName.InvaderShotDown, points, position);

    if (GetInvaders().Count == 0)
    {
        Halt();
    }
}

/// <summary>A raj megáll, és nem lő többet.</summary>
public void Halt()
{
    _stepTimer.Stop();
}
```

A raj továbbadja a hírt a `Game` felé. Ha elfogytak az űrlények, a `Halt` leállítja az órát. Enélkül a következő lépésnél az `IsAtEdge` egy üres listában keresné a legszélsőt, és hibával állna meg.

### Pattogatott kukorica

Mi történjen, amikor egy forró fedélzetű űrhajóba kukorica csapódik? Egyértelmű.

1. Új scene, a gyökere `CPUParticles2D`, a neve `Popcorn`. Mentsd el: `popcorn.tscn`.
2. A beállításai az Inspectorban:

| Tulajdonság | Érték |
|---|---|
| **Emitting** | kikapcsolva |
| **Amount** | `12` |
| **Texture** | `popcorn.svg` |
| **Time > Lifetime** | `0.8` |
| **Time > One Shot** | bekapcsolva |
| **Time > Explosiveness** | `1` |
| **Direction > Direction** | `0` és `-1` |
| **Direction > Spread** | `80` |
| **Gravity > Gravity** | `0` és `900` |
| **Initial Velocity > Velocity Min**, **Max** | `160` és `340` |
| **Angular Velocity > Velocity Min**, **Max** | `-360` és `360` |

![A pattogatott kukorica](img/popcorn.png)

Ha ki akarod próbálni, kattints az **Emitting** jelölőnégyzetére: egyszer kipukkad, aztán magától kikapcsol.

Az **Explosiveness** mondja meg, mennyire egyszerre indulnak a szemek. `0` értéknél szép sorban, mint egy szökőkútban, `1`-nél mind ugyanabban a pillanatban.

A `Game.cs` új mezői:

```csharp
[Export] private PackedScene _popcornScene;
```

```csharp
private Fleet _fleet;
```

És a metódusok:

```csharp
public override void _Ready()
{
    _tractor = GetNode<Tractor>("Tractor");
    _fleet = GetNode<Fleet>("Fleet");
    _shots = GetNode<Node2D>("Shots");

    _tractor.Fired += OnFired;
    _fleet.InvaderShotDown += OnInvaderShotDown;
}

private void OnInvaderShotDown(int points, Vector2 position)
{
    Pop(position);
}

private void Pop(Vector2 position)
{
    CpuParticles2D popcorn = _popcornScene.Instantiate<CpuParticles2D>();
    popcorn.Position = position;
    popcorn.Finished += popcorn.QueueFree;
    AddChild(popcorn);
    popcorn.Emitting = true;
}
```

A `Finished` jelzés akkor jön, amikor az utolsó szem is eltűnt. Ilyenkor a `Popcorn` törli magát, különben ötven láthatatlan node maradna a pályán minden éjszaka után.

Fordíts, a `Game` node **Popcorn Scene** mezőjébe húzd be a `popcorn.tscn` fájlt, és futtasd. Pukk!

> **Miért a `Game` pukkant, és nem az űrlény?** Ugyanazért, amiért a kukoricát is ő teszi a pályára. Az űrlény épp eltűnik, és a gyerekei vele együtt. A pattogatott kukoricának tovább kell élnie nála.

> **Látni szeretnéd az ütközési alakzatokat?** **Debug > Visible Collision Shapes**, és futtasd újra. Ha valami nem talál, itt derül ki, hogy a téglalap rossz helyen van, vagy hiányzik.

## 6.8. Minél kevesebben, annál gyorsabban

A `Fleet.cs` két új beállítása:

```csharp
[Export] private float _slowestStep = 0.7f;
[Export] private float _fastestStep = 0.08f;
```

Egy új metódus számolja ki, milyen gyakran lépjen a raj:

```csharp
private void UpdateStepTime()
{
    float remaining = (float)GetInvaders().Count / (_rows.Length * Columns);
    _stepTimer.WaitTime = Mathf.Lerp(_fastestStep, _slowestStep, remaining);
}
```

A `Mathf.Lerp` két érték között ad vissza egy arányos közbülsőt. `1`-nél a másodikat kapod, `0`-nál az elsőt, `0.5`-nél pont a felezőpontot.

![A lépések közötti idő](img/speed.svg)

Ketten hívják. Az `Arrive` végén, az óra indítása előtt, hogy az új raj megint lassan kezdjen:

```csharp
UpdateStepTime();
_stepTimer.Start();
```

És minden találat után, ha maradt még űrlény:

```csharp
private void OnInvaderShotDown(int points, Vector2 position)
{
    EmitSignal(SignalName.InvaderShotDown, points, position);

    if (GetInvaders().Count > 0)
    {
        UpdateStepTime();
    }
    else
    {
        Halt();
    }
}
```

Az első találatnál alig érezni a különbséget. Az utolsó űrlény viszont már másodpercenként több mint tízszer lép, és neked ezt az egyet kell eltalálnod.

> **Háttér: a leghíresebb hiba, amely a játékban maradt.** Nisikado Tomohiro egyedül tervezte és programozta az eredetit, a gépet is ő építette hozzá. A gép olyan lassú volt, hogy ötvenöt űrlényt nem tudott elég gyorsan kirajzolni. Ahogy fogytak, egyre könnyebb dolga lett, és a maradék felgyorsult. Nisikado észrevette, és úgy hagyta, mert izgalmasabb volt tőle a játék. Nálunk egy mai gép ötezer űrlénnyel is elbírna, ezért a gyorsulást meg kell írni.

## 6.9. Visszalőnek

### A sugár

A lövedék készen van, csak más ruha kell rá:

1. A **FileSystem** ablakban jobb gomb a `corn.tscn` fájlon, **Duplicate…**, a neve legyen `beam.tscn`. Nyisd meg.
2. A gyökér neve `Beam`, a **Velocity** `0` és `300`.
3. A `Sprite2D` képe `beam.svg`.
4. A **Groups** fülön vedd ki a `corn` csoportból, és tedd a `beams` csoportba.
5. **Collision:** a **Layer** üres marad, a **Mask** 1 (`farm`) és 3 (`straw`).

> **Tipikus hiba:** a 4. lépés kimarad. A sugarak is `corn` csoportban vannak, a traktor pedig összeszámolja őket a saját lövéseivel. A tünet: néha nem tudsz lőni, és nem érted, miért.

### Ki lő?

A `Fleet` alá még egy `Timer`: a neve `FireTimer`, a **Wait Time** `0.9`. A `Fleet.cs` új sorai:

```csharp
[Signal] public delegate void FiredEventHandler(PackedScene shotScene, Vector2 position);
```

```csharp
[Export] private PackedScene _beamScene;
```

```csharp
private Timer _fireTimer;
```

A `_Ready` metódusba, a többi `GetNode` és a másik feliratkozás mellé:

```csharp
_fireTimer = GetNode<Timer>("FireTimer");
_fireTimer.Timeout += Fire;
```

Az `Arrive` végére:

```csharp
_fireTimer.Start();
```

A `Halt` ezt is megállítja, a lövés pedig új metódus:

```csharp
/// <summary>A raj megáll, és nem lő többet.</summary>
public void Halt()
{
    _stepTimer.Stop();
    _fireTimer.Stop();
}

private void Fire()
{
    List<Invader> invaders = GetInvaders();
    Invader chosen = invaders[GD.RandRange(0, invaders.Count - 1)];

    // Mindig az oszlop legalsó tagja lő, hogy ne egymást találják el.
    Invader shooter = invaders
        .Where(invader => invader.Position.X == chosen.Position.X)
        .MaxBy(invader => invader.Position.Y);

    EmitSignal(SignalName.Fired, _beamScene, shooter.GlobalPosition);
}
```

A `Fire` kisorsol egy űrlényt, aztán megkeresi, ki van alatta a legalján, és az lő. A `Where` kiválogatja az azonos oszlopban lévőket, a `MaxBy` megkeresi közülük a legnagyobb `Y` értékűt, vagyis a legalsót. A teli oszlopokból többször jön lövés, mint a megritkultakból.

A `Fired` ugyanolyan alakú, mint a traktoré. Szándékosan: a `Game` ugyanazzal a metódussal fogadja mindkettőt. A `Game.cs` `_Ready` metódusába ennyi kell:

```csharp
_fleet.Fired += OnFired;
```

Fordíts, és a `Fleet` node **Beam Scene** mezőjébe húzd be a `beam.tscn` fájlt.

### A traktor eltalálható

A `Tractor.cs` osztálya is megkapja az interface-t, egy signalt, egy mezőt és egy metódust:

```csharp
public partial class Tractor : Area2D, IHittable
```

```csharp
[Signal] public delegate void HitEventHandler();
```

```csharp
private bool _isSafe;
```

```csharp
public void TakeHit()
{
    if (_isSafe)
    {
        return;
    }

    _isSafe = true;
    EmitSignal(SignalName.Hit);

    // Hatszor elhalványul és visszajön. Amíg villog, nem érheti baj.
    Tween tween = CreateTween().SetLoops(6);
    tween.TweenProperty(this, "modulate:a", 0.2, 0.15);
    tween.TweenProperty(this, "modulate:a", 1.0, 0.15);
    tween.Finished += () => _isSafe = false;
}
```

A `Shot` egyetlen sora sem változott, mégis eltalálja a traktort is. Ez az interface haszna: a lövedék nem ismeri a traktort, csak annyit tud róla, hogy van `TakeHit` metódusa.

A találat után jár egy kis szünet. A `Tween` hatszor lejátssza a két lépést: elhalványul, visszajön. Ez 6 × 0,3 = 1,8 másodperc, és addig a traktor sebezhetetlen. Enélkül két egymás mellett jövő sugár egyszerre két életbe kerülne, és azt senki sem érezné igazságosnak.

Futtasd, és állj be egy sugár alá. A traktor villog, más baja egyelőre nincs.

## 6.10. A tehenek

Az eredetiben az életeket kis ágyúk mutatták a képernyő alján. Nálunk ott legelnek a réten.

1. Új scene, a gyökere **2D Scene**, a neve `Cow`. Mentsd el: `cow.tscn`. Kerüljön a `cows` csoportba.
2. Alá egy `Polygon2D`, a neve `Light`. A **Polygon** négy pontja: `(-16, -640)`, `(16, -640)`, `(48, 24)`, `(-48, 24)`. A **Color** `6fe07a`, az átlátszósága (**A**) `89`. A szem ikonnal rejtsd el.
3. Alá egy `Sprite2D`, a **Texture** a `cow.svg`.
4. Csatolj a `Cow` node-hoz scriptet ([`Cow.cs`](cow-invaders/Cow.cs)):

```csharp
using Godot;

/// <summary>Egy tehén a réten, vagyis egy élet. Elrabolható, és ha szerencséje van, vissza is kerül.</summary>
public partial class Cow : Node2D
{
    private static readonly Vector2 HighAbove = new(0, -700);

    private Sprite2D _sprite;
    private Polygon2D _light;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _light = GetNode<Polygon2D>("Light");
    }

    public void Abduct()
    {
        RemoveFromGroup("cows");
        Fly(HighAbove);
    }

    private void Fly(Vector2 target)
    {
        _light.Show();

        Tween tween = CreateTween();
        tween.TweenProperty(_sprite, "position", target, 1.2).SetTrans(Tween.TransitionType.Sine);
        tween.TweenCallback(Callable.From(_light.Hide));
    }
}
```

A `Tween` lépései egymás után futnak le: előbb felszáll a tehén, aztán a `TweenCallback` meghívja a `Hide` metódust, és kialszik a fény. Csak a kép mozog, a `Cow` node a helyén marad. Később így tudjuk majd visszatenni oda, ahonnan elvitték.

Illessz be három tehenet a `game.tscn` scene-be, a `Fleet` fölé. A **Position** értékük `(820, 612)`, `(930, 612)`, `(1040, 612)`.

A `Game.cs` feliratkozik a traktor jelzésére. Egy sor a `_Ready` metódusba, és egy új metódus:

```csharp
_tractor.Hit += OnTractorHit;
```

```csharp
private void OnTractorHit()
{
    if (GetTree().GetNodeCountInGroup("cows") > 0)
    {
        Cow cow = (Cow)GetTree().GetNodesInGroup("cows").PickRandom();
        cow.Abduct();
    }
}
```

A `PickRandom` egy véletlen elemet ad a csoportból. Hogy hány életed van még, azt sehol nem tároljuk: annyi, ahány tehén áll a réten.

![Riska utazik](img/abduct.png)

Futtasd, és engedd el egyik tehenet a másik után. Ha elfogytak, a traktor még vidáman gurul tovább. A vége a 6.12. pontban jön.

## 6.11. Szalmabálák

A bála fala darabonként kopik: ahová lövés csapódik, ott lyuk marad. Ezért egy bála sok kis szalmacsomóból áll.

1. Új scene, a gyökere `Area2D`, a neve `Straw`. Mentsd el: `straw.tscn`.
2. Alá egy `Sprite2D`, a **Texture** a `straw.svg`.
3. Egy `CollisionShape2D`: **RectangleShape2D**, a **Size** `16` és `16`.
4. **Collision:** a **Layer** 3 (`straw`), a **Mask** 2 (`invaders`).
5. A scriptje ([`Straw.cs`](cow-invaders/Straw.cs)):

```csharp
using Godot;

/// <summary>Egy szalmacsomó. A lövés kiüti, az űrlény keresztülrágja magát rajta.</summary>
public partial class Straw : Area2D, IHittable
{
    public override void _Ready()
    {
        AreaEntered += _ => QueueFree();
    }

    public void TakeHit()
    {
        QueueFree();
    }
}
```

A `TakeHit` a lövések miatt kell. Az `AreaEntered` akkor szólal meg, ha egy űrlény ér a szalmához: aki addig leereszkedik, az átrágja magát rajta. A lövedéket itt nem érzékeli, mert az egyetlen rétegen sincs rajta. A lambda elején az `_` azt jelzi, hogy a jelzés hozna egy értéket, de nem kell.

A bála összerakása:

1. Új scene, a gyökere **2D Scene**, a neve `Bale`. Mentsd el: `bale.tscn`.
2. A scriptje ([`Bale.cs`](cow-invaders/Bale.cs)):

```csharp
using Godot;

/// <summary>Szalmabála: a lenti rajz szerint szalmacsomókból rakja össze magát.</summary>
public partial class Bale : Node2D
{
    [Export] private PackedScene _strawScene;

    private const int StrawSize = 16;

    private static readonly string[] Shape =
    [
        " #### ",
        "######",
        "######",
        "##  ##"
    ];

    public override void _Ready()
    {
        for (int row = 0; row < Shape.Length; row++)
        {
            for (int column = 0; column < Shape[row].Length; column++)
            {
                if (Shape[row][column] == '#')
                {
                    Straw straw = _strawScene.Instantiate<Straw>();
                    straw.Position = new Vector2(column, row) * StrawSize;
                    AddChild(straw);
                }
            }
        }
    }
}
```

3. Fordíts, és húzd a `straw.tscn` fájlt a **Straw Scene** mezőre.
4. A `game.tscn` scene-be, a tehenek fölé kerüljön négy példány. A **Position** értékük `(176, 444)`, `(416, 444)`, `(656, 444)`, `(896, 444)`.

A bála rajza ott van a kódban, olvasható formában. Ha a `#` jeleket átírod, más alakú bálád lesz. Egy szöveg betűi ugyanúgy érhetők el, mint egy tömb elemei: a `Shape[row][column]` a sorból egy karaktert ad.

Futtasd. A saját lövéseid is rágják a szalmát, tehát érdemes meggondolni, honnan lősz.

> **A szerkesztőben a bálák nem látszanak.** A szalmacsomókat a `_Ready` rakja le, az pedig csak a futó játékban fut le. Csak a kis keresztek mutatják a helyüket.

## 6.12. Éjszakák

Most lesz belőle játék: indulás, egyre nehezebb éjszakák, pontszám és vége.

### A feliratok

1. A `Game` alá egy `CanvasLayer`, a neve `Hud`.
2. A `Hud` alá egy `Label`, a neve `ScoreLabel`, a **Text** `00000`. A **Position** `24` és `8`, a **Size** `400` és `44`, a **Vertical Alignment** **Center**. A **Theme Overrides** részben: **Font** `Bungee.ttf`, **Font Size** `28`, **Font Color** `ffd23f`.
3. **Ctrl+D**: a másolat neve `NightLabel`, a **Text** üres, a **Position** `728` és `8`, a **Horizontal Alignment** **Right**.
4. A `Hud` alá egy `PanelContainer`, a neve `MessagePanel`. A **Theme Overrides > Styles > Panel** legyen új **StyleBoxFlat**: a **BG Color** `14122b`, az átlátszósága (**A**) `230`, a **Border Width** mindenhol `4`, a **Border > Color** `ffd23f`, a **Content Margins** bal és jobb oldalon `32`, fent és lent `24`.
5. A `MessagePanel` alá egy `VBoxContainer`, az **Alignment** **Center**, a **Theme Overrides > Constants > Separation** `16`.
6. A `VBoxContainer` alá két `Label`, mindkettőn **Bungee** és középre igazítás:
   - `TitleLabel`: **Text** `Nem adjuk Riskát!`, **Font Size** `48`, **Font Color** `ffd23f`
   - `MessageLabel`: **Text** `Nyilak: gurulás`, `Szóköz: kukorica`, egy üres sor, `Enter: indulás`, **Font Size** `24`
7. A `MessagePanel` **Custom Minimum Size** értéke `620` és `240`, utána az anchor menüben **Center**.
8. A `ScoreLabel`, a `NightLabel`, a `TitleLabel`, a `MessageLabel` és a `MessagePanel` kapjon egyedi nevet.

![A feliratok](img/hud.png)

A képen már a 6.13. és a 6.14. pont node-jai is ott vannak.

### A raj éjszakáról éjszakára

Eddig a raj magától megjelent. Mostantól a `Game` hívja, és megmondja, hányadik éjszaka van. A `Fleet.cs` új signaljai, beállítása, konstansai és mezője:

```csharp
[Signal] public delegate void ClearedEventHandler();
[Signal] public delegate void LandedEventHandler();
```

```csharp
[Export] private float _firePause = 0.9f;
```

```csharp
private const float GroundY = 520f;
private const int MaxNightDrops = 4;
```

```csharp
private Vector2 _home;
```

A `_Ready` végén az `Arrive()` hívása helyett megjegyezzük a kiinduló helyet:

```csharp
_home = Position;
```

Az `Arrive` megkapja az éjszaka sorszámát, és két dolgot nehezít vele:

```csharp
/// <summary>Új raj érkezik. Minden éjszaka egy lépéssel lejjebbről indul, legfeljebb néggyel.</summary>
public void Arrive(int night)
{
    Position = _home + Drop * Mathf.Min(night - 1, MaxNightDrops);
    _direction = 1;

    for (int row = 0; row < _rows.Length; row++)
    {
        for (int column = 0; column < Columns; column++)
        {
            AddInvader(_rows[row], new Vector2(column, row) * Spacing);
        }
    }

    // Minden éjszaka egy tizeddel sűrűbben lőnek.
    _fireTimer.WaitTime = _firePause * Mathf.Pow(0.9f, night - 1);
    UpdateStepTime();
    _stepTimer.Start();
    _fireTimer.Start();
}
```

A raj egyre lejjebbről indul, a negyedik lépés után viszont már nem, különben a tizedik éjszakán rögtön a réten kezdenének. A lövések pedig mindig egy tizeddel sűrűbbek: `0.9`, `0.81`, `0.729` másodperc, és így tovább. A `Pow(0.9f, night - 1)` a `0.9` hatványa.

Egy éjszakának kétféleképp lehet vége, és mindkettőt a raj veszi észre. Leszálltak: ez a feltétel a `Step` végére kerül.

```csharp
if (invaders.Max(invader => invader.GlobalPosition.Y) > GroundY)
{
    EmitSignal(SignalName.Landed);
}
```

Vagy elfogytak:

```csharp
private void OnInvaderShotDown(int points, Vector2 position)
{
    EmitSignal(SignalName.InvaderShotDown, points, position);

    if (GetInvaders().Count > 0)
    {
        UpdateStepTime();
    }
    else
    {
        Halt();
        EmitSignal(SignalName.Cleared);
    }
}
```

### A játék menete

![Egy játék, éjszakáról éjszakára](img/night-flow.svg)

A `Game.cs` most sokat nő. Az állapotok és a beállítás:

```csharp
private enum GameState { Waiting, Playing, GameOver }
```

```csharp
[Export] private double _nightTitleTime = 2;
```

A mezők:

```csharp
// A static mező az újratöltést is túléli.
private static int _bestScore;
```

```csharp
private Label _scoreLabel;
private Label _nightLabel;
private Label _titleLabel;
private Label _messageLabel;
private PanelContainer _messagePanel;

private GameState _state = GameState.Waiting;
private int _score;
private int _night;
```

Az `OnFired` és a `Pop` marad a régi, a többi metódus új vagy változik. A `_Ready` megkeresi a feliratokat, és feliratkozik a raj új jelzéseire is:

```csharp
public override void _Ready()
{
    _tractor = GetNode<Tractor>("Tractor");
    _fleet = GetNode<Fleet>("Fleet");
    _shots = GetNode<Node2D>("Shots");
    _scoreLabel = GetNode<Label>("%ScoreLabel");
    _nightLabel = GetNode<Label>("%NightLabel");
    _titleLabel = GetNode<Label>("%TitleLabel");
    _messageLabel = GetNode<Label>("%MessageLabel");
    _messagePanel = GetNode<PanelContainer>("%MessagePanel");

    _tractor.Fired += OnFired;
    _tractor.Hit += OnTractorHit;
    _fleet.Fired += OnFired;
    _fleet.InvaderShotDown += OnInvaderShotDown;
    _fleet.Cleared += OnFleetCleared;
    _fleet.Landed += OnFleetLanded;

    _tractor.SetPhysicsProcess(false);
}
```

A `SetPhysicsProcess(false)` leállítja a traktort. Enélkül már az üzenet mögött is lőhetne, és elpazarolná a szalmát. Az Enter indítja el:

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (!@event.IsActionPressed("start"))
    {
        return;
    }

    if (_state == GameState.Waiting)
    {
        _state = GameState.Playing;
        _tractor.SetPhysicsProcess(true);
        StartNextNight();
    }
    else if (_state == GameState.GameOver)
    {
        GetTree().ReloadCurrentScene();
    }
}
```

**Az éjszaka eleje.** Kiírjuk, hányadik éjszaka jön, várunk két másodpercet, aztán jöhet a raj. Az `await` miatt ezt sorban, egy metódusban lehet leírni. A `CreateTimer` egyszer használatos óra, node sem kell hozzá.

```csharp
private async void StartNextNight()
{
    _night++;
    _nightLabel.Text = $"{_night}. éjszaka";
    ShowMessage($"{_night}. éjszaka", "Jönnek!");
    await ToSignal(GetTree().CreateTimer(_nightTitleTime), SceneTreeTimer.SignalName.Timeout);
    _messagePanel.Hide();
    _fleet.Arrive(_night);
}
```

**Az éjszaka közben.** A lelőtt űrlény pontot ér, a találat pedig egy tehénbe kerül. Az `OnTractorHit` elején már nem kell megnézni, van-e még tehén: ha elfogytak, a játék véget ért, és többé nem jön találat.

```csharp
private void OnInvaderShotDown(int points, Vector2 position)
{
    AddScore(points);
    Pop(position);
}

private void OnTractorHit()
{
    Cow cow = (Cow)GetTree().GetNodesInGroup("cows").PickRandom();
    cow.Abduct();

    if (GetTree().GetNodeCountInGroup("cows") == 0)
    {
        EndGame("Elvitték az összes tehenet.");
    }
}
```

**Az éjszaka vége.** Vagy elfogytak az űrlények, vagy leszálltak:

```csharp
private void OnFleetCleared()
{
    GetTree().CallGroup("beams", Node.MethodName.QueueFree);
    StartNextNight();
}

private void OnFleetLanded()
{
    EndGame("Leszálltak a réten.");
}
```

A `CallGroup` a beépített metódusokat is tudja hívni, itt a `QueueFree`-t. A nevét most a `Node.MethodName` adja.

**A játék vége.** Az `EndGame` a levegőben lévő lövéseket is törli. Különben egy eltévedt kukorica a játék vége után is lelőhetné az utolsó űrlényt, és elindulna a következő éjszaka.

```csharp
private void EndGame(string reason)
{
    _state = GameState.GameOver;
    _fleet.Halt();
    _tractor.SetPhysicsProcess(false);
    GetTree().CallGroup("beams", Node.MethodName.QueueFree);
    GetTree().CallGroup("corn", Node.MethodName.QueueFree);

    _bestScore = Mathf.Max(_bestScore, _score);
    ShowMessage("Vége", $"{reason}\n{_score} pont, rekord: {_bestScore}\n\nEnter: új játék");
}
```

Végül a két rövid segítő:

```csharp
private void AddScore(int points)
{
    _score += points;
    _scoreLabel.Text = $"{_score:00000}";
}

private void ShowMessage(string title, string text)
{
    _titleLabel.Text = title;
    _messageLabel.Text = text;
    _messagePanel.Show();
}
```

A tehenek és a szalma éjszakáról éjszakára annyi marad, amennyi volt. Az új játék viszont tiszta lappal indul, mert a `ReloadCurrentScene` az egész scene-t újratölti.

Futtasd. Meddig jutsz?

![Vége](img/game-over.png)

## 6.13. Az anyahajó

Három tehén három hiba. Kell valami, amivel egy rossz éjszakát helyre lehet hozni, de csak annak, aki kockáztat érte.

1. Új scene, a gyökere `Area2D`, a neve `MotherShip`. Mentsd el: `mother_ship.tscn`.
2. Alá egy `Sprite2D` (`mother-ship.svg`), egy `CollisionShape2D` (**RectangleShape2D**, `104` és `40`) és egy `VisibleOnScreenNotifier2D` (**Rect**: `-56`, `-24`, `112`, `48`).
3. **Collision:** a **Layer** 2 (`invaders`), a **Mask** üres.
4. A scriptje ([`MotherShip.cs`](cow-invaders/MotherShip.cs)):

```csharp
using Godot;

/// <summary>Az anyahajó: egyszer átrepül a pálya tetején. Aki lelövi, visszaszerez egy tehenet.</summary>
public partial class MotherShip : Area2D, IHittable
{
    [Signal] public delegate void ShotDownEventHandler(int points, Vector2 position);

    [Export] private float _speed = 170f;
    [Export] private int _points = 200;

    public override void _Ready()
    {
        GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Vector2.Right * _speed * (float)delta;
    }

    public void TakeHit()
    {
        QueueFree();
        EmitSignal(SignalName.ShotDown, _points, GlobalPosition);
    }
}
```

A hajó a képernyőn kívül születik, bal oldalon. A `ScreenExited` ettől még nem szólal meg, mert ahhoz előbb be kell jönnie.

A `Cow.cs` megtanul visszatérni:

```csharp
private Tween _tween;
```

```csharp
public void Abduct()
{
    RemoveFromGroup("cows");
    AddToGroup("abducted_cows");
    Fly(HighAbove);
}

public void Return()
{
    RemoveFromGroup("abducted_cows");
    AddToGroup("cows");
    Fly(Vector2.Zero);
}

private void Fly(Vector2 target)
{
    _light.Show();

    // Ha még az előző útja tart, az itt véget ér.
    _tween?.Kill();
    _tween = CreateTween();
    _tween.TweenProperty(_sprite, "position", target, 1.2).SetTrans(Tween.TransitionType.Sine);
    _tween.TweenCallback(Callable.From(_light.Hide));
}
```

Az elrabolt tehén másik csoportba kerül. Így mindig tudjuk, van-e kit visszahozni.

A `Tween` most mezőbe kerül. Ha a tehenet visszahozod, miközben még fölfelé száll, két `Tween` húzná kétfelé ugyanazt a képet. A `Kill` leállítja az elsőt. A `?.` azért kell, mert az első útnál még nincs mit leállítani.

A `game.tscn` scene-ben a `Game` alá, a `Hud` fölé:

- egy `Marker2D`, a neve `MotherShipStart`, a **Position** `-60` és `84`
- egy `Timer`, a neve `MotherShipTimer`, a **Wait Time** `14`

A `Game.cs` új mezői:

```csharp
[Export] private PackedScene _motherShipScene;
```

```csharp
private Timer _motherShipTimer;
private Marker2D _motherShipStart;
```

A `_Ready` metódusba, a többi `GetNode` és a többi feliratkozás mellé:

```csharp
_motherShipTimer = GetNode<Timer>("MotherShipTimer");
_motherShipStart = GetNode<Marker2D>("MotherShipStart");
```

```csharp
_motherShipTimer.Timeout += OnMotherShipTimerTimeout;
```

Az óra az éjszakával indul, ez a sor a `StartNextNight` végére kerül:

```csharp
_motherShipTimer.Start();
```

A játékkal pedig megáll. Az `EndGame` metódusba, a `_fleet.Halt();` alá:

```csharp
_motherShipTimer.Stop();
```

És két új metódus. Az egyik elindítja a hajót, a másik visszahoz egy tehenet, ha eltaláltad:

```csharp
private void OnMotherShipTimerTimeout()
{
    if (GetTree().GetNodeCountInGroup("abducted_cows") == 0)
    {
        return;
    }

    MotherShip ship = _motherShipScene.Instantiate<MotherShip>();
    ship.Position = _motherShipStart.Position;
    ship.ShotDown += OnMotherShipShotDown;
    AddChild(ship);
}

private void OnMotherShipShotDown(int points, Vector2 position)
{
    AddScore(points);
    Pop(position);

    if (GetTree().GetFirstNodeInGroup("abducted_cows") is Cow cow)
    {
        cow.Return();
    }
}
```

Fordíts, és húzd a `mother_ship.tscn` fájlt a **Mother Ship Scene** mezőre.

Az anyahajó csak akkor jön, ha van kit visszahozni. Aki hibátlanul játszik, sosem látja. Hogy mire jó, azt ki sem kell írni: a kupola alatt ott ül a tehén.

![Az anyahajó](img/mother-ship.png)

## 6.14. Hang

Nyolc hang van a `sounds` mappában. A lejátszást ismered: node, mező, `GetNode`, `Play()`. Az `AudioStreamPlayer` node-ok helye és a hangjuk:

| Szülő | Node | Hang | Hol szólal meg? |
|---|---|---|---|
| `Tractor` | `CornSound` | `corn.wav` | lövéskor, a `_PhysicsProcess` metódusban |
| `Fleet` | `StepSound` | `step.wav` | a `Step` metódusban |
| `Fleet` | `BeamSound` | `beam.wav` | a `Fire` metódusban |
| `Game` | `PopSound` | `pop.wav` | a `Pop` végén |
| `Game` | `MooSound` | `moo.wav` | az `OnTractorHit` metódusban, az `Abduct` után |
| `Game` | `RescueSound` | `rescue.wav` | az `OnMotherShipShotDown` metódusban |
| `Game` | `GameOverSound` | `game-over.wav` | az `EndGame` metódusban |
| `MotherShip` | `AudioStreamPlayer` | `mother-ship.wav` | magától: az **Autoplay** legyen bekapcsolva |

A `PopSound` **Max Polyphony** értéke legyen `3`, hogy két gyors találat hangja ne vágja el egymást.

A lépésé egy kicsit érdekesebb:

```csharp
_stepSound.PitchScale = _stepSound.PitchScale == 1f ? 0.8f : 1f;
_stepSound.Play();
```

A `PitchScale` a hang magassága és sebessége egyszerre. Két érték között váltogatjuk, ebből lesz a dumm-dimm, dumm-dimm. A lassan gyorsuló lépések hangja az eredeti játékban is a feszültség fele volt: a játékos szíve előbb-utóbb felveszi az ütemet.

A többit írd meg egyedül, és hasonlítsd össze a mintaprojekttel.

## Próbáld ki

1. Állítsd a **Max Corn** értékét `1`-re, aztán `10`-re. Melyikkel jobb játszani, és miért?
2. Rajzolj másik bálát a `Shape` tömbbe. Lehet hosszabb is, csak minden `#` egy csomó.
3. Kapcsold be a `beam.tscn` maszkjában a 2-es réteget is, és nézd egy darabig, lövés nélkül. Mi történik az űrlényekkel, és miért? Utána kapcsold vissza.
4. Vedd ki a `TakeHit` metódusból a `RemoveFromGroup` sort, és lődd le az összes űrlényt. Melyik metódusban jön a hiba, és miért nem jön új éjszaka?
5. Rajzolj egy negyedik fajtát, akár csak egy átszínezett csészealjat, és tedd be a **Rows** listába. Kell hozzá új kód?
6. A tehenek most némán legelnek. Fél percenként bőgjön egyet valamelyik, és a kép közben ugorjon egy kicsit. Kell hozzá egy `Timer` és egy `Tween`.

## Ellenőrizd

- ☐ A traktor arra néz, amerre utoljára ment, és mindkét irányban a csövéből lő.
- ☐ Egyszerre legfeljebb két kukorica van a levegőben, és a traktor gurulása nem téríti el őket.
- ☐ A saját lövésed nem találja el a traktort, az űrlényeké nem találja el őket.
- ☐ A raj akkor is a kép széléig megy, ha a szélső oszlopai elfogytak.
- ☐ Az utolsó űrlény sokkal gyorsabb, mint az első ötven.
- ☐ Villogás közben a traktort nem éri újabb baj.
- ☐ A szalmán ott marad a lyuk, ahová lőttek, és a következő éjszakán is.
- ☐ Az anyahajó csak elrabolt tehén esetén jön.
- ☐ El tudod mondani, mi a különbség a layer és a mask között.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| A kukorica átrepül az űrlényeken. | Rossz a **Mask** vagy a **Layer**, vagy hiányzik a `CollisionShape2D`. | Nézd végig a 6.7. pont táblázatát, és kapcsold be a **Visible Collision Shapes** nézetet. |
| Az űrlények maguktól pukkannak ki, a traktort pedig nem éri baj. | A `beam.tscn` maszkja a másolás után a kukoricáé maradt. | **Mask:** 1 és 3. |
| Néha nem lehet lőni. | A `beam.tscn` is a `corn` csoportban van. | A **Groups** fülön vedd ki belőle. |
| `NullReferenceException` az `Invader` `_Ready` metódusában | A `Kind` üres. | Az `invader.Kind = kind;` az `AddChild` előtt legyen, és a **Rows** listában ne maradjon üres elem. |
| `IndexOutOfRangeException` az `Invader` `_Ready` metódusában | Az egyik `.tres` fájlban üres a **Frames**. | Két kép mindháromba. |
| `InvalidOperationException: Sequence contains no elements` a `Step`, vagy `ArgumentOutOfRangeException` a `Fire` metódusban, újra és újra | A raj üresen is lép és lő tovább. | Kell a `Halt()` az `OnInvaderShotDown` metódusba, és a `RemoveFromGroup` a `TakeHit` metódusba. |
| Nem jelenik meg egyetlen űrlény sem. | Üres a **Rows**, vagy a 6.12. pont után senki sem hívja az `Arrive` metódust. | Öt elem a **Rows** listába, `_fleet.Arrive(_night);` a `StartNextNight` metódusba. |
| A pattogatott kukorica nem látszik. | Nincs `Emitting = true`, vagy üres a **Texture**. | Nézd meg a `Pop` végét és a `popcorn.tscn` beállításait. |
| A rajzok elmosódottak. | A **Default Texture Filter** még **Linear**. | **Nearest**, a 6.2. pont 4. lépése. |
| A bálák a szerkesztőben üresek. | A csomókat a `_Ready` rakja le. | Ez nem hiba. Futtasd a játékot. |

## Ha tovább építenéd

- **Rekord fájlban:** a Snake `SaveData` osztálya szinte változtatás nélkül átvehető.
- **Cikcakkos sugár:** egy új lövedék, amely oldalra is kileng. A `beam.tscn` másolata, saját scripttel.
- **Páncélos űrlény:** két találat kell hozzá. Az `InvaderKind` kap egy új számot, a `TakeHit` pedig számol.
- **Új szalma:** minden ötödik éjszaka után új bálák érkeznek.
- **Két traktor:** egy billentyűzeten, közös tehenekkel. A Pong ütője már megmutatta, hogyan kap egy scene más-más műveleteket.

## Merre tovább?

- [Groups](https://docs.godotengine.org/en/4.8/tutorials/scripting/groups.html): a csoportokról bővebben
- [Physics introduction](https://docs.godotengine.org/en/4.8/tutorials/physics/physics_introduction.html): rétegek és maszkok, kettes számrendszerben is
- [Using Area2D](https://docs.godotengine.org/en/4.8/tutorials/physics/using_area_2d.html): mire jó még egy terület
- [2D particle systems](https://docs.godotengine.org/en/4.8/tutorials/2d/particle_systems_2d.html): szikra, füst, eső
- A következő fejezet: **7. Aknakereső**. Egyetlen kattintás, és fél pálya felnyílik: megnézzük, hogyan hívja egy metódus saját magát.
