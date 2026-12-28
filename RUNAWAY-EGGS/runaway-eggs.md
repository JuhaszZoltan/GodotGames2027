# 9. Sokoban: Elgurult a tojás!

Egy tüsszentés volt az egész. A többiek halászni mentek, te pedig vigyáztál a tojásokra. Egyetlen dolgot kértek tőled: ne csinálj semmit. Most huszonnégy tojás hever szanaszét a jégen, és anyáék estére hazaérnek.

![Félúton a tizedik pályán](img/game.png)

A **sokoban** japánul raktárost jelent. Az eredeti játék 1982-ben jelent meg, és ládákat kellett benne a helyükre tologatni. Két szabálya van: tolni lehet, húzni nem, és egyszerre csak egyet. Ennyi elég hozzá, hogy az ember húsz percig nézzen egy hat mező széles szobát. Mi hozzáteszünk egy harmadikat: a jégen a tojás tovább csúszik.

Ez a fejezet három kérdésre válaszol. Hogyan rakunk ki egy világot csempékből? Hogyan lesz egy szövegfájlból pálya? És hogyan lehet *bármit* visszavonni?

**C#-elemek, amelyek előkerülnek:**

- [`Stack<T>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.stack-1): verem, `Push` és `Pop`
- [`record`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record), és hogyan lehet szétszedni változókba
- [`yield return`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/yield)
- [kivétel dobása: `throw`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements)
- [minták: `is '.' or '*'`, `< 0 =>`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [tartomány: `lines[1..]`](https://learn.microsoft.com/dotnet/csharp/tutorials/ranges-indexes)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **tile** (csempe) | Egy mezőnyi kép, amelyből sokat rakunk egymás mellé. |
| **`TileSet`** | A csempekészlet: egy kép felvágva, és hogy melyik darab mit tud. |
| **atlas** | Egyetlen kép, amelyen az összes csempe egymás mellett van. |
| **`TileMapLayer`** | Rács, amelynek minden mezőjébe egy csempe kerülhet. Festeni is lehet rá, és kódból is tölthető. |
| **autoload** | Node vagy scene, amely a játékkal együtt indul, és végig megmarad, akármelyik scene van a képernyőn. |
| **előzmény** (history) | A korábbi állások, egymásra rakva. Ebből lesz a visszavonás. |

## 9.1. A terv

- A nyilakkal vagy a **WASD** gombokkal lépsz, mindig egy egész mezőt.
- Ha tojás van előtted, megtolod. Ha mögötte is van valami, nem mozdul.
- Hóban egy mezőt gurul. Jégen addig csúszik, amíg havat nem ér, vagy neki nem ütközik valaminek.
- Ha minden tojás fészekben van, kikelnek.
- A **Z** visszavon egy lépést, akárhányszor. Az **R** elölről kezdi a pályát.
- Tizenkét pálya van, mindig legalább kettő közül választhatsz. A játék emlékszik rá, mi van meg.

Időmérő nincs, élet nincs, veszíteni nem lehet. Legfeljebb elakadni.

![Ki kivel beszél?](img/roles.svg)

A két zöld doboz nem node. A `Level` a pálya, a `Board` a szabályok, és egyik sem tudja, hogy létezik képernyő. Az aknakereső kertje is így készült. Most látszik majd igazán, mire jó: a visszavonás húsz sor lesz, mert a szabályok mellett nem kell képeket, animációkat és hangokat is visszatekerni.

## 9.2. Új projekt és beállítások

1. **Project Name:** `RunawayEggs`, **Renderer:** **Compatibility**.
2. A mintaprojektből másold át az `images`, a `fonts` és a `sounds` mappát, meg az `ice_theme.tres` és a `levels.txt` fájlt.
3. **Project Settings > Display > Window**: a **Stretch > Mode** **canvas_items**, a **Stretch > Aspect** **expand**.
4. **GUI > Theme**: a **Custom** mezőbe az `ice_theme.tres`.
5. **Rendering > Environment**: a **Default Clear Color** `2f6f92`. Ez a tenger színe, ha valahová nem jutna hullám.
6. Az **Input Map** fülön nyolc művelet: `move_left`, `move_right`, `move_up`, `move_down` (nyilak és **WASD**), `undo` (**Z** és **Backspace**), `restart` (**R**), `menu` (**Escape**), `next` (**Enter** és **Space**).

> **A Z és az R más, mint a többi.** A **WASD** gomboknál a hely számít, ezért jó nekik a **Physical Keycode**. A **Z** gombot viszont a súgó a betűje szerint nevezi meg, a magyar billentyűzeten pedig a Z és az Y helyet cserélt az amerikaihoz képest. Ennél a kettőnél a dialógus alján, az **Additional Options** résznél válaszd a **Keycode (Latin Equivalent)** beállítást, különben az Y feliratú gomb vonna vissza.

A tenger két scene-ben is kell, ezért rögtön külön készül:

1. Új scene, a gyökere `Parallax2D`, a neve `Sea`. Mentsd el: `sea.tscn`.
2. A **Repeat Size** `256` és `256`, a **Repeat Times** `15`, az **Autoscroll** `9` és `5`. Az **Ordering > Z Index** `-10`.
3. Alá egy `Sprite2D`, a **Texture** a `sea.svg`.

Az **Autoscroll** magától mozgatja a hátteret, itt másodpercenként kilenc képpontot jobbra és ötöt le. Kód nem kell hozzá.

## 9.3. Jégtábla csempékből

Az első jégtábla a kezdőképernyőre kerül, és kézzel fested meg.

1. Új scene, a gyökere **2D Scene**, a neve `LevelMenu`. Mentsd el: `level_menu.tscn`. Ez legyen a főscene is.
2. Illeszd be a `sea.tscn` scene-t.
3. Alá (testvérnek) egy `TileMapLayer`, a neve `Ground`.

### A csempekészlet

1. A `Ground` **Tile Set** mezőjében **New TileSet**. Kattints rá, és a **Tile Size** legyen `96` és `96`.
2. Alul megjelent két új fül, a **TileSet** és a **TileMap**. Nyisd meg a **TileSet** fület, és húzd a `tiles.svg` fájlt a **Tile Sources** alatti üres listára.
3. A Godot megkérdezi, felvágja-e magától a képet. Most válaszd azt, hogy **No**, mert előbb meg kell mondanunk a darabok méretét.
4. A **Setup** résznél a **Texture Region Size** `128` és `160`. Ha nem látszik, görgess lejjebb a keskeny panelen, vagy húzd feljebb a tetejét.
5. A **Paint** gomb mellett van egy három pontos menü, csak a **Setup** résznél látszik. Ebben válaszd: **Create Tiles in Non-Transparent Texture Regions**. (A bal alsó sarokban lévő három pont egy másik menü.) Elkészült a hat csempe.
6. Válts a **Select** eszközre. Kattints az első hókupacra, aztán **Shift** lenyomásával a másodikra. A **Rendering > Z Index** legyen `1`.
7. A **Tile Set** mező melletti lefelé nyílnál **Save As…**, a neve `ground.tres`. A játék is ezt használja majd.

![A hat csempéből négy, a hókupacok kijelölve](img/tileset.png)

**Miért nagyobb a kép, mint a mező?** A vékony narancssárga négyzet a mező, 96 × 96 képpont. A fehér keret a kép, 128 × 160. A hókupac körben kilóg a saját mezőjéből, és rálóg a szomszédaira. Ettől nem kockás a jégtábla széle. A `Z Index` pedig azt intézi, hogy a kupac mindig a hó *fölé* kerüljön, akármilyen sorrendben rajzolja őket a Godot.

### Festés

Nyisd meg a **TileMap** fület. Alul a csempék, felettük az eszközök, balról jobbra: kijelölés, ecset, vonal, téglalap, vödör, pipetta, radír.

1. A `Ground` **Transform > Scale** értéke `0.6` és `0.6`, a **Position** `115` és `406`.
2. Válaszd a hókupacot és a **téglalap** eszközt, és húzz egy 16 × 4-es téglalapot a bal felső saroktól, vagyis a `(0, 0)` mezőtől. A bal alsó sarokban látod, melyik mező fölött jársz.
3. A havas csempével fesd át a belsejét: 14 × 2 mező.
4. Az ecsettel tegyél bele egy kis jeget is.

![Egy jégtábla, festés közben](img/painting.png)

A képen egy kisebb tábla van, nagyítva. Ha elrontasz valamit, a jobb gomb minden eszközzel radíroz.

> **Két hókupac van, melyiket válasszam?** Mindkettőt. **Shift** lenyomásával egyszerre több csempét is kijelölhetsz, és ha bekapcsolod a dobókockát az eszközök végén, a Godot véletlenül válogat köztük.

Futtasd. Még nem csinál semmit, de már szívesen laknál rajta.

## 9.4. Pálya szövegből

Egy ilyen táblát megfesteni öt perc. Tizenkettőt is meg lehet, de minden apró javításnál egérrel kellene keresgélni, és a pingvin meg a tojások helye sehol sem lenne. Írjuk le inkább betűkkel:

![Szövegből pálya](img/text-to-map.svg)

| Jel | Jelentése |
|---|---|
| `#` | hókupac |
| szóköz | hó |
| `~` | jég |
| `.` | fészek |
| `$` | tojás |
| `@` | pingvin |
| `*` | tojás, amely már fészekben van |
| `+` | pingvin, aki egy fészken áll |

A jég kivételével ezek nem az én jeleim. A sokobanosok évtizedek óta így írják le a pályáikat, több ezer van fent belőlük a neten. A `levels.txt` fájlban egymás alatt van mind a tizenkettő. Mindegyik előtt a címe áll, pontosvessző után, és üres sor választja el őket.

A Ködhágó története JSON volt, itt miért nem az? Mert egy pálya *rajz*. A JSON-ban idézőjelek és vesszők közé kerülne minden sor, és pont az veszne el, hogy ránézésre látod.

### A pálya osztálya

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy pálya, ahogy a szövegfájlban áll. Játék közben nem változik.</summary>
public class Level
{
    private readonly string[] _rows;

    public string Title { get; }
    public Vector2I Size { get; }
    public Vector2I PenguinStart { get; }
    public List<Vector2I> EggStarts { get; } = [];

    private Level(string title, string[] rows)
    {
        _rows = rows;
        Title = title;
        Size = new Vector2I(rows.Max(row => row.Length), rows.Length);

        foreach (Vector2I cell in GetCells())
        {
            if (GetMark(cell) is '@' or '+')
            {
                PenguinStart = cell;
            }
            else if (GetMark(cell) is '$' or '*')
            {
                EggStarts.Add(cell);
            }
        }

        int nests = GetCells().Count(IsNest);

        if (PenguinStart == Vector2I.Zero)
        {
            throw new FormatException($"„{title}”: nincs rajta pingvin (@).");
        }

        if (EggStarts.Count != nests)
        {
            throw new FormatException($"„{title}”: {EggStarts.Count} tojás van, de {nests} fészek.");
        }
    }

    /// <summary>Beolvassa az összes pályát. Az üres sor választja el őket, az első soruk a cím.</summary>
    public static List<Level> LoadAll(string path)
    {
        string text = FileAccess.GetFileAsString(path).ReplaceLineEndings("\n");
        string[] blocks = text.Split("\n\n", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        List<Level> levels = [];

        foreach (string block in blocks)
        {
            string[] lines = block.Split('\n');
            levels.Add(new Level(lines[0].TrimStart(';', ' '), lines[1..]));
        }

        return levels;
    }

    /// <summary>A pálya minden mezője, soronként balról jobbra.</summary>
    public IEnumerable<Vector2I> GetCells()
    {
        for (int row = 0; row < Size.Y; row++)
        {
            for (int column = 0; column < Size.X; column++)
            {
                yield return new Vector2I(column, row);
            }
        }
    }

    public bool IsBank(Vector2I cell)
    {
        return GetMark(cell) == '#';
    }

    public bool IsIce(Vector2I cell)
    {
        return GetMark(cell) == '~';
    }

    public bool IsNest(Vector2I cell)
    {
        return GetMark(cell) is '.' or '*' or '+';
    }

    private char GetMark(Vector2I cell)
    {
        bool isInside = cell.Y >= 0 && cell.Y < _rows.Length && cell.X >= 0 && cell.X < _rows[cell.Y].Length;
        return isInside ? _rows[cell.Y][cell.X] : '#';
    }
}
```

- **A `LoadAll`** az üres soroknál vágja szét a szöveget. A `ReplaceLineEndings` azért kell, mert a Windows két karakterrel jelöli a sor végét, a Git és a Linux eggyel. Így mindegy, hol mentették a fájlt.
- **A konstruktor `private`.** Pályát csak a `LoadAll` készíthet, kívülről nem lehet félkészet összerakni.
- **A `GetCells`** sorban visszaadja az összes mezőt. A `yield return` nem gyűjt listát: mindig csak a következőt adja oda, aztán megvárja, amíg kérik a többit. A két egymásba ágyazott ciklust így egyetlen helyen kell leírni.
- **A `GetMark`** a pályán kívül mindenhol hókupacot lát. Emiatt sehol máshol nem kell figyelni rá, hogy le ne lógjunk a széléről.
- **A két `throw`** neked szól, a pályatervezőnek. Három fészekhez négy tojás: ezt a pályát lehetetlen megoldani. Jobb, ha a játék az indításkor megmondja, melyik pályával mi a baj, mint ha a játékos jön rá egy óra múlva.

### Kirajzolás

1. Új scene, a gyökere **2D Scene**, a neve `Game`. Mentsd el: `game.tscn`. Illeszd be a `sea.tscn` scene-t.
2. Alá egy `TileMapLayer`, a neve `Ground`. A **Tile Set** mezőbe húzd be a `ground.tres` fájlt. Festeni nem kell rá.
3. Egy `Camera2D`.
4. Egy `CanvasLayer`, a neve `Hud`, alá egy `Label`, a neve `TitleLabel`, egyedi névvel, a **Font Size** `34`: **Offset Left** `24`, **Top** `14`, **Right** `700`, **Bottom** `54`.
5. A `Game` scriptje (`Game.cs`):

```csharp
using Godot;

/// <summary>Egy pálya a képernyőn, a kezdő állástól a kikelésig.</summary>
public partial class Game : Node2D
{
    [Export] private int _levelNumber = 1;

    /// <summary>A tiles.svg képkockái, balról jobbra. A hóból és a hókupacból kétféle van.</summary>
    private enum Tile { Snow, OtherSnow, Ice, Nest, Bank, OtherBank }

    private const float HudHeight = 150;

    private TileMapLayer _ground;
    private Camera2D _camera;

    private Level _level;

    public override void _Ready()
    {
        _ground = GetNode<TileMapLayer>("Ground");
        _camera = GetNode<Camera2D>("Camera2D");

        _level = Level.LoadAll("res://levels.txt")[_levelNumber - 1];
        GetNode<Label>("%TitleLabel").Text = $"{_levelNumber}. {_level.Title}";

        DrawGround();
        FitCamera();
        GetViewport().SizeChanged += FitCamera;
    }

    private void DrawGround()
    {
        foreach (Vector2I cell in _level.GetCells())
        {
            if (!IsOpenSea(cell))
            {
                _ground.SetCell(cell, 0, new Vector2I((int)GetTile(cell), 0));
            }
        }
    }

    private Tile GetTile(Vector2I cell)
    {
        bool isOther = GD.Randf() < 0.5f;

        if (_level.IsBank(cell))
        {
            return isOther ? Tile.OtherBank : Tile.Bank;
        }

        if (_level.IsIce(cell))
        {
            return Tile.Ice;
        }

        if (_level.IsNest(cell))
        {
            return Tile.Nest;
        }

        return isOther ? Tile.OtherSnow : Tile.Snow;
    }

    /// <summary>Ahol a mező és mind a nyolc szomszédja hókupac, oda senki sem jut el: ott tenger van.</summary>
    private bool IsOpenSea(Vector2I cell)
    {
        for (int row = -1; row <= 1; row++)
        {
            for (int column = -1; column <= 1; column++)
            {
                if (!_level.IsBank(cell + new Vector2I(column, row)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>A pálya közepére áll, és annyira közelít, hogy az egész beleférjen.</summary>
    private void FitCamera()
    {
        Vector2 size = _level.Size * _ground.TileSet.TileSize;
        Vector2 room = GetViewportRect().Size - new Vector2(0, HudHeight);

        _camera.Position = size / 2;
        _camera.Zoom = Vector2.One * Mathf.Min(1, Mathf.Min(room.X / size.X, room.Y / size.Y));
    }
}
```

- **A `SetCell`** három dolgot kér: melyik mezőbe, melyik képről (`0`, mert csak egy atlaszunk van), és azon hányadik csempe. A `Tile` felsorolás sorrendje ugyanaz, mint a csempéké a képen, ezért a sorszáma egyben az oszlop is.
- **Az `IsOpenSea`** faragja ki a jégtáblát. A szövegben a pálya mindig téglalap, a sarkait `#` tölti ki. Ahol viszont körös-körül minden hókupac, oda a pingvin sosem jut el, tehát fölösleges odarajzolni. Ott marad a tenger.
- **A `FitCamera`** kiszámolja, mekkora a pálya képpontban, és mennyi hely van rá. A kettő hányadosa a nagyítás. A `Zoom` egynél kisebb értéke távolít.
- **A `SizeChanged`** akkor szól, ha a játékos átméretezi az ablakot. A kamera azonnal igazodik.

> **Miért `HudHeight = 150`?** Felül van a cím, alul a súgó lesz. A pálya ne lógjon rájuk.

Futtasd **F6**-tal (**Run Current Scene**), mert a főscene most a menü. A **Level Number** mezőben tudsz másik pályára váltani. Próbáld ki a `12`-t is.

## 9.5. A szabályok

![Mi lesz a tojással?](img/push-rules.svg)

Mielőtt bármi megmozdul, döntsük el, mi *szabad*. Egyetlen lépés, az elejétől a végéig:

![A TryMove és a Slide](img/try-move-flow.svg)

Ugyanez C#-ban (`Board.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A játék szabályai: ki hol áll, ki hová léphet. A képernyőről semmit sem tud.</summary>
public class Board
{
    private readonly Level _level;
    private readonly Vector2I[] _eggs;

    public Vector2I Penguin { get; private set; }

    public IReadOnlyList<Vector2I> Eggs => _eggs;

    public Board(Level level)
    {
        _level = level;
        _eggs = [.. level.EggStarts];
        Penguin = level.PenguinStart;
    }

    /// <summary>Egyet lép, és ha tojás van előtte, megtolja. Hamisat ad, ha nem lehet.</summary>
    public bool TryMove(Vector2I direction)
    {
        Vector2I target = Penguin + direction;
        int egg = Array.IndexOf(_eggs, target);

        if (_level.IsBank(target) || (egg >= 0 && IsBlocked(target + direction)))
        {
            return false;
        }

        Penguin = target;

        if (egg >= 0)
        {
            _eggs[egg] = Slide(target + direction, direction);
        }

        return true;
    }

    /// <summary>A jégen a tojás addig csúszik, amíg havat nem ér, vagy neki nem megy valaminek.</summary>
    private Vector2I Slide(Vector2I cell, Vector2I direction)
    {
        while (_level.IsIce(cell) && !IsBlocked(cell + direction))
        {
            cell += direction;
        }

        return cell;
    }

    private bool IsBlocked(Vector2I cell)
    {
        return _level.IsBank(cell) || _eggs.Contains(cell);
    }
}
```

- **A `TryMove`** előbb minden akadályt megvizsgál, és csak a végén változtat. Félig végrehajtott lépés így nem létezhet.
- **A `Slide`** az az egy szabály, amely ezt a játékot megkülönbözteti a többi sokobantól. Három sor. Nézd meg, mi történik, ha a tojás havon van: a ciklus egyszer sem fut le, és a tojás ott marad. A hóhoz ezért nem kell külön ág.
- **Az `Array.IndexOf`** `-1`-et ad, ha azon a mezőn nincs tojás. Ezért hasonlítjuk nullához.
- **A tojásoknak sorszámuk van.** A nulladik mindig ugyanaz a tojás, akárhová gurul. Ez a következő pontban lesz fontos.

A `Board` egyedül a `Vector2I` miatt hivatkozik a Godotra. Az csak két szám, a rajzoláshoz semmi köze.

A két osztály könnyen összekeverhető. A `Level` az, ami induláskor *volt*, és sosem változik. A `Board` az, ami most *van*. Ha elölről akarod kezdeni a pályát, elég lesz egy új `Board` ugyanarra a `Level`-re.

Futtatni most nincs mit. Fordíts, és ha hibátlan, jöhetnek a képek.

## 9.6. Totyogás és gurulás

### A pingvin

1. Új scene, a gyökere **2D Scene**, a neve `Penguin`. Mentsd el: `penguin.tscn`. Az **Ordering > Z Index** `2`: a hókupacok előtt van.
2. Alá egy `Sprite2D`: **Texture** `penguin-front.svg`, **Position** `0` és `38`, **Offset > Offset** `0` és `-46`.
3. A scriptje (`Penguin.cs`):

```csharp
using Godot;

/// <summary>A pingvin képe: néz, totyog, nekimegy. Hogy hová léphet, azt nem ő dönti el.</summary>
public partial class Penguin : Node2D
{
    [Export] private Texture2D _front;
    [Export] private Texture2D _back;
    [Export] private Texture2D _side;

    /// <summary>Ennyi ideig tart egy lépés, másodpercben.</summary>
    public const double StepTime = 0.15;

    private Sprite2D _sprite;
    private Tween _tween;
    private Vector2 _place;
    private float _tilt = 8;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
    }

    public void PlaceAt(Vector2 place)
    {
        _place = place;
        Position = place;
    }

    public void LookTowards(Vector2I direction)
    {
        _sprite.Texture = direction.Y switch
        {
            < 0 => _back,
            > 0 => _front,
            _ => _side
        };
        _sprite.FlipH = direction.X < 0;
    }

    public void WalkTo(Vector2 place)
    {
        _place = place;
        _tilt = -_tilt;

        StartTween();
        _tween.TweenProperty(this, "position", place, StepTime);
        _tween.Parallel().TweenProperty(_sprite, "rotation_degrees", _tilt, StepTime / 2);
        _tween.TweenProperty(_sprite, "rotation_degrees", 0, StepTime / 2);
    }

    /// <summary>Nem fér el: nekidől, és visszalép.</summary>
    public void Bump(Vector2I direction)
    {
        StartTween();
        _tween.TweenProperty(this, "position", _place + (Vector2)direction * 10, StepTime / 3);
        _tween.TweenProperty(this, "position", _place, StepTime / 2);
        _tween.Parallel().TweenProperty(_sprite, "rotation_degrees", 0, StepTime / 2);
    }

    private void StartTween()
    {
        _tween?.Kill();
        _tween = CreateTween();
    }
}
```

4. Fordíts, és töltsd ki a három képet: **Front**, **Back**, **Side**.

![A pingvin az Inspectorban](img/penguin.png)

A `Sprite2D` a pingvin talpánál áll, a kép pedig fölötte van. Ezért ha megdől, a talpa körül billen, nem a hasa körül. Lépésenként egyszer jobbra, egyszer balra: ennyi a totyogás.

A `_place` azt jegyzi meg, hol *kell* lennie. A `Position` azt, hol látszik éppen. Ha gyorsabban nyomkodod a gombokat, mint ahogy az animáció halad, a `StartTween` leállítja a régit, és az új onnan indul, ahol a kép éppen tart.

### A tojás

1. Új scene, a gyökere **2D Scene**, a neve `Egg`. Mentsd el: `egg.tscn`. A **Z Index** `1`.
2. Alá egy `Sprite2D`, a **Texture** `egg-cold.svg`.
3. A scriptje (`Egg.cs`):

```csharp
using Godot;

/// <summary>Egy tojás képe: gurul, csúszik, a fészekben megmelegszik, a végén kikel.</summary>
public partial class Egg : Node2D
{
    /// <summary>A leghosszabb csúszás sem tart tovább ennyi másodpercnél.</summary>
    public const double LongestRoll = 0.6;

    [Export] private Texture2D _cold;
    [Export] private Texture2D _warm;

    private Sprite2D _sprite;
    private Tween _tween;
    private Vector2 _place;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
    }

    public void PlaceAt(Vector2 place, bool isHome)
    {
        _place = place;
        Position = place;
        _sprite.Texture = isHome ? _warm : _cold;
    }

    /// <summary>Átgurul az új helyére. Ha már ott van, nem csinál semmit.</summary>
    public void RollTo(Vector2 place, bool isHome)
    {
        if (place == _place)
        {
            return;
        }

        float distance = _place.DistanceTo(place);
        bool isSliding = distance > 100;
        _place = place;
        _sprite.Texture = _cold;
        _sprite.Rotation = 0;

        // Egy mező 0,15 másodperc, mint a pingvin lépése. A hosszú csúszás ennél gyorsabb.
        double time = Mathf.Min(LongestRoll, 0.07 + distance / 1200);

        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenProperty(this, "position", place, time);

        if (isSliding)
        {
            _tween.Parallel().TweenProperty(_sprite, "rotation", Mathf.Tau, time);
        }

        if (isHome)
        {
            _tween.TweenCallback(Callable.From(WarmUp));
        }
    }

    private void WarmUp()
    {
        _sprite.Texture = _warm;
    }
}
```

4. Fordíts, és töltsd ki: **Cold** az `egg-cold.svg`, **Warm** az `egg-warm.svg`.

A `RollTo` megkapja az új helyet, és ha az ugyanaz, mint a régi, nem csinál semmit. Emiatt minden lépés után *minden* tojásnak szólhatunk, nem kell kiválogatni, melyik mozdult meg.

A `LongestRoll` a hosszú pályák miatt van. A 9.8. pontban a kikelés megvárja, amíg az utolsó tojás is beér, és ehhez tudni kell, legfeljebb mennyi ideig tarthat egy csúszás.

### A játék

A `game.tscn` scene-ben a `Ground` alá (testvérnek) egy `Node2D`, a neve `Eggs`, utána illeszd be a `penguin.tscn` scene-t. A `Game.cs` elejére:

```csharp
using System.Collections.Generic;
```

Az osztály új beállítása, állandói és mezői:

```csharp
[Export] private PackedScene _eggScene;
```

```csharp
private const double FirstPause = 0.25;
```

```csharp
private static readonly Dictionary<string, Vector2I> Directions = new()
{
    ["move_left"] = Vector2I.Left,
    ["move_right"] = Vector2I.Right,
    ["move_up"] = Vector2I.Up,
    ["move_down"] = Vector2I.Down
};

private readonly List<Egg> _eggs = [];
```

```csharp
private Penguin _penguin;
private Board _board;
private double _pause;
```

A `_Ready`, és ami utána jön:

```csharp
public override void _Ready()
{
    _ground = GetNode<TileMapLayer>("Ground");
    _penguin = GetNode<Penguin>("Penguin");
    _camera = GetNode<Camera2D>("Camera2D");

    _level = Level.LoadAll("res://levels.txt")[_levelNumber - 1];
    _board = new Board(_level);
    GetNode<Label>("%TitleLabel").Text = $"{_levelNumber}. {_level.Title}";

    DrawGround();
    PlacePieces();
    FitCamera();
    GetViewport().SizeChanged += FitCamera;
}

public override void _Process(double delta)
{
    _pause -= delta;

    foreach ((string action, Vector2I direction) in Directions)
    {
        bool isFirst = Input.IsActionJustPressed(action);

        if (isFirst || (Input.IsActionPressed(action) && _pause <= 0))
        {
            _pause = isFirst ? FirstPause : Penguin.StepTime;
            Step(direction);
            return;
        }
    }
}

private void Step(Vector2I direction)
{
    _penguin.LookTowards(direction);

    if (!_board.TryMove(direction))
    {
        _penguin.Bump(direction);
        return;
    }

    ShowBoard();
}

/// <summary>Minden kép oda megy, ahol a szabályok szerint lennie kell.</summary>
private void ShowBoard()
{
    _penguin.WalkTo(_ground.MapToLocal(_board.Penguin));

    for (int i = 0; i < _eggs.Count; i++)
    {
        Vector2I cell = _board.Eggs[i];
        _eggs[i].RollTo(_ground.MapToLocal(cell), _level.IsNest(cell));
    }
}

private void PlacePieces()
{
    _penguin.PlaceAt(_ground.MapToLocal(_board.Penguin));

    foreach (Vector2I cell in _board.Eggs)
    {
        Egg egg = _eggScene.Instantiate<Egg>();
        GetNode("Eggs").AddChild(egg);
        egg.PlaceAt(_ground.MapToLocal(cell), _level.IsNest(cell));
        _eggs.Add(egg);
    }
}
```

Fordíts, és az **Egg Scene** legyen az `egg.tscn`.

- **A `Step` sorrendje a lényeg.** Előbb a `Board` lép, azonnal. Utána a `ShowBoard` szól minden képnek, hogy hol a helye. A kép siet a szabályok után, és sosem fordítva. Így akármilyen gyorsan nyomkodsz, a játék nem téved el.
- **A `MapToLocal`** a mezőből képpontot csinál, és a mező közepét adja.
- **A `_pause` a lenyomva tartásé.** Az első lépés azonnal megtörténik. Ha a gomb negyed másodperc múlva is le van nyomva, onnantól folyamatosan megy, 0,15 másodpercenként. A külön, hosszabb első szünet miatt egy lassabb koppintás is csak egy lépés.

Futtasd (**F6**), és told be az első tojást. Sapkát kap.

## 9.7. Vissza az egész

Aki sokobant játszik, percenként egyszer elrontja. Betolod a tojást a sarokba, és onnan soha többé nem jön ki, mert húzni nem tudsz. Ha emiatt mindig elölről kellene kezdeni, a játék büntetés lenne. A visszavonás teszi játékká.

Két út van. Lehetne minden lépésről feljegyezni, mi történt, és megírni a fordítottját: visszalép, visszahúzza, visszacsúsztatja. Vagy lépés előtt egyszerűen lefényképezzük az egész állást. Itt a másodikat választjuk, mert a teljes állás néhány szám.

![Az előzmények](img/history.svg)

A `Board.cs` elejére, az osztályon belülre:

```csharp
private record Snapshot(Vector2I Penguin, Vector2I[] Eggs);
```

A `_history` új mező, a `_eggs` pedig nem lehet többé `readonly`, mert visszavonáskor az egész tömböt kicseréljük:

```csharp
private readonly Stack<Snapshot> _history = [];
private Vector2I[] _eggs;
```

```csharp
/// <summary>Az eddigi lépések száma. Amit visszavontál, az nem számít.</summary>
public int Moves => _history.Count;
```

A két metódus:

```csharp
/// <summary>Egyet lép, és ha tojás van előtte, megtolja. Hamisat ad, ha nem lehet.</summary>
public bool TryMove(Vector2I direction)
{
    Vector2I target = Penguin + direction;
    int egg = Array.IndexOf(_eggs, target);

    if (_level.IsBank(target) || (egg >= 0 && IsBlocked(target + direction)))
    {
        return false;
    }

    _history.Push(new Snapshot(Penguin, [.. _eggs]));
    Penguin = target;

    if (egg >= 0)
    {
        _eggs[egg] = Slide(target + direction, direction);
    }

    return true;
}

/// <summary>Visszalép az előző állásra. Hamisat ad, ha nincs hová.</summary>
public bool Undo()
{
    if (_history.Count == 0)
    {
        return false;
    }

    (Penguin, _eggs) = _history.Pop();
    return true;
}
```

- **A `Stack`** olyan, mint egy halom papír: a `Push` rátesz egyet, a `Pop` leveszi a legfelsőt. Amit utoljára csináltál, azt vonod vissza először.
- **A `[.. _eggs]`** lemásolja a tömböt. Ha csak `_eggs` állna ott, minden pillanatkép ugyanarra a tömbre mutatna, és mindegyik a mostani állást mutatná. Próbáld ki, érdemes egyszer látni.
- **A `(Penguin, _eggs) = _history.Pop();`** a rekord két részét egyszerre adja vissza a két helyre.

A `Game.cs` új mezője, a hozzá tartozó sorok és az új metódus:

```csharp
private Label _movesLabel;
```

```csharp
_movesLabel = GetNode<Label>("%MovesLabel");
```

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event.IsActionPressed("undo", allowEcho: true) && _board.Undo())
    {
        ShowBoard();
    }
    else if (@event.IsActionPressed("restart"))
    {
        _board = new Board(_level);
        ShowBoard();
    }
}

/// <summary>Minden kép oda megy, ahol a szabályok szerint lennie kell.</summary>
private void ShowBoard()
{
    _penguin.WalkTo(_ground.MapToLocal(_board.Penguin));

    for (int i = 0; i < _eggs.Count; i++)
    {
        Vector2I cell = _board.Eggs[i];
        _eggs[i].RollTo(_ground.MapToLocal(cell), _level.IsNest(cell));
    }

    _movesLabel.Text = $"{_board.Moves} lépés";
}
```

A `Hud` alá két új `Label`:

- `MovesLabel`, egyedi névvel: a **Text** `0 lépés`, **Font Size** `34`, jobbra igazítva, anchor **Top Right**, **Offset Left** `-240`, **Top** `14`, **Right** `-24`, **Bottom** `54`.
- `HelpLabel`: a **Text** `Nyilak vagy WASD: lépés    Z: vissza    R: elölről    Esc: pályák`, **Font Size** `20`, középre igazítva, anchor **Bottom Wide**, **Offset Top** `-42`, **Bottom** `-10`.

A visszavonáshoz a képeknek semmit sem kellett tanulniuk. A `ShowBoard` ugyanaz, mint lépésnél: *itt a helyed, menj oda*. A pingvin hátrál, a tojás visszagurul, és ha fészekben volt, leveszi a sapkáját. Az `R` is ezt használja: új `Board` készül, és mindenki hazasétál.

Az `allowEcho: true` miatt a **Z** gombot nyomva is lehet tartani. A billentyűzet ilyenkor magától ismétli a jelet, és a pálya visszapereg az elejéig.

## 9.8. Mindenki megvan

A `Board.cs`:

```csharp
public bool IsSolved => _eggs.All(_level.IsNest);
```

Két új metódus a képeknek. A `Penguin.cs`:

```csharp
/// <summary>Örömében ugrál.</summary>
public void Cheer()
{
    LookTowards(Vector2I.Down);
    StartTween();
    _tween.SetLoops(4).SetTrans(Tween.TransitionType.Quad);
    _tween.TweenProperty(this, "position", _place + Vector2.Up * 22, 0.14).SetEase(Tween.EaseType.Out);
    _tween.TweenProperty(this, "position", _place, 0.14).SetEase(Tween.EaseType.In);
}
```

Az `Egg.cs`:

```csharp
[Export] private Texture2D _chick;
```

```csharp
/// <summary>Kikel: a tojás helyén egy fióka ugrál.</summary>
public void Hatch(double delay)
{
    _tween?.Kill();
    _tween = CreateTween();
    _tween.TweenInterval(delay);
    _tween.TweenCallback(Callable.From(() => _sprite.Texture = _chick));

    for (int i = 0; i < 3; i++)
    {
        _tween.TweenProperty(this, "position", _place + Vector2.Up * 16, 0.12);
        _tween.TweenProperty(this, "position", _place, 0.12);
    }
}
```

Fordíts, és az `egg.tscn` scene-ben a **Chick** legyen a `chick.svg`.

A `game.tscn` scene-ben a `Hud` alá egy `PanelContainer`, a neve `SolvedPanel`, egyedi névvel, elrejtve, anchor **Center**. Alá egy `VBoxContainer`, abba három középre igazított `Label`, mindegyik betűszíne `1b324b`:

| Név | Text | Font Size |
|---|---|---|
| `HeadLabel` | `Mindenki megvan!` | `44` |
| `SolvedLabel`, egyedi névvel | `7 lépés` | `26` |
| `NextLabel` | `Enter: tovább    Esc: pályák` | `20` |

A `Game.cs` új mezői és a `_Ready` új sorai:

```csharp
private Label _solvedLabel;
private PanelContainer _solvedPanel;
private bool _isSolved;
```

```csharp
_solvedLabel = GetNode<Label>("%SolvedLabel");
_solvedPanel = GetNode<PanelContainer>("%SolvedPanel");
```

A metódusok:

```csharp
public override void _Process(double delta)
{
    _pause -= delta;

    if (_isSolved)
    {
        return;
    }

    foreach ((string action, Vector2I direction) in Directions)
    {
        bool isFirst = Input.IsActionJustPressed(action);

        if (isFirst || (Input.IsActionPressed(action) && _pause <= 0))
        {
            _pause = isFirst ? FirstPause : Penguin.StepTime;
            Step(direction);
            return;
        }
    }
}

public override void _UnhandledInput(InputEvent @event)
{
    if (_isSolved)
    {
        if (@event.IsActionPressed("next") && _solvedPanel.Visible)
        {
            GetTree().ReloadCurrentScene();
        }
    }
    else if (@event.IsActionPressed("undo", allowEcho: true) && _board.Undo())
    {
        ShowBoard();
    }
    else if (@event.IsActionPressed("restart"))
    {
        _board = new Board(_level);
        ShowBoard();
    }
}

private void Step(Vector2I direction)
{
    _penguin.LookTowards(direction);

    if (!_board.TryMove(direction))
    {
        _penguin.Bump(direction);
        return;
    }

    ShowBoard();

    if (_board.IsSolved)
    {
        Finish();
    }
}

private void Finish()
{
    _isSolved = true;
    _solvedLabel.Text = $"{_board.Moves} lépés";

    Tween tween = CreateTween();
    tween.TweenInterval(Egg.LongestRoll + 0.1);
    tween.TweenCallback(Callable.From(Hatch));
    tween.TweenInterval(1.6);
    tween.TweenCallback(Callable.From(_solvedPanel.Show));
}

private void Hatch()
{
    _penguin.Cheer();

    for (int i = 0; i < _eggs.Count; i++)
    {
        _eggs[i].Hatch(i * 0.15);
    }
}
```

![Kikeltek](img/solved.png)

A `Finish` egy kis forgatókönyv: vár, amíg az utolsó tojás is a helyére ér, kikelti mindet, vár megint, aztán megjelenik a felirat. A `Tween` most nem mozgat semmit, csak az időt méri.

**Miért nem `await`?** Azzal is menne. Csakhogy ha a játékos közben kilép a pályáról, az `await` után a program egy már törölt scene-ben folytatná. A `CreateTween` a node-hoz köti az időzítést: ha a node eltűnik, a forgatókönyvnek is vége.

Az **Enter** most ugyanazt a pályát kezdi újra. A következőhöz emlékezni kellene rá, hányadiknál tartunk, és a scene újratöltése ezt is elfelejti.

## 9.9. Ami túléli a váltást

A Flappyban a rekord `static` mezőben élte túl az újratöltést. Egyetlen számnak jó volt. Most tizenkét pálya, a rekordok, a mentés és két különböző scene osztozna rajta. Erre való az **autoload**: egy node, amelyet a Godot a játék elején létrehoz, és soha nem vesz ki a fából.

![Autoload és scene](img/autoload.svg)

A mentés a Snake `SaveData` osztálya, egyetlen új tulajdonsággal (`SaveData.cs`):

```csharp
using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>Ami két indítás között is megmarad. A lemezen egy JSON-fájl.</summary>
public class SaveData
{
    private const string FilePath = "user://save.json";

    /// <summary>A megoldott pályák címe, és hogy hány lépés volt a legkevesebb.</summary>
    public Dictionary<string, int> BestMoves { get; set; } = [];

    /// <summary>Beolvassa a mentést. Ha nincs, vagy sérült, tiszta lappal indul.</summary>
    public static SaveData Load()
    {
        if (!FileAccess.FileExists(FilePath))
        {
            return new SaveData();
        }

        try
        {
            string json = FileAccess.GetFileAsString(FilePath);
            return JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();
        }
        catch (JsonException exception)
        {
            GD.PushWarning($"Sérült a mentés, új kezdődik. {exception.Message}");
            return new SaveData();
        }
    }

    public void Save()
    {
        using FileAccess file = FileAccess.Open(FilePath, FileAccess.ModeFlags.Write);

        if (file is null)
        {
            GD.PushWarning($"Nem sikerült menteni: {FileAccess.GetOpenError()}");
            return;
        }

        file.StoreString(JsonSerializer.Serialize(this));
    }
}
```

És aki mindenre emlékszik (`Progress.cs`):

```csharp
using System.Collections.Generic;
using Godot;

/// <summary>A pályák, és hogy hol tartasz bennük. Autoload: minden scene eléri, és a váltásokat is túléli.</summary>
public partial class Progress : Node
{
    private SaveData _saveData;

    public List<Level> Levels { get; private set; }

    public int CurrentIndex { get; set; }

    public Level CurrentLevel => Levels[CurrentIndex];

    public override void _Ready()
    {
        Levels = Level.LoadAll("res://levels.txt");
        _saveData = SaveData.Load();
    }

    /// <summary>A legkevesebb lépés ezen a pályán, vagy nulla, ha még nem sikerült.</summary>
    public int GetBestMoves(Level level)
    {
        return _saveData.BestMoves.GetValueOrDefault(level.Title);
    }

    public void FinishLevel(int moves)
    {
        int best = GetBestMoves(CurrentLevel);

        if (best == 0 || moves < best)
        {
            _saveData.BestMoves[CurrentLevel.Title] = moves;
            _saveData.Save();
        }
    }
}
```

Fordíts, és jelentsd be: **Project Settings > Globals > Autoload**, **Select Script/Scene**, `Progress.cs`.

![Az Autoload lista](img/autoload-tab.png)

A képen a 9.11. pont zenéje is ott van. Az új node neve `Progress`, és a `/root/Progress` útvonalon bárhonnan elérhető.

A `Game.cs` ettől egyszerűbb lesz. A `_levelNumber` mező mehet, helyette:

```csharp
private Progress _progress;
```

```csharp
public override void _Ready()
{
    _progress = GetNode<Progress>("/root/Progress");
    _ground = GetNode<TileMapLayer>("Ground");
    _penguin = GetNode<Penguin>("Penguin");
    _camera = GetNode<Camera2D>("Camera2D");
    _movesLabel = GetNode<Label>("%MovesLabel");
    _solvedLabel = GetNode<Label>("%SolvedLabel");
    _solvedPanel = GetNode<PanelContainer>("%SolvedPanel");

    _level = _progress.CurrentLevel;
    _board = new Board(_level);
    GetNode<Label>("%TitleLabel").Text = $"{_progress.CurrentIndex + 1}. {_level.Title}";

    DrawGround();
    PlacePieces();
    FitCamera();
    GetViewport().SizeChanged += FitCamera;
}

private void Finish()
{
    _isSolved = true;
    _progress.FinishLevel(_board.Moves);
    _solvedLabel.Text = $"{_board.Moves} lépés, a legjobb: {_progress.GetBestMoves(_level)}";

    Tween tween = CreateTween();
    tween.TweenInterval(Egg.LongestRoll + 0.1);
    tween.TweenCallback(Callable.From(Hatch));
    tween.TweenInterval(1.6);
    tween.TweenCallback(Callable.From(_solvedPanel.Show));
}

private void GoToNextLevel()
{
    _progress.CurrentIndex = (_progress.CurrentIndex + 1) % _progress.Levels.Count;
    GetTree().ReloadCurrentScene();
}
```

Az `_UnhandledInput` metódusban pedig a `GetTree().ReloadCurrentScene();` helyére kerüljön `GoToNextLevel();`.

- **A `BestMoves` kulcsa a pálya címe**, nem a sorszáma. Ha holnap beszúrsz egy új pályát a harmadik helyre, a rekordok a helyükön maradnak. Ára is van: ha átnevezel egy pályát, a rekordja elvész.
- **A `FinishLevel`** csak akkor ment, ha jobb az eredmény. A nulla azt jelenti, hogy még nem sikerült, mert nulla lépésből nem lehet megoldani semmit.

> **Akkor legyen minden autoload?** Ne. Ami mindenhonnan elérhető, azt bárki el is ronthatja. Az kerüljön oda, ami tényleg az *egész játéké*: hol tart a játékos, mi szól a háttérben. A lépésszámláló a pályáé, maradjon ott.

Most már végig lehet játszani mind a tizenkettőt, **F6**-tal a `game.tscn` scene-ből.

## 9.10. A pályaválasztó

A `Progress.cs` új tagjai:

```csharp
using System.Linq;
```

```csharp
public bool IsLastLevel => CurrentIndex == Levels.Count - 1;

/// <summary>Ennyi fióka kelt ki eddig.</summary>
public int Chicks => Levels.Where(IsSolved).Sum(level => level.EggStarts.Count);
```

```csharp
public bool IsSolved(Level level)
{
    return _saveData.BestMoves.ContainsKey(level.Title);
}

/// <summary>Mindig két megoldatlan pálya van nyitva: ha elakadsz az egyiken, ott a másik.</summary>
public bool IsOpen(Level level)
{
    return IsSolved(level) || Levels.Where(other => !IsSolved(other)).Take(2).Contains(level);
}
```

**Miért kettő van nyitva?** Ha csak egy lenne, és azon elakadsz, vége a játéknak. Ha mind, elveszne az öröm, hogy kinyílt valami. Kettővel mindig van hová továbbmenni.

### A gombok

1. Új scene, a gyökere `Button`, a neve `LevelButton`. Mentsd el: `level_button.tscn`. A **Custom Minimum Size** `120` és `78`, a **Font Size** `36`, a **Theme Overrides > Constants > Icon Max Width** `46`.
2. Vissza a `level_menu.tscn` scene-be. A `Ground` alá (testvérnek):

| Node | Név | Beállítás |
|---|---|---|
| `Node2D` | `Chicks` | **Position** `286` és `486`, **Scale** `0.85`, **Z Index** `2` |
| `Sprite2D` | `Penguin` | `penguin-side.svg`, **Position** `216` és `494`, **Scale** `0.9`, **Z Index** `2` |
| `Camera2D` | | **Position** `576` és `324`: a kép közepe |
| `CanvasLayer` | `Hud` | |

3. A `Hud` alá egy `VBoxContainer`: anchor **Top Wide**, **Offset Top** `22`, a **Separation** `10`. Benne sorban:

| Node | Név | Beállítás |
|---|---|---|
| `Label` | `TitleLabel` | `Elgurult a tojás!`, **Font Size** `64`, középre |
| `Label` | `StoryLabel`, egyedi névvel | két sor: `Egy tüsszentés volt az egész.` és `Gyűjtsd össze őket, mielőtt anyáék hazaérnek!`, középre |
| `GridContainer` | `Buttons`, egyedi névvel | **Columns** `6`, **H Separation** és **V Separation** `14`, **Container Sizing > Horizontal** **Shrink Center** |
| `Label` | `LevelLabel`, egyedi névvel | középre |

![A level_menu.tscn](img/menu-tree.png)

A képen lévő `Snowfall` a következő pontban készül el. A `LevelMenu` scriptje (`LevelMenu.cs`):

```csharp
using System.Linq;
using Godot;

/// <summary>A kezdőképernyő: pályánként egy gomb, és az összes fióka, aki már kikelt.</summary>
public partial class LevelMenu : Node2D
{
    [Export] private PackedScene _buttonScene;
    [Export] private Texture2D _chick;

    private const float ChickRowWidth = 864;

    private Progress _progress;
    private GridContainer _buttons;
    private Label _levelLabel;

    public override void _Ready()
    {
        _progress = GetNode<Progress>("/root/Progress");
        _buttons = GetNode<GridContainer>("%Buttons");
        _levelLabel = GetNode<Label>("%LevelLabel");

        _buttons.Columns = Mathf.Max(6, GetRowLength(_progress.Levels.Count));

        for (int i = 0; i < _progress.Levels.Count; i++)
        {
            AddButton(i);
        }

        _buttons.GetChild<Button>(_progress.CurrentIndex).GrabFocus();
        ShowChicks();

        if (_progress.Levels.All(_progress.IsSolved))
        {
            GetNode<Label>("%StoryLabel").Text = $"Mind a {_progress.Chicks} megvan.\nMost már csak tüsszenteni nem szabad.";
        }
    }

    private void AddButton(int index)
    {
        Level level = _progress.Levels[index];
        Button button = _buttonScene.Instantiate<Button>();

        button.Text = $"{index + 1}";
        button.Icon = _progress.IsSolved(level) ? _chick : null;
        button.Disabled = !_progress.IsOpen(level);
        button.FocusEntered += () => ShowLevel(level);
        button.MouseEntered += button.GrabFocus;
        button.Pressed += () => StartLevel(index);

        _buttons.AddChild(button);
    }

    private void ShowLevel(Level level)
    {
        int best = _progress.GetBestMoves(level);
        _levelLabel.Text = best > 0 ? $"{level.Title} (legjobb: {best} lépés)" : level.Title;
    }

    private void StartLevel(int index)
    {
        _progress.CurrentIndex = index;
        GetTree().ChangeSceneToFile("res://game.tscn");
    }

    /// <summary>A kikelt fiókák két sorban állnak a jégtáblán.</summary>
    private void ShowChicks()
    {
        Node2D chicks = GetNode<Node2D>("Chicks");
        int chicksInRow = Mathf.Max(12, GetRowLength(_progress.Chicks));

        for (int i = 0; i < _progress.Chicks; i++)
        {
            Vector2 place = new(i % chicksInRow * ChickRowWidth / chicksInRow, i / chicksInRow * 46);
            Vector2 mess = new(GD.RandRange(-9, 9), GD.RandRange(-6, 6));
            chicks.AddChild(new Sprite2D { Texture = _chick, Position = place + mess });
        }
    }

    /// <summary>Hány dolog kerül egymás mellé, ha két sorba kell kiférniük?</summary>
    private static int GetRowLength(int count)
    {
        return (count + 1) / 2;
    }
}
```

Fordíts, a **Button Scene** a `level_button.tscn`, a **Chick** a `chick.svg`.

- **A `MouseEntered += button.GrabFocus`** miatt az egér és a nyilak ugyanazt a kijelölést mozgatják. A pálya címét így elég egyetlen eseményre, a `FocusEntered`-re kiírni.
- **A `GetRowLength`** a saját pályáidra gondol. Hat gomb és tizenkét fióka mindenképp kerül egy sorba, de ha több van belőlük, inkább szélesebb lesz a sor, hogy kettőben elférjenek.
- **A `ShowChicks`** minden megmentett fiókát kirak a jégtáblára, kis rendetlenséggel. Ez a játék igazi pontszáma. Egy szám is lehetne, de huszonnégy fiókát jobb nézni.

### Oda és vissza

A `Game.cs` két metódusa:

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event.IsActionPressed("menu"))
    {
        GetTree().ChangeSceneToFile("res://level_menu.tscn");
    }
    else if (_isSolved)
    {
        if (@event.IsActionPressed("next") && _solvedPanel.Visible)
        {
            GoToNextLevel();
        }
    }
    else if (@event.IsActionPressed("undo", allowEcho: true) && _board.Undo())
    {
        ShowBoard();
    }
    else if (@event.IsActionPressed("restart"))
    {
        _board = new Board(_level);
        ShowBoard();
    }
}

private void GoToNextLevel()
{
    if (_progress.IsLastLevel)
    {
        GetTree().ChangeSceneToFile("res://level_menu.tscn");
        return;
    }

    _progress.CurrentIndex++;
    GetTree().ReloadCurrentScene();
}
```

![A kezdőképernyő öt megoldott pálya után](img/menu.png)

Mostantól **F5**-tel is futtathatod, a menüvel indul. A `ChangeSceneToFile` eldobja az egyik scene-t, és betölti a másikat. A kettő semmit sem tud egymásról, csak a `Progress` tartja őket össze.

## 9.11. Hó, hang, altató

### Hóesés

1. Új scene, a gyökere `CanvasLayer`, a neve `Snowfall`. Mentsd el: `snowfall.tscn`.
2. Alá egy `CPUParticles2D`, a neve `Flakes`, a **Position** `576` és `-20`, a **Texture** `flake.svg`. Az **Amount** `100`.
3. **Time:** a **Lifetime** `20`, a **Preprocess** szintén `20`.
4. **Emission Shape > Shape** **Rectangle**, a **Rect Extents** `800` és `1`.
5. **Direction:** a **Direction** `0.25` és `1`, a **Spread** `14`. **Gravity:** `0` és `0`.
6. **Initial Velocity:** **Min** `38`, **Max** `66`. **Scale:** **Min** `0.35`, **Max** `1`.
7. Illeszd be a `level_menu.tscn` és a `game.tscn` scene-be, a `Hud` elé.

A **Preprocess** előre lejátszik húsz másodpercet, mielőtt az első képkocka megjelenne. Enélkül minden pálya elején üres lenne az ég, és onnan kezdene el szállingózni.

### Hangok

| Scene | Node | Hang | Volume dB | Mikor szól? |
|---|---|---|---|---|
| `penguin.tscn` | `StepSound` | `step.wav` | `-6` | minden lépésnél |
| `penguin.tscn` | `BumpSound` | `bump.wav` | `-4` | ha nem fér el |
| `egg.tscn` | `RollSound` | `push.wav` | `-4` | ha egy mezőt gurul |
| `egg.tscn` | `SlideSound` | `slide.wav` | `-2` | ha csúszik |
| `egg.tscn` | `HomeSound` | `home.wav` | `-4` | ha fészekbe ért |
| `game.tscn` | `UndoSound` | `undo.wav` | `-6` | visszavonáskor |
| `game.tscn` | `HatchSound` | `hatched.wav` | `-2` | a végén |

Mindegyik `AudioStreamPlayer`. A mezők és a `GetNode` sorok már mennek egyedül. A lejátszás egy-egy sor: `_stepSound.Play();` a `WalkTo`, `_bumpSound.Play();` a `Bump` metódusba, `_homeSound.Play();` a `WarmUp` végére, `_hatchSound.Play();` a `Game` `Hatch` metódusának elejére, `_undoSound.Play();` a sikeres visszavonás ágába, a `ShowBoard` elé.

A `RollTo` maga dönti el, melyik kell a kettő közül:

```csharp
(isSliding ? _slideSound : _rollSound).Play();
```

### A zene

Az altató egy huszonkét másodperces dallam, amely a végén visszatér az elejére. Két dologra kell figyelni.

**Az első: ismétlődjön.** Jelöld ki a **FileSystem** ablakban a `lullaby.ogg` fájlt, nyisd meg fent, a **Scene** mellett az **Import** fület, kapcsold be a **Loop** jelölőnégyzetet, és kattints a **Reimport** gombra.

![Az Import fül](img/import-loop.png)

Itt lehet beállítani, mit csináljon a Godot egy fájllal, amikor beolvassa. Képeknél, betűtípusoknál is ez a fül kell.

**A második: ne kezdődjön elölről minden pályán.** Ha a zene a `game.tscn` része lenne, minden scene-váltás elvágná. Ezért ez is autoload lesz, csak most egy egész scene:

1. Új scene, a gyökere `AudioStreamPlayer`, a neve `Music`. Mentsd el: `music.tscn`.
2. A **Stream** a `lullaby.ogg`, a **Volume dB** `-12`, az **Autoplay** bekapcsolva.
3. **Project Settings > Globals > Autoload**: vedd fel a `music.tscn` fájlt is.

Kód nem kell hozzá. Ez a kész `game.tscn`:

![A game.tscn](img/game-tree.png)

## 9.12. A te pályád

Nyisd meg a `levels.txt` fájlt, írj a végére egy üres sort, egy címet, és rajzolj. Ha a fájl a Visual Studio **Solution Explorer** ablakában nem látszik, ott a **Show All Files** gomb segít. A tizenharmadik gomb magától megjelenik a menüben. Az `IsLastLevel` és a fiókák száma is tudni fog róla, mert sehol sem írtuk le, hogy tizenkettő. Tizenhat pályáig minden gomb elfér, utána kisebbre kell venni őket a `level_button.tscn` scene-ben.

Néhány tanács, a saját káromon:

- **Hátulról tervezz.** Tedd a tojást a fészekbe, és *húzd* ki onnan gondolatban, lépésenként. Ahová így eljut, onnan biztosan vissza is tolható. A jégre ez nem igaz, ott előre is végig kell gondolni.
- **Kisebb legyen.** A jó sokoban szűk. Egy nagy, üres térben mindent meg lehet kerülni.
- **Egy pálya egy ötlet.** Az ötödik azt mutatja meg, hogy a jég csúszik. A hetedikben az a kérdés, melyik tojás mehet előre. Ha két új dolog van egyszerre, a játékos egyiket sem érti meg.
- **Játszd végig te is.** Nem elég, ha megoldhatónak látszik.

A tizenkét pályát egy kis program ellenőrizte: az összes lehetséges állást végignézte, és megkereste a legrövidebb utat. Az első hét lépés, az utolsó kilencven. Ha valamelyiken végleg elakadtál, a mintaprojekt `solutions.txt` fájljában ott a megoldás.

## Próbáld ki

1. Vedd ki a `[.. _eggs]` másolást a `TryMove` metódusból, és írd a helyére azt, hogy `_eggs`. Tolj meg egy tojást, aztán vond vissza. Mi történik, és miért?
2. Mi lenne, ha a pingvin is csúszna a jégen? Melyik metódust kell átírni? Megoldható még az ötödik pálya? És a hatodik?
3. Az `R` most minden előzményt eldob. Írd át úgy, hogy az újrakezdést is vissza lehessen vonni!
4. Adj a pályákhoz új jelet: `^`, vékony jég, amely a pingvint megtartja, a tojást nem engedi át. Hány helyen kell a kódhoz nyúlni?
5. Rajzold át a világot: raktáros, ládák, polcok. Elég hozzá az `images` mappa?
6. A `Board` nem tud a képernyőről, tehát tesztelhető, ahogy az aknakereső kertje. Írj tesztet arra, hogy a jégen csúszó tojás az akadály *előtt* áll meg! Egy akadályod lesz: a `LoadAll` a Godottal olvassa be a fájlt, a teszt alatt viszont nem fut Godot. Válaszd ketté: az egyik metódus olvasson, a másik a kész szövegből dolgozzon.

## Ellenőrizd

- ☐ Két tojást egyszerre nem lehet eltolni.
- ☐ A jégen a tojás az első havas mezőn áll meg, vagy az akadály előtt.
- ☐ A **Z** a pálya legelejéig visszavisz, és a lépésszám is csökken.
- ☐ Gyors nyomkodás után is mindenki pontosan a mezője közepén áll.
- ☐ Az ablak átméretezésekor az egész pálya látszik.
- ☐ Kilépés és újraindítás után is megvannak a megoldott pályák.
- ☐ A zene pályaváltáskor nem akad meg, és nem kezdődik elölről.
- ☐ El tudod mondani, miért nem a `Penguin` dönti el, hová léphet.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| Csempék helyett összevágott darabok látszanak. | A Godot 96 × 96-os darabokra vágta a képet. | A **TileSet** fülön, a **Setup** résznél **Texture Region Size** `128` és `160`, és a hibás csempék helyett újak. |
| A hókupac széle kockás, mintha levágták volna. | A havas csempe a kupac fölé került. | A két kupac **Z Index** értéke `1`. |
| A pingvin a hókupacok mögé bújik. | A **Z Index** kisebb, mint a kupacé. | `2` a `penguin.tscn` gyökerén. |
| `System.FormatException: „…”: 2 tojás van, de 1 fészek.` | Hibás pálya. A címe ott van az üzenetben. | Javítsd a `levels.txt` fájlban. |
| Csak egyetlen pálya jelenik meg, pedig több van a fájlban. | Az elválasztó sor nem üres, szóköz van benne. | Töröld ki belőle. |
| `Node not found: "/root/Progress"` | A `Progress` nincs az autoload listában, vagy más néven van. | **Project Settings > Globals > Autoload**. |
| Visszavonáskor a pingvin visszalép, a tojás nem. | A `Snapshot` nem másolatot kapott. | `new Snapshot(Penguin, [.. _eggs])` |
| A tojás helyben marad, pedig a pingvin rálép. | A `ShowBoard` nem szól neki, mert a `_eggs` lista üres. | A `PlacePieces` végén kell a `_eggs.Add(egg);`. |
| A zene egyszer lejátszódik, aztán csend. | Nincs bekapcsolva az ismétlés. | **Import** fül, **Loop**, **Reimport**. |
| Az exportált játékban egy pálya sincs. | A `.txt` fájl nem került bele. | Az exportnál a **Resources** fülön a szűrőbe írd be: `*.txt`. |

## Ha tovább építenéd

- **Előre is:** a visszavont lépések kerüljenek egy második verembe, és az **Y** hozza vissza őket.
- **Aggódó pingvin:** ha egy tojás olyan sarokba került, ahonnan nem lehet kitolni, vakarja meg a fejét.
- **Csillagok:** a legrövidebb megoldás hossza kerüljön a cím mellé a `levels.txt` fájlba, és kapjon jelet, aki eléri.
- **Pályaszerkesztő:** ugyanaz a `TileMapLayer`, csak most a játékos fest rá, és a játék írja ki a szöveget.
- **Mások pályái:** a neten talált sokobanpályák jelei ugyanezek. Előtte nézd meg, ki készítette, és mit enged meg.

**És a valódi pingvinek?** Az Adélie-pingvin tényleg kavicsból rakja a fészkét, és tényleg az apa és az anya felváltva ül a tojásokon. A jó kavicsból kevés van, ezért rendszeresen lopják egymástól. Tüsszenteni is szoktak: az orruk fölötti mirigy így szabadul meg a tengervíz sójától.

## Merre tovább?

- [Using TileSets](https://docs.godotengine.org/en/4.8/tutorials/2d/using_tilesets.html): ütközés, animált csempék, saját adatok a csempéken
- [Using TileMaps](https://docs.godotengine.org/en/4.8/tutorials/2d/using_tilemaps.html): minden festőeszköz, és a **terrain**, amely magától illeszti össze a széleket
- [Singletons (Autoload)](https://docs.godotengine.org/en/4.8/tutorials/scripting/singletons_autoload.html): mikor érdemes, és hogyan
- A következő fejezet: **10. A Ködhágó 3.** A goblinok észrevettek. Kockát elő!
