# 14. A Ködhágó 4.: a barlang mélye

A zsebedben még ott a mágus második levele. Három fejezet óta hordod magadnál, és reméljük, nem nyitottad ki. A címzett a barlang alján lakik, és rég nem írt senkinek.

![Miért van papírból a fal?](img/game.png)

A könyv eddigi helyszíneit valaki megírta: a hidat, a tornyot, a tábort. A barlangot most nem írja meg senki. A program ássa ki, minden alkalommal másképp, és te sem fogod tudni, merre van a kijárat, pedig te írtad a programot.

Ez az ötlet régi. 1984-ben az *Elite* nyolc galaxist mutatott, mindegyikben 256 bolygóval, és az egész játék 32 kilobájt memóriában futott. A bolygók adatai sehol sem voltak eltárolva. Mindig ugyanazokból a számokból indult a számolás, ezért mindig ugyanazok a bolygók jöttek ki. Nálunk a barlang lesz ilyen: egyetlen szám.

**C#-elemek, amelyek előkerülnek:**

- [`HashSet<T>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.hashset-1): halmaz, amelyben minden csak egyszer van benne
- [`Queue<T>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1): sor, `Enqueue` és `TryDequeue`
- [véletlen magból: `new Random(seed)`](https://learn.microsoft.com/dotnet/api/system.random.-ctor)
- [`init`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/init): csak létrehozáskor állítható adat
- [gyűjtemény kifejezéssel: `[.. lista, elem]`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [LINQ](https://learn.microsoft.com/dotnet/csharp/linq/): `MinBy`, `Aggregate`, `Zip`
- [szétszedés változókba: `foreach ((kulcs, érték) in szótár)`](https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/deconstruct)
- [`async`, `await`](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/), ahogy a 10. fejezetben

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **procedurális generálás** (*procedural generation*) | A tartalmat szabályok és véletlen számok állítják elő, nem egy tervező. |
| **mag** (*seed*) | A szám, amelyből a véletlen indul. Ugyanabból a magból mindig ugyanaz a barlang lesz. |
| **szélességi keresés** (*breadth-first search*) | A szomszédoktól a szomszédok szomszédaiig halad, így minden mezőről kiderül, hány lépésre van. |
| **látóvonal** (*line of sight*) | Egyenes két mező között. Ha szikla van az útjában, nem látsz el odáig. |
| **a háború köde** (*fog of war*) | A térkép ismeretlen része le van takarva. Nálunk ez tényleg köd. |
| **`clip_contents`** | Egy `Control` tulajdonsága: ami kilóg belőle, az nem látszik. |

## 14.1. A terv

> **Vigyázat:** a rajz most is elárul mindent. Ha előbb játszanál, futtasd a mintaprojektet.

![A negyedik rész folyamatábrája](img/story-chart-4.svg)

A sárga dobozok ezúttal barlangok, mindegyik mögött egy egész szint. A dobozban lévő kisebb szó a terv neve, erről a 14.3. pontban lesz szó. A narancssárga nyilak megint visszavisznek: a vereség itt sem végleges.

Egy szint szabályai:

1. Lépésenként haladsz. Amíg te állsz, mindenki áll.
2. Csak addig látsz, ameddig a lámpásod elér, és a sarkon túlra nem.
3. A barlang lakói alszanak. Ha közel mész, felébredhetnek, és utánad jönnek.
4. Aki alvóra támad, az előnyben kezd.
5. Van egy láda, és van egy forrás, amelynél egyszer megpihenhetsz.
6. Az életerőd és a mozdulataid készlete az egész szintre szól, nem egy harcra.
7. A kijáratot kell megtalálni, nem a szörnyeket legyőzni. A legtöbbjük kikerülhető, de előfordul, hogy valaki épp az egyetlen járatban alszik.

A hetedik szabály fontosabb, mint amilyennek látszik. Tapasztalat nem jár a harcért, tehát a lopakodó zsivány ugyanolyan jól játszik, mint a harcos, aki mindenkit felébreszt.

Az SRD-hez képest ez most sem teljes: a látást és a hallást egy-egy számra egyszerűsítettük, és a barlang lakóit mi találtuk ki.

![Ki kivel beszél?](img/roles.svg)

## 14.2. Új projekt és beállítások

1. A Project Managerben jelöld ki a `MistyPass3` projektet, **Duplicate**, és legyen a neve `MistyPass4`.
2. A mintaprojekt `images` mappájából másold át, ami még nincs meg: tizennégy kép és a `tokens` mappa. A legegyszerűbb az egészet átmásolni, a régiek ugyanazok maradtak.
3. A `sounds` mappából négy új hang kell: `step`, `wake`, `chest`, `spring`.
4. Másold át az `enemies.json` és az `items.json` fájlt a régi helyére. Hét új lakó van bennük, és minden kasztnak három új tárgy. A kódhoz nem kell nyúlni, a 10. fejezetben pont ezért került minden adat fájlba.
5. Az **Input Map** fülön négy művelet: `move_left`, `move_right`, `move_up`, `move_down` (nyilak és **WASD**).

A `story.json` maradjon még a régi. Az új olyasmit is tud, amit a program még nem ért.

Fordíts, és futtasd. Ha a könyv megnyílik, minden név a helyén van.

## 14.3. A vakond ás

Valaki kiássa a barlangot, és ezt a valakit a kódban `Mole` osztálynak hívják. Hogy miért pont vakond, az a könyvből is kiderül.

A vakond négy lépésben dolgozik:

![Az 1. barlang](img/digging.svg)

1. **Hová?** Találomra bök a papírra. Ha az új pont túl közel esne egy régihez, máshová bök. A szaggatott körök nem érhetnek össze.
2. **Üregek.** Mindegyik pont köré egyet, különböző méretben.
3. **Járatok.** Minden üregből a legközelebbi olyanhoz, amelyik előbb készült el. Az első üreghez így mindenhonnan vezet út, akárhány üreg van.
4. **Egy fölösleges járat.** Az utolsó üregtől az elsőig. A barlang nélküle is bejárható lenne, csakhogy minden járat zsákutca volna, és ha valaki üldöz, nem lenne merre kitérni előle.

### A terv

Hogy mekkora legyen a barlang, és ki lakjon benne, azt nem a vakond dönti el. `caves.json`, a projekt gyökerében:

```json
{
  "bats": {
    "name": "A denevérek szintje",
    "width": 26, "height": 18, "dens": 6,
    "tiles": 0, "rock": "1c1a28", "mist": "56627a",
    "creatures": [ "stalactite", "bat", "bat", "bat" ]
  },

  "goblins": {
    "name": "A goblinok szintje",
    "width": 30, "height": 20, "dens": 8,
    "tiles": 1, "rock": "21160f", "mist": "6b5f63",
    "creatures": [ "off-duty-guard", "hiding-goblin", "hiding-goblin", "hiding-goblin", "bat" ]
  },

  "goblins-calm": {
    "name": "A goblinok szintje",
    "width": 30, "height": 20, "dens": 8,
    "tiles": 1, "rock": "21160f", "mist": "6b5f63",
    "creatures": [ "off-duty-guard", "bat" ]
  },

  "drafts": {
    "name": "A piszkozatok",
    "width": 32, "height": 22, "dens": 9,
    "tiles": 2, "rock": "cfc6ad", "mist": "f3efe4",
    "creatures": [ "dragon-draft", "knight-draft", "blot", "blot", "blot" ]
  }
}
```

A színek hatjegyű kódok, a `tiles` a csempék hányadik sorát jelenti, a `creatures` pedig az `enemies.json` neveit. A goblinoknak két változata van. Hogy melyiket kapod, az a történeten múlik.

`CavePlan.cs`:

```csharp
using System.Collections.Generic;

/// <summary>Egy szint terve: mekkora legyen, mi legyen benne, és hogyan nézzen ki. A többi a vakondon múlik.</summary>
/// <param name="Tiles">A cave-tiles.svg hányadik sorából rakjuk ki.</param>
/// <param name="Rock">A szikla színe.</param>
/// <param name="Mist">A köd színe.</param>
/// <param name="Creatures">Az első a kijáratnál lakik, a második a ládánál, a többi bárhol.</param>
public record CavePlan(
    string Name, int Width, int Height, int Dens,
    int Tiles, string Rock, string Mist, string[] Creatures)
{
    public static Dictionary<string, CavePlan> All { get; private set; } = [];

    /// <summary>Beolvassa a terveket a caves.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, CavePlan>>("res://caves.json");
    }
}
```

### A barlang

A Sokoban pályája rács volt, minden mezőnek helye volt egy tömbben. A barlangról most elég azt tudni, *hol nincs szikla*. Ezek a mezők egy halmazba kerülnek. A halmaznak mindegy, hányszor teszünk bele valamit, csak egyszer lesz benne, tehát a vakond nyugodtan áshat ott is, ahol már ásott.

`Cave.cs`:

```csharp
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Godot;

/// <summary>Egy barlang: hol lehet járni benne.</summary>
/// <param name="ground">A kivájt mezők. Minden más szikla.</param>
public class Cave(HashSet<Vector2I> ground)
{
    public IReadOnlySet<Vector2I> Ground => ground;

    /// <summary>Az a téglalap, amelybe minden kivájt mező belefér.</summary>
    public Rect2I Bounds { get; } = ground.Aggregate(
        new Rect2I(ground.First(), Vector2I.One), (bounds, cell) => bounds.Expand(cell).Expand(cell + Vector2I.One));

    public bool IsGround(Vector2I cell)
    {
        return ground.Contains(cell);
    }

    /// <summary>A barlang térképe betűkkel, az Output ablaknak.</summary>
    public override string ToString()
    {
        StringBuilder map = new();

        for (int y = Bounds.Position.Y; y < Bounds.End.Y; y++)
        {
            for (int x = Bounds.Position.X; x < Bounds.End.X; x++)
            {
                map.Append(IsGround(new Vector2I(x, y)) ? '.' : '#');
            }

            map.AppendLine();
        }

        return map.ToString();
    }
}
```

- **A `Bounds`** a legkisebb téglalap, amelybe az egész barlang belefér. Az `Aggregate` végigmegy a mezőkön, és a téglalapot mindig annyira növeli, hogy a következő is beleférjen. A `cell + Vector2I.One` azért kell, mert egy `Rect2I` széle már nem tartozik bele a téglalapba.
- **A `ToString`** betűkkel rajzolja ki a barlangot. Kép még nincs, de látni már szeretnénk valamit.

### A vakond

`Mole.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A vakond, aki a barlangot ássa. Ugyanarra a számra mindig ugyanazt.</summary>
public class Mole(int seed)
{
    /// <summary>Két üreg közepe legalább ennyi mezőre van egymástól.</summary>
    private const float MinimumGap = 7.5f;

    private const int Attempts = 500;

    private readonly Random _random = new(seed);
    private readonly HashSet<Vector2I> _ground = [];

    public Cave Dig(CavePlan plan)
    {
        List<Vector2I> dens = ChooseDens(plan);

        for (int i = 0; i < dens.Count; i++)
        {
            DigDen(dens[i]);

            if (i > 0)
            {
                DigTunnel(dens[i], dens.Take(i).MinBy(den => den.DistanceSquaredTo(dens[i])));
            }
        }

        // Egy fölösleges járat: így körbe is lehet menni, nem csak ugyanott vissza.
        DigTunnel(dens[^1], dens[0]);
        return new Cave(_ground);
    }

    /// <summary>Találomra bök a papírra, és ha túl közel esne egy másik üreghez, máshová bök.</summary>
    private List<Vector2I> ChooseDens(CavePlan plan)
    {
        List<Vector2I> dens = [];

        for (int i = 0; i < Attempts && dens.Count < plan.Dens; i++)
        {
            Vector2I den = new(_random.Next(plan.Width), _random.Next(plan.Height));

            if (dens.All(other => other.DistanceTo(den) >= MinimumGap))
            {
                dens.Add(den);
            }
        }

        return dens;
    }

    /// <summary>Kerek, vagy legalábbis lapos üreg.</summary>
    private void DigDen(Vector2I center)
    {
        Vector2 radius = new(_random.Next(2, 4) + 0.4f, _random.Next(1, 3) + 0.4f);

        for (int x = -3; x <= 3; x++)
        {
            for (int y = -3; y <= 3; y++)
            {
                if ((new Vector2(x, y) / radius).Length() <= 1)
                {
                    _ground.Add(center + new Vector2I(x, y));
                }
            }
        }
    }

    /// <summary>Elindul, és addig ás, amíg oda nem ér. Néha meggondolja, merre kanyarodjon.</summary>
    private void DigTunnel(Vector2I from, Vector2I to)
    {
        Vector2I cell = from;
        bool isHorizontal = _random.Next(2) == 0;

        while (cell != to)
        {
            Vector2I way = (to - cell).Sign();

            if (_random.Next(4) == 0)
            {
                isHorizontal = !isHorizontal;
            }

            cell += way.Y == 0 || (isHorizontal && way.X != 0) ? new Vector2I(way.X, 0) : new Vector2I(0, way.Y);
            _ground.Add(cell);
        }
    }
}
```

- **A `new(seed)`** a véletlen magja. A vakond minden döntése ebből a számból következik: ha ugyanazt a számot kapja, ugyanazt a barlangot ássa. A `GD.Randf` erre nem jó, mert azt mindenki használja, és akkor a barlang attól is függne, hányszor gurult előtte a kocka.
- **Az `Attempts`** nélkül a program végtelen ciklusba kerülhetne. Ha egy kis területre húsz üreget kérsz, a huszadiknak már biztosan nem lesz hely. Ötszáz próba után a vakond vállat von, és annyival dolgozik, amennyi van.
- **A `DigDen`** a kör képletét használja, csak előbb elosztja a két irányt a sugárral. Ettől lesz a körből lapos kör.
- **A `DigTunnel`** minden lépésnél közelebb kerül a célhoz, ezért biztosan odaér. A `_random.Next(4) == 0` annyit tud, hogy a vakond átlagosan minden negyedik lépésnél meggondolja magát, és a másik irányba halad tovább. Enélkül minden járat egyetlen derékszögű kanyar lenne. Ha az egyik irányban már célba ért, onnantól csak a másikban halad.
- **A `dens[^1]`** az utolsó üreg.

### Megnézzük

A 10. fejezet mérlegéhez hasonló scene kell: egy üres `Node`, a neve `Survey`, mentve: `survey.tscn`. A scriptje:

```csharp
using Godot;

/// <summary>Felmérés: kirajzol egy-egy barlangot betűkkel.</summary>
public partial class Survey : Node
{
    [Export] private int _seed = 1;

    public override void _Ready()
    {
        CavePlan.Load();

        foreach (CavePlan plan in CavePlan.All.Values)
        {
            GD.Print($"{plan.Name}, {_seed}. barlang");
            GD.Print(new Mole(_seed).Dig(plan));
        }

        GetTree().Quit();
    }
}
```

Fordíts, és futtasd **F6**-tal. Az **Output** panelen négy barlang jelenik meg. Ez az első:

```text
A denevérek szintje, 1. barlang
#####...###################
###.......#############...#
###..........#########.....
###.......##.#########....#
#####...####......####.####
######.##########...##.####
######.############..#.####
######.########........####
######.#######........#####
######.########.....#.#####
#...##.#########..###.#####
.....#.#########..###.#####
.....#.......##...###.#####
.....#####......#.###.#####
#...............#.###.#####
##########.....##.##...####
#################.......###
####################...####
```

A tiednek pontosan ugyanilyennek kell lennie, hiszen a vakondod ugyanazt a számot kapta. Az **Inspector** ablakban írd át a **Seed** értékét kettőre, és egészen más barlangot kapsz. Az 1.-höz bármikor visszatérhetsz.

## 14.4. Mindenhová el lehet jutni?

A rajz azt állítja, hogy igen. A véletlennel viszont az a baj, hogy száz barlang lehet hibátlan, és a százegyediknek nincs kijárata. Aki pont azt kapja, nem fogja tudni, hogy a program rossz, csak azt, hogy két órája bolyong.

Azt kellene megtudni, hány lépésre van a kezdőponttól minden mező. Képzeld el, hogy vizet öntesz a barlangba. Először a szomszédos mezőket éri el, aztán azok szomszédait, és így tovább. Ahová nem ér el, oda te sem tudsz eljutni.

![Minden szám annyi lépés](img/distances.svg)

A `Cave.cs` osztályába kerül a négy irány:

```csharp
public static readonly Vector2I[] Directions = [Vector2I.Up, Vector2I.Right, Vector2I.Down, Vector2I.Left];
```

És a víz:

```csharp
/// <summary>Hány lépésre van innen minden mező? Amelyik nincs benne, oda nem vezet út.</summary>
public Dictionary<Vector2I, int> GetDistances(Vector2I start)
{
    Dictionary<Vector2I, int> distances = new() { [start] = 0 };
    Queue<Vector2I> waiting = new([start]);

    while (waiting.TryDequeue(out Vector2I cell))
    {
        foreach (Vector2I direction in Directions)
        {
            Vector2I next = cell + direction;

            if (IsGround(next) && distances.TryAdd(next, distances[cell] + 1))
            {
                waiting.Enqueue(next);
            }
        }
    }

    return distances;
}
```

- **A `waiting`** azokat a mezőket tartja, amelyeket a víz már elért, de a szomszédaikat még nem. A sor elejéről vesszük ki őket, és a végére tesszük az újakat. Emiatt előbb jön minden kétlépéses mező, mint az első háromlépéses.
- **A `TryAdd`** egyszerre ellenőriz és ír. Hamisat ad, ha a mező már szerepel a szótárban. Akkor a víz egy másik úton már odaért, ugyanolyan gyorsan vagy gyorsabban, nincs vele dolgunk.

> **Ki találta ki?** Konrad Zuse írta le először, 1945-ben, egy doktori dolgozatban, amelyet nem fogadtak el. Tizennégy évvel később Edward F. Moore újra kitalálta, mégpedig arra, hogyan lehet a legrövidebb úton kijutni egy *labirintusból*.

Ez a húsz sor a fejezet legszorgalmasabb metódusa. Négy helyen fog dolgozni: ellenőrzi a barlangot, kiválasztja a kijáratot, megmondja a szörnyeknek, merre vagy, és vezeti a robotot, amely a végén végigjátssza helyetted az egészet.

### A berendezés

A kijárat legyen a kezdőponttól legtávolabbi üregben. A barlangnak tudnia kell, mi hol van. A `Cave.cs`, a `Ground` alá:

```csharp
public Vector2I Start { get; init; }

public Vector2I Exit { get; init; }

public Vector2I Chest { get; init; }

public Vector2I Spring { get; init; }
```

Az `init` azt jelenti, hogy ezeket csak a barlang születésekor lehet megadni, utána már senki nem tolhatja odébb a kijáratot. A `Mole.cs` új metódusa:

```csharp
/// <summary>Kijelöli, mi hol legyen. A kijárat a legtávolabbi üregbe kerül.</summary>
private Cave Furnish(List<Vector2I> dens)
{
    Dictionary<Vector2I, int> distances = new Cave(_ground).GetDistances(dens[0]);
    Vector2I exit = dens.MaxBy(den => distances[den]);
    Vector2I[] others = [.. dens.Where(den => den != dens[0] && den != exit)];
    _random.Shuffle(others);

    return new Cave(_ground)
    {
        Start = dens[0],
        Exit = exit,
        Chest = others[0],
        Spring = others[1]
    };
}
```

A `Dig` utolsó sora pedig erre változik:

```csharp
return Furnish(dens);
```

A `ToString` is mutassa meg, mi hol van. A `Cave.cs` új metódusa:

```csharp
private char GetLetter(Vector2I cell)
{
    return cell == Start ? 'S'
        : cell == Exit ? 'X'
        : cell == Chest ? 'L'
        : cell == Spring ? 'F'
        : IsGround(cell) ? '.' : '#';
}
```

És a `ToString` ciklusában ezt hívjuk:

```csharp
map.Append(GetLetter(new Vector2I(x, y)));
```

### Ezer barlang

A `Survey.cs` elejére `using System.Collections.Generic;` és `using System.Linq;` kerül, a `_seed` alá egy új mező:

```csharp
[Export] private int _caves = 1000;
```

A `foreach` végére, a térkép után:

```csharp
Measure(plan);
```

Ez pedig a mérés:

```csharp
private void Measure(CavePlan plan)
{
    List<int> lengths = [];

    for (int seed = 0; seed < _caves; seed++)
    {
        Cave cave = new Mole(seed).Dig(plan);
        Dictionary<Vector2I, int> distances = cave.GetDistances(cave.Start);

        if (distances.Count < cave.Ground.Count)
        {
            GD.PushError($"{plan.Name}, {seed}. barlang: nem lehet mindenhová eljutni!");
        }

        lengths.Add(distances[cave.Exit]);
    }

    GD.Print($"{_caves} barlang. A kijárat {lengths.Min()}–{lengths.Max()} lépésre van, átlagosan {lengths.Average():F0}-re.\n");
}
```

A `distances` csak azokat a mezőket tartalmazza, ahová el lehet jutni. Ha kevesebb van benne, mint ahány mezőt a vakond kiásott, akkor valahol van egy bezárt üreg. **F6**:

```text
A denevérek szintje, 1. barlang
#####...###################
###.......#############...#
###...S......#########.....
###.......##.#########....#
#####...####......####.####
######.##########...##.####
######.############..#.####
######.########........####
######.#######...F....#####
######.########.....#.#####
#...##.#########..###.#####
.....#.#########..###.#####
.....#.......##...###.#####
.....#####......#.###.#####
#...........L...#.###.#####
##########.....##.##...####
#################....X..###
####################...####

1000 barlang. A kijárat 14–57 lépésre van, átlagosan 30-re.
```

Hibaüzenet egy sincs, négyszer ezer barlangból sem. Ettől még nem bizonyítottuk be, hogy nem is lehet. Azt a járatok rajza bizonyítja: minden üreg egy korábbihoz kapcsolódik. A mérés arra való, hogy kiderüljön, tényleg azt írtuk-e meg, amit lerajzoltunk.

## 14.5. Lemászunk

Most jön a képernyő. A barlang nagyobb, mint a hely, ahová rajzoljuk, tehát egyszerre csak egy része látszik.

### Csempék

![A csempék](img/tiles.svg)

A `cave-tiles.svg` minden sora egy szint. A képek itt is nagyobbak a mezőjüknél, ahogy a Sokobanban: a talaj kilóg a szikla fölé, ettől nem szögletes a barlang széle. Falat csak a járatok fölé rajzolunk, mert felülről és egy kicsit elölről nézzük a barlangot. A többi szikla egyetlen sötét szín.

### Egy figura

A hős, a láda és a kijárat egyaránt egy kép, amely egy mezőn áll. Új scene, a gyökere **2D Scene**, a neve `Token`. Alá egy `Sprite2D`, a neve `Picture`, a **Position** `0` és `-12`, a **Texture** az `images/tokens/bat.svg`. Mentsd el: `token.tscn`. A scriptje (`Token.cs`):

```csharp
using Godot;

/// <summary>Egy figura vagy tárgy a barlang képén. Hogy hol a helye, azt nem ő dönti el.</summary>
public partial class Token : Node2D
{
    /// <summary>Ennyi ideig tart egy lépés, másodpercben.</summary>
    public const double StepTime = 0.16;

    private Sprite2D _picture;
    private Tween _tween;
    private float _tilt = 6;

    public Texture2D Picture
    {
        set => _picture.Texture = value;
    }

    public override void _Ready()
    {
        _picture = GetNode<Sprite2D>("Picture");
    }

    /// <summary>Átsétál az új helyére. Ha már ott van, marad.</summary>
    public void WalkTo(Vector2 place)
    {
        if (place == Position)
        {
            return;
        }

        _tilt = -_tilt;
        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenProperty(this, "position", place, StepTime);
        _tween.Parallel().TweenProperty(_picture, "rotation_degrees", _tilt, StepTime / 2);
        _tween.TweenProperty(_picture, "rotation_degrees", 0, StepTime / 2);
    }
}
```

A séta két dolog egyszerre: csúszik a helyére, és közben megbillen, minden lépésnél a másik oldalra. Lábakat nem kellett rajzolni hozzá.

### A képernyő

Új scene, a gyökere **User Interface**, a neve `CaveScreen`. Mentsd el: `cave_screen.tscn`.

| Node | Típus | Szülő | Beállítás |
|---|---|---|---|
| `Background` | `ColorRect` | `CaveScreen` | **Full Rect**, a **Color** `11151f` |
| `Margin` | `MarginContainer` | `CaveScreen` | **Full Rect**, mind a négy **Margin** `40` |
| `Columns` | `HBoxContainer` | `Margin` | **Separation** `40` |
| `View` % | `Control` | `Columns` | **Clip Contents** be, **Horizontal** **Expand** |
| `Rock` % | `ColorRect` | `View` | **Full Rect**, a **Color** `1c1a28` |
| `World` % | `Node2D` | `View` | |
| `Ground` % | `TileMapLayer` | `World` | lásd lent |
| `Tokens` % | `Node2D` | `World` | **Z Index** `2` |
| `TextColumn` | `VBoxContainer` | `Columns` | **Custom Minimum Size** `x` `300`, **Separation** `16` |
| `TitleLabel` % | `Label` | `TextColumn` | **Text** `A szint neve`, **Font Size** `36`, **Autowrap** **Word (Smart)**, **Custom Minimum Size** `x` `300` |
| `StatsLabel` % | `Label` | `TextColumn` | **Text** `Ellátsz: 6 mezőre`, **Font Size** `18`, **Font Color** `e8cf9a` |
| `LogLabel` % | `Label` | `TextColumn` | **Text** `Ide kerül, mi történt.`, **Font Size** `20`, **Autowrap** **Word (Smart)**, **Custom Minimum Size** `x` `300`, **Vertical** **Expand** |

A `%` azt jelöli, hogy egyedi neve van (**Access as Unique Name**).

A `Ground` csempekészlete a 9. fejezetből ismerős:

1. A **Tile Set** mezőben **New TileSet**, kattints rá, és a **Tile Size** legyen `64` és `64`.
2. A **TileSet** fülön húzd a `cave-tiles.svg` képet a **Tile Sources** listára. A kérdésre **No**.
3. A **Texture Region Size** `96` és `96`, aztán a három pontos menüből **Create Tiles in Non-Transparent Texture Regions**. Tizenöt csempe lett.
4. A **Select** eszközzel jelöld ki a hat falat (a két jobb szélső oszlopot), és a **Rendering > Z Index** legyen `1`.
5. A **Tile Set** mező melletti nyílnál **Save As…**, a neve `cave_tiles.tres`.

**Hol a kamera?** Nincs. A `View` egy ablak a falon, a **Clip Contents** miatt semmi sem lóg ki belőle, és mögötte a `World` csúszik ide-oda. Ha a hős jobbra lép, a világ megy balra. Egy kamera az egész képernyőt vinné magával, a szövegoszloppal együtt.

### A szabályok

Mielőtt a képernyő megmozdulna, valakinek tudnia kell, mit szabad. `Expedition.cs`:

```csharp
using Godot;

/// <summary>Egy barlangjárás szabályai: hol jár a hős. A képernyőről semmit sem tud.</summary>
public class Expedition(Cave cave)
{
    public Cave Cave { get; } = cave;

    public Vector2I Position { get; private set; } = cave.Start;

    public bool IsAtExit => Position == Cave.Exit;

    /// <summary>A hős lép egyet. Hamisat ad, ha arra szikla van.</summary>
    public bool TryStep(Vector2I direction)
    {
        Vector2I target = Position + direction;

        if (!Cave.IsGround(target))
        {
            return false;
        }

        Position = target;
        return true;
    }
}
```

Rövid, és még jócskán nőni fog. Azért külön osztály, mert a robotnak is ez kell majd, képernyő nélkül.

### A script

`CaveScreen.cs`:

```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>A barlang képernyője: lépked a játékossal, és kirakja a barlangot csempékből.</summary>
public partial class CaveScreen : Control
{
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

    private readonly List<string> _log = [];

    private Control _view;
    private ColorRect _rock;
    private Node2D _world;
    private TileMapLayer _ground;
    private Node2D _tokens;
    private Label _titleLabel;
    private Label _statsLabel;
    private Label _logLabel;

    private Expedition _expedition;
    private Token _hero;

    public override void _Ready()
    {
        _view = GetNode<Control>("%View");
        _rock = GetNode<ColorRect>("%Rock");
        _world = GetNode<Node2D>("%World");
        _ground = GetNode<TileMapLayer>("%Ground");
        _tokens = GetNode<Node2D>("%Tokens");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _statsLabel = GetNode<Label>("%StatsLabel");
        _logLabel = GetNode<Label>("%LogLabel");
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
        int seed = GD.RandRange(1, 99999);
        _expedition = new Expedition(new Mole(seed).Dig(plan));

        DrawGround(plan);
        PlaceTokens(hero.ClassName);
        _titleLabel.Text = plan.Name;
        _statsLabel.Text = $"{seed}. barlang";
        _log.Clear();
        WriteLine("Leértél. Nyilakkal vagy WASD-vel lépkedhetsz.");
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

            _hero.WalkTo(_ground.MapToLocal(_expedition.Position));
            await Wait(Token.StepTime);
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
        AddToken("chest", cave.Chest);
        AddToken("spring", cave.Spring);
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
```

- **Az `Explore`** pont olyan, mint a csata `Fight` metódusa: aki meghívja, az `await` után megtudja, sikerült-e. Hogy közben hány lépés volt, nem érdekli.
- **A `ReadDirection`** gombnyomásra vár. Minden képkockánál megnézi, le van-e nyomva valamelyik irány, és ha nincs, vár még egy képkockát. Ha nyomva tartod a gombot, a hős addig megy, amíg el nem engeded.
- **A `Walk`** emiatt egy közönséges `while`. A lépések között nincs mit számolni, ez nem a Pong. A történet is ilyen volt: amíg nem döntesz, semmi sem történik.
- **A `_Process`** gondoskodik róla, hogy a hős mindig az ablak közepén legyen. A `Round` nélkül a világ fél képpontokon is megállhatna, és a csempék között csíkok villannának.
- **Az `AddToken`** előbb teszi a figurát a fába, és csak utána adja meg a képét. A `_picture` a `_Ready` metódusban kap értéket, az pedig akkor fut le, amikor a figura a fába kerül.
- **A `DrawGround`** nyolcvan százalékban a sima talajt választja. Ha a három fajta egyforma gyakori, a repedésekből tapéta lesz. Az első változatban az volt.

A `cave_screen.tscn` scene-ben húzd a `token.tscn` fájlt a `CaveScreen` node **Token Scene** mezőjébe.

### Barlang a könyvben

A `Story.cs` fájlban a barlang is olyan, mint a próba meg a harc: egy hely, ahol a történet két irányba mehet.

```csharp
/// <summary>Egy barlangjárás, amelyen múlik, melyik oldal jön.</summary>
/// <param name="Plan">A szint neve a caves.json fájlban.</param>
/// <param name="FailTarget">Az oldal, ahová a kudarc visz.</param>
public record Descent(string Plan, string FailTarget);
```

A `Choice` megkapja, a `Fight` után:

```csharp
/// <summary>Egy választás. Amelyik adat hiányzik a fájlból, annak az értéke null lesz.</summary>
/// <param name="Text">A gomb felirata.</param>
/// <param name="Target">Az oldal, ahová visz.</param>
/// <param name="Needs">A tárgy, amely nélkül nem választható.</param>
/// <param name="Gives">A tárgy, amelyet a játékos megszerez vele.</param>
/// <param name="Takes">A tárgy, amelyet a játékos elveszít. Enélkül nem is választható.</param>
/// <param name="Becomes">A kaszt, amellyé a hős ettől válik.</param>
/// <param name="Only">Csak ez a kaszt látja.</param>
/// <param name="Check">A próba, amelyen a siker múlik.</param>
/// <param name="Fight">A harc, amelyen a siker múlik.</param>
/// <param name="Descent">A barlangjárás, amelyen a siker múlik.</param>
/// <param name="Experience">Ennyi tapasztalat jár érte, ha sikerül.</param>
/// <param name="HasLoot">Ha sikerül, véletlen zsákmány is jár.</param>
public record Choice(
    string Text, string Target,
    string Needs, string Gives, string Takes,
    string Becomes, string Only, Check Check,
    Fight Fight, Descent Descent, int Experience, bool HasLoot)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}
```

A `FindProblems` két új sora, a harcok alá:

```csharp
AddIfUnknown(problems, entry.Key, choice.Descent?.FailTarget, Pages.Keys);
AddIfUnknown(problems, entry.Key, choice.Descent?.Plan, CavePlan.All.Keys);
```

A `game.tscn` scene-ben húzd rá a `cave_screen.tscn` fájlt a `Game` node-ra, legyen az utolsó gyerek, **Full Rect**. A `Game.cs`:

```csharp
private CaveScreen _caveScreen;
```

```csharp
_caveScreen = GetNode<CaveScreen>("CaveScreen");
```

```csharp
CavePlan.Load();
```

Az utolsó megint a `Story.Load();` elé való. Az `AddChoiceButton` metódusba, a harc után:

```csharp
if (choice.Descent is not null)
{
    button.Text += " (barlang)";
}
```

A `Choose` metódusba, a harc ága után:

```csharp
else if (choice.Descent is not null)
{
    StartDescent(choice);
}
```

És a `StartFight` testvére:

```csharp
private async void StartDescent(Choice choice)
{
    _choiceList.Clear();
    CavePlan plan = CavePlan.All[choice.Descent.Plan];
    bool hasReachedExit = await _caveScreen.Explore(plan, _hero);

    if (hasReachedExit)
    {
        Succeed(choice);
    }
    else
    {
        ShowPage(choice.Descent.FailTarget);
    }
}
```

Most már jöhet az új `story.json`. Másold át a mintaprojektből. Így néz ki benne egy barlang:

```json
  "cave-again": {
    "title": "A barlang, megint",
    "image": "cave",
    "text": "A denevérek megismernek, és úgy tesznek, mintha aludnának. A túlsó kijárat mellett nyílik egy járat. Tegnap még nem volt ott.\nEgy kötél lóg bele. Lentről kaparászás hallatszik, aztán egy sóhaj, aztán megint kaparászás.",
    "choices": [
      { "text": "Leereszkedsz.", "target": "hideout", "descent": { "plan": "bats", "failTarget": "bats-rescue" } }
    ]
  }
```

### Rövidebb út

A barlangig végigjátszani a könyvet szép, de nem minden próba előtt. A könyvjelző fájl, tehát meg is lehet írni:

1. **Project > Open User Data Folder**. Az új projekt neve is új, úgyhogy ez a mappa még üres.
2. Hozz létre benne egy `save.json` fájlt:

```json
{ "page": "cave-again", "className": "wizard", "experience": 200, "items": [] }
```

3. Fordíts, futtasd, és válaszd azt, hogy **Folytatod, ahol abbahagytad.**

![Még minden látszik](img/walk.png)

A `className` lehet `rogue`, `fighter` vagy `cleric` is. Ha egy szintet végigjártál, a könyv továbblapoz, és a könyvjelző is. A `page` értéke, ahonnan barlang nyílik: `cave-again`, `hideout`, `drafts`.

## 14.6. Köd

Barlangnak jó. Felfedezni viszont nincs rajta mit, hiszen mindent látsz, ami az ablakba belefér.

### Mit lát a hős?

Aki bölcs, az a homályban is észrevesz ezt-azt. A `Hero.cs`:

```csharp
/// <summary>Ennyi mezőre világít a lámpása. Aki bölcs, az a homályban is észrevesz ezt-azt.</summary>
public int Sight => 4 + GetModifier("bölcsesség");
```

A varázsló hat mezőre lát el, a pap hétre, a zsivány és a harcos négyre. Így a bölcsesség is ér valamit, pedig ebben a játékban eddig alig került elő.

A távolság kevés, a sarkon túlra akkor sem látsz, ha egy lépésre van. Húzzunk egyenest a két mező közé, és menjünk végig rajta:

![Ellát-e odáig?](img/sight.svg)

Annyi megállót teszünk az egyenesre, ahány mezőnyire a cél a hosszabbik irányban van. Mindegyik megálló beleesik egy mezőbe. Ha az szikla, vége. A `Cave.cs`:

```csharp
/// <summary>Ellátni-e egyik mezőről a másikra? A cél maga lehet szikla is.</summary>
public bool CanSee(Vector2I from, Vector2I to)
{
    Vector2 way = to - from;
    int steps = Mathf.Max(Mathf.Abs(to.X - from.X), Mathf.Abs(to.Y - from.Y));

    for (int i = 1; i < steps; i++)
    {
        if (!IsGround(from + (Vector2I)(way * i / steps).Round()))
        {
            return false;
        }
    }

    return true;
}
```

A ciklus egytől indul, és a cél *előtt* áll meg. A hős saját mezője nem érdekes, a célnak pedig szabad sziklának lennie, különben a falakat sosem látnád.

Az `Expedition.cs` mostantól a hőst is ismeri, és minden lépés után körülnéz:

```csharp
using System.Collections.Generic;
using Godot;

/// <summary>Egy barlangjárás szabályai: hol jár a hős, és mit lát. A képernyőről semmit sem tud.</summary>
public class Expedition
{
    private readonly Hero _hero;
    private readonly HashSet<Vector2I> _known = [];

    public Cave Cave { get; }

    public Vector2I Position { get; private set; }

    /// <summary>Amit a hős most lát.</summary>
    public HashSet<Vector2I> Visible { get; private set; }

    /// <summary>Amit már látott valamikor.</summary>
    public IReadOnlySet<Vector2I> Known => _known;

    public int Sight => _hero.Sight;

    public bool IsAtExit => Position == Cave.Exit;

    public Expedition(Cave cave, Hero hero)
    {
        _hero = hero;
        Cave = cave;
        Position = cave.Start;
        LookAround();
    }

    /// <summary>A hős lép egyet. Hamisat ad, ha arra szikla van.</summary>
    public bool TryStep(Vector2I direction)
    {
        Vector2I target = Position + direction;

        if (!Cave.IsGround(target))
        {
            return false;
        }

        Position = target;
        LookAround();
        return true;
    }

    private void LookAround()
    {
        Visible = [];

        for (int x = -Sight; x <= Sight; x++)
        {
            for (int y = -Sight; y <= Sight; y++)
            {
                Vector2I offset = new(x, y);

                if (offset.Length() < Sight + 0.5f && Cave.CanSee(Position, Position + offset))
                {
                    Visible.Add(Position + offset);
                }
            }
        }

        _known.UnionWith(Visible);
    }
}
```

A `Visible` az, amit most látsz, minden lépésnél újra elkészül. A `Known` csak nő: ez az emlékezet.

### Egy kép, amelyen egy képpont egy mező

![Mezők, elmosva, gomolyogva](img/mist-steps.png)

A ködöt nem csempékből rakjuk ki, hanem **egyetlen képből**, amelyen minden mezőnek egy képpont jut. A világos képpont sűrű köd, a fekete tiszta idő. A barlang képe így ötven-hatvan képpont széles, és hatvannégyszeresére nagyítjuk.

A bal oldali képen a képpontok négyzetek. A középsőn a Godot magától elmossa őket, mert nagyításkor a szomszédos képpontok közötti átmenetet is kiszámolja. Ezt a videokártya ingyen adja. A jobb oldalin a 13. fejezet zajtextúrája keveri meg az egészet, és a lámpás fénye is ott van.

A `mist.gdshader` a temető ködének rokona:

```glsl
shader_type canvas_item;

uniform sampler2D noise : repeat_enable;
uniform vec4 color : source_color;
uniform vec2 cells;
uniform float speed;

void fragment() {
	float thickness = texture(TEXTURE, UV).r;
	vec2 place = UV * cells * 0.06;
	float slow = texture(noise, place + vec2(TIME * speed, 0.0)).r;
	float fast = texture(noise, place * 1.7 - vec2(TIME * speed * 2.0, 0.0)).r;
	float swirl = slow + fast - 1.0;
	float edge = thickness * (1.0 - thickness);
	COLOR = vec4(color.rgb + swirl * 0.12, clamp(thickness + swirl * edge * 2.0, 0.0, 1.0));
}
```

- **A `thickness`** a kis képből jön, a `texture(TEXTURE, UV)` már az elmosott értéket adja.
- **A `swirl`** két egymással szemben úszó zaj összege, nagyjából a nulla körül.
- **Az `edge`** mondja meg, hol gomolyoghat a köd. A `t · (1 − t)` nulla, ha a `t` nulla, és akkor is, ha egy, középen a legnagyobb. Tiszta helyre így nem szökik be köd, a sűrűben nem keletkezik lyuk, a széle viszont mozog.

A `Mist.cs`:

```csharp
using System;
using Godot;

/// <summary>A barlang köde: egy kép, amelyen minden mező egyetlen képpont. Minél világosabb, annál sűrűbb ott a köd.</summary>
public partial class Mist : Sprite2D
{
    /// <summary>Ennyi mezővel lóg túl a köd a barlangon, hogy a szélén se lásson ki senki.</summary>
    private const int Margin = 12;

    private const byte Unknown = 255;
    private const byte Remembered = 150;
    private const byte Dim = 110;

    [Export] private double _speed = 900;

    private Rect2I _area;
    private byte[] _thickness = [];
    private byte[] _target = [];
    private Image _image;
    private ImageTexture _texture;

    /// <summary>Mindent betakar.</summary>
    public void Cover(Cave cave, Color color, int cellSize)
    {
        _area = cave.Bounds.Grow(Margin);
        _thickness = new byte[_area.Area];
        Array.Fill(_thickness, Unknown);
        _target = [.. _thickness];

        _image = Image.CreateFromData(_area.Size.X, _area.Size.Y, false, Image.Format.L8, _thickness);
        _texture = ImageTexture.CreateFromImage(_image);
        Texture = _texture;
        Position = _area.Position * cellSize;
        Scale = Vector2.One * cellSize;

        ShaderMaterial material = (ShaderMaterial)Material;
        material.SetShaderParameter("color", color);
        material.SetShaderParameter("cells", _area.Size);
    }

    /// <summary>Megadja, hol milyen sűrű legyen. A köd innen magától húzódik oda.</summary>
    public void Follow(Expedition expedition)
    {
        for (int i = 0; i < _target.Length; i++)
        {
            Vector2I cell = _area.Position + new Vector2I(i % _area.Size.X, i / _area.Size.X);
            float distance = cell.DistanceTo(expedition.Position) / expedition.Sight;

            _target[i] = expedition.Visible.Contains(cell) ? (byte)(Dim * Mathf.Min(1, distance * distance))
                : expedition.Known.Contains(cell) ? Remembered
                : Unknown;
        }
    }

    public override void _Process(double delta)
    {
        if (_image is null)
        {
            return;
        }

        for (int i = 0; i < _thickness.Length; i++)
        {
            _thickness[i] = (byte)Mathf.MoveToward(_thickness[i], _target[i], _speed * delta);
        }

        _image.SetData(_area.Size.X, _area.Size.Y, false, Image.Format.L8, _thickness);
        _texture.Update(_image);
    }
}
```

- **Az `L8`** olyan képformátum, amelyben egy képpont egyetlen bájt: 0 fekete, 255 fehér. Ezért lehet a kép egy egyszerű `byte[]`.
- **Két tömb van.** A `_target` az, amilyennek a ködnek lennie kellene, a `_thickness` az, amilyen most. A `_Process` az elsőt követi a másodikkal, ettől a köd *elhúzódik*, és nem eltűnik.
- **Amit már láttál, de most nem**, az félhomályban marad. A lámpás körüli fényt a távolság négyzete halványítja: közel hozzád alig, a széle felé gyorsan.
- **A `Margin`** miatt a köd a barlangon túl is folytatódik. A kis kép széle különben ott lenne az ablakban.

### A helyére

A `cave_screen.tscn` scene-ben:

1. A `World` alá, a `Tokens` után egy `Sprite2D`, a neve `Mist`, egyedi névvel. Az **Offset > Centered** ki, a **Z Index** `3`. Csatold hozzá a `Mist.cs` scriptet.
2. A **Material** mezőben **New ShaderMaterial**, a **Shader** lenyílójából **New Shader…**, a neve `mist.gdshader`, a tartalma a fenti. A megjelenő **Shader Parameters** közül a **Noise** új **NoiseTexture2D**, a **Seamless** be, a **Noise** mezője új **FastNoiseLite**, a **Speed** pedig `0.02`. A másik kettőt a script tölti ki.
3. A `View` alá, a `World` után egy `TextureRect`, a neve `LampLight`. A **Texture** új **GradientTexture2D**: a **Fill** **Radial**, a **From** `0.5` és `0.5`, a **To** `1` és `0.5`. A **Gradient** mindkét végpontja `ffc26b`, a balé `102`, a jobbé `0` átlátszósággal (**A**).
4. A `LampLight` **Expand Mode** értéke **Ignore Size**, a **Custom Minimum Size** `520` és `520`, a **Z Index** `1`, és csak ezután az **Anchor preset**: **Center**.

A sorrend, alulról fölfelé: talaj, fal, lámpafény, figurák, köd. Ezt a **Z Index** intézi. A lámpás mindig középen van, hiszen a hős is, ezért a fénynek nem kell követnie senkit.

A `CaveScreen.cs` mezői és a `_Ready`:

```csharp
private Mist _mist;
```

```csharp
_mist = GetNode<Mist>("%Mist");
```

Az `Explore` a hőst is odaadja az expedíciónak, betakarja a barlangot, és kiírja, meddig látsz el:

```csharp
/// <summary>Lejátszik egy teljes barlangjárást. Igazat ad, ha a hős kijutott.</summary>
public async Task<bool> Explore(CavePlan plan, Hero hero)
{
    int seed = GD.RandRange(1, 99999);
    _expedition = new Expedition(new Mole(seed).Dig(plan), hero);

    DrawGround(plan);
    PlaceTokens(hero.ClassName);
    _mist.Cover(_expedition.Cave, new Color(plan.Mist), _ground.TileSet.TileSize.X);
    _titleLabel.Text = plan.Name;
    _statsLabel.Text = $"{seed}. barlang\nEllátsz: {hero.Sight} mezőre";
    _log.Clear();
    WriteLine("Leértél. Nyilakkal vagy WASD-vel lépkedhetsz.");
    ShowSight();
    Show();

    bool hasReachedExit = await Walk();
    Hide();
    return hasReachedExit;
}
```

A `Walk` metódusban a `_hero.WalkTo(…)` sor helyére ez kerül:

```csharp
ShowSight();
```

```csharp
/// <summary>Odateszi a hőst, és elhúzza a ködöt onnan, ahová a hős ellát.</summary>
private void ShowSight()
{
    _hero.WalkTo(_ground.MapToLocal(_expedition.Position));

    _mist.Follow(_expedition);
}
```

Fordíts, és futtasd. A falak most a lámpás fényében bukkannak elő, és mire elmész, visszaúszik eléjük a köd.

## 14.7. Lakók

A barlangban laknak is. Mindenki alszik, és jobb is, ha így marad.

![Pszt!](img/sleeping.png)

### Ki ő, és hol van?

`Creature.cs`:

```csharp
using Godot;

/// <summary>Egy szörny a barlangban: ki ő, hol van, és ébren van-e.</summary>
public class Creature(Enemy kind, Vector2I cell)
{
    public Enemy Kind { get; } = kind;

    public Vector2I Cell { get; set; } = cell;

    public bool IsAwake { get; set; }
}
```

A helyüket a vakond jelöli ki. A `Cave.cs`, a `Spring` alá:

```csharp
/// <summary>Ahol a szörnyek alszanak.</summary>
public Vector2I[] Lairs { get; init; } = [];
```

A `GetLetter` egy új sora, a forrás után:

```csharp
: Lairs.Contains(cell) ? 'z'
```

A `Mole.cs` új állandója, és a `Furnish` a szörnyek számával:

```csharp
/// <summary>A bejárathoz ennél közelebb nem alszik senki.</summary>
private const int SafeDistance = 8;
```

```csharp
/// <summary>Kijelöli, mi hol legyen. A kijárat a legtávolabbi üregbe kerül.</summary>
private Cave Furnish(List<Vector2I> dens, int creatures)
{
    Dictionary<Vector2I, int> distances = new Cave(_ground).GetDistances(dens[0]);
    Vector2I exit = dens.MaxBy(den => distances[den]);
    Vector2I[] others = [.. dens.Where(den => den != dens[0] && den != exit)];
    _random.Shuffle(others);

    // A szörnyek közül az első a kijárat, a második a láda mellett alszik, a többi bárhol.
    Vector2I[] lairs = [.. _ground.Where(cell => distances[cell] >= SafeDistance && !dens.Contains(cell))];
    _random.Shuffle(lairs);
    lairs = [exit + Vector2I.Left, others[0] + Vector2I.Left, .. lairs];

    return new Cave(_ground)
    {
        Start = dens[0],
        Exit = exit,
        Chest = others[0],
        Spring = others[1],
        Lairs = [.. lairs.Distinct().Take(creatures)]
    };
}
```

```csharp
return Furnish(dens, plan.Creatures.Length);
```

A `caves.json` listája ettől kap értelmet: az első név a kijáratnál alszik, a második a ládánál. A legnehezebb ellenfél mindig ott lesz, ahol a legkevésbé hiányzik. A `Distinct` arra való, ha két hely véletlenül ugyanaz lenne.

### Mi hallatszik?

Aki ügyes, az halkabban jár. A `Hero.cs`:

```csharp
/// <summary>Ennyi lépésről hallják meg a szörnyek. Aki ügyes, az halkabban jár.</summary>
public int Noise => Mathf.Max(1, 5 - GetModifier("ügyesség"));
```

A zsiványt két lépésről hallják meg, a papot hatról. A pap cserébe messzebb lát, tehát előbb tudja, kit fog felébreszteni.

A ládához a hősnek magának kell tudnia zsákmányt találni. A `FindLoot` eddig a `Game` metódusa volt. Töröld onnan, és tedd át a `Hero` osztályba, egy kicsit átalakítva:

```csharp
/// <summary>Véletlen tárgy a saját kasztja tárgyaiból, olyan, amilyen még nincs nála. Null, ha már mind megvan.</summary>
public string FindLoot()
{
    string[] candidates = [.. Item.All.Keys
        .Where(name => Item.All[name].ClassName == ClassName && !items.Contains(name))];

    if (candidates.Length == 0)
    {
        return null;
    }

    string loot = candidates[Dice.Roll(candidates.Length) - 1];
    items.Add(loot);
    return loot;
}
```

Most hat tárgy van kasztonként, és a könyv végére akár el is fogyhatnak. Ilyenkor `null` az eredmény, és ezt a láda majd kiírja. A `Game.cs` `Succeed` metódusában a régi hívás helyett:

```csharp
_hero.FindLoot();
```

### Sebek, amelyek megmaradnak

A `Combatant` eddig minden harchoz újonnan készült, teli életerővel. Most ugyanaz a `Combatant` megy végig az egész szinten. Három dolog változik rajta. A ládából előkerülhet egy sisak, tehát a lapja cserélhető, és kívülről is adhatunk neki előnyt:

```csharp
public Sheet Sheet { get; set; } = sheet;
```

```csharp
public bool HasAdvantage { get; set; }
```

És meg tud pihenni:

```csharp
/// <summary>Sérült, vagy elhasznált valamit. Ilyenkor van értelme pihenni.</summary>
public bool IsTired => HitPoints < Sheet.HitPoints || _used.Keys.Any(move => move.Uses is not null);
```

```csharp
/// <summary>Kipiheni magát: újra teli az életereje, és minden mozdulata megvan.</summary>
public void Rest()
{
    HitPoints = Sheet.HitPoints;
    _used.Clear();
}
```

A csata képernyőjéhez nem kell hozzányúlni. Az eddig is két `Combatant` harcát játszotta le, és nem kérdezte, honnan jöttek.

### Egy lépés

![Egy lépés a barlangban](img/step-flow.svg)

Az `Expedition.cs` a végleges formájában:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy barlangjárás szabályai: ki hol áll, mit lát, és ki ébredt fel. A képernyőről semmit sem tud.</summary>
public class Expedition
{
    /// <summary>Ennél messzebbről a szörny már nem követi a hőst, inkább visszaalszik.</summary>
    private const int LosingDistance = 9;

    /// <summary>Aki most ébredt, az álmos: minden negyedik lépésnél megáll ásítani. Ezért lehet elfutni előle.</summary>
    private const int YawnEvery = 4;

    private readonly Hero _hero;
    private readonly HashSet<Vector2I> _known = [];

    private int _steps;

    public event Action<Creature> WokeUp;
    public event Action<Creature> FellAsleep;
    public event Action<string> ChestOpened;
    public event Action Rested;

    public Cave Cave { get; }

    /// <summary>A hős a harchoz. Az életereje és a készlete az egész szintre szól.</summary>
    public Combatant Fighter { get; }

    public Vector2I Position { get; private set; }

    public List<Creature> Creatures { get; }

    /// <summary>Akivel most meg kell küzdeni, vagy null.</summary>
    public Creature Opponent { get; private set; }

    /// <summary>Amit a hős most lát.</summary>
    public HashSet<Vector2I> Visible { get; private set; }

    /// <summary>Amit már látott valamikor.</summary>
    public IReadOnlySet<Vector2I> Known => _known;

    public bool IsChestOpen { get; private set; }

    public bool IsSpringUsed { get; private set; }

    public int Sight => _hero.Sight;

    public int Noise => _hero.Noise;

    public bool IsAtExit => Position == Cave.Exit;

    public Expedition(Cave cave, CavePlan plan, Hero hero)
    {
        _hero = hero;
        Cave = cave;
        Fighter = new Combatant("Te", hero.Sheet);
        Position = cave.Start;
        Creatures = [.. plan.Creatures.Zip(cave.Lairs, (name, lair) => new Creature(Enemy.All[name], lair))];
        LookAround();
    }

    /// <summary>A hős lép egyet, és utána mindenki más is. Hamisat ad, ha arra szikla van.</summary>
    public bool TryStep(Vector2I direction)
    {
        Vector2I target = Position + direction;

        if (Creatures.Find(creature => creature.Cell == target) is Creature inTheWay)
        {
            Meet(inTheWay);
            return true;
        }

        if (!Cave.IsGround(target))
        {
            return false;
        }

        Position = target;
        LookAround();
        UsePlace();

        if (!IsAtExit)
        {
            MoveCreatures();
        }

        return true;
    }

    /// <summary>Győzött a hős, az ellenfél odébbáll.</summary>
    public void SendAway()
    {
        Creatures.Remove(Opponent);
        Opponent = null;
    }

    /// <summary>Aki alvó szörnyre támad, az előnyben kezd.</summary>
    private void Meet(Creature creature)
    {
        Opponent = creature;
        Fighter.HasAdvantage = !creature.IsAwake;
    }

    private void LookAround()
    {
        Visible = [];

        for (int x = -Sight; x <= Sight; x++)
        {
            for (int y = -Sight; y <= Sight; y++)
            {
                Vector2I offset = new(x, y);

                if (offset.Length() < Sight + 0.5f && Cave.CanSee(Position, Position + offset))
                {
                    Visible.Add(Position + offset);
                }
            }
        }

        _known.UnionWith(Visible);
    }

    private void UsePlace()
    {
        if (Position == Cave.Chest && !IsChestOpen)
        {
            IsChestOpen = true;
            string loot = _hero.FindLoot();
            Fighter.Sheet = _hero.Sheet;
            LookAround();
            ChestOpened?.Invoke(loot);
        }

        if (Position == Cave.Spring && !IsSpringUsed && Fighter.IsTired)
        {
            IsSpringUsed = true;
            Fighter.Rest();
            Rested?.Invoke();
        }
    }

    /// <summary>Aki alszik, az felébredhet. Aki ébren van, az közelebb lép.</summary>
    private void MoveCreatures()
    {
        Dictionary<Vector2I, int> distances = Cave.GetDistances(Position);
        _steps++;

        foreach (Creature creature in Creatures)
        {
            int distance = distances[creature.Cell];

            if (!creature.IsAwake && distance <= Noise)
            {
                creature.IsAwake = true;
                WokeUp?.Invoke(creature);
            }
            else if (creature.IsAwake && distance > LosingDistance)
            {
                creature.IsAwake = false;
                FellAsleep?.Invoke(creature);
            }
            else if (creature.IsAwake && _steps % YawnEvery != 0)
            {
                Chase(creature, distances);
            }
        }
    }

    /// <summary>A szomszédos mezők közül arra lép, amelyik a legközelebb van a hőshöz.</summary>
    private void Chase(Creature creature, Dictionary<Vector2I, int> distances)
    {
        Vector2I next = Cave.Directions
            .Select(direction => creature.Cell + direction)
            .Where(cell => Cave.IsGround(cell) && Creatures.All(other => other.Cell != cell))
            .Append(creature.Cell)
            .MinBy(cell => distances[cell]);

        if (next == Position)
        {
            Meet(creature);
        }
        else
        {
            creature.Cell = next;
        }
    }
}
```

- **A `Zip`** két listát összecipzároz: az első név az első helyre kerül, a második a másodikra.
- **A `MoveCreatures`** egyszer számolja ki a távolságokat, a *hőstől* mérve, és ez minden szörnynek elég. A hang sem megy át a sziklán: a távolság lépésekben van megadva, tehát a fal túloldalán alvó goblin nem hall meg.
- **A `Chase`** a négy szomszédos mező közül arra lép, amelyiken a legkisebb szám van. Más dolga nincs. A szörny nem tudja, hol vagy, csak azt, merre lejt a térkép. Az `Append(creature.Cell)` miatt helyben is maradhat, ha mindenki más útban van.
- **A `YawnEvery` és a `LosingDistance`** a menekülő barátai. Aki az imént ébredt, az minden negyedik lépésnél megáll ásítani, és aki kilenc lépésnél jobban lemarad, visszaalszik. Az első változatban nem ásítottak. Mindenki pont olyan gyors volt, mint a hős, és soha senki nem maradt le.
- **Az események** szólnak a képernyőnek, ha történt valami. A robot majd fel sem iratkozik rájuk, és attól még minden működik.
- **Az `Opponent`** nem esemény, hanem adat, mert a harcot meg kell várni. A képernyő minden lépés után megnézi, van-e.

### A képernyőn

A `token.tscn` scene-ben a `Token` alá egy második `Sprite2D`, a neve `SleepSign`, a **Texture** a `sleep.svg`, a **Position** `18` és `-44`, a **Scale** `0.6` és `0.6`. A szem ikonnal rejtsd el. A `Token.cs`:

```csharp
private Sprite2D _sleepSign;
```

```csharp
public bool IsSleeping
{
    set => _sleepSign.Visible = value;
}
```

```csharp
_sleepSign = GetNode<Sprite2D>("SleepSign");
```

A `cave_screen.tscn` scene-ben húzd a `health_bar.tscn` fájlt a `TextColumn` alá, a neve `HeroBar`, egyedi névvel. A **Fill** stílusa itt is új **StyleBoxFlat**: `3e7954`, a sarkai `6`.

![A kész cave_screen.tscn. A négy hang a fejezet végén kerül bele.](img/cave-scene.png)

A `CaveScreen.cs` új mezői:

```csharp
[Export] private Battle _battle;
```

```csharp
private readonly Dictionary<Creature, Token> _creatures = [];
```

```csharp
private HealthBar _heroBar;
```

```csharp
private Token _chest;
private Token _spring;
private int _seed;
```

A `_Ready` metódusba:

```csharp
_heroBar = GetNode<HealthBar>("%HeroBar");
```

Az első mezőt a `game.tscn` scene-ben kell kitölteni, mert a csata ott van: jelöld ki a `CaveScreen` node-ot, és a **Battle** mezőjébe húzd bele a `Battle` node-ot.

A `_creatures` szótár köti össze a szabályokat a képpel: melyik szörnyhöz melyik figura tartozik. Az `Explore` feliratkozik az eseményekre, a `Walk` pedig minden lépés után megkérdezi, nem kell-e harcolni:

```csharp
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

        ShowSight();
        await Wait(Token.StepTime);

        if (_expedition.Opponent is Creature opponent && !await Fight(opponent))
        {
            return false;
        }
    }

    return true;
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
```

**Miért kell elrejteni a barlangot a csata alatt?** Az első változatban a harc elindult, és semmi sem látszott belőle. A csata képernyője ott volt, csak a barlang mögött. A **Z Index** ugyanis nem a saját szülőjén belül rendez, hanem az egész képernyőn, tehát a kettes és hármas rétegen lévő figurák és köd az egyszerű csata *elé* kerültek.

A `PlaceTokens` minden szörnynek is ad egy figurát, a `ShowSight` pedig csak azt mutatja meg, akit a hős lát:

```csharp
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
```

A három eseménykezelő, és a felirat, amelyet a láda is megváltoztathat, mert egy szemüveggel messzebb látsz:

```csharp
private void WakeCreature(Creature creature)
{
    WriteLine($"{creature.Kind.Name}: felébredt.");
}

private void OpenChest(string loot)
{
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
    _spring.Picture = LoadToken("spring-dry");
    _heroBar.ShowHitPoints(_expedition.Fighter);
    WriteLine("Meleg víz. Kipihented magad.");
}
```

Végül a `Story.cs` `FindProblems` metódusa a barlangok lakóit is ellenőrizheti, a `return` előtt:

```csharp
foreach (KeyValuePair<string, CavePlan> entry in CavePlan.All)
{
    foreach (string creature in entry.Value.Creatures)
    {
        AddIfUnknown(problems, entry.Key, creature, Enemy.All.Keys);
    }
}
```

Fordíts, és futtasd.

![Felébredt](img/bat-fight.png)

Van, akit megkerülni jobb. A cseppkőnek látszó valami például a kijárat mellett lóg, és nem cseppkő.

## 14.8. Kinek sikerül?

Három szint, négy kaszt, minden alkalommal más barlang. Ezt kézzel ki nem próbálod. A 10. fejezetben a gép harcolt helyettünk, most sétálni is megtanul. A `Balance.cs` új tartalma:

```csharp
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Mérleg: egy robot rengeteg barlangot végigjár képernyő nélkül, és kiírja, melyik kaszt mire jutott.</summary>
public partial class Balance : Node
{
    [Export] private int _caves = 100;

    private int _steps;

    public override void _Ready()
    {
        HeroClass.Load();
        Enemy.Load();
        Item.Load();
        CavePlan.Load();

        foreach (KeyValuePair<string, CavePlan> entry in CavePlan.All)
        {
            foreach (string className in HeroClass.All.Keys)
            {
                int wins = 0;
                int hitPoints = 0;
                _steps = 0;

                for (int seed = 0; seed < _caves; seed++)
                {
                    Hero hero = new(className, [], 200);
                    Expedition expedition = new(new Mole(seed).Dig(entry.Value), entry.Value, hero);

                    if (HasReachedExit(expedition))
                    {
                        wins++;
                        hitPoints += expedition.Fighter.HitPoints * 100 / expedition.Fighter.Sheet.HitPoints;
                    }
                }

                GD.Print($"{entry.Key}, {HeroClass.All[className].Name}: {100 * wins / _caves}%, "
                    + $"{_steps / _caves} lépés, a végén {hitPoints / Mathf.Max(1, wins)}% életerő");
            }
        }

        GetTree().Quit();
    }

    private bool HasReachedExit(Expedition expedition)
    {
        while (!expedition.IsAtExit)
        {
            _steps++;
            expedition.TryStep(ChooseStep(expedition));

            if (expedition.Opponent is not null)
            {
                Enemy enemy = expedition.Opponent.Kind;

                if (!HasWon(expedition.Fighter, new Combatant(enemy.Name, enemy.Sheet)))
                {
                    return false;
                }

                expedition.SendAway();
            }
        }

        return true;
    }

    /// <summary>A robot egyet lép arra, amerre menni akar.</summary>
    private static Vector2I ChooseStep(Expedition expedition)
    {
        Dictionary<Vector2I, int> distances = expedition.Cave.GetDistances(ChooseGoal(expedition));

        return Cave.Directions
            .Where(direction => expedition.Cave.IsGround(expedition.Position + direction))
            .MinBy(direction => distances[expedition.Position + direction]);
    }

    /// <summary>Ha gyenge, a forráshoz. Ha látta a ládát, oda. Ha megvan a kijárat is, kimegy. Különben felfedez.</summary>
    private static Vector2I ChooseGoal(Expedition expedition)
    {
        Cave cave = expedition.Cave;
        Combatant fighter = expedition.Fighter;
        bool isWeak = fighter.HitPoints * 2 < fighter.Sheet.HitPoints;

        if (isWeak && !expedition.IsSpringUsed && expedition.Known.Contains(cave.Spring))
        {
            return cave.Spring;
        }

        if (!expedition.IsChestOpen && expedition.Known.Contains(cave.Chest))
        {
            return cave.Chest;
        }

        if (expedition.IsChestOpen && expedition.Known.Contains(cave.Exit))
        {
            return cave.Exit;
        }

        Dictionary<Vector2I, int> distances = cave.GetDistances(expedition.Position);

        return cave.Ground
            .Where(cell => cell != cave.Exit && !expedition.Known.Contains(cell))
            .DefaultIfEmpty(cave.Exit)
            .MinBy(cell => distances[cell]);
    }

    private static bool HasWon(Combatant hero, Combatant enemy)
    {
        while (true)
        {
            TakeTurn(hero, enemy);

            if (enemy.IsDown)
            {
                return true;
            }

            TakeTurn(enemy, hero);

            if (hero.IsDown)
            {
                return false;
            }
        }
    }

    private static void TakeTurn(Combatant attacker, Combatant target)
    {
        Move move;

        do
        {
            move = attacker.PickMove();
            attacker.Use(move);

            for (int i = 0; i < move.Attacks && move.Damage is not null; i++)
            {
                attacker.Attack(target, move);
            }
        }
        while (move.IsQuick && !target.IsDown);
    }
}
```

A robot nem csal: a `ChooseGoal` csak olyasmiről dönt, amit a hős már látott. Ha gyenge, és tudja, hol a forrás, odamegy. Ha látta a ládát, kinyitja. Egyébként a legközelebbi mező felé tart, amelyet még nem ismer. Azt viszont, hogy egy szörnyet meg is lehetne kerülni, nem tudja.

Nyisd meg a `balance.tscn` scene-t, és **F6**. Legyen fél perc türelmed, a robot ezerhatszázszor mászik le:

```text
bats, Varázsló: 95%, 73 lépés, a végén 87% életerő
bats, Zsivány: 100%, 82 lépés, a végén 86% életerő
bats, Harcos: 100%, 81 lépés, a végén 78% életerő
bats, Pap: 99%, 75 lépés, a végén 79% életerő
goblins, Varázsló: 92%, 100 lépés, a végén 79% életerő
goblins, Zsivány: 95%, 99 lépés, a végén 84% életerő
goblins, Harcos: 98%, 102 lépés, a végén 76% életerő
goblins, Pap: 94%, 95 lépés, a végén 75% életerő
goblins-calm, Varázsló: 100%, 100 lépés, a végén 85% életerő
goblins-calm, Zsivány: 100%, 99 lépés, a végén 89% életerő
goblins-calm, Harcos: 99%, 99 lépés, a végén 83% életerő
goblins-calm, Pap: 99%, 93 lépés, a végén 81% életerő
drafts, Varázsló: 66%, 117 lépés, a végén 73% életerő
drafts, Zsivány: 96%, 125 lépés, a végén 75% életerő
drafts, Harcos: 98%, 129 lépés, a végén 70% életerő
drafts, Pap: 73%, 115 lépés, a végén 74% életerő
```

A te számaid nem pontosan ezek lesznek. A barlangok ugyanazok, hiszen a számuk nullától kilencvenkilencig megy, a kocka viszont minden futásnál másképp gurul. Száz barlangnál tíz százalék eltérés is belefér.

Olvassuk el, mit mond:

- **Az első szint bemelegítés**, és ez rendben is van. Itt tanulod meg, hogyan mozogj.
- **A goblinok nyugodtan veszélytelenebbek**, mint pánikban. Aki a könyvben szépen beszél velük, könnyebb szintet kap. A karizma itt három goblint ér.
- **A piszkozatok nehezek**, a varázslónak és a papnak főleg. A robotnál viszont egyetlen tárgy sincs. Két tárggyal (annyi biztosan összegyűlik addig, ha kinyitod a ládákat) négyszáz barlangon a varázsló 80, a zsivány 95, a harcos 98, a pap 92 százalékot ért el.

A vereség pedig nem a vége: egy gombóc papírban ébredsz, és a vakond addigra új barlangot ásott.

## 14.9. Négy hang

A `cave_screen.tscn` gyökere alá négy `AudioStreamPlayer`:

| Node | Hang | Volume dB | Mikor szól? |
|---|---|---|---|
| `StepSound` | `step.wav` | `-10` | minden lépésnél |
| `WakeSound` | `wake.wav` | `-4` | ha valaki felébredt |
| `ChestSound` | `chest.wav` | `-4` | a ládánál |
| `SpringSound` | `spring.wav` | `-4` | a forrásnál |

A mezők és a `GetNode` sorok a szokásosak. Az utolsó három lejátszása a három eseménykezelő első sora. A lépésé a `Walk` metódusban, a `ShowSight();` elé kerül:

```csharp
_stepSound.PitchScale = (float)GD.RandRange(0.9, 1.1);
_stepSound.Play();
```

A `PitchScale` minden lépést egy kicsit másképp szólaltat meg. Száz egyforma koppanás kopogás, száz különböző séta.

Töröld a `save.json` fájlt, és kezdd el a könyvet az elején, a fogadó ablakánál. Vidd le a levelet.

## Próbáld ki

1. Írd át a `bats` tervben a `dens` értékét `12`-re, a méretet hagyd. Mi történik, és miért nem fagy le a program? Mi történik `3`-nál?
2. Vedd ki a `Mole.cs` fölösleges járatát, és játssz egyet. Mikor hiányzik?
3. Írj egy új szintet: a fogadó pincéjét. Kód nem kell hozzá, csak a `caves.json` és egy oldal a `story.json` fájlban. Mi az, amihez mégis kellene?
4. **A nap barlangja:** a szám legyen a mai dátumból (`System.DateTime.Today.DayOfYear`). Ma mindenki ugyanazt a barlangot kapja, holnap mindenki másikat.
5. Mi történik, ha a szörnyek távolságát légvonalban méred (`creature.Cell.DistanceTo(Position)`), és nem lépésekben? Ki jár rosszabbul?
6. Tanítsd meg a robotot kerülni: ha alvó szörnyet lát, és van más út, menjen arra. Melyik kaszton segít a legtöbbet?

## Ellenőrizd

- ☐ Ugyanaz a szám ugyanazt a barlangot adja, akárhányszor futtatod.
- ☐ A `Survey` ezer barlangja között nincs hibaüzenet.
- ☐ A sarkon túlra nem látsz, a falakat viszont látod.
- ☐ Ahol már jártál, ott félhomály van, nem sűrű köd.
- ☐ A pap messzebb lát, mint a harcos, a zsiványt pedig nehezebben hallják meg.
- ☐ Ha elég messzire futsz valaki elől, visszaalszik.
- ☐ Harc után az életerőd annyi, amennyi maradt, a forrásnál megint teli.
- ☐ A forrás csak egyszer jó, és teli életerővel nem használod el véletlenül.
- ☐ Vereség után új barlangot kapsz, nem ugyanazt.
- ☐ El tudod mondani, miért elég az összes szörnynek egyetlen távolságtérkép.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `JsonException: The JSON property 'descent' could not be mapped…` | A `story.json` már az új, a `Choice` még a régi. | A `Choice` rekordba kerüljön be a `Descent Descent`. |
| `KeyNotFoundException: The given key 'bats' was not present…` | A tervek nincsenek beolvasva. | `CavePlan.Load();` a `_Ready` metódusban, a `Story.Load();` elé. |
| A barlang kilóg a szövegre. | A `View` nem vág. | **Clip Contents** be. |
| A csempék helyett összevágott darabok látszanak. | A **Texture Region Size** nem `96`. | **TileSet** fül, **Setup**, és a hibás csempék helyett újak. |
| A figurák a falak mögött járnak. | A `Tokens` **Z Index** értéke nulla. | Legyen `2`, a ködé `3`. |
| Semmi sem mozdul. Az Output szerint `The InputMap action "move_up" doesn't exist.` | Hiányzik vagy el van írva egy művelet. | **Project Settings > Input Map**, a négy név betűre egyezzen. |
| A köd fél mezővel odébb tisztul ki, mint ahol állsz. | A `Mist` **Centered** beállítása bekapcsolva maradt. | Kapcsold ki. |
| A köd szép, de mozdulatlan. | Üres a **Noise**, vagy a **Speed** nulla. | **NoiseTexture2D**, benne **FastNoiseLite**, a **Speed** `0.02`. |
| `NullReferenceException` a `CaveScreen.AddToken` metódusban. | Üres a **Token Scene** mező. | `cave_screen.tscn`, a gyökér node, **Inspector**. |
| `NullReferenceException` a `CaveScreen.Fight` metódusban. | Üres a **Battle** mező. | A `game.tscn` scene-ben kell kitölteni, nem a `cave_screen.tscn` fájlban. |
| Harc közben is a barlang látszik. | A **Z Index** a csata elé emeli. | `Hide();` a harc elé, `Show();` utána. |
| Nincs **Folytatod** gomb. | A `save.json` rossz mappában van, vagy elgépeltél benne egy nevet. | **Open User Data Folder**, és nézd meg az Output figyelmeztetését. |

## Ha tovább építenéd

- **Térkép:** a `Known` mezői egy kis képen, sarokban. A köd képe már majdnem az.
- **Ajtó és kulcs:** a kulcs csak olyan helyen lehet, ahová az ajtó nélkül is el lehet jutni. A `GetDistances` megmondja, hol lehet.
- **Csapda:** bölcsességpróba, mielőtt rálépnél.
- **Mentés a barlang közepén:** elég a barlang száma, a helyed és a sebeid. A falakat nem kell elmenteni.
- **Udvarias alvók:** feküdjön mindenki olyan mezőre, amelynek legalább három szomszédja járat. Így ritkábban zárja el valaki az utat.
- **Végleges halál, száz szint, találomra összerakott szörnyek:** ezt már *roguelike*-nak hívják, és amit most megírtál, az az első fele.
- **A te barlangod:** más ásóval. A vakond járatokat ás, de lehet víz, amely kimossa, vagy termeszek, amelyek szobákat építenek. A `Cave` osztálynak mindegy, ki készítette.

## Merre tovább?

- [Using TileMaps](https://docs.godotengine.org/en/4.8/tutorials/2d/using_tilemaps.html): rétegek, festés, `SetCell`
- [Image](https://docs.godotengine.org/en/4.8/classes/class_image.html) és [ImageTexture](https://docs.godotengine.org/en/4.8/classes/class_imagetexture.html): képek kódból
- [AStarGrid2D](https://docs.godotengine.org/en/4.8/classes/class_astargrid2d.html): a Godot saját útkeresője, ha egyszer nagyobb lesz a barlang
- [CanvasItem shaders](https://docs.godotengine.org/en/4.8/tutorials/shaders/shader_reference/canvas_item_shader.html): ha a köd még mindig tetszik
- [SRD 5.2.1](https://www.dndbeyond.com/srd): a szabálykönyv, amelyből a hős és a harc származik
- [A. függelék](../SHARE-YOUR-GAME/share-your-game.md): így lesz bármelyik játékodból elküldhető `.exe`

Ez volt az utolsó fejezet. Tizenöt projekt van a gépeden, és mindegyiket meg tudod változtatni. A vakondnak három évig nem volt papírja. Neked van.
