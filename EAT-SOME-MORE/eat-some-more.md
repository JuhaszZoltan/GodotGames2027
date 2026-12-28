# 12. Tower defense: Egyél még!

Búcsú van a faluban, és busszal jön az egész megye. Mindenki éhes. Az út végén ott a spájz, benne tíz üveg lekvár, télire. Aki éhesen ér oda, kinyit egyet. Szerencsére az út mentén laknak a nagymamák.

![Béla bácsi üzente, hogy csak beugrik](img/game.png)

**Tower defense**, azaz toronyvédelem: valakik jönnek egy úton, te tornyokat építesz mellé, és azok maguktól lőnek. A tieid kendőt viselnek, és pogácsát dobnak. A műfaj őse a *Rampart* 1990-ből, egy játéktermi gép, ahol a két ostrom között gyorsan be kellett foltozni a várfalat. Utána évekig rajongók készítették a legjobbakat, más játékok pályaszerkesztőjével. Aztán jött egy kert, tele zombikkal és borsóvető növényekkel, és onnantól a nagymamák is ismerték.

A játékos itt mást csinál, mint eddig. Nem ugrál, nem céloz, hanem berendez valamit, aztán hátradől, és nézi, bevált-e. A programnak emiatt magától kell működnie: a vendég megy, a nagymama észreveszi, a pogácsa odatalál. Te csak azt döntöd el, ki hol álljon.

**C#-elemek, amelyek előkerülnek:**

- [`record`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record), alapértelmezett paraméterekkel
- [LINQ: `SelectMany`, `OrderBy`, `MaxBy`, `Take`, `Sum`](https://learn.microsoft.com/dotnet/csharp/linq/)
- [`Queue<T>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1): `TryPeek`, vagyis megnézni, ki a következő, anélkül hogy kivennénk
- [`Dictionary<TKey, TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2): `GetValueOrDefault`
- [`enum`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum) és [`switch` kifejezés](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/switch-expression)
- [lambda, amely megjegyzi a külső változót](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions)
- [metódus egy tulajdonságban: `Func<…>`](https://learn.microsoft.com/dotnet/csharp/programming-guide/delegates/using-delegates)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **hullám** (*wave*) | Egyszerre érkező ellenfelek csapata. Két hullám között lehet építkezni. Nálunk a hullám busszal jön. |
| **`Path2D`**, **`Curve2D`** | Egy út, és a görbe, amely leírja az alakját. |
| **`PathFollow2D`** | Az úton haladó node. Annyit tud, hogy hány képpontnál tart. |
| **`Line2D`** | Vonal sok pontból, vastagsággal és textúrával. |
| **Y Sort** | Aki lejjebb áll a képernyőn, az van elöl. |
| **célzási szabály** (*targeting*) | Kit válasszon a torony, ha többen vannak a közelében? |
| **területre ható** (*splash*) | Annak is jut belőle, aki a célpont mellett áll. |
| **`Engine.TimeScale`** | Az egész játék sebessége egyetlen számban. |

## 12.1. A terv

- A vendégek a buszmegállótól a spájzig mennek. Aki útközben jóllakik, megköszöni, és elmegy.
- A köszönet **dicséret**, és a dicséret pénz: abból jön új nagymama, és attól lesz jobb, aki már itt van.
- Aki éhesen ér a spájzig, megeszik egy üveg lekvárt. A nagyobbak többet. Ha elfogyott a tíz üveg, vége.
- Tizenkét busz jön. A következő csak akkor indul, ha szólsz neki.
- Négyféle nagymama van, mindegyiknek három szintje. A mezőn, ahol áll, más már nem fér el.

![Tizenkét busz](img/guest-flow.svg)

És hogy ki kivel beszél:

![Ki kivel beszél?](img/roles.svg)

Nézd meg az alsó sort! A `Grandma` megkeresi, ki van a közelében, és elhajít egy adagot. A `Dish` repül, és szól a vendégnek, hogy egyen. A `Game` ebből semmit sem lát. Ő akkor tudja meg, hogy valaki jóllakott, amikor a vendég megköszöni.

## 12.2. Új projekt és beállítások

1. **Project Name:** `EatSomeMore`, **Renderer:** **Compatibility**.
2. A mintaprojektből másold át az `images`, a `fonts` és a `sounds` mappát, meg a `kitchen_theme.tres` és a három `.json` fájlt.
3. **Project Settings > Display > Window**: a **Stretch > Mode** **canvas_items**. A **Stretch > Aspect** marad **keep**, mert a faluból sem többet, sem kevesebbet nem akarunk mutatni.
4. **GUI > Theme**: a **Custom** mezőbe a `kitchen_theme.tres`.
5. Új scene, a gyökere **2D Scene**, a neve `Game`. Mentsd el: `game.tscn`. Ez a főscene.

## 12.3. A falu

### A rét

1. Új scene, a gyökere **2D Scene**, a neve `Village`. Mentsd el: `village.tscn`.
2. Alá egy `Sprite2D`, a neve `Meadow`, a **Texture** a `meadow.svg`. Az **Offset > Centered** kikapcsolva, az **Ordering > Z Index** `-2`.
3. Még egy gyerek: `Node2D`, a neve `Decorations`. Alá `Sprite2D` node-ok:

| Node | Texture | Position | Offset > Offset |
|---|---|---|---|
| `Pantry` | `pantry.svg` | `1052`, `192` | `0`, `-90` |
| `BusStop` | `bus.svg` | `98`, `96` | `0`, `-40` |
| `PlumTree`, `PlumTree2`, `PlumTree3` | `plum-tree.svg` | `48`, `344`; `864`, `120`; `928`, `152` | `0`, `-46` |
| `Well` | `well.svg` | `736`, `120` | `0`, `-39` |
| `Haystack`, `Haystack2` | `haystack.svg` | `800`, `80`; `480`, `472` | `0`, `-31` |
| `Pond` | `pond.svg` | `288`, `72` | `0`, `-26` |
| `Sunflowers`, `Sunflowers2`, `Sunflowers3` | `sunflowers.svg` | `1120`, `344`; `1120`, `472`; `32`, `472` | `0`, `-34` |

A fákat és a virágokat **Ctrl+D**-vel másold.

Miért kell mindegyiknek **Offset**? Mert a képet feljebb tolja, és így a node helye nem a fa közepén lesz, hanem a tövében. Erre épül a következő beállítás. A `Village` és a `Decorations` node-on is kapcsold be: **Ordering > Y Sort Enabled**.

Az **Y Sort** a gyerekeket az `y` értékük szerint rajzolja ki. Akinek lejjebb van a lába, az van közelebb hozzánk, tehát ő takarja a másikat. A `Decorations` azért kell a listára, mert különben az egész egyetlen tömbként menne a sorba. Így viszont a fák, a vendégek és később a nagymamák is egy közös sorban állnak majd, és nem kell azon gondolkodni, ki kerüljön kinek a mellkasa elé.

### Az út

A buszt és a spájzt már látod. A kettőt egy út köti össze. A `Village` alá, a `Decorations` után egy `Path2D`, a neve `Road`, és ezen is kapcsold be az **Y Sort Enabled** mezőt. Az **Inspector** ablakban már van benne egy üres `Curve2D`.

A nézet fölött új gombok jelentek meg. Válaszd az **Add Point (in empty space)** eszközt, és kattints hétszer: a busztól a spájzig, hullámvonalban. Az út egyelőre szögletes, mint egy félig összecsukott colstok. Vissza a **Select Points** eszközhöz, aztán tartsd nyomva a **Shift**et, és húzd el valamelyik pontot. A pont a helyén marad, de két fogantyú nő belőle, és az út kikerekedik.

![Hét pont, a legtöbbnek két fogantyúja](img/path-editor.png)

Ha megvolt a játék, nyisd le a **Curve > Points** listát, és írd be a pontos számokat:

| Pont | Position | In | Out |
|---|---|---|---|
| 0 | `124`, `104` | | `0`, `120` |
| 1 | `240`, `416` | `-110`, `0` | `90`, `0` |
| 2 | `368`, `256` | `0`, `90` | `0`, `-90` |
| 3 | `496`, `96` | `-90`, `0` | `90`, `0` |
| 4 | `624`, `256` | `0`, `-90` | `0`, `90` |
| 5 | `752`, `416` | `-90`, `0` | `180`, `0` |
| 6 | `1052`, `196` | `0`, `160` | |

Az **In** és az **Out** a ponthoz képest értendő: innen érkezik, és arra indul tovább. Minél hosszabb a fogantyú, annál nagyobb ívet vesz.

> Más út is jó, csak akkor más játék lesz belőle. A buszok létszáma ehhez az úthoz készült, és egy rövidebb úton a vendégek hamarabb érnek a lekvárhoz.

### Hogy látsszon is

A `Path2D` a játékban láthatatlan. Rajzoljunk rá két vonalat, egy szélesebb sötétet, és fölé egy keskenyebb világosat. A `Meadow` után, a `Decorations` elé két `Line2D` kerül, testvérnek:

| Tulajdonság | `RoadEdge` | `RoadSurface` |
|---|---|---|
| **Width** | `72` | `60` |
| **Default Color** | `b88f54` | |
| **Fill > Texture**, **Texture Mode** | | `road.svg`, **Tile** |
| **Texture > Repeat** | | **Enabled** |
| **Capping > Joint Mode**, **Begin Cap Mode**, **End Cap Mode** | **Round** | **Round** |
| **Ordering > Z Index** | `-1` | `-1` |

A pontjaikat nem kattintgatjuk végig még egyszer. Script a `Village` node-ra (`Village.cs`):

```csharp
using Godot;

/// <summary>A falu: az út, és ami mellette van.</summary>
public partial class Village : Node2D
{
    public override void _Ready()
    {
        Vector2[] points = GetNode<Path2D>("Road").Curve.GetBakedPoints();
        GetNode<Line2D>("RoadEdge").Points = points;
        GetNode<Line2D>("RoadSurface").Points = points;
    }
}
```

A `GetBakedPoints` „kisütve” adja az utat: legfeljebb ötképpontonként egy pont, tehát elég sűrűn ahhoz, hogy egyenes szakaszokból is gömbölyűnek látsszon. Ha később arrébb húzod az utat, a két vonal megy utána.

A `game.tscn` scene-ben illeszd be a `Game` alá a `village.tscn` scene-t, és futtasd. Szép, csendes falu. Használd ki.

## 12.4. Az első vendég

### Kik jönnek?

A vendégek adatai a `guests.json` fájlban vannak. Az első:

```json
{
  "id": "hiker",
  "name": "Kiránduló",
  "thanks": [ "Isteni volt!", "Elkérem a receptet!", "Innen már csak gurulok." ],
  "hunger": 28, "speed": 58, "praise": 6
}
```

A `hunger` azt mondja meg, hány falattól lakik jól, a `speed` a sebessége, a `praise` pedig az, amennyi dicséretet itt hagy. A hozzá tartozó `GuestKind.cs`:

```csharp
using System.Linq;

/// <summary>Egy vendégfajta adatai.</summary>
/// <param name="Id">Erre hivatkozik a buszok listája, és ez a képe neve is.</param>
/// <param name="Name">Így hívjuk.</param>
/// <param name="Thanks">Amiket mondani szokott, ha jóllakott.</param>
/// <param name="Hunger">Ennyi falattól lakik jól.</param>
/// <param name="Speed">A sebessége, képpont másodpercenként.</param>
/// <param name="Praise">Ennyi dicséretet hagy itt, ha jóllakott.</param>
/// <param name="Jars">Ennyi üveg lekvárt eszik meg, ha éhesen ér a spájzig.</param>
/// <param name="Leftover">Ennyi falatot hagy ott minden adagból.</param>
public record GuestKind(
    string Id, string Name, string[] Thanks,
    int Hunger, float Speed, int Praise, int Jars = 1, int Leftover = 0)
{
    public static GuestKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<GuestKind[]>("res://guests.json");
    }

    public static GuestKind Get(string id)
    {
        return All.Single(kind => kind.Id == id);
    }
}
```

Az utolsó két paraméternek van alapértéke, ezért a kirándulónál nem kell leírni, hogy egy üveget eszik, és nem hagy ott semmit. Csak az szól róla, aki más.

A beolvasó most is ugyanaz a `JsonFile.cs`, mint a zokniknál. Másold át, változtatás nélkül:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;

/// <summary>A projekt adatfájljainak beolvasása. Elgépelt vagy ismétlődő névnél hibát dob.</summary>
public static class JsonFile
{
    private static readonly JsonSerializerOptions StrictOptions = new(JsonSerializerOptions.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    public static T Load<T>(string path)
    {
        string json = FileAccess.GetFileAsString(path);
        return JsonSerializer.Deserialize<T>(json, StrictOptions);
    }
}
```

### Végig az úton

1. Új scene, a gyökere `PathFollow2D`, a neve `Guest`. Mentsd el: `guest.tscn`. A **Rotates** és a **Loop** legyen kikapcsolva.
2. Alá egy `Sprite2D`, a neve `Picture`, a **Texture** a `hiker.svg`.
3. A scriptje (`Guest.cs`):

```csharp
using Godot;

/// <summary>Egy vendég: végigmegy az úton.</summary>
public partial class Guest : PathFollow2D
{
    public GuestKind Kind { get; set; }

    public override void _Ready()
    {
        Sprite2D picture = GetNode<Sprite2D>("Picture");
        picture.Texture = GD.Load<Texture2D>($"res://images/{Kind.Id}.svg");
        picture.Offset = Vector2.Up * picture.Texture.GetHeight() / 2;
    }

    public override void _PhysicsProcess(double delta)
    {
        Progress += Kind.Speed * (float)delta;

        if (ProgressRatio >= 1)
        {
            QueueFree();
        }
    }
}
```

A `PathFollow2D` helyét nem te állítod. Te azt mondod meg, *mennyit tett meg*, és ő odaáll. Ez a `Progress`, képpontban:

![A megtett út és a hely](img/path.svg)

- **A Rotates** kanyarban elforgatná a vendéget az út irányába. Autónál jó. A kiránduló viszont hason csúszna a spájzig.
- **A Loop** a végén visszatenné az elejére. Aki egyszer megette a lekvárt, ne jöjjön még egyszer.
- **A `ProgressRatio`** ugyanaz, mint a `Progress`, csak 0 és 1 között. A végén nem kell tudni, milyen hosszú volt az út.
- **A képet a script tolja feljebb**, a magassága felével. A birkózó magasabb, mint az unoka, de a talpa mindkettőnek az úton van.

### A menetrend

A `buses.json` első busza:

```json
{
  "news": "Az első buszon csak kirándulók ülnek.",
  "groups": [
    { "guest": "hiker", "count": 5, "gap": 2.6 }
  ]
}
```

Egy buszon csoportok ülnek, egy csoportban egyforma vendégek. `BusGroup.cs`:

```csharp
/// <summary>Egyforma vendégek egy csoportja a buszon.</summary>
/// <param name="Guest">A vendégfajta azonosítója.</param>
/// <param name="Count">Ennyien vannak.</param>
/// <param name="Gap">Ennyi másodpercenként száll le egy.</param>
/// <param name="Start">Az első ennyi másodperc múlva száll le.</param>
public record BusGroup(string Guest, int Count, double Gap, double Start = 0);
```

`Bus.cs`:

```csharp
/// <summary>Egy busz: egyszerre ennyi vendég érkezik.</summary>
/// <param name="News">Amit a faluban beszélnek róla.</param>
/// <param name="Groups">Akik rajta ülnek.</param>
public record Bus(string News, BusGroup[] Groups)
{
    public static Bus[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<Bus[]>("res://buses.json");
    }
}
```

A két csoport tagjai egymás közé keveredve szállnak le. Hogyan lesz a csoportokból egyetlen sor?

![Két csoportból egy várósor](img/timetable.svg)

A `village.tscn` scene-ben a `BusStop` node kap egy scriptet (`BusStop.cs`):

```csharp
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A buszmegálló: a menetrend szerint leszállnak a vendégek.</summary>
public partial class BusStop : Sprite2D
{
    [Signal] public delegate void GuestArrivedEventHandler(Guest guest);

    [Export] private PackedScene _guestScene;

    private readonly Queue<Arrival> _arrivals = [];
    private double _time;

    public bool IsEmpty => _arrivals.Count == 0;

    public override void _PhysicsProcess(double delta)
    {
        _time += delta;

        while (_arrivals.TryPeek(out Arrival arrival) && arrival.Time <= _time)
        {
            _arrivals.Dequeue();
            Guest guest = _guestScene.Instantiate<Guest>();
            guest.Kind = arrival.Kind;
            EmitSignal(SignalName.GuestArrived, guest);
        }
    }

    public void Welcome(Bus bus)
    {
        _time = 0;

        foreach (Arrival arrival in GetArrivals(bus))
        {
            _arrivals.Enqueue(arrival);
        }
    }

    /// <summary>Ki mikor száll le, időrendben.</summary>
    private static IEnumerable<Arrival> GetArrivals(Bus bus)
    {
        return bus.Groups
            .SelectMany(group => Enumerable.Range(0, group.Count)
                .Select(i => new Arrival(group.Start + i * group.Gap, GuestKind.Get(group.Guest))))
            .OrderBy(arrival => arrival.Time);
    }

    private record Arrival(double Time, GuestKind Kind);
}
```

- **A `GetArrivals`** kiszámolja mindenkinek az idejét, még mielőtt az első vendég leszállna. A csoportonként elkészült listákat a `SelectMany` összefűzi, az `OrderBy` időrendbe rakja.
- **A `_PhysicsProcess`** csak a sor elejét nézi. Ha annak eljött az ideje, leszáll. Ha nem, a többivel sem kell törődni, mert ők még később jönnek.
- **Miért `while`, és miért nem `if`?** Mert ketten is érkezhetnek ugyanabban a pillanatban. A negyedik busznál a hetedik másodpercben ez meg is történik.
- **Az `Arrival`** az osztály belsejében van, `private` szóval. Másnak nincs vele dolga.
- **A `BusStop` csak létrehozza a vendéget**, és szól róla. Hogy hová kerüljön, azt nem ő dönti el.

Fordíts, és húzd a `guest.tscn` fájlt a **Guest Scene** mezőbe.

### Leszállás

A `Village` kap egy mezőt és egy metódust. Az egész fájl:

```csharp
using Godot;

/// <summary>A falu: az út, és ami mellette van.</summary>
public partial class Village : Node2D
{
    private Path2D _road;

    public override void _Ready()
    {
        _road = GetNode<Path2D>("Road");

        Vector2[] points = _road.Curve.GetBakedPoints();
        GetNode<Line2D>("RoadEdge").Points = points;
        GetNode<Line2D>("RoadSurface").Points = points;
    }

    public void AddGuest(Guest guest)
    {
        _road.AddChild(guest);
    }
}
```

Végül script a `Game` node-ra (`Game.cs`):

```csharp
using Godot;

/// <summary>A játék: ő köti össze a többieket.</summary>
public partial class Game : Node2D
{
    private Village _village;
    private BusStop _busStop;

    public override void _Ready()
    {
        GuestKind.Load();
        Bus.Load();

        _village = GetNode<Village>("Village");
        _busStop = GetNode<BusStop>("Village/Decorations/BusStop");

        _busStop.GuestArrived += OnBusStopGuestArrived;

        _busStop.Welcome(Bus.All[0]);
    }

    private void OnBusStopGuestArrived(Guest guest)
    {
        _village.AddGuest(guest);
    }
}
```

Futtasd! Öten szállnak le, végigsétálnak, és eltűnnek a spájzban. Nézd meg a kirándulókat a kanyarokban: aki lejjebb jár, az van elöl. Ezt az **Y Sort** csinálja, nem mi.

## 12.5. Az első nagymama

### Mit tud?

A `grandmas.json` elején Rózsi néni áll:

```json
{
  "id": "rozsi",
  "name": "Rózsi néni",
  "dish": "scone",
  "about": "Pogácsát dob, szaporán. Egyszerre egy vendéget etet.",
  "sayings": [ "Egyél még!" ],
  "levels": [
    { "price": 50, "range": 120, "wait": 0.7, "portion": 8 },
    { "price": 50, "range": 130, "wait": 0.6, "portion": 11 },
    { "price": 100, "range": 140, "wait": 0.5, "portion": 15 }
  ]
}
```

A szintek három sora ugyanazokból az adatokból áll. `GrandmaLevel.cs`:

```csharp
/// <summary>Mit tud egy nagymama egy adott szinten.</summary>
/// <param name="Price">Ennyi dicséretbe kerül.</param>
/// <param name="Range">Ilyen messzire ér el.</param>
/// <param name="Wait">Ennyi másodperc telik el két adag között.</param>
/// <param name="Portion">Ennyi falat egy adag.</param>
/// <param name="Splash">Ekkora körben jut belőle másnak is.</param>
/// <param name="Slowdown">Ennyivel lassítja a vendégeket: 0.4 = 40 százalék.</param>
public record GrandmaLevel(
    int Price, float Range, double Wait, int Portion = 0, float Splash = 0, float Slowdown = 0);
```

`GrandmaKind.cs`:

```csharp
/// <summary>Egy nagymama adatai.</summary>
/// <param name="Id">A képe neve.</param>
/// <param name="Name">Így szólítják.</param>
/// <param name="Dish">A képe annak, amit dob. A kíváncsi nagymama semmit sem dob.</param>
/// <param name="About">Egy mondat arról, hogy mit tud.</param>
/// <param name="Sayings">Amiket mondani szokott.</param>
/// <param name="Levels">A szintjei. Az elsőn kezd.</param>
public record GrandmaKind(
    string Id, string Name, string Dish, string About, string[] Sayings, GrandmaLevel[] Levels)
{
    public static GrandmaKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<GrandmaKind[]>("res://grandmas.json");
    }
}
```

### Éhség

A vendég eddig csak ment. Most már eszik is, és látszik, mennyire van tele. A `guest.tscn` scene-ben a `Guest` alá egy `Node2D`, a neve `HungerBar`, a **Visible** kikapcsolva. A scriptje (`HungerBar.cs`):

```csharp
using Godot;

/// <summary>Kis csík a vendég feje fölött: mennyire lakott már jól.</summary>
public partial class HungerBar : Node2D
{
    private static readonly Rect2 Frame = new(-20, -4, 40, 8);

    [Export] private Color _backColor = Colors.White;
    [Export] private Color _fillColor = Colors.Orange;

    private float _fullness;

    public override void _Draw()
    {
        DrawRect(Frame, _backColor);
        Rect2 fill = Frame.Grow(-2);
        fill.Size *= new Vector2(_fullness, 1);
        DrawRect(fill, _fillColor);
    }

    public void ShowFullness(float fullness)
    {
        _fullness = fullness;
        Show();
        QueueRedraw();
    }
}
```

Fordíts, és állítsd be a két színt: **Back Color** `4a2a1f`, **Fill Color** `ffa833`.

A `Guest.cs` alaposan megnőtt:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy vendég: végigmegy az úton, és közben eszik.</summary>
public partial class Guest : PathFollow2D
{
    private const string GroupName = "guests";

    private Sprite2D _picture;
    private HungerBar _hungerBar;
    private int _eaten;

    public GuestKind Kind { get; set; }

    /// <summary>Ennyi falat fér még belé.</summary>
    public int Hunger => Kind.Hunger - _eaten;

    /// <summary>Ide érkezik az étel: a szájához.</summary>
    public Vector2 Mouth => GlobalPosition + Vector2.Up * 40;

    public override void _Ready()
    {
        AddToGroup(GroupName);
        _picture = GetNode<Sprite2D>("Picture");
        _picture.Texture = GD.Load<Texture2D>($"res://images/{Kind.Id}.svg");
        _hungerBar = GetNode<HungerBar>("HungerBar");

        float height = _picture.Texture.GetHeight();
        _picture.Offset = Vector2.Up * height / 2;
        _hungerBar.Position = Vector2.Up * (height + 6);
    }

    public override void _PhysicsProcess(double delta)
    {
        Progress += Kind.Speed * (float)delta;

        if (ProgressRatio >= 1)
        {
            QueueFree();
        }
    }

    /// <summary>A közelben lévő éhes vendégek.</summary>
    public static IEnumerable<Guest> FindNear(Node2D center, float distance)
    {
        return center.GetTree().GetNodesInGroup(GroupName)
            .Cast<Guest>()
            .Where(guest => guest.GlobalPosition.DistanceTo(center.GlobalPosition) <= distance);
    }

    public void Eat(int portion)
    {
        if (Hunger <= 0)
        {
            return;
        }

        _eaten += portion;
        float fullness = Math.Min(1, (float)_eaten / Kind.Hunger);
        _hungerBar.ShowFullness(fullness);
        CreateTween().TweenProperty(_picture, "scale:x", 1 + 0.4 * fullness, 0.15);

        if (Hunger <= 0)
        {
            Leave();
        }
    }

    /// <summary>Jóllakott: kiszáll a sorból, és boldogan eltűnik.</summary>
    private void Leave()
    {
        RemoveFromGroup(GroupName);
        SetPhysicsProcess(false);
        _hungerBar.Hide();

        Tween tween = CreateTween();
        tween.TweenProperty(this, "modulate:a", 0f, 0.5).SetDelay(0.9);
        tween.Finished += QueueFree;
    }
}
```

- **A csoport** a `guests`. Aki benne van, az éhes, és etetni kell. A `Leave` első dolga, hogy kivegye belőle. Nélküle a nagymama olyanra is pazarolná a pogácsát, aki már búcsúzik.
- **A `FindNear`** `static`, mert nem egy vendég dolga, hanem az összesé. Ezt fogja használni a nagymama, később a leves is.
- **A `Hunger`** nincs tárolva. Kiszámoljuk abból, amennyit eddig evett, így a kettő sosem mondhat ellent egymásnak.
- **A `(float)_eaten / Kind.Hunger`** elején kell a `(float)`. Két egész szám hányadosa itt az utolsó falatig 0 lenne, és a csík végig üres maradna.
- **Az evéstől hízik**, akár negyven százalékkal. A csíkot látni kell, ezt viszont érezni.

### A pogácsa

1. Új scene, a gyökere `Sprite2D`, a neve `Dish`. Mentsd el: `dish.tscn`. A **Texture** a `scone.svg`, a **Z Index** `5`, hogy mindenki feje fölött repüljön.
2. A scriptje (`Dish.cs`):

```csharp
using System;
using Godot;

/// <summary>Egy adag étel a levegőben. Mindig ugyanannyi idő alatt ér oda.</summary>
public partial class Dish : Sprite2D
{
    private const double FlightTime = 0.4;
    private const float ArcHeight = 46;

    private GrandmaLevel _level;
    private Guest _guest;
    private Vector2 _start;
    private Vector2 _goal;
    private double _time;

    public void SetUp(string image, GrandmaLevel level, Guest guest)
    {
        Texture = GD.Load<Texture2D>($"res://images/{image}.svg");
        _level = level;
        _guest = guest;
    }

    public override void _Ready()
    {
        _start = GlobalPosition + Vector2.Up * 30;
        _goal = _guest.Mouth;
        GlobalPosition = _start;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsInstanceValid(_guest))
        {
            _goal = _guest.Mouth;
        }

        _time = Math.Min(_time + delta, FlightTime);
        float progress = (float)(_time / FlightTime);
        float height = ArcHeight * MathF.Sin(MathF.PI * progress);
        GlobalPosition = _start.Lerp(_goal, progress) + Vector2.Up * height;

        if (progress >= 1)
        {
            Serve();
            QueueFree();
        }
    }

    private void Serve()
    {
        if (IsInstanceValid(_guest))
        {
            _guest.Eat(_level.Portion);
        }
    }
}
```

![Így lesz az egyenesből ív](img/dish.svg)

A `Lerp` két pont között egyenesen és egyenletesen halad. Ehhez adjuk hozzá a magasságot: a szinusz 0-ról indul, félúton 1, a végén megint 0. A kettő együtt egy dobás. Fizikai motor nem kell hozzá.

**A célpont közben mozog**, ezért a `_goal` minden lépésben frissül. A pogácsa így mindig odatalál. Egy tapasztalt nagymama nem szokott mellédobni.

**Az `IsInstanceValid`** azt kérdezi meg, él-e még a node. Előfordul, hogy a pogácsa még repül, a vendég pedig közben belép a spájzba, és ezzel törlődik. A C# változó ettől még nem lesz `null`, csak egy olyan objektumra mutat, amely mögül kihúzták a node-ot. Ha hozzányúlsz, `ObjectDisposedException` a jutalom.

### Rózsi néni

1. Új scene, a gyökere **2D Scene**, a neve `Grandma`. Mentsd el: `grandma.tscn`.
2. Alá egy `Sprite2D`, a neve `Picture`, a **Texture** a `rozsi.svg`, az **Offset > Offset** `0` és `-18`.
3. A scriptje (`Grandma.cs`):

```csharp
using System.Linq;
using Godot;

/// <summary>Egy nagymama: aki a közelébe ér, azt megeteti vagy kifaggatja.</summary>
public partial class Grandma : Node2D
{
    [Export] private PackedScene _dishScene;

    private Sprite2D _picture;
    private double _wait;

    public GrandmaKind Kind { get; set; }
    public GrandmaLevel Level => Kind.Levels[0];

    public override void _Ready()
    {
        _picture = GetNode<Sprite2D>("Picture");
        _picture.Texture = GD.Load<Texture2D>($"res://images/{Kind.Id}.svg");
        Hop();
    }

    public override void _PhysicsProcess(double delta)
    {
        _wait -= delta;
        Guest[] guests = [.. Guest.FindNear(this, Level.Range)];

        if (_wait <= 0 && guests.Length > 0)
        {
            _wait = Level.Wait;
            Hop();
            Throw(guests.MaxBy(guest => guest.Progress));
        }
    }

    private void Throw(Guest guest)
    {
        Dish dish = _dishScene.Instantiate<Dish>();
        dish.SetUp(Kind.Dish, Level, guest);
        AddChild(dish);
    }

    private void Hop()
    {
        Tween tween = CreateTween();
        tween.TweenProperty(_picture, "scale", new Vector2(1.12f, 0.88f), 0.06);
        tween.TweenProperty(_picture, "scale", new Vector2(0.94f, 1.08f), 0.08);
        tween.TweenProperty(_picture, "scale", Vector2.One, 0.1);
    }
}
```

4. Fordíts, és húzd a `dish.tscn` fájlt a **Dish Scene** mezőbe.

A `_wait` akkor is csökken, ha nincs kit etetni. A nagymama ilyenkor már kézben tartja a következő pogácsát, és az első vendég, aki belép a körbe, azonnal kapja.

**A `MaxBy(guest => guest.Progress)`** azt választja, aki a legtovább jutott, vagyis a lekvárhoz a legközelebb van. Ha csak egy szabályod lehet, ez legyen az.

### A helyére

A falu 18 × 8 mezőből áll, egy mező 64 képpont. A `Village` új állandója és metódusa:

```csharp
private const float CellSize = 64;
```

```csharp
public static Vector2 GetCenter(Vector2I cell)
{
    return ((Vector2)cell + new Vector2(0.5f, 0.5f)) * CellSize;
}
```

A `Game` új mezője:

```csharp
[Export] private PackedScene _grandmaScene;
```

A `_Ready` metódusban a `GuestKind.Load();` alá:

```csharp
GrandmaKind.Load();
```

és a `_busStop.Welcome` elé:

```csharp
Build(GrandmaKind.All[0], new Vector2I(4, 4));
```

A metódus:

```csharp
private void Build(GrandmaKind kind, Vector2I cell)
{
    Grandma grandma = _grandmaScene.Instantiate<Grandma>();
    grandma.Kind = kind;
    grandma.Position = Village.GetCenter(cell);
    _village.AddChild(grandma);
}
```

Fordíts, húzd a `grandma.tscn` fájlt a **Grandma Scene** mezőbe, és futtasd.

![Az első adag](img/first-grandma.png)

Rózsi néni dob, a kirándulók esznek és gömbölyödnek. Az első öt vendéget egyedül is jóllakatja. Írd át a `Bus.All[0]`-t `Bus.All[1]`-re, és nézd meg a második buszt is: a kilencből már csak kettő megy el tele hassal.

## 12.6. Dicséret és lekvár

### Aki elmegy, szóljon

A `Guest` két jelzést kap:

```csharp
[Signal] public delegate void SatisfiedEventHandler();
[Signal] public delegate void ReachedPantryEventHandler();
```

Az egyiket az út végén küldi el, a másikat akkor, amikor jóllakott:

```csharp
public override void _PhysicsProcess(double delta)
{
    Progress += Kind.Speed * (float)delta;

    if (ProgressRatio >= 1)
    {
        RemoveFromGroup(GroupName);
        EmitSignal(SignalName.ReachedPantry);
        QueueFree();
    }
}

/// <summary>Jóllakott: kiszáll a sorból, és boldogan eltűnik.</summary>
private void Leave()
{
    RemoveFromGroup(GroupName);
    SetPhysicsProcess(false);
    _hungerBar.Hide();
    EmitSignal(SignalName.Satisfied);

    Tween tween = CreateTween();
    tween.TweenProperty(this, "modulate:a", 0f, 0.5).SetDelay(0.9);
    tween.Finished += QueueFree;
}
```

### Az asztal

Az adatok a képernyő alján lesznek, egy hímzett terítőn. Új scene, a gyökere **User Interface**, a neve `Kitchen`. Mentsd el: `kitchen.tscn`. Az anchor menüben **Top Left**, a **Size** `1152` és `136`. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Tablecloth` | `TextureRect` | `0`, `0` | `1152`, `136` | `tablecloth.svg` |
| `JarRow` | `TextureRect` | `16`, `30` | `220`, `30` | `jar.svg`, **Expand Mode** **Ignore Size**, **Stretch Mode** **Tile** |
| `Embroidery` | `TextureRect` | `128`, `74` | `116`, `50` | `embroidery.svg`, **Ignore Size**, **Keep Aspect Centered** |
| `Heart` | `TextureRect` | `18`, `82` | `32`, `30` | `heart.svg` |
| `PraiseLabel` | `Label` | `58`, `70` | `120`, `52` | **Text** `120`, **Font Size** `40`, **Vertical Alignment** **Center** |
| `InfoLabel` | `Label` | `736`, `28` | `240`, `100` | **Custom Minimum Size** `240` és `0`, **Autowrap Mode** **Word (Smart)**, **Font Size** `17` |
| `BusButton` | `Button` | `990`, `28` | `146`, `60` | **Text** `Jöhet a busz!`, **Font Size** `19` |
| `BusLabel` | `Label` | `990`, `94` | `96`, `34` | **Text** `1. busz / 12`, **Font Size** `17`, **Vertical Alignment** **Center** |

A `JarRow`, a `PraiseLabel`, az `InfoLabel`, a `BusButton` és a `BusLabel` kapjon egyedi nevet. A script (`Kitchen.cs`):

```csharp
using Godot;

/// <summary>Az asztal a képernyő alján: lekvár, dicséret, nagymamák, busz.</summary>
public partial class Kitchen : Control
{
    [Signal] public delegate void BusPressedEventHandler();

    private const float JarWidth = 22;

    private Control _jarRow;
    private Label _praiseLabel;
    private Label _busLabel;
    private Label _infoLabel;
    private Button _busButton;

    public override void _Ready()
    {
        _jarRow = GetNode<Control>("%JarRow");
        _praiseLabel = GetNode<Label>("%PraiseLabel");
        _busLabel = GetNode<Label>("%BusLabel");
        _infoLabel = GetNode<Label>("%InfoLabel");
        _busButton = GetNode<Button>("%BusButton");

        _busButton.Pressed += () => EmitSignal(SignalName.BusPressed);
    }

    public void ShowJars(int jars)
    {
        _jarRow.Size = new Vector2(jars * JarWidth, _jarRow.Size.Y);
    }

    public void ShowPraise(int praise)
    {
        _praiseLabel.Text = praise.ToString();
    }

    /// <summary>Megmutatja, hányadik busz jön, és mit beszélnek róla.</summary>
    public void ShowNextBus(int index)
    {
        _busLabel.Text = $"{index + 1}. busz / {Bus.All.Length}";
        _busButton.Disabled = false;
        _infoLabel.Text = Bus.All[index].News;
    }

    public void ShowBusArrived()
    {
        _busButton.Disabled = true;
    }
}
```

Tíz üveg lekvár, és nincs tíz node. Egyetlen `TextureRect` ismétli ugyanazt a 22 képpont széles képet, amíg van helye. Nyolc üveghez elég 176 képpont szélesre húzni.

### Mézeskalács

Az eleje és a vége egy búcsúi szívre kerül. Új scene, a gyökere `ColorRect`, a neve `MessagePanel`. Mentsd el: `message_panel.tscn`. A **Color** `291a0d73`, az anchor menüben **Full Rect**. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Heart` | `TextureRect` | `266`, `44` | `620`, `540` | `gingerbread.svg` |
| `Heart/TitleLabel` | `Label` | `80`, `186` | `460`, `60` | **Text** `Egyél még!`, **Font Size** `46`, **Font Color** fehér, mindkét **Alignment** **Center** |
| `Heart/TextLabel` | `Label` | `80`, `252` | `460`, `120` | **Custom Minimum Size** `460` és `0`, **Autowrap Mode** **Word (Smart)**, **Font Size** `20`, **Line Spacing** `3`, fehér, középen |
| `Heart/Button` | `Button` | `230`, `384` | `160`, `44` | **Text** `Kezdjük!`, **Font Size** `22` |

A `TextLabel` szövege:

```text
Búcsú van a faluban, jön az egész megye.
Aki éhesen ér a spájzba, lekvárt bont.
Etesd meg őket, mielőtt odaérnek!
```

A `Heart` három gyereke kapjon egyedi nevet. A script (`MessagePanel.cs`):

```csharp
using Godot;

/// <summary>Nagy üzenet a képernyő közepén: a játék eleje és vége.</summary>
public partial class MessagePanel : Control
{
    [Signal] public delegate void ButtonPressedEventHandler();

    public override void _Ready()
    {
        GetNode<Button>("%Button").Pressed += () => EmitSignal(SignalName.ButtonPressed);
    }

    public void ShowMessage(string title, string text, string buttonText)
    {
        GetNode<Label>("%TitleLabel").Text = title;
        GetNode<Label>("%TextLabel").Text = text;
        GetNode<Button>("%Button").Text = buttonText;
        Show();
    }
}
```

### A Game számol

A `game.tscn` scene-ben a `Game` alá egy `CanvasLayer`, a neve `Ui`. Alá a `kitchen.tscn`, a **Position** `0` és `512`, majd a `message_panel.tscn`. Mindkettő kapjon egyedi nevet.

A `Game.cs` elejére `using System;` kerül, a mezői pedig ezek lettek:

```csharp
private const int StartPraise = 150;
private const int StartJars = 10;

[Export] private PackedScene _grandmaScene;

private Village _village;
private BusStop _busStop;
private Kitchen _kitchen;
private MessagePanel _messagePanel;

private int _praise = StartPraise;
private int _jars = StartJars;
private int _busIndex;
private int _guestCount;
private bool _isOver;
```

A `_Ready`:

```csharp
public override void _Ready()
{
    GuestKind.Load();
    GrandmaKind.Load();
    Bus.Load();

    _village = GetNode<Village>("Village");
    _busStop = GetNode<BusStop>("Village/Decorations/BusStop");
    _kitchen = GetNode<Kitchen>("%Kitchen");
    _messagePanel = GetNode<MessagePanel>("%MessagePanel");

    _busStop.GuestArrived += OnBusStopGuestArrived;
    _kitchen.BusPressed += OnKitchenBusPressed;
    _messagePanel.ButtonPressed += OnMessagePanelButtonPressed;

    _kitchen.ShowJars(_jars);
    _kitchen.ShowPraise(_praise);
    _kitchen.ShowNextBus(_busIndex);

    Build(GrandmaKind.All[0], new Vector2I(4, 4));
}
```

A busz már nem indul magától. A többi metódus:

```csharp
private void AddPraise(int amount)
{
    _praise += amount;
    _kitchen.ShowPraise(_praise);
}

private void OnBusStopGuestArrived(Guest guest)
{
    _guestCount++;
    guest.Satisfied += () => OnGuestSatisfied(guest.Kind);
    guest.ReachedPantry += () => OnGuestReachedPantry(guest.Kind);
    _village.AddGuest(guest);
}

private void OnGuestSatisfied(GuestKind kind)
{
    AddPraise(kind.Praise);
    CountGuestOut();
}

private void OnGuestReachedPantry(GuestKind kind)
{
    _jars = Math.Max(0, _jars - kind.Jars);
    _kitchen.ShowJars(_jars);
    CountGuestOut();
}

/// <summary>Egy vendéggel kevesebb. Ha ő volt az utolsó, jöhet a következő busz.</summary>
private void CountGuestOut()
{
    _guestCount--;

    if (_jars == 0)
    {
        End("Elfogyott a lekvár", $"Idáig bírtuk: {_busIndex + 1}. busz.\nJövőre több pogácsa kell.");
    }
    else if (_guestCount == 0 && _busStop.IsEmpty)
    {
        _busIndex++;

        if (_busIndex < Bus.All.Length)
        {
            _kitchen.ShowNextBus(_busIndex);
        }
        else
        {
            End("Mindenki jóllakott!", $"Télire {_jars} üveg lekvár maradt.\n"
                + "Már csak a mosogatás van hátra.\nÉrdekes, most mindenki siet haza.");
        }
    }
}

private void End(string title, string text)
{
    _isOver = true;
    _village.ProcessMode = ProcessModeEnum.Disabled;
    _messagePanel.ShowMessage(title, text, "Újra!");
}

private void OnKitchenBusPressed()
{
    _kitchen.ShowBusArrived();
    _busStop.Welcome(Bus.All[_busIndex]);
}

private void OnMessagePanelButtonPressed()
{
    if (_isOver)
    {
        GetTree().ReloadCurrentScene();
    }
    else
    {
        _messagePanel.Hide();
    }
}
```

- **Mikor van vége egy busznak?** Ha senki sincs az úton, *és* a megálló is üres. Az első feltétel egyedül kevés: ha a nagymamák gyorsak, az út kiürülhet, miközben a buszon még ülnek.
- **A `guest.Satisfied += () => …`** lambdája megjegyzi, melyik vendégről van szó. A jelzésnek így nem kell elmondania.
- **A `ProcessModeEnum.Disabled`** a falun az összes gyerekére érvényes. A vendégek egy lépés közben megdermednek, a pogácsa megáll a levegőben. A szív gombja a `Ui` alatt van, az működik tovább.

Futtasd, és indíts pár buszt. A lekvár fogy, a dicséret gyűlik, költeni viszont még nem lehet.

## 12.7. A többi nagymama

A `grandmas.json` négy nagymamát ismer. A képük és az ételük cserélődik magától, a tudásuk viszont hiányzik. A `Build(GrandmaKind.All[0], …)` sorban a 0-t átírva sorban kipróbálhatod őket.

### Ilonka néni levese

A levesből annak is jut, aki a célpont mellett áll. Kell hozzá egy csobbanás. Új scene, a gyökere `Sprite2D`, a neve `Splash`. Mentsd el: `splash.tscn`. A **Texture** a `splash.svg`, a **Z Index** `4`. A scriptje (`Splash.cs`):

```csharp
using Godot;

/// <summary>A kiloccsant leves: megmutatja, meddig jutott belőle.</summary>
public partial class Splash : Sprite2D
{
    public float Radius { get; set; }

    public override void _Ready()
    {
        Vector2 fullSize = Vector2.One * Radius * 2 / Texture.GetSize();

        Tween tween = CreateTween().SetParallel();
        tween.TweenProperty(this, "scale", fullSize, 0.25)
            .From(fullSize * 0.3f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "modulate:a", 0f, 0.35).SetDelay(0.1);
        tween.Finished += QueueFree;
    }
}
```

A `Dish` új mezője, és az új `Serve`:

```csharp
[Export] private PackedScene _splashScene;
```

```csharp
private void Serve()
{
    if (_level.Splash > 0)
    {
        Splash splash = _splashScene.Instantiate<Splash>();
        splash.Radius = _level.Splash;
        GetParent().AddChild(splash);
        splash.GlobalPosition = GlobalPosition;

        foreach (Guest guest in Guest.FindNear(this, _level.Splash))
        {
            guest.Eat(_level.Portion);
        }
    }
    else if (IsInstanceValid(_guest))
    {
        _guest.Eat(_level.Portion);
    }
}
```

Fordíts, és a `dish.tscn` scene-ben húzd a `splash.tscn` fájlt a **Splash Scene** mezőbe.

A csobbanás pontosan akkora lesz, amekkora körben etet, mert a `Splash` a képe méretéből számolja ki a nagyítást. Ha a rajz és a szabály mást mutatna, a játékos a rajznak hinne.

Azt is nézd meg, hogy a leves akkor is kifröccsen, ha a célpont közben eltűnt. Aki ott áll, annak attól még jut.

### Akinek nem ízlik

A válogatós minden adagból otthagy négy falatot. A `Guest` osztály `Eat` metódusában az `_eaten += portion;` helyére:

```csharp
_eaten += Math.Max(1, portion - Kind.Leftover);
```

Rózsi néni pogácsája nyolc falat, a válogatósnak a fele kárba vész. Bözsi mama lángosa ötvenöt, abból a négy fel sem tűnik. Ugyanaz az egy szám az egyik nagymamának baj, a másiknak nem, és máris van min gondolkodni. A `Math.Max` miatt egy falat mindig lemegy.

### Buborék

Margit néni nem főz. Ő kérdez. Ehhez beszélni kell tudni:

1. Új scene, a gyökere `PanelContainer`, a neve `Bubble`. Mentsd el: `bubble.tscn`. A **Z Index** `10`, a **Position** `0` és `-84`.
2. Alá egy `Label`, a neve marad `Label`, a **Font Size** `16`.
3. A scriptje (`Bubble.cs`):

```csharp
using Godot;

/// <summary>Szövegbuborék: felbukkan, kicsit emelkedik, aztán eltűnik.</summary>
public partial class Bubble : PanelContainer
{
    private static PackedScene _scene;

    [Export] private double _time = 1.6;

    /// <summary>A beszélő feje fölött megjelenik valamelyik mondása.</summary>
    public static void Say(Node2D speaker, string[] sayings)
    {
        _scene ??= GD.Load<PackedScene>("res://bubble.tscn");
        Bubble bubble = _scene.Instantiate<Bubble>();
        bubble.GetNode<Label>("Label").Text = sayings[GD.RandRange(0, sayings.Length - 1)];
        speaker.AddChild(bubble);
    }

    public override void _Ready()
    {
        Position -= GetCombinedMinimumSize() * new Vector2(0.5f, 1);

        Tween tween = CreateTween();
        tween.TweenProperty(this, "position:y", Position.Y - 14, _time);
        tween.Parallel().TweenProperty(this, "modulate:a", 0f, 0.3).SetDelay(_time - 0.3);
        tween.Finished += QueueFree;
    }
}
```

- **A `Say` `static`**, tehát egyetlen sorból meg lehet szólalni: ki beszél, és miből válogasson. Emiatt viszont nincs hová húzni a scene-t az Inspectorban, a `GD.Load` tölti be.
- **A `_scene ??=`** csak akkor tölt be bármit, ha a mező még üres, vagyis egyetlenegyszer. A Godot ugyan megjegyzi a betöltött scene-t, de csak addig, amíg valaki fogja. Egy helyi változó a metódus végén elengedné, és a következő mondatnál kezdődne elölről a fájl beolvasása.
- **A `GetCombinedMinimumSize`** megmondja, mekkora lesz a buborék ezzel a szöveggel. A felével balra, a teljes magasságával feljebb toljuk, így az alja közepe marad a beszélő feje fölött.

### Margit néni

A `Guest` új mezője és metódusai:

```csharp
private float _slowdown;
```

```csharp
public override void _PhysicsProcess(double delta)
{
    Progress += Kind.Speed * (1 - _slowdown) * (float)delta;
    _slowdown = 0;

    if (ProgressRatio >= 1)
    {
        RemoveFromGroup(GroupName);
        EmitSignal(SignalName.ReachedPantry);
        QueueFree();
    }
}

/// <summary>Lassít a következő lépésig. Ha többen lassítják, a legerősebb számít.</summary>
public void SlowDown(float slowdown)
{
    _slowdown = Math.Max(_slowdown, slowdown);
}

/// <summary>Jóllakott: kiszáll a sorból, és boldogan eltűnik.</summary>
private void Leave()
{
    RemoveFromGroup(GroupName);
    SetPhysicsProcess(false);
    _hungerBar.Hide();
    Bubble.Say(this, Kind.Thanks);
    EmitSignal(SignalName.Satisfied);

    Tween tween = CreateTween();
    tween.TweenProperty(this, "modulate:a", 0f, 0.5).SetDelay(0.9);
    tween.Finished += QueueFree;
}
```

A lassítás csak egyetlen lépésig tart, és Margit néninek minden lépésben újra kell kérnie. Így nem kell figyelni, ki mikor lépett ki a köréből: aki kilépett, azt már nem lassítja senki. Két Margit néni között a `Math.Max` dönt. Ha összeadnánk őket, három Margit néninél a vendégek hátrafelé mennének.

A `Grandma` metódusa most így néz ki:

```csharp
public override void _PhysicsProcess(double delta)
{
    _wait -= delta;
    Guest[] guests = [.. Guest.FindNear(this, Level.Range)];

    if (guests.Length == 0)
    {
        return;
    }

    foreach (Guest guest in guests)
    {
        guest.SlowDown(Level.Slowdown);
    }

    if (_wait <= 0)
    {
        _wait = Level.Wait;
        Hop();

        if (Level.Portion > 0)
        {
            Throw(guests.MaxBy(guest => guest.Progress));
        }
        else
        {
            Bubble.Say(this, Kind.Sayings);
        }
    }
}
```

Írd át a 0-t 2-re, és nézd meg, hogyan torlódnak fel a kirándulók, miközben megtudjuk, van-e náluk sapka.

![Margit néni kérdez, Ilonka néni mer](img/four-grandmas.png)

Egyedül Margit néni senkit sem etet meg. Ilonka néni mellett viszont pont ő kell: aki lassan megy, az tovább van a körben, és ahol sokan állnak egymás hegyén-hátán, ott egy merőkanálból ötnek is jut.

## 12.8. Építés

### Hová lehet állni?

![Mikor szabad egy mező?](img/free-cell.svg)

Az útra nem. A tóba sem. Listát is írhatnánk a szabad mezőkről, de akkor az út minden módosítása után újra kellene írni. A `Village` inkább megnézi. A mezői:

```csharp
private const float CellSize = 64;

/// <summary>A mező közepe legalább ilyen messze legyen az út közepétől.</summary>
private const float RoadDistance = 50;

private static readonly Rect2I Grid = new(0, 0, 18, 8);

private Path2D _road;
private Node2D _decorations;
```

A `_Ready` elejére, a `_road` alá:

```csharp
_decorations = GetNode<Node2D>("Decorations");
```

A fájl elejére `using System.Linq;`, és a metódusok:

```csharp
public static Vector2I GetCell(Vector2 position)
{
    return (Vector2I)(position / CellSize).Floor();
}

/// <summary>Az üres mezőre igaz: nincs rajta sem út, sem fa, sem más.</summary>
public bool IsFree(Vector2I cell)
{
    if (!Grid.HasPoint(cell))
    {
        return false;
    }

    Vector2 center = GetCenter(cell);
    Vector2 nearest = _road.Curve.GetClosestPoint(center);

    return nearest.DistanceTo(center) >= RoadDistance
        && !_decorations.GetChildren().Cast<Sprite2D>().Any(sprite => Covers(sprite, center));
}

private static bool Covers(Sprite2D sprite, Vector2 point)
{
    return (sprite.Transform * sprite.GetRect()).HasPoint(point);
}
```

- **A `GetClosestPoint`** megkeresi az út legközelebbi pontját. Ha az legalább ötven képpontra van a mező közepétől, a nagymama kötényére nem lép rá senki.
- **A `Covers`** a kép téglalapját nézi. A `GetRect` a sprite saját rendszerében adja meg, a `Transform` teszi át a faluéba.
- **A `Floor`** lefelé kerekít, és ez nem ugyanaz, mint levágni a tizedeseket. A –0,5-ből –1 lesz, és nem 0. Enélkül a pálya bal szélén kívül, egy mezőnyi sávban is a legelső mezőre kerülne a nagymama.

Ezekre állhatsz, a fehér négyzetek jelölik:

![A 76 szabad mező](img/free-cells.png)

### A kör

Új scene, a gyökere **2D Scene**, a neve `RangeCircle`. Mentsd el: `range_circle.tscn`. A scriptje (`RangeCircle.cs`):

```csharp
using Godot;

/// <summary>Kör, ami megmutatja, meddig ér el egy nagymama.</summary>
public partial class RangeCircle : Node2D
{
    [Export] private Color _color = Colors.White;

    private float _radius;

    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, _radius, new Color(_color, 0.18f));
        DrawArc(Vector2.Zero, _radius, 0, Mathf.Tau, 64, _color, 2, true);
    }

    public void ShowRange(float radius)
    {
        _radius = radius;
        Show();
        QueueRedraw();
    }
}
```

### Aki a helyét keresi

1. Új scene, a gyökere **2D Scene**, a neve `GrandmaGhost`. Mentsd el: `grandma_ghost.tscn`. A **Z Index** `6`.
2. Alá a `range_circle.tscn`, majd egy `Sprite2D`, a neve `Picture`, a **Texture** a `rozsi.svg`, az **Offset > Offset** `0` és `-18`.
3. A scriptje (`GrandmaGhost.cs`):

```csharp
using System;
using Godot;

/// <summary>A helyét kereső nagymama: az egeret követi, mezőről mezőre.</summary>
public partial class GrandmaGhost : Node2D
{
    [Export] private Color _freeColor = Colors.White;
    [Export] private Color _takenColor = Colors.Red;

    private Sprite2D _picture;

    /// <summary>Megmondja, szabad-e egy mező. A játék állítja be.</summary>
    public Func<Vector2I, bool> IsFree { get; set; }

    /// <summary>Aki épp a helyét keresi. Null, ha senki.</summary>
    public GrandmaKind Kind { get; private set; }

    public override void _Ready()
    {
        _picture = GetNode<Sprite2D>("Picture");
        PutAway();
    }

    public override void _Process(double delta)
    {
        Vector2I cell = Village.GetCell(GetGlobalMousePosition());
        Position = Village.GetCenter(cell);
        Modulate = IsFree(cell) ? _freeColor : _takenColor;
    }

    public void PickUp(GrandmaKind kind)
    {
        Kind = kind;
        _picture.Texture = GD.Load<Texture2D>($"res://images/{kind.Id}.svg");
        GetNode<RangeCircle>("RangeCircle").ShowRange(kind.Levels[0].Range);
        SetProcess(true);
        Show();
    }

    public void PutAway()
    {
        Kind = null;
        SetProcess(false);
        Hide();
    }
}
```

4. Fordíts, és állítsd be a két színt: **Free Color** `ffffffd9`, **Taken Color** `ff4d40b3`.

A `Village` csak azt tudja, hogy van-e ott út vagy fa. Azt, hogy áll-e ott valaki, a `Game` tudja. A `GrandmaGhost` egyiküket sem ismeri: kap egy **`Func`**-ot, amely egy mezőre igent vagy nemet mond, és nem firtatja, honnan tudja.

Próbáld ki, mielőtt továbbmész! A `game.tscn` scene-ben illeszd be a `Village` alá a `grandma_ghost.tscn` scene-t, és írd ezt ideiglenesen a `Game` osztály `_Ready` metódusának a végére:

```csharp
GrandmaGhost ghost = GetNode<GrandmaGhost>("GrandmaGhost");
ghost.IsFree = _village.IsFree;
ghost.PickUp(GrandmaKind.All[0]);
```

Futtasd, tedd félre a szívet a gombjával, és járd be az egérrel a falut. Rózsi néni követ, az úton pedig elpirul.

### Kártyák

1. Új scene, a gyökere `Button`, a neve `GrandmaCard`. Mentsd el: `grandma_card.tscn`. A **Custom Minimum Size** `112` és `100`. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Picture` | `TextureRect` | `2`, `2` | `66`, `74` | `rozsi.svg`, **Ignore Size**, **Keep Aspect Centered**, **Mouse > Filter** **Ignore** |
| `Heart` | `TextureRect` | `75`, `14` | `24`, `22` | `heart.svg`, a többi ugyanaz |
| `PriceLabel` | `Label` | `66`, `38` | `42`, `28` | **Font Size** `22`, vízszintesen középen |
| `NameLabel` | `Label` | `0`, `79` | `112`, `20` | **Font Size** `15`, vízszintesen középen |

2. A scriptje (`GrandmaCard.cs`):

```csharp
using Godot;

/// <summary>Egy nagymama gombja az asztalon.</summary>
public partial class GrandmaCard : Button
{
    private int _price;

    public void SetUp(GrandmaKind kind)
    {
        GetNode<TextureRect>("Picture").Texture = GD.Load<Texture2D>($"res://images/{kind.Id}.svg");
        GetNode<Label>("NameLabel").Text = kind.Name;
    }

    public void ShowPrice(int price)
    {
        _price = price;
        GetNode<Label>("PriceLabel").Text = price.ToString();
    }

    public void ShowPraise(int praise)
    {
        Disabled = praise < _price;
    }
}
```

3. A `kitchen.tscn` scene-ben a `PraiseLabel` alá egy `HBoxContainer`, a neve `CardRow`, egyedi névvel. A **Position** `250` és `28`, a **Size** `472` és `100`, a **Separation** `8`.

A `Kitchen.cs` elejére `using System.Collections.Generic;` kerül. Az új jelzés és mezők:

```csharp
[Signal] public delegate void CardPressedEventHandler(int index);
```

```csharp
[Export] private PackedScene _cardScene;
```

```csharp
private readonly Dictionary<GrandmaKind, GrandmaCard> _cards = [];
```

```csharp
private string _news;
private string _about;
```

A metódusok:

```csharp
public void AddCards(GrandmaKind[] kinds)
{
    for (int i = 0; i < kinds.Length; i++)
    {
        int index = i;
        GrandmaKind kind = kinds[i];
        GrandmaCard card = _cardScene.Instantiate<GrandmaCard>();
        card.SetUp(kind);
        card.Pressed += () => EmitSignal(SignalName.CardPressed, index);
        card.MouseEntered += () => ShowAbout(kind.About);
        card.MouseExited += () => ShowAbout(null);
        GetNode("%CardRow").AddChild(card);
        _cards[kind] = card;
        ShowPrice(kind, kind.Levels[0].Price);
    }
}

public void ShowPrice(GrandmaKind kind, int price)
{
    _cards[kind].ShowPrice(price);
}

public void ShowPraise(int praise)
{
    _praiseLabel.Text = praise.ToString();

    foreach (GrandmaCard card in _cards.Values)
    {
        card.ShowPraise(praise);
    }
}

/// <summary>Megmutatja, hányadik busz jön, és mit beszélnek róla.</summary>
public void ShowNextBus(int index)
{
    _busLabel.Text = $"{index + 1}. busz / {Bus.All.Length}";
    _busButton.Disabled = false;
    _news = Bus.All[index].News;
    ShowInfo();
}

/// <summary>Annak a kártyának a leírása, amelyik fölött az egér áll. Null: egyik fölött sem.</summary>
private void ShowAbout(string about)
{
    _about = about;
    ShowInfo();
}

private void ShowInfo()
{
    _infoLabel.Text = _about ?? _news;
}
```

Fordíts, és húzd a `grandma_card.tscn` fájlt a **Card Scene** mezőbe.

**Mire kell az `int index = i;`?** A lambda nem az értéket jegyzi meg, hanem magát a változót. Az `i` egyetlen változó, amely a ciklus végére 4 lesz, és akkor mind a négy kártya az ötödik nagymamát kérné. Az `index` minden körben új, abból négy van.

**Miért számot küld a jelzés, és nem a `GrandmaKind`-ot?** Mert egy Godot-jelzés paramétere csak olyan lehet, amit a motor is ismer: szám, szöveg, vektor, node. A `GrandmaKind` a mi rekordunk, és arról a motor nem tud.

### Vásárlás

A `GrandmaGhost` már a helyén van. A `Game.cs` elejére `using System.Collections.Generic;` és `using System.Linq;`, az új mezők:

```csharp
/// <summary>Ennyivel drágább minden újabb ugyanolyan nagymama, mert féltékenyek egymásra.</summary>
private const int Jealousy = 15;
```

```csharp
private readonly Dictionary<Vector2I, Grandma> _grandmas = [];
```

```csharp
private GrandmaGhost _ghost;
```

A `_Ready` most:

```csharp
public override void _Ready()
{
    GuestKind.Load();
    GrandmaKind.Load();
    Bus.Load();

    _village = GetNode<Village>("Village");
    _busStop = GetNode<BusStop>("Village/Decorations/BusStop");
    _ghost = GetNode<GrandmaGhost>("GrandmaGhost");
    _kitchen = GetNode<Kitchen>("%Kitchen");
    _messagePanel = GetNode<MessagePanel>("%MessagePanel");

    _busStop.GuestArrived += OnBusStopGuestArrived;
    _ghost.IsFree = IsFree;
    _kitchen.CardPressed += OnKitchenCardPressed;
    _kitchen.BusPressed += OnKitchenBusPressed;
    _messagePanel.ButtonPressed += OnMessagePanelButtonPressed;

    _kitchen.AddCards(GrandmaKind.All);
    _kitchen.ShowJars(_jars);
    _kitchen.ShowPraise(_praise);
    _kitchen.ShowNextBus(_busIndex);
}
```

A `Build(GrandmaKind.All[0], …)` sor eltűnt. Mostantól te építesz.

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right } click)
    {
        return;
    }

    Vector2I cell = Village.GetCell(GetGlobalMousePosition());

    if (click.ButtonIndex == MouseButton.Right)
    {
        _ghost.PutAway();
    }
    else if (_ghost.Kind is not null && IsFree(cell))
    {
        Build(_ghost.Kind, cell);
        _ghost.PutAway();
    }
}

private bool IsFree(Vector2I cell)
{
    return _village.IsFree(cell) && !_grandmas.ContainsKey(cell);
}

private void Build(GrandmaKind kind, Vector2I cell)
{
    int price = GetPrice(kind);
    Grandma grandma = _grandmaScene.Instantiate<Grandma>();
    grandma.Kind = kind;
    grandma.Position = Village.GetCenter(cell);
    _village.AddChild(grandma);
    _grandmas[cell] = grandma;
    _kitchen.ShowPrice(kind, GetPrice(kind));
    AddPraise(-price);
}

private int GetPrice(GrandmaKind kind)
{
    int count = _grandmas.Values.Count(grandma => grandma.Kind == kind);
    return kind.Levels[0].Price + count * Jealousy;
}

private void End(string title, string text)
{
    _isOver = true;
    _ghost.PutAway();
    _village.ProcessMode = ProcessModeEnum.Disabled;
    _messagePanel.ShowMessage(title, text, "Újra!");
}

private void OnKitchenCardPressed(int index)
{
    _ghost.PickUp(GrandmaKind.All[index]);
}
```

- **Az `_UnhandledInput`** azt a kattintást kapja meg, amely senki másnak nem kellett. A kártyák és a gombok kattintásait meg sem látja. A bal és a jobb gomb kell neki, a görgő nem: a Godot szerint az is egérgomb.
- **A `Dictionary` kulcsa a mező.** Egy mezőn egy nagymama állhat, és egy kulcsból egy lehet. A szabályt a szótár tartja be.
- **A féltékenység.** Minden újabb Rózsi néni tizenöt dicsérettel drágább, mert ha már van egy, a másiknak külön el kell mondani, hogy az övé a jobb. Enélkül a legjobb terv az lenne, hogy a legjobb nagymamából veszel húszat, és az elég unalmas falu.
- **Miért előbb a `ShowPrice`, és csak utána az `AddPraise`?** Mert az `AddPraise` tiltja le azokat a kártyákat, amelyekre már nem telik, és ahhoz az új árat kell tudnia.

![Itt elfér, ott nem](img/ghost.png)

Futtasd! Ez már játék.

## 12.9. Szintek és szabályok

### Kit etessen?

![Négy vendég, három szabály](img/rules.svg)

Aki elöl jár, az van a legnagyobb veszélyben, vagyis pontosabban a lekvár. Bözsi mama ötvenöt falatos lángosát viszont kár egy unokára pazarolni, akinek tizenöt is elég. Döntse el a játékos. `TargetRule.cs`:

```csharp
/// <summary>Kit etessen a nagymama, ha többen is a közelében vannak.</summary>
public enum TargetRule
{
    First,
    Hungriest,
    Nearest
}
```

A `Grandma` eddig a `Kind.Levels[0]` adataival dolgozott. Az új mezője:

```csharp
private int _levelIndex;
```

A `Kind` alatt pedig a `Level` helyére ez az öt tulajdonság kerül:

```csharp
public TargetRule Rule { get; set; }

public int LevelNumber => _levelIndex + 1;
public GrandmaLevel Level => Kind.Levels[_levelIndex];
public GrandmaLevel NextLevel => Kind.Levels.ElementAtOrDefault(_levelIndex + 1);

/// <summary>Ha hazamegy, a rá költött dicséret háromnegyede visszajár.</summary>
public int Refund => Kind.Levels.Take(LevelNumber).Sum(level => level.Price) * 3 / 4;
```

A két új metódus:

```csharp
public void LevelUp()
{
    _levelIndex++;
    GetNode<Sprite2D>($"Flower{_levelIndex}").Show();
    Hop();
}

private Guest ChooseGuest(Guest[] guests)
{
    return Rule switch
    {
        TargetRule.Hungriest => guests.MaxBy(guest => guest.Hunger),
        TargetRule.Nearest => guests.MinBy(guest => guest.GlobalPosition.DistanceTo(GlobalPosition)),
        _ => guests.MaxBy(guest => guest.Progress)
    };
}
```

A `_PhysicsProcess` metódusban a `Throw` ezt használja:

```csharp
Throw(ChooseGuest(guests));
```

- **A `NextLevel`** a harmadik szinten `null`, mert az `ElementAtOrDefault` nem hibázik, ha nincs több elem. Ebből tudja a gomb, hogy nincs hová fejlődni.
- **A `* 3 / 4`** sorrendje számít. A `3 / 4` egész számokkal nulla, és akkor senki sem kapna vissza semmit.

A szintet virágok jelzik. A `grandma.tscn` scene-ben a `Picture` után két `Sprite2D`, a nevük `Flower1` és `Flower2`, a **Texture** a `flower.svg`, a **Visible** kikapcsolva. A **Position** `-30` és `22`, illetve `30` és `22`.

### Gombok

A `kitchen.tscn` új node-jai, mind egyedi névvel:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `GrandmaButtons` | `VBoxContainer` | `736`, `50` | `240`, `80` | **Separation** `3`, **Visible** kikapcsolva |
| `GrandmaButtons/LevelUpButton` | `Button` | | | **Font Size** `15`, **Container Sizing > Vertical** **Fill** és **Expand** |
| `GrandmaButtons/RuleButton` | `Button` | | | ugyanaz |
| `GrandmaButtons/GoHomeButton` | `Button` | | | ugyanaz |
| `SpeedButton` | `Button` | `1092`, `94` | `44`, `34` | **Text** `1×` |

A `Kitchen` három új jelzése és a mezői:

```csharp
[Signal] public delegate void LevelUpPressedEventHandler();
[Signal] public delegate void RulePressedEventHandler();
[Signal] public delegate void GoHomePressedEventHandler();
```

```csharp
private Control _grandmaButtons;
private Button _levelUpButton;
private Button _ruleButton;
private Button _goHomeButton;
private Button _speedButton;
private Grandma _grandma;
private int _praise;
```

A metódusok:

```csharp
public override void _Ready()
{
    _jarRow = GetNode<Control>("%JarRow");
    _praiseLabel = GetNode<Label>("%PraiseLabel");
    _busLabel = GetNode<Label>("%BusLabel");
    _infoLabel = GetNode<Label>("%InfoLabel");
    _grandmaButtons = GetNode<Control>("%GrandmaButtons");
    _levelUpButton = GetNode<Button>("%LevelUpButton");
    _ruleButton = GetNode<Button>("%RuleButton");
    _goHomeButton = GetNode<Button>("%GoHomeButton");
    _busButton = GetNode<Button>("%BusButton");
    _speedButton = GetNode<Button>("%SpeedButton");

    _levelUpButton.Pressed += () => EmitSignal(SignalName.LevelUpPressed);
    _ruleButton.Pressed += () => EmitSignal(SignalName.RulePressed);
    _goHomeButton.Pressed += () => EmitSignal(SignalName.GoHomePressed);
    _busButton.Pressed += () => EmitSignal(SignalName.BusPressed);
    _speedButton.Pressed += ChangeSpeed;
    Engine.TimeScale = 1;
}

public void ShowPraise(int praise)
{
    _praise = praise;
    _praiseLabel.Text = praise.ToString();
    ShowInfo();

    foreach (GrandmaCard card in _cards.Values)
    {
        card.ShowPraise(praise);
    }
}

/// <summary>A kijelölt nagymama adatai és gombjai. Null: senki sincs kijelölve.</summary>
public void ShowGrandma(Grandma grandma)
{
    _grandma = grandma;
    ShowInfo();
}

private void ShowInfo()
{
    _grandmaButtons.Visible = _grandma is not null && _about is null;

    if (!_grandmaButtons.Visible)
    {
        _infoLabel.Text = _about ?? _news;
        return;
    }

    GrandmaLevel next = _grandma.NextLevel;
    _infoLabel.Text = $"{_grandma.Kind.Name}, {_grandma.LevelNumber}. szint";
    _levelUpButton.Text = next is null ? "Mindent tud" : $"Megdicsérem ({next.Price})";
    _levelUpButton.Disabled = next is null || next.Price > _praise;
    _ruleButton.Text = _grandma.Rule switch
    {
        TargetRule.Hungriest => "A legéhesebbet",
        TargetRule.Nearest => "A legközelebbit",
        _ => "Aki elöl jár"
    };
    _ruleButton.Visible = _grandma.Level.Portion > 0;
    _goHomeButton.Text = $"Hazaküldöm (+{_grandma.Refund})";
}

private void ChangeSpeed()
{
    Engine.TimeScale = Engine.TimeScale % 3 + 1;
    _speedButton.Text = $"{Engine.TimeScale}×";
}
```

A jobb oldali szöveg helye közös. Ha senkit sem jelöltél ki, a buszról szóló hír van ott, különben a nagymama adatai. Amíg az egér egy kártyán áll, annak a leírása mindkettőt megelőzi. A `ShowInfo` minden változás után újrarajzolja az egészet, és nem kell számontartani, mi volt ott előtte. A `ShowPraise` is meghívja, mert egyetlen köszönettől is kattinthatóvá válhat a **Megdicsérem**.

**Az `Engine.TimeScale`** minden `delta` értékét megszorozza, és a `Tween` is hozzá igazodik. Egyetlen szám, és háromszor olyan gyorsan jönnek, esznek és köszönnek. A `% 3 + 1` körbejár: 1, 2, 3, megint 1.

> **A `TimeScale` nem a scene része**, hanem az egész motoré. Ha a játék végén háromszoros sebességgel nyomod meg az **Újra!** gombot, az új játék is háromszoros lenne. Ezért állítja vissza a `Kitchen` a `_Ready` metódusban.

### Kijelölés

A `game.tscn` scene-ben a `Village` után, de a `GrandmaGhost` előtt legyen még egy `range_circle.tscn`, a **Visible** kikapcsolva. A `Village` új állandója:

```csharp
/// <summary>Olyan mező, ami biztosan nincs a pályán.</summary>
public static readonly Vector2I Nowhere = new(-1, -1);
```

A `Game` új tagjai:

```csharp
private RangeCircle _circle;
```

```csharp
private Vector2I _selectedCell;
```

```csharp
/// <summary>A kijelölt mezőn álló nagymama. Null, ha a mező üres.</summary>
private Grandma Selected => _grandmas.GetValueOrDefault(_selectedCell);
```

A `_Ready` metódusba, a többi `GetNode` és a többi feliratkozás mellé:

```csharp
_circle = GetNode<RangeCircle>("RangeCircle");
```

```csharp
_kitchen.LevelUpPressed += OnKitchenLevelUpPressed;
_kitchen.RulePressed += OnKitchenRulePressed;
_kitchen.GoHomePressed += OnKitchenGoHomePressed;
```

És a metódusok:

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right } click)
    {
        return;
    }

    Vector2I cell = Village.GetCell(GetGlobalMousePosition());

    if (click.ButtonIndex == MouseButton.Right)
    {
        _ghost.PutAway();
    }
    else if (_ghost.Kind is null)
    {
        Select(cell);
    }
    else if (IsFree(cell))
    {
        Build(_ghost.Kind, cell);
        _ghost.PutAway();
    }
}

private void Select(Vector2I cell)
{
    _selectedCell = cell;
    _kitchen.ShowGrandma(Selected);

    if (Selected is null)
    {
        _circle.Hide();
    }
    else
    {
        _circle.Position = Selected.Position;
        _circle.ShowRange(Selected.Level.Range);
    }
}

private void End(string title, string text)
{
    _isOver = true;
    _ghost.PutAway();
    _village.ProcessMode = ProcessModeEnum.Disabled;
    _messagePanel.ShowMessage(title, text, "Újra!");
}

private void OnKitchenCardPressed(int index)
{
    Select(Village.Nowhere);
    _ghost.PickUp(GrandmaKind.All[index]);
}

private void OnKitchenLevelUpPressed()
{
    Selected.LevelUp();
    AddPraise(-Selected.Level.Price);
    Select(_selectedCell);
}

private void OnKitchenRulePressed()
{
    Selected.Rule = (TargetRule)(((int)Selected.Rule + 1) % 3);
    Select(_selectedCell);
}

private void OnKitchenGoHomePressed()
{
    Grandma grandma = Selected;
    _grandmas.Remove(_selectedCell);
    grandma.QueueFree();
    _kitchen.ShowPrice(grandma.Kind, GetPrice(grandma.Kind));
    AddPraise(grandma.Refund);
    Select(_selectedCell);
}
```

Kijelölve nem a nagymama van, hanem *egy mező*. Ha üres helyre kattintasz, a `GetValueOrDefault` `null` értéket ad, a kör és a gombok pedig eltűnnek. Ugyanez történik, ha hazaküldöd azt, aki ott állt. Egy szabály három helyzetre.

![Rózsi néni kijelölve](img/table.png)

A **Hazaküldöm** a rá költött dicséret háromnegyedét adja vissza. Ha mindet visszaadná, buszonként átrendeznéd az egész falut, és egyetlen döntésnek sem lenne súlya. Ha semmit, egy félrekattintás miatt kezdhetnéd elölről.

## 12.10. Egyensúly

Mennyibe kerüljön egy Bözsi mama? Hány birkózó üljön a tizenegyedik buszon? Tippelni lehet, de előbb számoljunk. A `Game` osztályban a `StartPraise` legyen `public`:

```csharp
public const int StartPraise = 150;
```

Új scene, a gyökere egy sima `Node`, a neve `Balance`. Mentsd el: `balance.tscn`. A scriptje (`Balance.cs`):

```csharp
using System.Linq;
using Godot;

/// <summary>Az egyensúly papíron: mennyit érnek a nagymamák, és mennyit esznek a vendégek.</summary>
public partial class Balance : Node
{
    public override void _Ready()
    {
        GuestKind.Load();
        GrandmaKind.Load();
        Bus.Load();

        PrintGrandmas();
        PrintBuses();
        GetTree().Quit();
    }

    private static void PrintGrandmas()
    {
        foreach (GrandmaKind kind in GrandmaKind.All)
        {
            int paid = 0;

            foreach (GrandmaLevel level in kind.Levels)
            {
                paid += level.Price;
                double speed = level.Portion / level.Wait;
                GD.Print($"{kind.Name}: összesen {paid} dicséret, {speed:F1} falat másodpercenként, "
                    + $"100 dicséretért {100 * speed / paid:F1}");
            }
        }
    }

    private static void PrintBuses()
    {
        int earned = Game.StartPraise;

        for (int i = 0; i < Bus.All.Length; i++)
        {
            BusGroup[] groups = Bus.All[i].Groups;
            int hunger = groups.Sum(group => group.Count * GuestKind.Get(group.Guest).Hunger);
            GD.Print($"{i + 1}. busz: {hunger} falat, eddig összegyűlt {earned} dicséret");
            earned += groups.Sum(group => group.Count * GuestKind.Get(group.Guest).Praise);
        }
    }
}
```

Futtasd **F6**-tal:

```text
Rózsi néni: összesen 50 dicséret, 11.4 falat másodpercenként, 100 dicséretért 22.9
Rózsi néni: összesen 100 dicséret, 18.3 falat másodpercenként, 100 dicséretért 18.3
Rózsi néni: összesen 200 dicséret, 30.0 falat másodpercenként, 100 dicséretért 15.0
Ilonka néni: összesen 90 dicséret, 7.2 falat másodpercenként, 100 dicséretért 8.0
Ilonka néni: összesen 180 dicséret, 13.8 falat másodpercenként, 100 dicséretért 7.6
Ilonka néni: összesen 350 dicséret, 27.1 falat másodpercenként, 100 dicséretért 7.8
Margit néni: összesen 70 dicséret, 0.0 falat másodpercenként, 100 dicséretért 0.0
Margit néni: összesen 130 dicséret, 0.0 falat másodpercenként, 100 dicséretért 0.0
Margit néni: összesen 240 dicséret, 0.0 falat másodpercenként, 100 dicséretért 0.0
Bözsi mama: összesen 130 dicséret, 22.9 falat másodpercenként, 100 dicséretért 17.6
Bözsi mama: összesen 250 dicséret, 43.2 falat másodpercenként, 100 dicséretért 17.3
Bözsi mama: összesen 470 dicséret, 84.2 falat másodpercenként, 100 dicséretért 17.9
1. busz: 140 falat, eddig összegyűlt 150 dicséret
2. busz: 252 falat, eddig összegyűlt 180 dicséret
3. busz: 180 falat, eddig összegyűlt 234 dicséret
4. busz: 424 falat, eddig összegyűlt 270 dicséret
5. busz: 524 falat, eddig összegyűlt 358 dicséret
6. busz: 540 falat, eddig összegyűlt 432 dicséret
7. busz: 936 falat, eddig összegyűlt 540 dicséret
8. busz: 1598 falat, eddig összegyűlt 664 dicséret
9. busz: 1790 falat, eddig összegyűlt 840 dicséret
10. busz: 2550 falat, eddig összegyűlt 1113 dicséret
11. busz: 4240 falat, eddig összegyűlt 1453 dicséret
12. busz: 6750 falat, eddig összegyűlt 1893 dicséret
```

Mit mond a papír?

- **Rózsi néni a legolcsóbb**, ha azt nézed, száz dicséretért hány falat jár. Minden szinten kicsit rosszabb üzlet, cserébe nem foglal el még egy mezőt.
- **Bözsi mama** majdnem ugyanannyit ér, csak egyben kell kifizetni. Cserébe nagyobb a köre, tehát tovább etet mindenkit.
- **Ilonka néni** drágának látszik, de a szám egyetlen vendégre szól. Ha hárman állnak a levesben, szorozd meg hárommal.
- **Margit néni** nulla. A papír szerint senkinek sem kellene.
- **A buszok** étvágya a végén minden alkalommal több mint a másfélszeresére nő. A dicséret nem tart lépést vele.

A papír tehát nem mond el mindent, hiszen nem tudja, ki mennyi ideig van a körben. Ezért robotokkal is végigjátszattam a tizenkét buszt:

| Terv | Meddig jut? |
|---|---|
| Csak Ilonka néni, vagy csak Margit néni | a 2. buszig |
| Vaktában, ahová épp jut (hét próba) | a 4. és a 9. busz közé |
| Csak Rózsi néni, szintlépés nélkül | a 9. buszig |
| Csak Bözsi mama | a 10. buszig |
| Csak Rózsi néni, mind a három szinten | a 12. buszig, de ott elfogy a lekvár |
| Vegyesen, átgondolt sorrendben (öt terv) | mind eljut a 12. buszig, három meg is nyeri |

A nyertesek három, három és nyolc üveg lekvárral zártak. Pont ezt szerettem volna: egyféle nagymamával nem lehet nyerni, vaktában sem, de jó tervből több is van.

A féltékenység is innen jött. Ha a `Jealousy` értéke 0, a robot egyetlen szintlépés nélkül végigviszi a játékot, negyvenhét Rózsi nénivel, vállvetve az út mentén. Vicces látvány, de egyszer elég belőle.

> Ha átírsz egy számot a `.json` fájlokban, előbb futtasd le a `Balance` scene-t, aztán játszd végig. A papír megmondja, hogy nem lehetetlen-e, a játék pedig azt, hogy jó-e.

## 12.11. Hangok

| Scene | Node (`AudioStreamPlayer`) | Hang | Volume dB |
|---|---|---|---|
| `game.tscn` | `BuildSound` | `build.wav` | `-8` |
| `game.tscn` | `LevelUpSound` | `level-up.wav` | `-8` |
| `game.tscn` | `JarSound` | `jar.wav` | `-6` |
| `game.tscn` | `WinSound` | `win.wav` | `-5` |
| `game.tscn` | `LoseSound` | `lose.wav` | `-6` |
| `guest.tscn` | `ThanksSound` | `thanks.wav` | `-10` |
| `grandma.tscn` | `Sound` | üres | `-12` |
| `village.tscn` | `HornSound`, a `BusStop` alatt | `bus.wav` | `-10` |

A `Game` öt hangjának mezőit és a `GetNode` sorokat már magadtól is megírod. A `Play` hívások helye:

| Hang | Hol szól? |
|---|---|
| `_buildSound` | a `Build` végén |
| `_levelUpSound` | az `OnKitchenLevelUpPressed` végén |
| `_jarSound` | az `OnGuestReachedPantry` metódusban, a `CountGuestOut();` előtt |
| `_loseSound`, `_winSound` | a `CountGuestOut` metódusban, a két `End` előtt |

A vendég egy sorból megoldja, a `Leave` metódusban, a `Bubble.Say` alatt:

```csharp
GetNode<AudioStreamPlayer>("ThanksSound").Play();
```

A nagymamák mindegyikének saját hangja van, a fájl neve ugyanaz, mint a képéé. A `Grandma` új mezője, két sor a `_Ready` metódusba a `Hop();` elé, és egy a `_PhysicsProcess` metódusba a `Hop();` alá:

```csharp
private AudioStreamPlayer _sound;
```

```csharp
_sound = GetNode<AudioStreamPlayer>("Sound");
_sound.Stream = GD.Load<AudioStream>($"res://sounds/{Kind.Id}.wav");
```

```csharp
_sound.Play();
```

A busz dudál, és rugózik egyet. A `BusStop` osztály `Welcome` metódusa:

```csharp
public void Welcome(Bus bus)
{
    _time = 0;
    GetNode<AudioStreamPlayer>("HornSound").Play();

    Tween tween = CreateTween();
    tween.TweenProperty(this, "scale", new Vector2(1.06f, 0.92f), 0.08);
    tween.TweenProperty(this, "scale", Vector2.One, 0.3)
        .SetTrans(Tween.TransitionType.Bounce)
        .SetEase(Tween.EaseType.Out);

    foreach (Arrival arrival in GetArrivals(bus))
    {
        _arrivals.Enqueue(arrival);
    }
}
```

Végül a lekvár: ha fogy, villanjon egyet pirosan. A `Kitchen` osztályban a `ShowJars` végére:

```csharp
CreateTween().TweenProperty(_jarRow, "modulate", Colors.White, 0.6).From(Colors.Red);
```

![Télire maradt hat üveg](img/win.png)

Jóllakott az egész megye. A mosogatásnál senki sem ér rá.

## Próbáld ki

1. Tegyél Margit nénit közvetlenül a spájz elé, aztán az első kanyarba. Hol ér többet, és miért?
2. Vedd ki a `Leave` metódusból a `RemoveFromGroup` sort. Mi történik a pogácsákkal?
3. Írd át a `RoadDistance` értékét `30`-ra. Hová lehet így állni, és hogyan néz ki?
4. A `% 3 + 1` helyett legyen öt a legnagyobb sebesség. Változik a játék eredménye?
5. Vegyél fel egy új vendéget a `guests.json` fájlba: a **szomszédasszonyt**, aki keveset eszik, de csak receptet kér, dicséretet nem ad. Kód nem kell hozzá, kép viszont igen: az `images` mappában legyen egy `.svg`, amelynek a neve a vendég `id`-je. Kezdetnek a kirándulóét is lemásolhatod.
6. Írj negyedik célzási szabályt: *a leggyorsabbat*. Hány helyen kell hozzányúlni?

## Ellenőrizd

- ☐ A vendég a kanyarban sem dől el, és aki lejjebb jár, az van elöl.
- ☐ A negyedik buszról a kirándulók és a válogatósok keverve szállnak le.
- ☐ Aki jóllakott, annak már senki sem dob.
- ☐ Az útra, a tóra, a fára és a foglalt mezőre nem lehet építeni.
- ☐ Jobb gombbal vissza lehet tenni a kiválasztott kártyát.
- ☐ A második Rózsi néni tizenöttel drágább, és ha hazaküldöd, az ár visszaáll.
- ☐ Amire nem telik, az a kártya szürke.
- ☐ Két busz között mindenki elfogyott az útról, és csak akkor aktív a **Jöhet a busz!**
- ☐ A levesből csak az kap, aki a csobbanáson belül áll.
- ☐ Az **Újra!** után a sebesség megint egyszeres.
- ☐ El tudod mondani, miért nem kell megjegyezni, melyik vendég lépett ki Margit néni köréből.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| A vendég a bal felső sarokban áll. | Nem a `Road` alá került. | A `PathFollow2D` csak a `Path2D` gyerekeként működik: `_road.AddChild(guest)`. |
| A vendégek a kanyarban eldőlnek. | Bekapcsolva maradt a **Rotates**. | Kapcsold ki a `guest.tscn` gyökerén. |
| Az út végén visszakerülnek a megállóhoz. | Bekapcsolva maradt a **Loop**. | Ugyanott. |
| Az út nem látszik, a vendégek mégis kanyarodnak. | A `Line2D` a rét mögött van. | A `Meadow` **Z Index** értéke `-2`, a két vonalé `-1`. |
| Az út egyetlen elnyújtott textúra. | Kimaradt a **Tile** vagy a **Repeat**. | **Fill > Texture Mode** és **Texture > Repeat**. |
| A nagymama a vendég mögött van, pedig lejjebb áll. | Nem minden szülőn van **Y Sort**. | A `Village`, a `Decorations` és a `Road` node-on is kell. |
| `ObjectDisposedException` a `Dish` osztályban. | A vendég már törölve van. | `IsInstanceValid(_guest)`, mielőtt hozzányúlsz. |
| `InvalidOperationException: Sequence contains no matching element` a `GuestKind.Get` metódusban. | Elgépelt vendég a `buses.json` fájlban. | A `guest` értéke a `guests.json` egyik `id`-je legyen. |
| Mindegyik kártya ugyanarra a hibára fut: `IndexOutOfRangeException`. | A lambda az `i`-t jegyezte meg. | Kell az `int index = i;`. |
| Elfogytak a vendégek, de a gomb szürke marad. | Valamelyik vendég kétszer vagy egyszer sem szólt, és a `_guestCount` nem nulla. | Mindenki pontosan egyszer szóljon: vagy `Satisfied`, vagy `ReachedPantry`. |
| A **Megdicsérem** gombra kattintva eltűnnek a gombok, és nem történik semmi. | A kattintást a falu is megkapta, és kijelölt helyette egy üres mezőt. | A metódus neve `_UnhandledInput` legyen, ne `_Input`. |

## Ha tovább építenéd

- **Második falu:** másik út, másik `buses.json`. Mi legyen közös?
- **Végtelen búcsú:** a tizenkettedik busz után a gép állítsa össze a következőt, egyre nagyobb étvágyból.
- **Kétfelé ágazó út:** két `Path2D`, és a vendég a megállónál választ.
- **Recept:** ha két különböző nagymama áll egymás mellett, tanuljanak egymástól valamit.
- **Rekord:** mentsd el, hány üveg lekvár maradt télire.

**És tényleg egyél még?** A gyomrod azonnal szól, ha feszül. A hormonok viszont, amelyek azt üzenik az agynak, hogy elég volt, a véráramban utaznak, és átlagosan húsz perc, mire megérkeznek. A nagymama tehát húsz percig jogosan mondja. A huszonegyedikben már csak szeretetből.

## Merre tovább?

- [Path2D](https://docs.godotengine.org/en/4.8/classes/class_path2d.html), [PathFollow2D](https://docs.godotengine.org/en/4.8/classes/class_pathfollow2d.html): az út és aki rajta megy
- [Curve2D](https://docs.godotengine.org/en/4.8/classes/class_curve2d.html): minden, amit egy görbétől kérdezni lehet
- [Beziers, curves and paths](https://docs.godotengine.org/en/4.8/tutorials/math/beziers_and_curves.html): mi a fogantyúk matematikája
- [Groups](https://docs.godotengine.org/en/4.8/tutorials/scripting/groups.html): a csoportokról bővebben
- A következő fejezet: **13. Pakliépítős**. Keverj!
