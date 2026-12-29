# 7. Aknakereső: Pszt, alszanak!

Ősz van, a kertet vastagon ellepte az avar. El kellene gereblyézni. Csakhogy néhány kupac alatt sün alszik, és nem szeretik, ha felébresztik őket.

![A kert](img/game.png)

Az aknakereső szabályai ezek, csak robbanás nincs benne. A Windowsos változat 1990-ben jelent meg, és azóta sok unalmas délutánt megmentett. A képernyőn alig történik valami, minden fejben dől el. Ezért ebben a fejezetben a szabályok lesznek a főszereplők. Olyan osztályba kerülnek, amelyik nem is tud a Godotról. És lesz egy metódus, amelyik saját magát hívja: egyetlen kattintás, és a fél kert avarja elrepül.

**C#-elemek, amelyek előkerülnek:**

- [kétdimenziós tömb](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/arrays)
- [`record`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record) és [primary constructor (elsődleges konstruktor)](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/instance-constructors#primary-constructors)
- [`enum`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum)
- [`Dictionary`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/collections)
- [LINQ: `Where`, `Except`, `Take`, `All`, `Count`](https://learn.microsoft.com/dotnet/csharp/linq/get-started/introduction-to-linq-queries)
- [mintaillesztés: `is not`, `or`, `{ Pressed: true }`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [lambda kifejezések](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **recursion** (rekurzió) | Amikor egy metódus saját magát hívja meg. |
| **call stack** (hívási verem) | Itt jegyzi meg a program, melyik hívásból hová kell visszatérnie. |
| **`GridContainer`** | Konténer, amely sorokba és oszlopokba rendezi a gyerekeit. |
| **`_GuiInput`** | Metódus, amelyet a Godot akkor hív, ha egy `Control` fölött történik valami az egérrel. |
| **Mouse Filter** | Megmondja, hogy egy `Control` megfogja-e a kattintást, vagy átengedi. |
| **unit test** (egységteszt) | Kis program, amely a kód egy darabját próbálja ki, játék nélkül. |

## 7.1. A terv

- Bal gombbal gereblyézel, jobb gombbal táblát szúrsz le: „itt alszik valaki”.
- A szám azt mondja meg, hány szomszédos kupac alatt van sün.
- Ha nincs a közelben egy sem, a szomszédos kupacok maguktól elrepülnek.
- Az első kattintás soha nem ébreszt fel senkit.
- Nyertél, ha már csak a sünök fölött van avar.
- Három kert van: virágágyás, hátsó kert, park.

![Ki mit tud?](img/roles.svg)

A `Garden` a szabályokat ismeri. Nem node, nincs képe, nem ismeri a Godotot sem. A `Tile` csak mutat, és szól, ha rákattintottak. A kettő közt a `Game` tolmácsol.

**Miért jó ez a szétválasztás?** A kinézetet lecserélheted aknákra vagy tengeri csillagokra, a szabályokhoz nem kell nyúlni. A szabályokat pedig ki lehet próbálni ablak nélkül is, a 7.10. pontban meg is tesszük.

## 7.2. Új projekt és beállítások

1. **Project Name:** `SleepingHedgehogs`, **Renderer:** **Compatibility**.
2. A [mintaprojektből](sleeping-hedgehogs) másold át az `images`, a `fonts` és a `sounds` mappát, meg a [`garden_theme.tres`](sleeping-hedgehogs/garden_theme.tres) fájlt.
3. **Project Settings > Display > Window**: a **Stretch > Mode** legyen **canvas_items**, a **Stretch > Aspect** **expand**.
4. **Project Settings > GUI > Theme**: a **Custom** mezőbe húzd be a `garden_theme.tres` fájlt. Alul megjelenik a **Save & Restart** gomb, kattints rá: a szerkesztő csak újraindítás után mér az új betűvel.

A Ködhágóban a gyökér node kapta a témát. Itt az egész projekt: minden felirat és gomb ilyen lesz, akkor is, ha kódból születik. Ha kíváncsi vagy, mi van benne, kattints rá duplán.

5. Új scene, a gyökere **User Interface**, a neve `Game`. Mentsd el: `game.tscn`.
6. Alá egy `TextureRect`, a neve `Background`, a **Texture** a `garden.svg`. Az **Expand Mode** **Ignore Size**, a **Stretch Mode** **Keep Aspect Covered**, az anchor menüben **Full Rect**.

## 7.3. A szabályok

### Egy kupac

Új C#-fájl a projektben, [`Cell.cs`](sleeping-hedgehogs/Cell.cs). A Godotban: **FileSystem** ablak, jobb gomb, **Create New > Script…**, vagy a Visual Studióban **Add > Class…**. Ez sima osztály, nem node, ezért nincs `partial`, és nincs őse:

```csharp
/// <summary>Egy kupac avar, és ami alatta van.</summary>
public class Cell(int column, int row)
{
    public int Column { get; } = column;
    public int Row { get; } = row;
    public bool HasHedgehog { get; set; }
    public bool IsRaked { get; set; }

    /// <summary>Hány sün alszik a szomszédos kupacokban.</summary>
    public int HedgehogsAround { get; set; }
}
```

És egy [`GardenSize.cs`](sleeping-hedgehogs/GardenSize.cs), ennyi az egész:

```csharp
/// <summary>Mekkora kertben játszunk.</summary>
public record GardenSize(string Name, int Columns, int Rows, int Hedgehogs);
```

### A kert

A [`Garden.cs`](sleeping-hedgehogs/Garden.cs) egyelőre csak kupacokat rak le:

```csharp
using System.Collections.Generic;

/// <summary>A kert szabályai. Nem tud a Godotról, ezért játék nélkül is ki lehet próbálni.</summary>
public class Garden
{
    private readonly Cell[,] _cells;
    private readonly int _columns;
    private readonly int _rows;

    /// <summary>Minden kupac, soronként balról jobbra.</summary>
    public List<Cell> Cells { get; } = [];

    public Garden(GardenSize size)
    {
        _columns = size.Columns;
        _rows = size.Rows;
        _cells = new Cell[_columns, _rows];

        for (int row = 0; row < _rows; row++)
        {
            for (int column = 0; column < _columns; column++)
            {
                Cell cell = new(column, row);
                _cells[column, row] = cell;
                Cells.Add(cell);
            }
        }
    }
}
```

Ugyanaz a kupac két helyen is szerepel. A `_cells` kétdimenziós tömbben a helye szerint lehet megtalálni: `_cells[3, 2]` a 3-as oszlop és a 2-es sor. A `Cells` listán pedig könnyű végigmenni. Nem két példány van belőle, csak két út vezet hozzá.

### Szomszédok

![Mit jelent a szám?](img/neighbours.svg)

A `Garden.cs` elejére ez a három `using` kerül, az osztály végére pedig egy metódus, amely összeszedi egy kupac szomszédait:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
```

```csharp
private List<Cell> GetNeighbours(Cell cell)
{
    List<Cell> neighbours = [];

    for (int row = Math.Max(cell.Row - 1, 0); row <= Math.Min(cell.Row + 1, _rows - 1); row++)
    {
        for (int column = Math.Max(cell.Column - 1, 0); column <= Math.Min(cell.Column + 1, _columns - 1); column++)
        {
            if (_cells[column, row] != cell)
            {
                neighbours.Add(_cells[column, row]);
            }
        }
    }

    return neighbours;
}
```

A szomszédok az eggyel kisebbtől az eggyel nagyobb sorig és oszlopig tartanak. A `Math.Max` és a `Math.Min` vágja le azt, ami már kilógna: a 0. sor fölött nincs mit nézni. Az `if` magát a mezőt hagyja ki.

> **`Math` vagy `Mathf`?** A `Mathf` a Godoté, a `Math` a .NET-é. Ez az osztály nem ismeri a Godotot, ezért itt a `Math` kell.

### Hová bújnak a sünök?

Az osztály fölé az állapotok, bele egy új mező és két tulajdonság:

```csharp
public enum GardenState { Untouched, Raking, Tidy, WokenUp }
```

```csharp
private readonly int _hedgehogs;
```

```csharp
public GardenState State { get; private set; } = GardenState.Untouched;

public bool IsOver => State is GardenState.Tidy or GardenState.WokenUp;
```

A konstruktorba, a `_rows` alá:

```csharp
_hedgehogs = size.Hedgehogs;
```

És a metódus, amelyik elbújtatja őket:

```csharp
private void HideHedgehogs(Cell firstCell)
{
    Cell[] places = [.. Cells.Except(GetNeighbours(firstCell)).Where(cell => cell != firstCell)];
    Random.Shared.Shuffle(places);

    foreach (Cell cell in places.Take(_hedgehogs))
    {
        cell.HasHedgehog = true;
    }

    foreach (Cell cell in Cells)
    {
        cell.HedgehogsAround = GetNeighbours(cell).Count(neighbour => neighbour.HasHedgehog);
    }
}
```

- **A sünök csak az első kattintás után bújnak el.** Így a kattintás helyét és a szomszédait ki lehet hagyni, és az első gereblyézés mindig nagy területet nyit meg. Fordítva is lehetne, csak akkor néha az első kattintással vége lenne.
- **A `Shuffle`** megkeveri a tömböt, mint egy pakli kártyát. A `Take` leveszi a tetejéről, amennyi kell. Ugyanaz a hely így nem jöhet ki kétszer. Ha véletlen számokat dobálnánk, azt külön figyelni kellene.
- **A számokat előre kiszámoljuk.** A sünök úgysem mozdulnak.

### A gereblye

```csharp
/// <summary>Elgereblyézi a kupacot, és visszaadja az összes mezőt, amely előkerült.</summary>
public List<Cell> Rake(Cell cell)
{
    List<Cell> raked = [];

    if (IsOver)
    {
        return raked;
    }

    if (State == GardenState.Untouched)
    {
        HideHedgehogs(cell);
        State = GardenState.Raking;
    }

    if (cell.HasHedgehog)
    {
        State = GardenState.WokenUp;
        return raked;
    }

    Clear(cell, raked);

    if (Cells.All(other => other.IsRaked || other.HasHedgehog))
    {
        State = GardenState.Tidy;
    }

    return raked;
}
```

A sünök csak az első gereblyézéskor bújnak el, ezért nem lehet rögtön rájuk lépni. A `Clear` a kupac eltakarítása:

```csharp
private void Clear(Cell cell, List<Cell> raked)
{
    if (cell.IsRaked)
    {
        return;
    }

    cell.IsRaked = true;
    raked.Add(cell);
}
```

A `Rake` listát ad vissza: ezek a mezők kerültek elő. Most legfeljebb egy ilyen van, a 7.6. pontban több is lesz. A szabályok készen vannak, és még egyetlen képpont sem volt sehol.

## 7.4. Egy mező a képernyőn

1. Új scene, a gyökere **User Interface**, a neve `Tile`. Mentsd el: `tile.tscn`. A **Layout > Custom Minimum Size** `48` és `48`.
2. Alá sorban öt node:

| Node | Név | Beállítás |
|---|---|---|
| `TextureRect` | `Grass` | **Texture:** `grass.svg` |
| `Label` | `NumberLabel` | **Full Rect**, középre igazítva mindkét irányban, **Font Size** `28` |
| `TextureRect` | `Leaves` | **Texture:** `leaves-1.svg`, **Position** `-4` és `-4` |
| `TextureRect` | `Hedgehog` | **Texture:** `hedgehog-asleep.svg`, elrejtve |
| `TextureRect` | `Sign` | **Texture:** `sign.svg`, elrejtve |

3. A négy `TextureRect` mindegyikén a **Mouse > Filter** legyen **Ignore**.
4. A `Leaves`, a `Hedgehog` és a `Sign` **Pivot Offset Ratio** értéke `0.5` és `0.5`: a közepük körül fordulnak és nőnek.

![A tile.tscn](img/tile.png)

A kattintást mindig a legfelső `Control` kapja meg. Az avar képe viszont négy képponttal túllóg a mezőn, bele a szomszédba. A 3. lépés nélkül a mezők szélén néha a szomszéd kupacot gereblyéznéd el. Az **Ignore** azt jelenti: az egér vegye úgy, hogy ott sincs. Így csak a `Tile` 48 × 48-as négyzete számít. A `Label` alapból ilyen.

A `Tile` scriptje ([`Tile.cs`](sleeping-hedgehogs/Tile.cs)), egyelőre a mezőkkel és a `_Ready` metódussal:

```csharp
using Godot;

/// <summary>Egy mező a képernyőn: fű, szám, avar, tábla, sün. A szabályokról nem tud, csak mutatja, amit mondanak neki.</summary>
public partial class Tile : Control
{
    [Signal] public delegate void RakedEventHandler();

    // Az 1-es, a 2-es és a többi szám színe, egészen nyolcig.
    private static readonly Color[] NumberColors =
    [
        new("295999"), new("1f6129"), new("ad291f"), new("522980"),
        new("80330d"), new("0d666b"), new("1f1f1f"), new("666666")
    ];

    [Export] private Texture2D[] _leafPiles = [];

    private Label _numberLabel;
    private TextureRect _leaves;

    public override void _Ready()
    {
        _numberLabel = GetNode<Label>("NumberLabel");
        _leaves = GetNode<TextureRect>("Leaves");

        _leaves.Texture = _leafPiles[GD.RandRange(0, _leafPiles.Length - 1)];
        _leaves.RotationDegrees = GD.RandRange(0, 3) * 90;

        MouseEntered += () => _leaves.SelfModulate = Colors.White * 1.2f;
        MouseExited += () => _leaves.SelfModulate = Colors.White;
    }
}
```

- **A `MouseEntered` és a `MouseExited`** jelzésre világosodik ki az avar. Az `1.2`-szeres fehér minden színt egy kicsit felerősít.
- **A negyed fordulatok** miatt három rajzból tizenkettő lesz.

A kattintás:

```csharp
public override void _GuiInput(InputEvent @event)
{
    if (@event is not InputEventMouseButton { Pressed: true } click)
    {
        return;
    }

    if (click.ButtonIndex == MouseButton.Left)
    {
        EmitSignal(SignalName.Raked);
    }
}
```

- **A `_GuiInput`** csak az ezen a mezőn történt eseményeket kapja meg. Az `_UnhandledInput` mindenről tud, ott nekünk kellene kiszámolni, melyik mező fölött jár az egér.
- **Az `is not … { Pressed: true } click`** egyszerre három dolgot intéz: egérgomb volt-e, lenyomták-e, és ha igen, `click` néven használható. Az egér mozgása és a gomb felengedése itt kiesik.

Végül az, amit a mezőnek kívülről mondanak majd:

```csharp
/// <summary>Az avar eltűnik, és előkerül a szám.</summary>
public void Clear(int hedgehogsAround)
{
    if (hedgehogsAround > 0)
    {
        _numberLabel.Text = hedgehogsAround.ToString();
        _numberLabel.AddThemeColorOverride("font_color", NumberColors[hedgehogsAround - 1]);
    }

    _leaves.Hide();
}
```

Fordíts, és a **Leaf Piles** tömbbe tedd be a három `leaves` képet.

## 7.5. A kert összerakása

1. A `game.tscn` scene-ben a `Background` alá (testvérnek) egy `CenterContainer`, **Full Rect**, de fent `72` képpontnyi hely kell a fejlécnek. Az Inspectorban a **Layout > Anchors Preset** legyen **Custom**. Ettől megjelenik alatta az **Anchor Offsets** rész, és abban a **Top** legyen `72`.
2. A `CenterContainer` alá egy `GridContainer`, a neve `TileGrid`, egyedi névvel. A **Theme Overrides > Constants** alatt a **H Separation** és a **V Separation** `0`.
3. Script a `Game` node-ra ([`Game.cs`](sleeping-hedgehogs/Game.cs)):

```csharp
using System.Collections.Generic;
using Godot;

/// <summary>Összeköti a kert szabályait a képernyővel.</summary>
public partial class Game : Control
{
    [Export] private PackedScene _tileScene;

    private readonly Dictionary<Cell, Tile> _tiles = [];

    private GridContainer _tileGrid;
    private Garden _garden;

    public override void _Ready()
    {
        _tileGrid = GetNode<GridContainer>("%TileGrid");
        CreateTiles(new GardenSize("Virágágyás", 9, 9, 10));
    }

    private void CreateTiles(GardenSize size)
    {
        _garden = new Garden(size);
        _tileGrid.Columns = size.Columns;

        foreach (Cell cell in _garden.Cells)
        {
            Tile tile = _tileScene.Instantiate<Tile>();
            tile.Raked += () => OnTileRaked(cell);
            _tileGrid.AddChild(tile);
            _tiles[cell] = tile;
        }
    }
}
```

4. Fordíts, és húzd a `tile.tscn` fájlt a **Tile Scene** mezőre.

> **Mit jelent az Anchor Offsets?** Az anchor azt mondja meg, az ablak melyik széléhez igazodik a node, az offset pedig azt, hogy hány képponttal arrébb. A **Left** és a **Right** jobbra, a **Top** és a **Bottom** lefelé számol, tehát a jobb és az alsó szélnél a negatív szám visz befelé.

A `GridContainer` csak annyit tud, hány oszlop van. Balról jobbra pakol, és ha betelt a sor, újat kezd. A `Cells` lista pont ebben a sorrendben készült.

Még egy metódus kell, amely a kattintásra válaszol:

```csharp
private void OnTileRaked(Cell cell)
{
    foreach (Cell other in _garden.Rake(cell))
    {
        _tiles[other].Clear(other.HedgehogsAround);
    }
}
```

A `_tiles` szótárban a kupachoz tartozik a mező a képernyőn. A `Garden` kupacokat ad vissza, a szótár megmondja, melyik képet kell hozzá frissíteni.

> **Honnan tudja a mező, melyik kupac az övé?** Nem tudja. A `() => OnTileRaked(cell)` lambda jegyzi meg. A ciklus minden körében új `cell` van, és minden lambda a sajátját viszi magával.

Futtasd, és gereblyézz! Minden kattintásra egy kupac tűnik el. Ha sünre kattintasz, látszólag semmi sem történik, de a kert már nem válaszol többé: a `State` értéke `WokenUp`.

## 7.6. Rekurzió: ha itt senki sincs, a szomszédban sem kell óvatoskodni

Ha egy mezőn nincs szám, akkor a nyolc szomszédja közül egyikben sem alszik sün. Azokat nyugodtan el lehet gereblyézni. És ha azok között is van szám nélküli, annak a szomszédait is. Meg azokét is. Meddig?

Ciklussal ezt nehéz leírni, mert előre nem tudjuk, merre és meddig megy. Szóban viszont egyszerű: *gereblyézd el ezt a mezőt, és ha nincs rajta szám, tedd ugyanezt minden szomszédjával.* Az „ugyanezt” a kulcsszó. A metódus saját magát hívja:

```csharp
private void Clear(Cell cell, List<Cell> raked)
{
    if (cell.IsRaked)
    {
        return;
    }

    cell.IsRaked = true;
    raked.Add(cell);

    if (cell.HedgehogsAround > 0)
    {
        return;
    }

    foreach (Cell neighbour in GetNeighbours(cell))
    {
        Clear(neighbour, raked);
    }
}
```

Ennyi. Ezt hívják **rekurziónak**.

![A Clear metódus](img/clear-flow.svg)

Az ábra már a táblát is kérdezi. Azt a 7.7. pontban szúrjuk le.

Minden rekurzióhoz két dolog kell:

- **Megállás.** Itt kettő is van: a már tiszta mező, és a számozott mező.
- **Haladás.** Minden hívás közelebb visz a végéhez. Itt minden körben eggyel kevesebb az avaros mező.

![Egy kattintás, 28 mező](img/recursion.svg)

Nézd meg a sorrendet! A metódus nem körökben terjed, hanem elindul az első szomszéd felé, onnan az első szomszédjáé felé, és megy, amíg tud. Ha elakad, visszalép egyet, és ott folytatja, ahol abbahagyta. A visszautat a **call stack** (hívási verem) jegyzi meg: ez egy lista, amelyre minden híváskor rákerül egy sor, visszatéréskor pedig lekerül róla.

> **Próbáld ki, mi lesz megállás nélkül!** Vedd ki a `Clear` elejéről a `return` ágat, és kattints. A játék ablaka egyszerűen eltűnik. Ha konzolból indítottad, ott marad az utolsó üzenete: `Stack overflow.`, alatta pedig a hívások listája, `at Garden.Clear(…)`, ugyanaz a sor újra meg újra. Ez maga a megtelt verem: két szomszédos mező örökké egymást hívta. Innen kapta a nevét a programozók leghíresebb kérdezz-felelek oldala is.

### Hadd vigye a szél

Most egyszerre tűnik el minden. Szebb, ha a szél a kattintástól kifelé söpör végig. A `Tile.cs` metódusa kap egy késleltetést, és a `Hide` helyére animáció kerül:

```csharp
/// <summary>Az avar elszáll, és előkerül a szám.</summary>
public void Clear(int hedgehogsAround, double delay)
{
    if (hedgehogsAround > 0)
    {
        _numberLabel.Text = hedgehogsAround.ToString();
        _numberLabel.AddThemeColorOverride("font_color", NumberColors[hedgehogsAround - 1]);
    }

    Vector2 wind = new(GD.RandRange(-30, 30), -60);

    Tween tween = CreateTween().SetParallel();
    tween.TweenProperty(_leaves, "position", _leaves.Position + wind, 0.4).SetDelay(delay);
    tween.TweenProperty(_leaves, "rotation", _leaves.Rotation + 1.5f, 0.4).SetDelay(delay);
    tween.TweenProperty(_leaves, "modulate:a", 0f, 0.4).SetDelay(delay);
}
```

A `SetDelay` ennyi másodpercig vár, mielőtt elindul. A `Game.cs` a távolságból számolja ki:

```csharp
private void OnTileRaked(Cell cell)
{
    foreach (Cell other in _garden.Rake(cell))
    {
        _tiles[other].Clear(other.HedgehogsAround, GetDelay(cell, other));
    }
}

/// <summary>Minél messzebb van a két kupac, annál később ér oda a szél.</summary>
private static double GetDelay(Cell from, Cell to)
{
    return new Vector2(to.Column - from.Column, to.Row - from.Row).Length() * 0.04;
}
```

A rekurzió összevissza sorrendje így nem látszik. A lista csak azt mondja meg, *mely* mezők kerültek elő, a *mikor* a távolságból jön.

Futtasd, és kattints a kert közepére. Megérte?

## 7.7. Tábla

A `Cell.cs` új tulajdonsága:

```csharp
public bool HasSign { get; set; }
```

A `Garden.cs`-ben a táblás kupachoz a gereblye nem nyúl. A `Rake` és a `Clear` első feltétele bővül:

```csharp
if (IsOver || cell.HasSign)
```

```csharp
if (cell.IsRaked || cell.HasSign)
```

És jön egy új metódus:

```csharp
/// <summary>Kiteszi vagy elveszi a táblát. Igazat ad, ha ez sikerült.</summary>
public bool ToggleSign(Cell cell)
{
    if (IsOver || cell.IsRaked)
    {
        return false;
    }

    cell.HasSign = !cell.HasSign;
    return true;
}
```

A `Tile.cs` új signalja és mezője:

```csharp
[Signal] public delegate void SignToggledEventHandler();
```

```csharp
private TextureRect _sign;
```

A `_Ready` elejére egy sor, a `_GuiInput` kap egy új ágat, és jön egy metódus:

```csharp
_sign = GetNode<TextureRect>("Sign");
```

```csharp
public override void _GuiInput(InputEvent @event)
{
    if (@event is not InputEventMouseButton { Pressed: true } click)
    {
        return;
    }

    if (click.ButtonIndex == MouseButton.Left)
    {
        EmitSignal(SignalName.Raked);
    }
    else if (click.ButtonIndex == MouseButton.Right)
    {
        EmitSignal(SignalName.SignToggled);
    }
}

public void ShowSign(bool isVisible)
{
    _sign.Visible = isVisible;
}
```

Végül a `Game.cs` is feliratkozik:

```csharp
private void CreateTiles(GardenSize size)
{
    _garden = new Garden(size);
    _tileGrid.Columns = size.Columns;

    foreach (Cell cell in _garden.Cells)
    {
        Tile tile = _tileScene.Instantiate<Tile>();
        tile.Raked += () => OnTileRaked(cell);
        tile.SignToggled += () => OnTileSignToggled(cell);
        _tileGrid.AddChild(tile);
        _tiles[cell] = tile;
    }
}

private void OnTileSignToggled(Cell cell)
{
    if (_garden.ToggleSign(cell))
    {
        _tiles[cell].ShowSign(cell.HasSign);
    }
}
```

A `ToggleSign` igazat ad, ha tényleg történt valami. A tiszta fűbe és a játék vége után nem lehet táblát szúrni, és ezt a szabályt nem a `Game` dönti el, csak megkérdezi.

## 7.8. Vége: rend van, vagy felébredtek

### A sün előbújik

A `Tile.cs` új beállításai, mezője, egy sor a `_Ready` elejére, és egy metódus:

```csharp
[Export] private Texture2D _asleep;
[Export] private Texture2D _awake;
```

```csharp
private TextureRect _hedgehog;
```

```csharp
_hedgehog = GetNode<TextureRect>("Hedgehog");
```

```csharp
/// <summary>Előbújik a sün: a játék végén alszik tovább, vagy mérgesen néz.</summary>
public void ShowHedgehog(bool isAwake, double delay)
{
    _hedgehog.Texture = isAwake ? _awake : _asleep;
    _hedgehog.Scale = Vector2.Zero;
    _hedgehog.Show();

    Tween tween = CreateTween();
    tween.TweenInterval(delay);
    tween.TweenCallback(Callable.From(_sign.Hide));
    tween.TweenProperty(_hedgehog, "scale", Vector2.One, 0.3)
        .SetTrans(Tween.TransitionType.Back)
        .SetEase(Tween.EaseType.Out);
}
```

A `Tween` lépései egymás után jönnek: vár, eltünteti a táblát, aztán kipattan a sün. A **Back** görbe egy kicsit túllő a célon, és visszaáll. Pont, mint valaki, aki hirtelen kidugja a fejét.

Fordíts, és töltsd ki az **Asleep** és az **Awake** mezőt.

### Fejléc és üzenet

A `game.tscn` scene-ben, a `CenterContainer` után, a `Game` alá:

| Node | Név | Beállítás |
|---|---|---|
| `ColorRect` | `Night` | **Full Rect**, **Color** `141a4d`, átlátszósága (**A**) `140`; **Visibility > Modulate** átlátszósága `0`; **Mouse > Filter** **Ignore** |
| `HBoxContainer` | `Header` | anchor: **Top Wide**, majd **Anchors Preset** **Custom**, **Anchor Offsets > Top** `8`, **Bottom** `60`; **Alignment** **Center**, **Separation** `12` |
| `CenterContainer` | `MessageScreen` | **Full Rect** |

A `Header` alá:

- `TextureRect`: a **Texture** `hedgehog-asleep.svg`, a **Stretch Mode** **Keep Centered**
- `Label`, a neve `HedgehogLabel`, a **Text** `10`
- `Label`, a neve `TimeLabel`, a **Text** `0:00`, jobbra igazítva

Mindkét felirat **Custom Minimum Size** értéke `120` és `0`, a **Font Size** `30`, a **Font Outline Color** `33211a`, az **Outline Size** `8`.

A `MessageScreen` alá egy `PanelContainer`, a neve `MessagePanel`. A **Theme Overrides > Styles > Panel** legyen új **StyleBoxFlat**: **BG Color** `f5ebd1`, átlátszósága (**A**) `245`, **Border Width** mindenhol `4`, **Border > Color** `6b4a32`, **Corner Radius** mindenhol `14`, **Content Margins** bal és jobb oldalon `36`, fent `22`, lent `28`. Bele egy `VBoxContainer`, **Separation** `16`, abba pedig:

- `Label`, a neve `TitleLabel`, a **Text** `Pszt, alszanak!`, **Font Size** `44`, **Font Color** `6b3d1f`, középen
- `Label`, a neve `MessageLabel`, a **Text** két sor (itt alább), **Font Color** `402e21`, középen
- `HBoxContainer`, a neve `SizeButtons`, **Alignment** **Center**, **Separation** `14`

A `MessageLabel` szövege:

```text
Az avar alatt sünök alszanak. Gereblyézz el mindent, csak őket ne!
Bal gomb: gereblye. Jobb gomb: tábla. A szám a szomszédos sünöket számolja.
```

Egyedi nevet kap: `Night`, `HedgehogLabel`, `TimeLabel`, `MessageScreen`, `TitleLabel`, `MessageLabel`, `SizeButtons`.

![Az üzenet](img/message.png)

A képen már a 7.9. pont hangjai is ott vannak. A gombok viszont hiányoznak: azokat a kód rakja be.

> **Miért nem közvetlenül a `Game` alatt van az üzenet?** A `MessageScreen` középre teszi, és közben az egész képernyőt lefedi. A kattintást a legfelső `Control` kapja, ezért az üzenet mellett sem lehet gereblyézni, amíg nem választottál kertet.

### A kód

A `Garden.cs` egy új tulajdonsága a fejlécnek:

```csharp
/// <summary>Ennyi sünnek nincs még táblája, ha minden tábla jó helyen áll.</summary>
public int HedgehogsWithoutSign => _hedgehogs - Cells.Count(cell => cell.HasSign);
```

A `Game.cs` elejére egy új `using`, a mezők elé pedig a három kert:

```csharp
using System.Linq;
```

```csharp
private static readonly GardenSize[] Sizes =
[
    new("Virágágyás", 9, 9, 10),
    new("Hátsó kert", 14, 10, 22),
    new("Park", 20, 11, 40)
];
```

```csharp
[Export] private double _endTime = 2;
```

```csharp
private Label _hedgehogLabel;
private Label _timeLabel;
private Label _titleLabel;
private Label _messageLabel;
private CenterContainer _messageScreen;
private ColorRect _night;
private HBoxContainer _sizeButtons;

private double _time;
```

A `_Ready` a kertek listájából készíti a gombokat:

```csharp
public override void _Ready()
{
    _tileGrid = GetNode<GridContainer>("%TileGrid");
    _hedgehogLabel = GetNode<Label>("%HedgehogLabel");
    _timeLabel = GetNode<Label>("%TimeLabel");
    _titleLabel = GetNode<Label>("%TitleLabel");
    _messageLabel = GetNode<Label>("%MessageLabel");
    _messageScreen = GetNode<CenterContainer>("%MessageScreen");
    _night = GetNode<ColorRect>("%Night");
    _sizeButtons = GetNode<HBoxContainer>("%SizeButtons");

    foreach (GardenSize size in Sizes)
    {
        Button button = new() { Text = size.Name };
        button.Pressed += () => StartGarden(size);
        _sizeButtons.AddChild(button);
    }

    CreateTiles(Sizes[0]);
}
```

Az óra csak `Raking` állapotban jár. Az első kattintásig áll, a végén magától megáll.

```csharp
public override void _Process(double delta)
{
    if (_garden.State == GardenState.Raking)
    {
        _time += delta;
        _timeLabel.Text = $"{(int)_time / 60}:{(int)_time % 60:00}";
    }
}
```

**Új kert.** A `CreateTiles` először eltakarítja az előzőt, aztán újat épít. Az induláskor is ő rakja le az első kertet, hogy az üzenet mögött már látszódjon valami.

```csharp
private void StartGarden(GardenSize size)
{
    _messageScreen.Hide();
    _night.Modulate = Colors.Transparent;
    CreateTiles(size);
}

private void CreateTiles(GardenSize size)
{
    foreach (Tile tile in _tiles.Values)
    {
        tile.QueueFree();
    }

    _tiles.Clear();
    _garden = new Garden(size);
    _tileGrid.Columns = size.Columns;

    foreach (Cell cell in _garden.Cells)
    {
        Tile tile = _tileScene.Instantiate<Tile>();
        tile.Raked += () => OnTileRaked(cell);
        tile.SignToggled += () => OnTileSignToggled(cell);
        _tileGrid.AddChild(tile);
        _tiles[cell] = tile;
    }

    _time = 0;
    _timeLabel.Text = "0:00";
    ShowHedgehogCount();
}
```

**Kattintás.** Az `OnTileRaked` elején az `IsOver` azért kell, hogy a játék vége után ne induljon el újra a befejezés.

```csharp
private void OnTileRaked(Cell cell)
{
    if (_garden.IsOver)
    {
        return;
    }

    foreach (Cell other in _garden.Rake(cell))
    {
        _tiles[other].Clear(other.HedgehogsAround, GetDelay(cell, other));
    }

    if (_garden.IsOver)
    {
        EndGarden(cell);
    }
}

private void OnTileSignToggled(Cell cell)
{
    if (_garden.ToggleSign(cell))
    {
        _tiles[cell].ShowSign(cell.HasSign);
        ShowHedgehogCount();
    }
}
```

**A vége.** Az `EndGarden` két másodpercet vár az üzenettel. Ennyi idő jár a sünöknek, hogy szemrehányóan nézzenek.

```csharp
private async void EndGarden(Cell lastCell)
{
    bool isTidy = _garden.State == GardenState.Tidy;

    foreach (Cell cell in _garden.Cells.Where(cell => cell.HasHedgehog))
    {
        _tiles[cell].ShowHedgehog(!isTidy, GetDelay(lastCell, cell));
    }

    if (isTidy)
    {
        CreateTween().TweenProperty(_night, "modulate:a", 1f, _endTime);
    }

    await ToSignal(GetTree().CreateTimer(_endTime), SceneTreeTimer.SignalName.Timeout);

    _titleLabel.Text = isTidy ? "Rend van" : "Felébredtek";
    _messageLabel.Text = isTidy
        ? $"A kert tiszta, és mindenki alszik.\nIdő: {_timeLabel.Text}"
        : "Most mindenki téged néz.";
    _messageScreen.Show();
}
```

És a fejlécben lévő szám:

```csharp
private void ShowHedgehogCount()
{
    _hedgehogLabel.Text = _garden.HedgehogsWithoutSign.ToString();
}
```

Futtasd, és kattints szándékosan egy sünre. Aztán próbáld meg úgy, hogy mindenki aludjon tovább.

![Felébredtek](img/woken-up.png)

![Rend van](img/tidy.png)

## 7.9. Hang

Négy `AudioStreamPlayer` kerül a `Game` alá:

| Node | Hang | Hol szólal meg? |
|---|---|---|
| `RustleSound` | `rustle.wav` | az `OnTileRaked` metódusban, ha előkerült valami |
| `SignSound` | `sign.wav` | az `OnTileSignToggled` metódusban |
| `WakeUpSound` | `wake-up.wav` | az `EndGarden` metódusban, ha felébredtek |
| `LullabySound` | `lullaby.wav` | az `EndGarden` metódusban, ha rend van |

Az avar zörgéséhez tudni kell, került-e elő mező, ezért a `Rake` válaszát előbb el kell tenni:

```csharp
private void OnTileRaked(Cell cell)
{
    if (_garden.IsOver)
    {
        return;
    }

    List<Cell> raked = _garden.Rake(cell);

    foreach (Cell other in raked)
    {
        _tiles[other].Clear(other.HedgehogsAround, GetDelay(cell, other));
    }

    if (raked.Count > 0)
    {
        _rustleSound.Play();
    }

    if (_garden.IsOver)
    {
        EndGarden(cell);
    }
}
```

A többi már megy egyedül is. A befejező dallam Brahms bölcsődala, 1868-ból.

## 7.10. A szabályok próbája, játék nélkül

Honnan tudod, hogy az első kattintás *soha* nem ébreszt fel senkit? Rákattintasz százszor? A gép ezerszer is megteszi, egy másodperc alatt. Ehhez nem kell se ablak, se egér, mert a `Garden` nem tud a Godotról.

A tesztek külön projektbe kerülnek, a játék mappája *mellé*. Nyiss egy terminált abban a mappában, amelyikben a `sleeping-hedgehogs` van:

```text
dotnet new xunit -o sleeping-hedgehogs-tests -n SleepingHedgehogsTests
cd sleeping-hedgehogs-tests
dotnet add reference ../sleeping-hedgehogs/SleepingHedgehogs.csproj
```

A **mellé** fontos. A Godot-projekt minden `.cs` fájlt lefordít, ami a mappájában van, a teszteket is, és azokhoz neki nincs meg az xUnit.

A `UnitTest1.cs` helyett legyen egy [`GardenTests.cs`](sleeping-hedgehogs-tests/GardenTests.cs):

```csharp
namespace SleepingHedgehogsTests;

public class GardenTests
{
    private static readonly GardenSize Size = new("Próbakert", 9, 9, 10);

    [Fact]
    public void FirstRakeNeverWakesAnyone()
    {
        for (int i = 0; i < 1000; i++)
        {
            Garden garden = new(Size);
            garden.Rake(garden.Cells[i % garden.Cells.Count]);
            Assert.NotEqual(GardenState.WokenUp, garden.State);
        }
    }

    [Fact]
    public void HidesAsManyHedgehogsAsPromised()
    {
        Garden garden = new(Size);
        garden.Rake(garden.Cells[0]);
        Assert.Equal(Size.Hedgehogs, garden.Cells.Count(cell => cell.HasHedgehog));
    }
}
```

A `[Fact]` jelöli a teszteket, az `Assert` pedig ellenőriz. Még kettő kell, az osztály végére. Az egyik végigjátszik egy egész kertet, a másik azt nézi, véd-e a tábla:

```csharp
[Fact]
public void GardenIsTidyWhenOnlyHedgehogsRemain()
{
    Garden garden = new(Size);
    garden.Rake(garden.Cells[0]);

    foreach (Cell cell in garden.Cells.Where(cell => !cell.HasHedgehog))
    {
        garden.Rake(cell);
    }

    Assert.Equal(GardenState.Tidy, garden.State);
}

[Fact]
public void SignProtectsTheHedgehog()
{
    Garden garden = new(Size);
    garden.Rake(garden.Cells[0]);
    Cell hedgehog = garden.Cells.First(cell => cell.HasHedgehog);

    garden.ToggleSign(hedgehog);
    garden.Rake(hedgehog);

    Assert.NotEqual(GardenState.WokenUp, garden.State);
}
```

Futtatás:

```text
dotnet test
```

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

Most rontsd el szándékosan: a `HideHedgehogs` metódusban a `places` értéke legyen simán `[.. Cells]`, és futtasd újra. A teszt azonnal szól. Kattintgatva lehet, hogy tíz játék után sem tűnt volna fel.

**Mikor éri meg?** Ha a szabály fontos, és kézzel nehéz kipróbálni. A sün kipattanását nem érdemes tesztelni, azt látni kell. A számokat igen.

## Próbáld ki

1. Írj be egy negyedik kertet: 24 oszlop, 11 sor, 60 sün. Mekkora ablak kell hozzá?
2. Mi történik, ha több a sün, mint a hely? Előbb tippelj, aztán próbáld ki egy 4 × 4-es kerttel és 20 sünnel.
3. A `GetDelay` szorzója `0.04`. Milyen `0.2`-vel, és milyen `0`-val?
4. Írj tesztet arra, hogy a tisztára gereblyézett mezőre nem lehet táblát szúrni.
5. Ha egy számra kattintasz, és körülötte pont annyi tábla áll, a többi szomszéd gereblyézhető. Írd meg! A `GetNeighbours` megvan hozzá.
6. Rajzolj másik kertet: a sünökből lehetnek cicák a mosott ruha alatt. Hány C#-fájlhoz kell hozzányúlni?

## Ellenőrizd

- ☐ Az első kattintás mindig nagyobb területet nyit meg.
- ☐ A számok a szomszédos sünöket számolják, a kert szélén is.
- ☐ Az avar a kattintástól kifelé repül el.
- ☐ A táblás kupacot bal gombbal nem lehet elgereblyézni.
- ☐ A játék vége után a kert nem reagál, az üzenet mellett sem.
- ☐ Az óra az első kattintáskor indul, és a végén megáll.
- ☐ El tudod mondani, mitől áll meg a rekurzió.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| A kattintásra semmi sem történik. | A `Night` az egész kertet lefedi, és megfogja a kattintást. | **Mouse > Filter: Ignore** a `Night` node-on. |
| A mező szélére kattintva a szomszéd kupac repül el. | Az avar képe túllóg, és megfogja a kattintást. | **Mouse > Filter: Ignore** a `tile.tscn` mind a négy `TextureRect` node-ján. |
| Minden mező egy oszlopban van. | Kimaradt a `_tileGrid.Columns` sor. | Nézd meg a `CreateTiles` metódust. |
| `NullReferenceException` a `CreateTiles` metódusban | Üres a **Tile Scene**. | Húzd rá a `tile.tscn` fájlt. |
| `IndexOutOfRangeException` a `Tile` `_Ready` metódusában | Üres a **Leaf Piles**. | Kell bele legalább egy kép. |
| Az ablak kattintásra eltűnik, `Stack overflow.` | A `Clear` nem áll meg. | Az elején kell az `IsRaked` vizsgálata, és az értékét még a szomszédok hívása *előtt* át kell állítani. |
| Mindent elgereblyéztem, és mégsem ér véget. | Egy üres kupacon tábla áll, és azt a gereblye kikerüli. | Vedd le a táblát jobb gombbal, és gereblyézd el. |
| Az avar a bal felső sarka körül fordul el. | Hiányzik a **Pivot Offset Ratio**. | `0.5` és `0.5` a `Leaves` node-on. |
| Az üzenet mellett gereblyézni lehet. | A `MessageScreen` nem fedi le a képernyőt, vagy nem ő van legfelül. | **Full Rect**, és a fában a `CenterContainer` alatt a helye. |
| `CS0246: The type or namespace name 'Xunit' could not be found` | A teszt a játék mappájába került. | Tedd mellé, külön mappába. |

## Ha tovább építenéd

- **Legjobb idő kertenként:** a Snake `SaveData` osztálya kis átírással jó hozzá.
- **Kérdőjel:** a jobb gomb második kattintásra „talán” táblát tesz ki.
- **Rossz táblák a végén:** mutasd meg, hol állt fölöslegesen tábla.
- **Lusta sün:** egy kattintást elnéz, csak a másodikra ébred fel.
- **Segítség:** egy gomb, amely keres egy biztosan üres kupacot. Ez nehéz, és nagyon szép feladat.

**És a valódi kertben?** A sünök ősz végétől tavaszig tényleg avar alatt alszanak. Mielőtt odanyúlsz egy kupachoz, nézd meg óvatosan, van-e benne valaki, egyet pedig nyugodtan hagyj meg nekik.

## Merre tovább?

- [Using InputEvent](https://docs.godotengine.org/en/4.8/tutorials/inputs/inputevent.html): hogyan jut el egy kattintás a node-okhoz
- [Using Containers](https://docs.godotengine.org/en/4.8/tutorials/ui/gui_containers.html): a konténerek egy helyen
- [Unit testing C# with xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit): a tesztelés első lépései
- A következő fejezet: **8. Túlélő aréna**. Vége a csendnek: egyszerre száz ellenfél jön, minden irányból.
