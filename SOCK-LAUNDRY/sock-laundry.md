# 11. Match-3: Három láb, három zokni

A szörnyeknek három lábuk van. Aki látott már szörnyet teljes egészében, tudja, a többiek az ágyig jutnak. A zoknit viszont párban árulják, úgyhogy a sarkon nyílt egy mosoda, ahol hármasával mosnak. Ma te vagy az ügyeletes.

![Dr. Polip kilencet kér mindegyikből](img/game.png)

**Match-3**, azaz hármat egymás mellé: két szomszédos elem helyet cserél, és ha ettől három egyforma kerül egy sorba, eltűnnek. A többi lepotyog a helyükre. Az első ilyen játék, a *Shariki* 1994-ben készült DOS-ra, a neve oroszul annyit tesz: golyócskák. Azóta milliók mondják esténként, hogy csak még egy pályát.

A szabály egy mondat, a program mégis tele van kérdésekkel. Hogyan találjuk meg a sorokat? Mi történik, ha a leeső zoknikból megint sor lesz? És mi van, ha semmit sem lehet cserélni? A végén pedig két robot mossa ki az összes zoknit pár száz alkalommal, hogy megtudjuk, mennyi idő kell hozzá.

**C#-elemek, amelyek előkerülnek:**

- [kétdimenziós tömb: `Sock[,]`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/arrays)
- [indexelő (*indexer*): `board[hely]`](https://learn.microsoft.com/dotnet/csharp/programming-guide/indexers/)
- [`record struct`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record)
- [két érték cseréje: `(a, b) = (b, a)`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/value-tuples)
- [minták: `is { Count: > 0 } lines`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [LINQ: `from … select`, `SelectMany`, `MaxBy`](https://learn.microsoft.com/dotnet/csharp/linq/)
- [`Queue<T>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1): sor, `Enqueue` és `TryDequeue`
- [metódus paraméterként: `Func<…>`](https://learn.microsoft.com/dotnet/csharp/programming-guide/delegates/using-delegates)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **láncreakció** (*cascade*) | A leeső elemekből újabb sor lesz, abból megint, és te közben csak nézed. |
| **mag** (*seed*) | Szám, amelyből a véletlenszám-generátor elindul. Ugyanabból a magból mindig ugyanaz a „véletlen” jön. |
| **tipp** (*hint*) | Ha a játékos rég nem lépett, a játék mutat egyet. |
| **Clip Contents** | A `Control` levágja, ami kilóg belőle. |
| **robotjátékos** (*bot*) | Kódrész, amely ember helyett játszik, hogy mérni lehessen. |

## 11.1. A terv

- Húzz el egy zoknit a szomszédja helyére. Ha lesz belőle három egyforma egy sorban vagy oszlopban, kimosódnak. Ha nem, a két zokni visszamegy.
- Egy csere egy perc. A mosásnak vége, ha lejár az idő, vagy ha a megrendelő kosara megtelt.
- Ha négyen vannak egy sorban, az egyik buborékos lesz. Amikor az is kimosódik, viszi magával a szomszédait.
- A **Centrifuga** összekever mindent, és három percbe kerül.
- Nyolc rendelés van. Ha valamelyik nem készül el, a megrendelő megvárja a következőt.

Egy csere útja a húzástól a következő húzásig:

![Egy csere menete](img/wash-flow.svg)

A dobban 56 zokni van, és mindegyiknek két élete. Van a szabályok zoknija, amely egyetlen szó: `ducks`. És van a képernyő zoknija, amely esik, pattan, integet. A kettőt most is különtartjuk:

![Ki kivel beszél?](img/roles.svg)

## 11.2. Új projekt és beállítások

1. **Project Name:** `SockLaundry`, **Renderer:** **Compatibility**.
2. A mintaprojektből másold át az `images`, a `fonts` és a `sounds` mappát, meg a `laundry_theme.tres` és az `orders.json` fájlt.
3. **Project Settings > Display > Window**: a **Stretch > Mode** **canvas_items**, a **Stretch > Aspect** **expand**.
4. **GUI > Theme**: a **Custom** mezőbe a `laundry_theme.tres`.
5. Új scene, a gyökere **User Interface**, a neve `Game`. Mentsd el: `game.tscn`. Ez a főscene.
6. Alá egy `TextureRect`, a neve `Room`, a **Texture** a `room.svg`. Az **Expand Mode** **Ignore Size**, a **Stretch Mode** **Keep Aspect Covered**, az anchor menüben **Full Rect**.
7. A `Room` alá (testvérnek) még egy `TextureRect`, a neve `Machine`, a **Texture** a `machine.svg`. Az anchor menüben **Bottom Left**, utána a **Position** `12` és `10`.

A **Bottom Left** miatt a gép a padlón áll. Magasabb ablakban a fal nő meg fölötte, és nem a gép kezd el lebegni.

![A nyolc minta színesben és szürkében](img/patterns.png)

Mielőtt továbbmegyünk, nézd meg a zoknikat. Az alsó sor ugyanaz, színek nélkül. Nagyjából minden tizenkettedik férfi másképp látja a színeket, a pirosat a zöldtől például alig különbözteti meg. Ha a játékod csak a színre épül, nekik ez egy másik játék, sokkal nehezebb. Itt a minta és a szár formája is más mindegyiknél. Ha saját képeket rajzolsz, mentsd el őket egyszer szürkében is, és nézd meg, melyik kettőt kevered össze.

## 11.3. Egy dobnyi zokni

### Ami a dobban van

Egy zokniról egyetlen dolgot kell tudni. `Sock.cs`:

```csharp
/// <summary>Egy zokni a dobban.</summary>
public class Sock(string pattern)
{
    /// <summary>A minta neve. Az images mappában ugyanez a képfájl neve.</summary>
    public string Pattern { get; } = pattern;
}
```

`Board.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A dob tartalma és a szabályok. A képernyőről semmit sem tud.</summary>
public class Board
{
    private readonly Sock[,] _socks;
    private readonly string[] _patterns;
    private readonly Random _random;

    public Vector2I Size { get; }

    /// <summary>A dob összes helye, oszloponként, felülről lefelé.</summary>
    public Vector2I[] Places { get; }

    public Sock this[Vector2I place]
    {
        get => _socks[place.X, place.Y];
        private set => _socks[place.X, place.Y] = value;
    }

    public Board(Vector2I size, string[] patterns, Random random)
    {
        Size = size;
        Places = [.. from x in Enumerable.Range(0, size.X) from y in Enumerable.Range(0, size.Y) select new Vector2I(x, y)];

        _socks = new Sock[size.X, size.Y];
        _patterns = patterns;
        _random = random;

        Fall();
    }

    /// <summary>Minden zokni leesik az alatta lévő lyukba, felülre pedig újak jönnek.</summary>
    public void Fall()
    {
        for (int x = 0; x < Size.X; x++)
        {
            List<Sock> column = [];

            for (int y = Size.Y - 1; y >= 0; y--)
            {
                if (_socks[x, y] is Sock sock)
                {
                    column.Add(sock);
                }
            }

            while (column.Count < Size.Y)
            {
                column.Add(new Sock(_patterns[_random.Next(_patterns.Length)]));
            }

            for (int i = 0; i < Size.Y; i++)
            {
                _socks[x, Size.Y - 1 - i] = column[i];
            }
        }
    }
}
```

- **A `Sock[,]`** kétdimenziós tömb: egyetlen tömb két indexszel, `[oszlop, sor]`. A `Sock` osztály, ezért a tömb eleinte 56 darab `null`.
- **Az indexelő** (`this[Vector2I place]`) miatt írhatjuk azt, hogy `board[hely]`. Kívülről csak olvasni lehet, mert a `set` `private`. A dobba csak a dob nyúlhat bele.
- **A `Places`** az összes hely, egyetlen listában. A `from … from … select` két egymásba ágyazott ciklus, csak rövidebb. Ezután egy `foreach` elég mindenhez, ami az egész dobot átnézi.
- **A `random` paraméter.** A `Board` nem készít magának véletlenszám-generátort, hanem kap egyet. Mindjárt kiderül, miért jó ez.

A `Fall` a legfontosabb metódus. Oszloponként dolgozik:

![Egy oszlop leesik](img/fall.svg)

A legelején minden hely üres. Ilyenkor a `Fall` hét új zoknit tesz minden oszlopba, vagyis a dob megtöltése is ugyanez a metódus. Nem kellett külön megírni.

### Ami látszik

1. Új scene, a gyökere `Sprite2D`, a neve `Sock`. Mentsd el: `sock.tscn`. A **Texture** a `striped.svg`, hogy lássunk valamit.
2. A scriptje `SockView.cs`, mert `Sock` osztályunk már van:

```csharp
using Godot;

/// <summary>Egy zokni képe a dobban.</summary>
public partial class SockView : Sprite2D
{
    public void ShowSock(Sock sock)
    {
        Texture = GD.Load<Texture2D>($"res://images/{sock.Pattern}.svg");
    }
}
```

3. Még egy scene, a gyökere `Control`, a neve `Drum`. Mentsd el: `drum.tscn`. A **Layout > Transform > Size** `544` és `476`, vagyis nyolcszor és hétszer 68 képpont.
4. A **Layout > Clip Contents** legyen bekapcsolva. Az új zoknik a dob fölül esnek be, és amíg nem érnek be az ablakba, ne látsszanak.
5. A scriptje `Drum.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>A mosógép ablaka: megmutatja a dobot, és szól, ha a játékos elhúz egy zoknit.</summary>
public partial class Drum : Control
{
    public static readonly Vector2I BoardSize = new(8, 7);

    private const float CellSize = 68;

    [Export] private PackedScene _sockScene;

    private readonly Dictionary<Sock, SockView> _views = [];
    private Board _board;

    /// <summary>Új mosás: kidobja a régi képeket, és beönti az új zoknikat.</summary>
    public async Task Fill(Board board)
    {
        foreach (SockView view in _views.Values)
        {
            view.QueueFree();
        }

        _views.Clear();
        _board = board;
        await MoveSocks();
    }

    /// <summary>Minden zoknit oda visz, ahol a táblán van. Aki új, az felülről esik be.</summary>
    public async Task MoveSocks()
    {
        Tween tween = CreateTween().SetParallel();
        tween.TweenInterval(0);     // ha senki sem mozdul, akkor is véget érjen

        for (int x = 0; x < _board.Size.X; x++)
        {
            int newCount = 0;

            for (int y = _board.Size.Y - 1; y >= 0; y--)
            {
                Sock sock = _board[new Vector2I(x, y)];

                if (!_views.TryGetValue(sock, out SockView view))
                {
                    newCount++;
                    view = AddView(sock, GetCenter(new Vector2I(x, -newCount)));
                }

                view.ShowSock(sock);
                Vector2 target = GetCenter(new Vector2I(x, y));

                if (view.Position != target)
                {
                    double time = 0.16 * Math.Sqrt(view.Position.DistanceTo(target) / CellSize);
                    tween.TweenProperty(view, "position", target, time)
                        .SetTrans(Tween.TransitionType.Quad)
                        .SetEase(Tween.EaseType.In);
                }
            }
        }

        await ToSignal(tween, Tween.SignalName.Finished);
    }

    private SockView AddView(Sock sock, Vector2 position)
    {
        SockView view = _sockScene.Instantiate<SockView>();
        view.Position = position;
        AddChild(view);
        _views[sock] = view;
        return view;
    }

    private static Vector2 GetCenter(Vector2I place)
    {
        return ((Vector2)place + new Vector2(0.5f, 0.5f)) * CellSize;
    }
}
```

6. Fordíts, és húzd a `sock.tscn` fájlt a **Sock Scene** mezőbe.

A `MoveSocks` az egész képernyős rész lelke. Nem kérdezi meg, mi változott. Végigmegy a dobon, és minden zoknit oda küld, ahol a tábla szerint lennie kell. Aki már ott van, marad. Akinek még nincs képe, az új, és felülről jön. Emiatt ugyanez az egy metódus kell majd a cserénél, az esésnél és a centrifugánál is.

**Mit keres ott egy nulla hosszú `TweenInterval`?** Egy `Tween`, amelynek nincs dolga, sosem ér véget, és akkor az `await` az idők végezetéig várna. Így mindig van legalább egy feladata: semmit sem csinálni, nulla másodpercig.

**Miért négyzetgyök?** Mert ami szabadon esik, az gyorsul. Négyszer akkora magasságból csak kétszer annyi ideig tart leérni. Az `Ease In` és a `Quad` ugyanezt a gyorsulást adja a mozgásnak. Egyenletes sebességgel a zoknik úgy ereszkednének le, mintha liftben állnának.

### Összerakva

1. A `game.tscn` scene-ben a `Machine` alá illeszd be a `drum.tscn` scene-t. A **Position** `48` és `100`. Kapjon egyedi nevet (**Access as Unique Name**).
2. Script a `Game` node-ra (`Game.cs`):

```csharp
using System;
using Godot;

/// <summary>A mosoda: jönnek a rendelések, megy a mosás, telik az idő.</summary>
public partial class Game : Control
{
    private static readonly string[] Patterns = ["striped", "dotted", "hearts", "ducks", "argyle"];

    /// <summary>Ugyanabból a magból mindig ugyanazok a zoknik jönnek. Nullánál minden játék más.</summary>
    [Export] private int _seed;

    private Drum _drum;
    private Random _random;
    private Board _board;

    public override void _Ready()
    {
        _drum = GetNode<Drum>("%Drum");

        int seed = _seed == 0 ? Random.Shared.Next() : _seed;
        GD.Print($"A mai mosás magja: {seed}");
        _random = new Random(seed);

        StartOrder();
    }

    private async void StartOrder()
    {
        _board = new Board(Drum.BoardSize, Patterns, _random);

        await _drum.Fill(_board);
    }
}
```

Futtasd!

![Esnek a zoknik](img/falling.png)

**Mire jó a mag?** Az **Output** panelen minden indításkor ott egy szám. Ha a `Game` **Seed** mezőjébe beírod, pontosan ugyanazokat a zoknikat kapod, ugyanabban a sorrendben. Próbáld ki a `7`-et kétszer egymás után. Hibakeresésnél ez aranyat ér. Ha egy játékos azt írja, hogy az 1187785674-es mosásnál elakadt, te is meg tudod nézni.

> **A `StartOrder` egyelőre túlzás**, hiszen rendelésünk még nincs. A 11.7. pontban lesz, és akkor már nem kell átnevezni.

## 11.4. Húzás

Egy cseréhez két hely kell. `Move.cs`:

```csharp
using Godot;

/// <summary>Két szomszédos hely, amelyen a zoknik helyet cserélnek.</summary>
public record struct Move(Vector2I From, Vector2I To);
```

A `record struct` olyan, mint a `record`, csak érték: másoláskor nem hivatkozás jön létre, hanem egy másik ugyanolyan. A `Vector2I` is ilyen. Két helynyi adathoz ez pont elég.

A `Board` két új metódusa:

```csharp
public bool IsInside(Vector2I place)
{
    return new Rect2I(Vector2I.Zero, Size).HasPoint(place);
}

public void Swap(Move move)
{
    (this[move.From], this[move.To]) = (this[move.To], this[move.From]);
}
```

A csere egyetlen sor. A jobb oldal előbb kiolvassa mindkét zoknit, és csak utána írja be őket fordítva, ezért nem kell harmadik változó, amelyben az egyik addig várakozik.

A húzást a `Drum` veszi észre. Új jelzés és mező:

```csharp
[Signal] public delegate void DraggedEventHandler(Vector2I from, Vector2I to);
```

```csharp
private Vector2I? _grabbed;
```

És a metódusai:

```csharp
public override void _GuiInput(InputEvent @event)
{
    if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
    {
        _grabbed = button.Pressed ? (Vector2I)(button.Position / CellSize) : null;
    }
    else if (@event is InputEventMouseMotion motion && _grabbed is Vector2I from)
    {
        Vector2 distance = motion.Position - GetCenter(from);

        if (distance.Length() > CellSize * 0.6f)
        {
            _grabbed = null;
            EmitSignal(SignalName.Dragged, from, from + GetDirection(distance));
        }
    }
}

/// <summary>A négy irány közül az, amelyikre a húzás a leginkább hasonlít.</summary>
private static Vector2I GetDirection(Vector2 distance)
{
    return Math.Abs(distance.X) > Math.Abs(distance.Y)
        ? new Vector2I(Math.Sign(distance.X), 0)
        : new Vector2I(0, Math.Sign(distance.Y));
}
```

- **A `_grabbed`** a megfogott hely. Kérdőjel van a típusa után, mert többnyire semmit sem fogsz.
- **Nem várjuk meg, hogy elengedd a gombot.** Amint az egér a zokni közepétől több mint fél mezőnyire van, megvan a szándék, és indul a csere. Ettől érződik azonnalinak.
- **A `GetDirection`** a ferde húzásból is irányt csinál: amerre többet mozdultál, arra megy.
- **A `Drum` nem cserél.** Szól, hogy „innen oda”, és kész. Hogy szabad-e, azt a `Game` dönti el.

A `Game` is kap egy mezőt, és a `_Ready` metódusában, a `_drum` alatt feliratkozik:

```csharp
private bool _isBusy;
```

```csharp
_drum.Dragged += OnDrumDragged;
```

```csharp
private async void StartOrder()
{
    _isBusy = true;
    _board = new Board(Drum.BoardSize, Patterns, _random);

    await _drum.Fill(_board);
    _isBusy = false;
}

private async void OnDrumDragged(Vector2I from, Vector2I to)
{
    if (_isBusy || !_board.IsInside(to))
    {
        return;
    }

    _isBusy = true;

    Move move = new(from, to);
    _board.Swap(move);
    await _drum.MoveSocks();
    _isBusy = false;
}
```

Amíg a zoknik repülnek, az `_isBusy` igaz, és minden húzás süket fülekre talál. Nélküle el lehetne kapni egy zoknit röptében, és a tábla meg a képernyő mást mondana.

Futtasd, és húzogass! Egyelőre bármit bárhová lehet.

### Ablaküveg

Egy mosógépnek van üvege. A `Machine` alá, a `Drum` *után* egy `TextureRect`, a neve `Glass`, a **Texture** a `glass.svg`, a **Position** `41` és `93`.

Futtasd. Szép, csillog, és egyetlen zokni sem mozdul. Az üveg a dob előtt van, tehát ő kapja meg a kattintást, és nem adja tovább. A gyereknek is mindig az üveg mögött van a cukorka.

A **Mouse > Filter** legyen **Ignore**, és újra megy minden.

## 11.5. Három egyforma

![Hol kezdődik egy sor?](img/find-lines.svg)

A sorokat az *elejüknél* fogjuk meg. Egy zokni akkor kezd sort, ha a bal szomszédja más. Innen megszámoljuk, hány egyforma következik. Ugyanezt lefelé is, minden helyről. A `Board` elejére:

```csharp
private static readonly Vector2I[] Directions = [Vector2I.Right, Vector2I.Down];
```

A metódusok:

```csharp
/// <summary>Minden sor és oszlop, amelyben legalább három egyforma van egymás mellett.</summary>
public List<Vector2I[]> FindLines()
{
    List<Vector2I[]> lines = [];

    foreach (Vector2I start in Places)
    {
        foreach (Vector2I direction in Directions)
        {
            int length = CountSame(start, direction) + 1;

            if (length >= 3 && !AreSame(start, start - direction))
            {
                lines.Add([.. Enumerable.Range(0, length).Select(i => start + direction * i)]);
            }
        }
    }

    return lines;
}

/// <summary>Kiveszi a sorokat a dobból. Megadja, mi került ki.</summary>
public List<Sock> Remove(List<Vector2I[]> lines)
{
    List<Sock> removed = [];

    foreach (Vector2I place in lines.SelectMany(line => line))
    {
        if (this[place] is Sock sock)
        {
            this[place] = null;
            removed.Add(sock);
        }
    }

    return removed;
}

/// <summary>Hány ugyanolyan zokni van közvetlenül egymás után az adott irányban.</summary>
private int CountSame(Vector2I place, Vector2I direction)
{
    int count = 0;

    while (AreSame(place, place + direction * (count + 1)))
    {
        count++;
    }

    return count;
}

private bool AreSame(Vector2I a, Vector2I b)
{
    return IsInside(a) && IsInside(b) && this[a].Pattern == this[b].Pattern;
}
```

- **Egy sor helyek tömbje**, tehát a `FindLines` tömbök listáját adja vissza. A `[.. ]` belsejében lévő `Select` sorolja fel a helyeket az elejétől.
- **Az `AreSame`** a dobon kívüli helyre mindig azt mondja, hogy nem egyforma. A `CountSame` ciklusa ezért magától megáll a szélén, és nem kell mindenhol azt figyelni, hogy ki ne lógjunk.
- **A `SelectMany`** a sorok listájából egyetlen hosszú felsorolást készít: az első sor helyei, aztán a másodiké, és így tovább.
- **Miért kell az `if` a `Remove` ciklusában?** Mert egy zokni egyszerre lehet vízszintes és függőleges sorban is, például a sarokban. Másodszorra ott már `null` van, és nem szabad kétszer beleszámolni.

### Eltűnni szépen

A `SockView`:

```csharp
/// <summary>Összemegy, mint a gyapjú kilencven fokon, és eltűnik.</summary>
public void Shrink()
{
    Tween tween = CreateTween();
    tween.TweenProperty(this, "scale", Vector2.One * 1.2f, 0.08);
    tween.TweenProperty(this, "scale", Vector2.Zero, 0.16);
    tween.TweenCallback(Callable.From(QueueFree));
}
```

A `Drum`:

```csharp
public async Task RemoveSocks(List<Sock> socks)
{
    foreach (Sock sock in socks)
    {
        _views.Remove(sock, out SockView view);
        view.Shrink();
    }

    await ToSignal(GetTree().CreateTimer(0.26), SceneTreeTimer.SignalName.Timeout);
}
```

A szabályok szempontjából a zokni már rég nincs a dobban, amikor a képe még összemegy. Nem baj. Az `await` megvárja, és csak utána esik le a többi.

### A mosás

A `Game.cs` elejére `using System.Collections.Generic;` és `using System.Threading.Tasks;` kerül. Az `OnDrumDragged` most már válogat, és van mit mosni:

```csharp
private async void OnDrumDragged(Vector2I from, Vector2I to)
{
    if (_isBusy || !_board.IsInside(to))
    {
        return;
    }

    _isBusy = true;

    Move move = new(from, to);
    _board.Swap(move);
    await _drum.MoveSocks();

    if (_board.FindLines().Count > 0)
    {
        await Wash();
    }
    else
    {
        _board.Swap(move);
        await _drum.MoveSocks();
    }

    _isBusy = false;
}

/// <summary>Kiveszi a kész sorokat, és újra megnézi, mert a leeső zoknikból is lehet sor.</summary>
private async Task Wash()
{
    while (_board.FindLines() is { Count: > 0 } lines)
    {
        List<Sock> removed = _board.Remove(lines);

        await _drum.RemoveSocks(removed);
        _board.Fall();
        await _drum.MoveSocks();
    }
}
```

**Az `is { Count: > 0 } lines`** egyszerre kérdez és elnevez: van-e benne legalább egy, és ha van, mostantól `lines` a neve.

A láncreakcióért ez az egy `while` felel. Kimossa a sorokat, leejti a többit, és *újra megnézi*. Ha nincs új sor, vége. Ha van, megy tovább, akár ötször is, és a játékos hátradőlve élvezi, milyen ügyes volt.

Írd be magnak a `7`-et, és futtasd.

![Kész sorok, amelyekhez senki sem nyúlt](img/ready-lines.png)

Húzz arrébb valamit, és nézd, mi lesz a sorokkal, amelyek már az elején készen voltak: az első mosás azokat is elviszi. Ajándéknak jó, játéknak kevésbé.

## 11.6. Mindig legyen mit cserélni

Két baj lehet. Az elején kész sorok vannak a dobban, később pedig előfordulhat, hogy *semmit* sem érdemes cserélni. Az elsőn mosolyogsz, a második végzetes: a játékos ül, keresgél, és azt hiszi, ő a buta.

Mindkettőhöz tudni kell, milyen cserék vannak. Hogyan találod ki, hogy egy cseréből sor lesz-e? Kicseréled, megnézed, és visszacseréled. A `Board` közben senkinek sem szól róla.

```csharp
/// <summary>Minden csere, amelyből sor lesz.</summary>
public List<Move> FindMoves()
{
    List<Move> moves = [];

    foreach (Vector2I place in Places)
    {
        foreach (Vector2I direction in Directions)
        {
            Move move = new(place, place + direction);

            if (!IsInside(move.To))
            {
                continue;
            }

            Swap(move);

            if (IsInLine(move.From) || IsInLine(move.To))
            {
                moves.Add(move);
            }

            Swap(move);
        }
    }

    return moves;
}

/// <summary>Addig keveri a zoknikat, amíg nincs kész sor, de van mit cserélni.</summary>
public void Shuffle()
{
    Sock[] socks = [.. Places.Select(place => this[place])];

    do
    {
        _random.Shuffle(socks);

        for (int i = 0; i < socks.Length; i++)
        {
            this[Places[i]] = socks[i];
        }
    }
    while (FindLines().Count > 0 || FindMoves().Count == 0);
}

private bool IsInLine(Vector2I place)
{
    return CountSame(place, Vector2I.Left) + CountSame(place, Vector2I.Right) >= 2
        || CountSame(place, Vector2I.Up) + CountSame(place, Vector2I.Down) >= 2;
}
```

A konstruktor utolsó sora, a `Fall();` után:

```csharp
Shuffle();
```

- **A `FindMoves`** 97 cserét próbál ki: ennyi szomszédos pár van egy 8 × 7-es dobban. Az `IsInLine` csak a két megmozdult zokni környékét nézi, mert máshol nem változhatott semmi.
- **A `Shuffle`** találomra kever, és addig ismétli, amíg jó nem lesz. Buta módszer? Az. Viszont biztosan működik, és a másodperc töredéke alatt kész.
- **A `do … while`** legalább egyszer lefut. Keverni mindig kell, a feltételt csak utána érdemes megnézni.

### Centrifuga

A keverésnek látszania is kell, különben azt hinnéd, elromlott valami. A `SockView` két új mozdulata:

```csharp
/// <summary>Bukfencezik egyet, amíg a centrifuga átdobja a helyére.</summary>
public void Tumble()
{
    CreateTween().TweenProperty(this, "rotation", 0.0, 0.5).From(-Mathf.Tau);
}

/// <summary>Integet: vele érdemes cserélni.</summary>
public void Wave()
{
    Tween tween = CreateTween().SetLoops(3);
    tween.TweenProperty(this, "rotation", 0.25, 0.12);
    tween.TweenProperty(this, "rotation", -0.25, 0.24);
    tween.TweenProperty(this, "rotation", 0.0, 0.12);
}
```

A `Drum`:

```csharp
/// <summary>Centrifuga: minden zokni bukfencezve repül az új helyére.</summary>
public async Task Spin()
{
    foreach (SockView view in _views.Values)
    {
        view.Tumble();
    }

    await MoveSocks();
}

public void ShowHint(Move move)
{
    _views[_board[move.From]].Wave();
    _views[_board[move.To]].Wave();
}
```

Látod, a `Spin` milyen rövid? A `MoveSocks` nem tudja, hogy keverés volt. Annyit lát, hogy mindenki rossz helyen van.

### Segítség

Ha valaki hat másodpercig nem talált semmit, integessen neki két zokni.

1. A `game.tscn` scene-ben a `Game` alá egy `Timer`, a neve `HintTimer`. A **Wait Time** `6`, a **One Shot** bekapcsolva.
2. A `Game` új mezője, és két sor a `_Ready` metódusba:

```csharp
private Timer _hintTimer;
```

```csharp
_hintTimer = GetNode<Timer>("HintTimer");
_hintTimer.Timeout += OnHintTimerTimeout;
```

3. Amíg a játékos húz, ne szóljon közbe senki. Az `OnDrumDragged` metódusban az `_isBusy = true;` alá:

```csharp
_hintTimer.Stop();
```

4. A `StartOrder` és az `OnDrumDragged` utolsó sora eddig az `_isBusy = false;` volt. Mindkettőt cseréld erre:

```csharp
EndTurn();
```

5. A mosás a végén megnézi, maradt-e csere, és jön három új metódus:

```csharp
/// <summary>Kiveszi a kész sorokat, és újra megnézi, mert a leeső zoknikból is lehet sor.</summary>
private async Task Wash()
{
    while (_board.FindLines() is { Count: > 0 } lines)
    {
        List<Sock> removed = _board.Remove(lines);

        await _drum.RemoveSocks(removed);
        _board.Fall();
        await _drum.MoveSocks();
    }

    if (_board.FindMoves().Count == 0)
    {
        await Spin();
    }
}

private async Task Spin()
{
    _board.Shuffle();
    await _drum.Spin();
}

/// <summary>Jöhet a következő csere.</summary>
private void EndTurn()
{
    _isBusy = false;
    _hintTimer.Start();
}

private void OnHintTimerTimeout()
{
    _drum.ShowHint(_board.FindMoves()[0]);
    _hintTimer.Start();
}
```

Az `EndTurn` most csak annyit tud, hogy jöhet a következő. Azért külön metódus, mert egy kör végén hamarosan sok minden eldől.

> **Tippet adni udvariasan kell.** Hat másodperc alatt az ember végignézi a dobot. Ha két másodperc után integetnél, azt éreznék, hogy sürgeted őket. Ha pedig a *legjobb* cserét mutatnád, nem maradna mit kitalálni. A `FindMoves()[0]` az első, ami van, és ennyi elég.

## 11.7. Rendelések

A dob kész. Mehetne így is a végtelenségig, csak éppen senkinek sem kell a zokni. Jöjjenek a megrendelők.

### Rendelés és kosár

Az `orders.json` nyolc rendelést tartalmaz. Az első:

```json
{
  "customer": "Ödön",
  "image": "odon",
  "request": "Három lábam van, és mindhárom fázik. Csíkosat szeretnék. Hármat. A többi tartalék.",
  "thanks": "Mind a három egyforma! Otthon el sem fogják hinni.",
  "wanted": { "striped": 9 },
  "drum": [ "striped", "dotted", "hearts", "ducks", "argyle" ],
  "minutes": 10
}
```

Az `Order.cs`:

```csharp
using System.Collections.Generic;

/// <summary>Egy rendelés a mosodában.</summary>
/// <param name="Customer">A megrendelő neve.</param>
/// <param name="Image">A képe, kiterjesztés nélkül. A zoknis képe ugyanez, -happy végződéssel.</param>
/// <param name="Request">Amit kér.</param>
/// <param name="Thanks">Amit a végén mond.</param>
/// <param name="Wanted">Melyik mintából hány darab kell. Az any bármelyiket jelenti.</param>
/// <param name="Drum">A dobban lévő minták.</param>
/// <param name="Minutes">Ennyi perc a mosás. Egy csere egy perc.</param>
public record Order(
    string Customer, string Image, string Request, string Thanks,
    Dictionary<string, int> Wanted, string[] Drum, int Minutes)
{
    public static Order[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<Order[]>("res://orders.json");
    }
}
```

A beolvasó ugyanaz a `JsonFile.cs`, mint a Ködhágóban. Másold át onnan, egy betűt sem kell rajta változtatni.

A rendelés azt mondja meg, mit *kértek*, és nem változik. Hogy miből mennyi hiányzik még, azt a kosár tudja (`Basket.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>A megrendelő kosara: miből mennyi hiányzik még.</summary>
public class Basket(Order order)
{
    private const string AnyPattern = "any";

    private readonly Dictionary<string, int> _missing = new(order.Wanted);

    public IReadOnlyDictionary<string, int> Missing => _missing;

    public bool IsFull => _missing.Values.All(count => count == 0);

    public void Add(List<Sock> socks)
    {
        foreach (string pattern in order.Wanted.Keys)
        {
            int count = socks.Count(sock => pattern == AnyPattern || sock.Pattern == pattern);
            _missing[pattern] = Math.Max(0, _missing[pattern] - count);
        }
    }
}
```

- **A `new(order.Wanted)`** lemásolja a szótárat. Ha a rendelésé fogyna, az „Újra” gomb után a megrendelő már semmit sem kérne.
- **Az `any`** Százlábú Szilárd miatt van, akinek mindegy, milyen, csak 99 legyen. Az ő kosarában ez az egyetlen sor.
- **A `Math.Max`** miatt a fölösleg nem megy nulla alá.

### A cédula egy sora

1. Új scene, a gyökere `HBoxContainer`, a neve `OrderRow`. Mentsd el: `order_row.tscn`. A **Theme Overrides > Constants > Separation** `8`.
2. Alá egy `TextureRect`, a neve `Icon`: **Texture** `striped.svg`, **Custom Minimum Size** `48` és `48`, **Expand Mode** **Ignore Size**, **Stretch Mode** **Keep Aspect Centered**.
3. És egy `Label`, a neve `CountLabel`, a **Text** `9`, a **Font Size** `30`.
4. A scriptje (`OrderRow.cs`):

```csharp
using Godot;

/// <summary>A cédula egy sora: melyik mintából mennyi hiányzik még.</summary>
public partial class OrderRow : HBoxContainer
{
    private Label _countLabel;

    public void SetUp(string pattern)
    {
        _countLabel = GetNode<Label>("CountLabel");
        GetNode<TextureRect>("Icon").Texture = GD.Load<Texture2D>($"res://images/{pattern}.svg");
    }

    public void ShowMissing(int count)
    {
        _countLabel.Text = count == 0 ? "kész" : count.ToString();
        Modulate = count == 0 ? new Color(1, 1, 1, 0.5f) : Colors.White;
    }
}
```

A `SetUp` keresi meg a `Label` node-ot is, és nem a `_Ready`. A sort előbb beállítjuk, és csak utána tesszük a képernyőre, a `_Ready` pedig akkor futna le.

### A pult

Új scene, a gyökere `Control`, a neve `Counter`. Mentsd el: `counter.tscn`. A **Size** `476` és `632`. A gyerekei:

![A pult a szerkesztőben](img/counter-scene.png)

| Típus | Név | Hol? | Position | Size | Egyéb |
|---|---|---|---|---|---|
| `TextureRect` | `Picture` | `Counter` | `0`, `212` | | **Texture** `odon.svg`, egyedi név |
| `TextureRect` | `Speech` | `Counter` | `16`, `8` | | **Texture** `speech.svg` |
| `Label` | `NameLabel` | `Speech` | `26`, `12` | `392`, `32` | **Text** `Név`, **Font Size** `24`, **Font Color** `cf5442`, egyedi név |
| `Label` | `SpeechLabel` | `Speech` | `26`, `44` | `392`, `112` | **Text** `Ide kerül, mit kér.`, **Custom Minimum Size** `392` és `0`, **Autowrap Mode** **Word (Smart)**, egyedi név |
| `TextureRect` | `Slip` | `Counter` | `334`, `220` | | **Texture** `slip.svg` |
| `Label` | `TitleLabel` | `Slip` | `8`, `26` | `116`, `30` | **Text** `Kell még`, **Font Size** `20`, **Horizontal Alignment** **Center** |
| `VBoxContainer` | `OrderList` | `Slip` | `20`, `64` | `100`, `170` | **Separation** `6`, egyedi név |
| `Button` | `NextButton` | `Counter` | `338`, `498` | `140`, `58` | **Text** `Következő!`, **Visible** kikapcsolva, egyedi név |

A képeknél nem kell méretet beállítani, akkorák, amekkora a képfájl.

A scriptje (`Counter.cs`):

```csharp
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
```

Fordíts, és húzd az `order_row.tscn` fájlt az **Order Row Scene** mezőbe. Aztán egy **F6**: a pult egyedül is elindul. Ödön még nem kér semmit, de ha hiba van benne, most derüljön ki, amíg csak ez az egy scene lehet a hibás.

**Honnan tudja a pult, hogyan néz ki egy boldog Bruno?** Minden megrendelőnek két képe van: `bruno.svg` és `bruno-happy.svg`. A JSON-ban csak az első neve áll, a másodikat a `Game` rakja össze. Kilencedik rendelést tehát kód nélkül is felvehetsz: két kép és tíz sor JSON.

### A műszerfal

A `game.tscn` scene-ben illeszd be a `counter.tscn` scene-t a `Game` alá. Az anchor menüben **Bottom Left**, utána a **Position** `664` és `0`.

A `Machine` alá három új node:

| Típus | Név | Position | Size | Egyéb |
|---|---|---|---|---|
| `Label` | `ManualLabel` | `28`, `16` | `160`, `42` | **Text** két sorban: `Húzd a zoknit` és `a szomszédja helyére!`, **Font Size** `15`, mindkét **Alignment** **Center** |
| `Label` | `TimeLabel` | `214`, `16` | `112`, `42` | **Text** `0:10`, mindkét **Alignment** **Center**, **Font** `VT323-Regular.ttf`, **Font Size** `44`, **Font Color** `6dff9e`, egyedi név |
| `Button` | `SpinButton` | `420`, `13` | `200`, `48` | **Text** `Centrifuga (3 perc)`, **Font Size** `20`, egyedi név |

### Egy műszak

Most jön össze minden. A `Patterns` tömböt töröld a `Game` osztályból, a mintákat ezentúl a rendelés adja. A helyére:

```csharp
private const int SpinMinutes = 3;
```

Új mezők:

```csharp
private Counter _counter;
private Label _timeLabel;
private Button _spinButton;
private Basket _basket;
private int _orderIndex;
private int _minutes;
private int _washedCount;
```

A `_Ready` most így néz ki:

```csharp
public override void _Ready()
{
    _drum = GetNode<Drum>("%Drum");
    _counter = GetNode<Counter>("Counter");
    _timeLabel = GetNode<Label>("%TimeLabel");
    _spinButton = GetNode<Button>("%SpinButton");
    _hintTimer = GetNode<Timer>("HintTimer");

    _drum.Dragged += OnDrumDragged;
    _counter.NextPressed += OnCounterNextPressed;
    _hintTimer.Timeout += OnHintTimerTimeout;
    _spinButton.Pressed += OnSpinButtonPressed;

    Order.Load();

    int seed = _seed == 0 ? Random.Shared.Next() : _seed;
    GD.Print($"A mai mosás magja: {seed}");
    _random = new Random(seed);

    StartOrder();
}
```

Egy rendelés eleje, és a vége:

```csharp
private async void StartOrder()
{
    Order order = Order.All[_orderIndex];
    _isBusy = true;
    _board = new Board(Drum.BoardSize, order.Drum, _random);
    _basket = new Basket(order);
    _minutes = order.Minutes;

    _counter.ShowCustomer(order.Image, order.Customer, order.Request);
    _counter.AddOrderRows(order.Wanted.Keys);
    ShowProgress();

    await _drum.Fill(_board);
    EndTurn();
}

/// <summary>Kész a rendelés? Letelt az idő? Ha egyik sem, jöhet a következő csere.</summary>
private void EndTurn()
{
    Order order = Order.All[_orderIndex];

    if (_basket.IsFull)
    {
        _counter.ShowCustomer($"{order.Image}-happy", order.Customer, order.Thanks, "Következő!");
    }
    else if (_minutes == 0)
    {
        string speech = "Lejárt a mosás, és még mindig fázik a lábam. Megvárom a következőt.";
        _counter.ShowCustomer(order.Image, order.Customer, speech, "Újra");
    }
    else
    {
        _isBusy = false;
        _hintTimer.Start();
    }
}

private void OnCounterNextPressed()
{
    if (_orderIndex == Order.All.Length)
    {
        _orderIndex = 0;
        _washedCount = 0;
    }
    else if (_basket.IsFull)
    {
        _orderIndex++;
    }

    if (_orderIndex == Order.All.Length)
    {
        string speech = $"Ma {_washedCount} zoknit mostál ki. Egy hiányzik. "
            + "A mosógép böfög egyet, és úgy tesz, mintha aludna.";
        _counter.ShowCustomer("closing", "Zárás", speech, "Elölről");
    }
    else
    {
        StartOrder();
    }
}

private void ShowProgress()
{
    _timeLabel.Text = $"0:{_minutes:00}";
    _spinButton.Disabled = _minutes <= SpinMinutes;
    _counter.ShowMissing(_basket.Missing);
}
```

- **Az `EndTurn`** a folyamatábra alja. Ha nem oldja fel az `_isBusy` értékét, a dob süket marad, és csak a pult gombja működik.
- **A sorrend számít.** Előbb nézzük, hogy tele van-e a kosár, és csak utána az időt. Aki az utolsó percben készül el, az elkészült.
- **Az `OnCounterNextPressed`** háromféle gombot szolgál ki. Hogy melyiket, azt az állapotból tudja: ha tele a kosár, a következő jön, ha nem, akkor ugyanaz még egyszer, a zárás után pedig minden elölről.

A mosás számolja a perceket és a zoknikat. Az `OnDrumDragged` metódusban, az `await Wash();` elé:

```csharp
_minutes--;
```

```csharp
/// <summary>Kiveszi a kész sorokat, és újra megnézi, mert a leeső zoknikból is lehet sor.</summary>
private async Task Wash()
{
    while (_board.FindLines() is { Count: > 0 } lines)
    {
        List<Sock> removed = _board.Remove(lines);
        _washedCount += removed.Count;
        _basket.Add(removed);
        ShowProgress();

        await _drum.RemoveSocks(removed);
        _board.Fall();
        await _drum.MoveSocks();
    }

    if (_board.FindMoves().Count == 0)
    {
        await Spin();
    }
}
```

És a centrifuga gombja:

```csharp
private async void OnSpinButtonPressed()
{
    if (_isBusy)
    {
        return;
    }

    _isBusy = true;
    _hintTimer.Stop();
    _minutes -= SpinMinutes;
    ShowProgress();

    await Spin();
    EndTurn();
}
```

Az utolsó három percben a gomb kikapcsol, erről a `ShowProgress` gondoskodik. Aki ott pörgetne, az egyetlen kattintással elveszítené a rendelést, és ezt senki sem akarja. Ha elfogynak a cserék, a gép ilyenkor is magától pörget, ingyen.

Futtasd, és nyisd ki a mosodát!

![Kilencvenkilenc](img/szilard.png)

> **Egy perc nem egy perc.** Az óra csak akkor lép, amikor te. Ha közben kimész teát főzni, Ödön megvár. A szorításhoz elég tudni, hogy *hány* lépésed van, és nem kell hozzá kapkodni. A valódi órával járó változat egy másik játék lenne: gyorsabb, idegesebb, és a tipp is másképp kellene benne.

## 11.8. Buborék

Ha valaki négyet hoz össze, az nehezebb volt, mint a három. Kapjon érte valamit.

![A buborék élete](img/bubble.svg)

A `Sock` új tulajdonsága:

```csharp
/// <summary>A buborékos zokni a szomszédait is magával viszi, amikor kimosódik.</summary>
public bool HasBubble { get; set; }
```

A `Board` két metódusa:

```csharp
/// <summary>Kiveszi a sorokat, és mindent, amit egy buborék elér. Megadja, mi került ki.</summary>
public List<Sock> Remove(List<Vector2I[]> lines)
{
    Queue<Vector2I> waiting = [];
    List<Sock> bubbles = [];
    List<Sock> removed = [];

    foreach (Vector2I[] line in lines)
    {
        Sock middle = this[line[line.Length / 2]];

        if (line.Length > 3 && !middle.HasBubble)
        {
            bubbles.Add(middle);
        }

        foreach (Vector2I place in line)
        {
            waiting.Enqueue(place);
        }
    }

    while (waiting.TryDequeue(out Vector2I place))
    {
        Sock sock = this[place];

        if (sock is null || bubbles.Contains(sock))
        {
            continue;
        }

        this[place] = null;
        removed.Add(sock);

        if (sock.HasBubble)
        {
            foreach (Vector2I neighbor in GetNeighbors(place))
            {
                waiting.Enqueue(neighbor);
            }
        }
    }

    foreach (Sock sock in bubbles)
    {
        sock.HasBubble = true;
    }

    return removed;
}

private IEnumerable<Vector2I> GetNeighbors(Vector2I place)
{
    return Places.Where(other => (other - place).LengthSquared() is 1 or 2);
}
```

Egy buborék elérhet egy másik buborékot, az egy harmadikat, és így tovább. Hogyan ne felejtsünk ki egyet sem? Az aknakeresőben a mező saját magát hívta meg a szomszédaira. Itt egy **sor** áll a pult előtt: a `Queue`. Aki bekerül, a végére áll, és mindig az első következik. Ha buborékos, a szomszédait is odaküldi a sor végére. Amikor nincs több várakozó, kész vagyunk.

- **Ha valaki kétszer áll sorba**, másodszorra a helyén már `null` van, és a `continue` továbblép. Emiatt nem kergethetik egymást a buborékok a végtelenségig.
- **A `bubbles`** azok listája, akik most kapnak buborékot: a háromnál hosszabb sorok közepe, ha ott még nincs. Ők is beállnak a sorba, de a `Contains` mindig átugorja őket. Akkor is a dobban maradnak, ha egy másik sor keresztezi őket, vagy ha eléri őket egy régebbi buborék. A legszebb húzásért járjon a legtöbb.
- **A `LengthSquared() is 1 or 2`**: a négy oldalszomszéd távolságának négyzete 1, a négy sarokszomszédé 1 + 1 = 2. Négyzetgyököt vonni ehhez fölösleges.

A képe:

1. A `sock.tscn` scene-ben a `Sock` alá egy `Sprite2D`, a neve `Bubble`, a **Texture** a `bubble.svg`, a **Visible** kikapcsolva.
2. A `SockView.cs`:

```csharp
private Sprite2D _bubble;
```

```csharp
public override void _Ready()
{
    _bubble = GetNode<Sprite2D>("Bubble");
}

public void ShowSock(Sock sock)
{
    Texture = GD.Load<Texture2D>($"res://images/{sock.Pattern}.svg");
    _bubble.Visible = sock.HasBubble;
}
```

A `MoveSocks` minden mozgásnál meghívja a `ShowSock` metódust, ezért az új buborék magától megjelenik. A `Game` és a `Drum` semmit sem vett észre az egészből.

![Kilenc zokni egyszerre](img/bubble-pop.png)

## 11.9. Meddig tart egy mosás?

Ödön kilenc csíkosat kér. Hány perc legyen rá? Ha megkérdezel, tízet mondok, mert az szép kerek. A Ködhágó harcainál már láttad, hogy ez nem módszer. Játsszon a gép.

Csakhogy ott kocka volt, itt pedig dönteni kell. Hogyan játszik egy gép? Két robotunk lesz:

- **A kapkodó** találomra választ a lehetséges cserék közül. Ő az a játékos, aki közben sorozatot néz.
- **A figyelmes** megnézi mindegyiket, és azt választja, amelyik a legtöbb olyan zoknit mossa ki, ami még kell.

Hogy a figyelmes tudja, mi kell, a `Basket` kap egy metódust:

```csharp
public bool Needs(Sock sock)
{
    return _missing.GetValueOrDefault(sock.Pattern) > 0 || _missing.GetValueOrDefault(AnyPattern) > 0;
}
```

Új scene, a gyökere egy sima `Node`, a neve `Balance`. Mentsd el: `balance.tscn`. A scriptje (`Balance.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Két robot végigmossa az összes rendelést, és kiírja, hányszor készültek el időben.</summary>
public partial class Balance : Node
{
    [Export] private int _washes = 200;

    private Random _random;

    public override void _Ready()
    {
        Order.Load();

        foreach (Order order in Order.All)
        {
            double hasty = GetPercent(order, PickAny);
            double careful = GetPercent(order, PickBest);
            GD.Print($"{order.Customer}: kapkodó {hasty:F0}%, figyelmes {careful:F0}%");
        }

        GetTree().Quit();
    }

    private double GetPercent(Order order, Func<Board, Basket, Move> pick)
    {
        _random = new Random(1);
        int successes = Enumerable.Range(0, _washes).Count(_ => Wash(order, pick));
        return 100.0 * successes / _washes;
    }

    /// <summary>Egy teljes mosás. Igazat ad, ha a kosár időben megtelt.</summary>
    private bool Wash(Order order, Func<Board, Basket, Move> pick)
    {
        Board board = new(Drum.BoardSize, order.Drum, _random);
        Basket basket = new(order);

        for (int minute = 0; minute < order.Minutes && !basket.IsFull; minute++)
        {
            board.Swap(pick(board, basket));

            while (board.FindLines() is { Count: > 0 } lines)
            {
                basket.Add(board.Remove(lines));
                board.Fall();
            }

            if (board.FindMoves().Count == 0)
            {
                board.Shuffle();
            }
        }

        return basket.IsFull;
    }

    /// <summary>A kapkodó robot az első cserét választja, ami a szeme elé kerül.</summary>
    private Move PickAny(Board board, Basket basket)
    {
        List<Move> moves = board.FindMoves();
        return moves[_random.Next(moves.Count)];
    }

    /// <summary>A figyelmes robot azt, amelyik a legtöbb hiányzó zoknit mossa ki.</summary>
    private Move PickBest(Board board, Basket basket)
    {
        return board.FindMoves().MaxBy(move => CountNeeded(board, basket, move));
    }

    private static int CountNeeded(Board board, Basket basket, Move move)
    {
        board.Swap(move);
        int count = board.FindLines().Sum(line => line.Count(place => basket.Needs(board[place])));
        board.Swap(move);
        return count;
    }
}
```

A `GetPercent` második paramétere egy metódus: egy `Func`, amely egy dobot és egy kosarat kap, és egy cserét ad vissza. A `Wash` nem tudja, melyik robot játszik. Harmadik robothoz elég egy harmadik metódus.

Futtasd **F6**-tal, és várj türelemmel. Ez nyolcszor kétszáz mosás, mindkét robottal, nagyjából tíz másodperc.

```text
Ödön: kapkodó 84%, figyelmes 92%
Lujza néni: kapkodó 58%, figyelmes 84%
Bruno, a postás: kapkodó 70%, figyelmes 74%
A nagyságos asszony: kapkodó 64%, figyelmes 82%
Valaki az ágy alól: kapkodó 69%, figyelmes 84%
Dr. Polip: kapkodó 66%, figyelmes 70%
Százlábú Szilárd: kapkodó 54%, figyelmes 73%
Egy goblin: kapkodó 63%, figyelmes 78%
```

Nálad is pontosan ezek a számok jönnek ki, mert a mag be van írva: `new Random(1)`. Ha átírsz egy percet az `orders.json` fájlban, csak az az egy sor változik, és nem kell azon tűnődni, hogy a véletlen miatt-e.

Mit olvasok ki belőle?

- **Ödön könnyű.** Az első rendelésnél még a húzást tanulod.
- **A figyelmes mindig jobb.** Ha a két szám egyforma lenne, mindegy volna, mit csinálsz, és akkor minek játszani?
- **Senki sem reménytelen.** A kapkodó is megnyeri legalább minden második mosást, és aki veszít, az újra próbálhatja.

A perceket így kaptam: addig igazítottam őket, amíg a figyelmes hetven és kilencven százalék közé nem ért. Az eleje legyen könnyű, ezért áll Ödön és Lujza néni a felső határon. Te okosabb vagy a robotnál, hiszen ő a buborékokat nem gyűjti, és a láncreakciókat sem látja előre.

> **Az első változat egy percnél is tovább futott.** A `FindMoves` minden próbacsere után az egész dobot átnézte, a `FindLines` segítségével. Játék közben ezt észre sem venni, mert ott egyetlen egyszer fut le. A mérésben viszont százezerszer. Ezért lett az `IsInLine`, amely csak a megmozdult zokni sorát és oszlopát nézi. Először legyen jó, és csak azután gyors, ha kiderül, hogy lassú.

## 11.10. Hang és hab

### Hangok

A `game.tscn` scene-ben a `Game` alá hat `AudioStreamPlayer`:

| Node | Hang | Volume dB | Mikor szól? |
|---|---|---|---|
| `SwapSound` | `swap.wav` | `-8` | az `OnDrumDragged` metódusban, a csere előtt |
| `PopSound` | `pop.wav` | `-5` | a `Wash` ciklusában |
| `SpinSound` | `spin.wav` | `-6` | a `Spin` metódusban |
| `DoneSound` | `done.wav` | `-4` | az `EndTurn` metódusban, ha tele a kosár |
| `LateSound` | `late.wav` | `-8` | az `EndTurn` metódusban, ha lejárt az idő |
| `BurpSound` | `burp.wav` | `-4` | az `OnCounterNextPressed` metódusban, záráskor |

A mezőket és a `GetNode` sorokat már ismered. A `Play` hívások helye a táblázatban van, egyedül a `PopSound` kér többet.

### A lánc hangja

A láncreakció harmadik tagja izgalmasabb, mint az első. Szóljon is úgy. A `Machine` alá, a `Glass` után egy `Label`, a neve `ChainLabel`, egyedi névvel:

| Tulajdonság | Érték |
|---|---|
| **Text** | `2×` |
| **Position**, **Size** | `200`, `258` és `240`, `160` |
| Mindkét **Alignment** | **Center** |
| **Font Size**, **Font Color** | `120`, `ffd84a` |
| **Font Outline Color**, **Outline Size** | `cf5442`, `24` |
| **Layout > Transform > Pivot Offset Ratio** | `0.5` és `0.5` |
| **Mouse > Filter** | **Ignore** |
| **Visibility > Modulate** | az átlátszósága (**A**) `0` |

A `Game` osztályban a hangok mezői mellé `private Label _chainLabel;`, a `_Ready` metódusba `_chainLabel = GetNode<Label>("%ChainLabel");`. A mosás végleges alakja:

```csharp
/// <summary>Kiveszi a kész sorokat, és újra megnézi, mert a leeső zoknikból is lehet sor.</summary>
private async Task Wash()
{
    int chain = 0;

    while (_board.FindLines() is { Count: > 0 } lines)
    {
        chain++;
        List<Sock> removed = _board.Remove(lines);
        _washedCount += removed.Count;
        _basket.Add(removed);
        ShowProgress();
        ShowChain(chain);

        _popSound.PitchScale = 1 + 0.15f * (chain - 1);
        _popSound.Play();

        await _drum.RemoveSocks(removed);
        _board.Fall();
        await _drum.MoveSocks();
    }

    if (_board.FindMoves().Count == 0)
    {
        await Spin();
    }
}

private void ShowChain(int chain)
{
    if (chain < 2)
    {
        return;
    }

    _chainLabel.Text = $"{chain}×";

    Tween tween = _chainLabel.CreateTween();
    tween.TweenProperty(_chainLabel, "modulate:a", 1.0, 0.05);
    tween.TweenProperty(_chainLabel, "scale", Vector2.One, 0.25)
        .From(Vector2.One * 0.4f)
        .SetTrans(Tween.TransitionType.Back)
        .SetEase(Tween.EaseType.Out);
    tween.TweenProperty(_chainLabel, "modulate:a", 0.0, 0.4);
}
```

A `PitchScale` minden láncszemnél magasabb. Egyetlen hangfájlból így lesz emelkedő dallam, és a játékos ettől érzi, hogy valami nagyszerű történik, pedig ő csak egy zoknit húzott arrébb.

### Hab

1. Új scene, a gyökere `CPUParticles2D`, a neve `Foam`. Mentsd el: `foam.tscn`.

| Tulajdonság | Érték |
|---|---|
| **Emitting** | kikapcsolva |
| **Amount** | `5` |
| **Texture** | `foam.svg` |
| **Time > Lifetime** | `0.7` |
| **Time > One Shot** | bekapcsolva |
| **Time > Explosiveness** | `0.9` |
| **Emission Shape > Shape**, **Sphere Radius** | **Sphere**, `16` |
| **Direction > Direction**, **Spread** | `0` és `-1`, `60` |
| **Gravity > Gravity** | `0` és `-120` |
| **Initial Velocity > Velocity Min**, **Max** | `30` és `90` |
| **Scale > Scale Amount Min**, **Max** | `0.25` és `0.8` |

2. A scriptje (`Foam.cs`):

```csharp
using Godot;

/// <summary>Néhány buborék a kimosott zokni helyén. Ha mind elpukkant, magától eltűnik.</summary>
public partial class Foam : CpuParticles2D
{
    public override void _Ready()
    {
        Finished += QueueFree;
        Emitting = true;
    }
}
```

3. A `Drum` új mezője, és a `RemoveSocks` végleges alakja:

```csharp
[Export] private PackedScene _foamScene;
```

```csharp
public async Task RemoveSocks(List<Sock> socks)
{
    foreach (Sock sock in socks)
    {
        _views.Remove(sock, out SockView view);
        view.Shrink();

        Foam foam = _foamScene.Instantiate<Foam>();
        foam.Position = view.Position;
        AddChild(foam);
    }

    await ToSignal(GetTree().CreateTimer(0.26), SceneTreeTimer.SignalName.Timeout);
}
```

4. Fordíts, és a `drum.tscn` scene-ben húzd a `foam.tscn` fájlt a **Foam Scene** mezőbe.

A gravitáció negatív, ezért a buborékok felfelé szállnak. A `Finished` jelzés akkor szól, amikor az utolsó is elpukkant.

![Műszak vége](img/closing.png)

Nyolc rendelés, egy műszak. Egy zokni hiányzik. Mindig hiányzik egy.

## Próbáld ki

1. Írd át a `BoardSize` értékét `6` és `9`-re. Mi romlik el, és mi alkalmazkodik magától?
2. A dobban eggyel kevesebb vagy eggyel több minta legyen. Mit gondolsz, melyik a könnyebb? Tippelj, aztán kérdezd meg a `Balance` scene-t.
3. Ötös sorért járjon több: a buborékja vigye el az egész sort *és* az egész oszlopot. Mit kell tudnia ehhez a `Sock` osztálynak?
4. Írj harmadik robotot, a **buborékvadászt**, aki a négyes sorokat keresi. Jobb lesz, mint a figyelmes?
5. A centrifuga ára három perc. Mennyi lenne, ha a játékos még éppen megnyomná? Honnan tudhatnád meg?
6. Vegyél fel egy kilencedik megrendelőt az `orders.json` fájlba. Kód nem kell hozzá, legfeljebb két rajz. A cédulára három sor fér, ennél többfélét ne kérjen.

## Ellenőrizd

- ☐ Ha a cseréből nem lesz sor, a két zokni visszamegy, és az óra nem lép.
- ☐ A dobban az elején sosincs kész sor.
- ☐ Ferde húzásnál is csak vízszintes vagy függőleges csere van.
- ☐ Amíg mozognak a zoknik, nem lehet újat húzni.
- ☐ Négyes sornál marad egy buborékos zokni.
- ☐ Két egymás melletti buborék egymást is kipukkasztja.
- ☐ Hat másodperc tétlenség után két zokni integet.
- ☐ Ha a kosár az utolsó percben telik meg, a megrendelő boldog.
- ☐ Ugyanazzal a maggal ugyanaz a mosás jön.
- ☐ El tudod mondani, miért nem kellett külön kód a dob megtöltésére.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| A zoknik látszanak, de nem lehet húzni őket. | A `Glass` megfogja a kattintást. | **Mouse > Filter: Ignore**. |
| Az első húzás működik, a többi nem. | Az `_isBusy` igaz maradt. | Minden út végén kell az `EndTurn();`. |
| A zoknik a gép tetején át esnek be. | A `Drum` nem vágja le, ami kilóg. | **Layout > Clip Contents** a `drum.tscn` gyökerén. |
| Egyetlen zokni sincs a dobban, és `NullReferenceException` jön az `AddView` metódusból. | Üres a **Sock Scene**. | Húzd bele a `sock.tscn` fájlt, a `drum.tscn` scene-ben. |
| A program lefagy indításkor. | A `Shuffle` nem talál jó keverést, mert túl kevés a minta. | A `drum` listában legyen legalább négy. |
| `NullReferenceException` az `AreSame` metódusban. | Mosás közben jött egy másik csere, és a dobban éppen lyuk volt. | Az `_isBusy = true;` az első `await` elé kell. |
| `JsonException: The JSON property … could not be mapped…` | Elgépelt név az `orders.json` fájlban. | A név az `Order` egyik adata legyen, kisbetűvel kezdve. |
| A cédulán olyan sor van, ami sosem fogy. | A kért minta nincs a rendelés dobjában. | A `wanted` minden mintája legyen benne a `drum` listában is. |
| A tipp egyszer jön, aztán soha többé. | Az `OnHintTimerTimeout` nem indítja újra az órát. | `_hintTimer.Start();` a végén. |

## Ha tovább építenéd

- **Makacs folt:** egy helyen a zokni alatt folt van, és csak az tünteti el, ha fölötte mosódik ki egy sor. Hol tárolnád?
- **Színes mosás:** ha pirosat és fehéret mosol együtt, a fehérből rózsaszín lesz.
- **Végtelen műszak:** a rendeléseket is a gép találja ki, egyre kevesebb perccel, amíg bírod.
- **Rekordok:** mentsd el, melyik rendeléshez hány perc maradt.
- **Bemutató:** készíts főmenüt, és a háttérben mosson a figyelmes robot, amíg a játékos el nem kezdi.

**És a valódi mosógép?** Néha tényleg eszik zoknit. Az elöltöltős gépek ajtajánál van egy gumitömítés, és a kisebb holmi beszorulhat közé és a dob közé, vagy még beljebb csúszik. A gyártók használati útmutatója is szól róla. Ha legközelebb hiányzik egy, nézz be a gumi alá. Előbb kopogj.

## Merre tovább?

- [Using InputEvent](https://docs.godotengine.org/en/4.8/tutorials/inputs/inputevent.html): mi történik egy kattintással, mielőtt hozzád ér
- [Tween](https://docs.godotengine.org/en/4.8/classes/class_tween.html): az összes átmenet, amellyel egy zokni eshet, pattanhat, integethet
- [Random number generation](https://docs.godotengine.org/en/4.8/tutorials/math/random_number_generation.html): a mag, és hogyan legyen igazságos a véletlen
- A következő fejezet: **12. Tower defense**. Valaki jön az úton, és te előbb értél oda.
