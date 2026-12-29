# 4. Snake: a világ rácsra kerül

A kígyós játékok őse az 1976-os Blockade nevű játékterem-automata, de a legtöbben egy zöldes telefonkijelzőről ismerik: a Nokia 6110 az 1990-es évek végén a Snake-kel együtt került a zsebekbe. Pár képpont, négy gomb, és mindig „csak még egy kör”.

![A kész játék](img/game.png)

Ebben a játékban semmi sem ütközik a szó eddigi értelmében. Nincs fizikai test, nincs `CollisionShape2D`, sőt a kígyó nem is node. Egy lista az egész, amelyet ütemenként átírunk és kirajzolunk. Aki ezt érti, annak az Aknakereső, a Sokoban és a Match-3 is ismerős lesz: mind rácson játszódik.

**C#-elemek, amelyek előkerülnek:**

- [`List<T>`](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/list-collection) és [`Queue<T>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1)
- [egymásba ágyazott `for` ciklus](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements)
- [`switch`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/selection-statements)
- [`try`–`catch`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements)
- [`using` változó](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/using)
- [`??` operátor](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/null-coalescing-operator)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **grid** (rács) | A pálya mezőkre osztva. A játék mezőkben számol, nem képpontokban. |
| **`Vector2I`** | Két egész szám együtt, például egy mező oszlopa és sora. |
| **tick** (ütem) | Egy lépés a játék idejében. Két ütem között semmi sem történik. |
| **`_UnhandledInput`** | Metódus, amelyet a Godot akkor hív, ha történt valami: lenyomtak egy gombot, kattintottak. |
| **input buffer** | A megnyomott gombok várakozási sora, hogy egyik se vesszen el. |
| **`user://`** | A játék saját mappája a játékos gépén. Ide szabad menteni. |
| **custom resource** (saját erőforrás) | Saját osztály, amelynek az adatait a szerkesztőben töltöd ki, és `.tres` fájlba mented. |
| **skin** | Cserélhető kinézet. A játék szabályain nem változtat. |

## 4.1. A terv

- A kígyó magától halad, ütemenként egy mezőt. A nyilakkal fordítod.
- Az almától eggyel hosszabb lesz, és egy kicsit gyorsabb is.
- Ha a falnak vagy önmagának megy, vége.
- A **Szóköz** indít, megállít, folytat és újrakezd. Hogy épp melyiket, az az állapottól függ.
- A rekord a program bezárása után is megmarad.
- A végén kap egy másik ruhát is: ugyanez a játék kacsákkal.

Két script osztozik a munkán. A `Board` a tábla: tudja, hol a kígyó, hol az alma, és mi történik egy lépésnél. A `Game` a játék menete: ő figyeli az órát és a billentyűket. A `Board` nem tudja, mikor kell lépni, a `Game` pedig nem tudja, mi történik a táblán. Ha egyszer órák helyett egérkattintásra lépne a kígyó, a `Board` egyetlen sora sem változna.

**Mi nem kerül bele?** Akadályok, több pálya, második kígyó. A fejezet végén ötleteket kapsz hozzájuk.

## 4.2. Új projekt és beállítások

1. **Project Name:** `Snake`, **Renderer:** **Compatibility**.
2. A [mintaprojektből](snake) másold át az `images`, a `fonts` és a `sounds` mappát.
3. **Project Settings > Display > Window**: az **Aspect** legyen **keep**.
4. Az **Input Map** fülön vegyél fel öt műveletet: `action` (**Szóköz**), `turn_left`, `turn_right`, `turn_up`, `turn_down`. A négy fordulás kapja meg a nyilat és a **WASD** megfelelő betűjét is.

![Öt művelet, kilenc billentyű](img/input-map.png)

5. Új scene, a gyökere **2D Scene**, a neve `Game`. Mentsd el: `game.tscn`.
6. Alá egy `ColorRect`, a neve `Background`, a **Color** `bccb8d`, a **Layout > Transform** részben a **Size** `1152` és `648`.
7. A `Game` alá egy `Node2D`, a neve `Board`, a **Position** `36` és `72`.

## 4.3. A rács

A tábla 30 oszlop és 15 sor, egy mező 36 képpont széles. Ez összesen 1080 × 540 képpont, és fölötte marad hely a pontszámnak.

Csatolj scriptet a `Board` node-hoz ([`Board.cs`](snake/Board.cs)):

```csharp
using System.Collections.Generic;
using Godot;

/// <summary>A tábla: a rács, a kígyó és az alma. Hogy mikor kell lépni, azt a Game mondja meg.</summary>
public partial class Board : Node2D
{
    private const int Columns = 30;
    private const int Rows = 15;
    private const int CellSize = 36;
    private const int StartLength = 4;

    private static readonly Color InkColor = new("2b3a1c");
    private static readonly Color GridColor = new("b5c486");

    private readonly List<Vector2I> _body = [];

    public override void _Ready()
    {
        for (int i = 0; i < StartLength; i++)
        {
            _body.Add(new Vector2I(8 - i, Rows / 2));
        }
    }

    public override void _Draw()
    {
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                DrawRect(GetCellRect(new Vector2I(x, y)).Grow(-1), GridColor);
            }
        }

        Rect2 frame = new(0, 0, Columns * CellSize, Rows * CellSize);
        DrawRect(frame.Grow(4), InkColor, false, 4);

        foreach (Vector2I cell in _body)
        {
            DrawRect(GetCellRect(cell).Grow(-4), InkColor);
        }
    }

    private static Rect2 GetCellRect(Vector2I cell)
    {
        return new Rect2(cell * CellSize, CellSize, CellSize);
    }
}
```

Futtasd (**F5**, **Select Current**). A táblán ott a kígyó: négy sötét kocka.

> **A szerkesztőben üres a tábla, és ez így van rendjén.** A `_Draw` csak a futó játékban hívódik meg.

A játék innentől mezőkben gondolkodik. Képpont egyetlen helyen kerül elő, a `GetCellRect` metódusban, amikor rajzolni kell:

![Mezőből képpont](img/grid.svg)

- A `Vector2I` két egész számot tárol. Az `I` az integer rövidítése. Rácson nincs „két és fél mező”, ezért nem a megszokott `Vector2` kell.
- A `Rows / 2` két egész szám osztása: 15 / 2 = 7, a középső sor. A tört rész elvész, és itt épp ez kell.
- A `Grow` minden oldalon növeli a téglalapot, negatív számmal zsugorítja. A `Grow(-1)` miatt látszanak a rácsvonalak, a `Grow(-4)` miatt a kígyó kockái között a hézag.
- A keretnél a `DrawRect` két további értéket kap. A `false` azt jelenti, hogy ne töltse ki a téglalapot, csak a körvonalát rajzolja meg, a `4` pedig a vonal vastagsága.
- A `_body` első eleme a fej, az utolsó a farok vége. Ez a sorrend az egész fejezetben számít.

## 4.4. Ütemre lépni

A Pongban minden képkockában elmozdult a labda egy kicsit. A kígyó máshogy mozog: sokáig áll, aztán ugrik egy mezőt. Ehhez egy `Timer` kell, nem a `_PhysicsProcess`.

A `Board.cs` mezői közé, a `_body` alá:

```csharp
private Vector2I _direction = Vector2I.Right;
```

A `_Ready` alá:

```csharp
/// <summary>Egy lépés: elöl új fej, hátul eggyel rövidebb.</summary>
public void Step()
{
    Vector2I head = _body[0] + _direction;

    _body.RemoveAt(_body.Count - 1);
    _body.Insert(0, head);
    QueueRedraw();
}
```

Nem kell az összes kockát arrébb tenni. Elég, ha elöl megjelenik egy új, hátul pedig eltűnik egy:

![Mi történik a listával?](img/steps.svg)

A `QueueRedraw` jelzi a Godotnak, hogy a rajz elavult, ezért az a képkocka végén újra meghívja a `_Draw` metódust.

Most jöhet az óra:

1. A `Game` alá tegyél egy `Timer` node-ot, a neve `StepTimer`, a **Wait Time** `0.16`.
2. Csatolj scriptet a `Game` node-hoz ([`Game.cs`](snake/Game.cs)):

```csharp
using Godot;

/// <summary>A játék menete: ütemezi a kígyót, figyeli a billentyűket, számol és ment.</summary>
public partial class Game : Node2D
{
    private Board _board;
    private Timer _stepTimer;

    public override void _Ready()
    {
        _board = GetNode<Board>("Board");
        _stepTimer = GetNode<Timer>("StepTimer");

        _stepTimer.Timeout += _board.Step;
        _stepTimer.Start();
    }
}
```

A `Timeout` jelzésre közvetlenül a `Board` metódusa iratkozik fel. Nem kell hozzá külön `OnStepTimerTimeout`, amely csak továbbhívna.

Futtasd. A kígyó elindul jobbra, átmegy a kereten, és kisétál a képből. Még semmi sem állítja meg.

## 4.5. Fordulás

A `Game.cs` elejére, a mezők elé kerül egy szótár: melyik művelet melyik irány?

```csharp
private static readonly Dictionary<string, Vector2I> Turns = new()
{
    ["turn_left"] = Vector2I.Left,
    ["turn_right"] = Vector2I.Right,
    ["turn_up"] = Vector2I.Up,
    ["turn_down"] = Vector2I.Down
};
```

A `Dictionary` miatt a `using Godot;` fölé ez is kell:

```csharp
using System.Collections.Generic;
```

Az osztály végére:

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    TurnSnake(@event);
}

private void TurnSnake(InputEvent @event)
{
    foreach ((string action, Vector2I direction) in Turns)
    {
        if (@event.IsActionPressed(action))
        {
            _board.Turn(direction);
        }
    }
}
```

Eddig mi kérdezgettük a Godotot minden képkockában: „lenyomták?” Itt megfordul a dolog, a Godot szól, ha történt valami. Az esemény (`InputEvent`) megmondja, mi volt az. A névben az *unhandled* azt jelenti, hogy még senki nem használta fel: ha egy gombra kattintasz a felületen, azt a gomb elintézi, és ide már nem jut el. Ritka, egyszeri gombnyomásokhoz ez a jobb. Folyamatos mozgáshoz, amilyen a Pong ütője, a kérdezgetés marad.

A `foreach` sora egy bejegyzést rögtön két változóra bont: az `action` a szótár kulcsa, a `direction` az értéke. Ennek a [szétbontás](https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/deconstruct) a neve.

> **Mi az a `@` az `@event` előtt?** Az `event` a C#-ban foglalt szó. A `@` jellel mégis használható névnek.

A `Board.cs` fájlba, a `Step` fölé:

```csharp
/// <summary>Elfordítja a kígyót. Hátraarc nincs.</summary>
public void Turn(Vector2I direction)
{
    if (direction != -_direction)
    {
        _direction = direction;
    }
}
```

A `-_direction` az ellenkező irány. Ha a kígyó jobbra halad, a balra gombot nem vesszük figyelembe, mert a saját nyakába lépne.

Futtasd, és kanyarogj egy kicsit. Aztán haladj jobbra, és üsd le nagyon gyorsan egymás után a **fel** és a **balra** gombot. Ha elég gyors voltál, a kígyó mégis visszafordult önmagába.

### A két gyors gomb hibája

![Két gyors gombnyomás](img/quick-turns.svg)

A két gomb ugyanabba az ütembe esett. Az első átállította az irányt felfelé, de a kígyó még nem lépett. A második pillanatban a balra már nem számított hátraarcnak, így szabad volt az út. A játékos ebből csak annyit érezne, hogy igazságtalanul veszített.

A megoldás: a fordulásokat nem hajtjuk végre azonnal, hanem sorba állítjuk, és ütemenként egyet veszünk le. A `Board.cs` elejére:

```csharp
using System.Linq;
```

```csharp
private const int MaxTurns = 2;
```

```csharp
private readonly Queue<Vector2I> _turns = [];
```

A `Turn` átalakul, a `Step` eleje pedig bővül:

```csharp
/// <summary>Megjegyez egy fordulást egy későbbi lépésre. Hátraarc nincs.</summary>
public void Turn(Vector2I direction)
{
    Vector2I lastDirection = _turns.Count > 0 ? _turns.Last() : _direction;

    if (_turns.Count < MaxTurns && direction != lastDirection && direction != -lastDirection)
    {
        _turns.Enqueue(direction);
    }
}

/// <summary>Egy lépés: elöl új fej, hátul eggyel rövidebb.</summary>
public void Step()
{
    if (_turns.Count > 0)
    {
        _direction = _turns.Dequeue();
    }

    Vector2I head = _body[0] + _direction;

    _body.RemoveAt(_body.Count - 1);
    _body.Insert(0, head);
    QueueRedraw();
}
```

A `Queue` úgy működik, mint a sor a pénztárnál: aki előbb jött (`Enqueue`), az kerül sorra előbb (`Dequeue`). A `Turn` most már az utoljára sorba állított irányhoz hasonlít, nem a mostanihoz.

Kettőnél több fordulást nem jegyzünk meg. Aki ijedtében össze-vissza nyomkod, annak a kígyója különben még másodpercekkel később is a régi parancsokat követné.

Próbáld újra a gyors fel–balra párost. Most szép, szűk kanyar lesz belőle.

## 4.6. Az alma

A `Board.cs` osztály legelejére:

```csharp
[Export] private Texture2D _foodTexture;
```

A `_direction` alá:

```csharp
private Vector2I _food;
```

A `_Ready` végére, a ciklus után:

```csharp
PlaceFood();
```

A `_Draw` metódusban a kígyó elé, tehát a `foreach` fölé:

```csharp
DrawTextureRect(_foodTexture, GetCellRect(_food), false, InkColor);
```

A növekedéshez semmit sem kell hozzátenni. Elég, ha evéskor **nem** vesszük el a farok végét. A `Step` ezért megnézi, az almára lép-e a fej:

```csharp
/// <summary>Egy lépés: elöl új fej, hátul eggyel rövidebb, kivéve ha evett.</summary>
public void Step()
{
    if (_turns.Count > 0)
    {
        _direction = _turns.Dequeue();
    }

    Vector2I head = _body[0] + _direction;
    bool hasEaten = head == _food;

    if (!hasEaten)
    {
        _body.RemoveAt(_body.Count - 1);
    }

    _body.Insert(0, head);

    if (hasEaten)
    {
        PlaceFood();
    }

    QueueRedraw();
}
```

A következő alma helyét egy új metódus sorsolja ki:

```csharp
private void PlaceFood()
{
    List<Vector2I> freeCells = [];

    for (int x = 0; x < Columns; x++)
    {
        for (int y = 0; y < Rows; y++)
        {
            Vector2I cell = new(x, y);

            if (!_body.Contains(cell))
            {
                freeCells.Add(cell);
            }
        }
    }

    _food = freeCells[GD.RandRange(0, freeCells.Count - 1)];
}
```

Összegyűjti a szabad mezőket, és közülük sorsol egyet. Egyszerűbbnek tűnik addig dobálni véletlen mezőket, amíg egy szabadot nem találunk, csakhogy egy hosszú kígyónál az már sokáig tarthat.

Fordíts egyet, jelöld ki a `Board` node-ot, és húzd az `apple.svg` képet a **Food Texture** mezőre.

> **Miért fehér az alma képe?** A `DrawTextureRect` utolsó értéke egy szín, amellyel a kép minden képpontját megszorozza. A fehér bármilyen színt felvesz, ezért ugyanabból a képből sötét alma és halvány árnyék is lehet. Ez utóbbira a 4.10. pontban lesz szükség.

Futtasd, és egyél meg pár almát. A falon és önmagadon még átmehetsz.

## 4.7. Ütközés, fizika nélkül

A `Board.cs` elejére egy signal, a `GetCellRect` fölé egy új metódus:

```csharp
[Signal] public delegate void EndedEventHandler();
```

```csharp
private static bool IsInside(Vector2I cell)
{
    return cell.X >= 0 && cell.X < Columns && cell.Y >= 0 && cell.Y < Rows;
}
```

A `Step` ezzel dönti el, vége van-e a játéknak:

```csharp
/// <summary>Egy lépés: elöl új fej, hátul eggyel rövidebb, kivéve ha evett.</summary>
public void Step()
{
    if (_turns.Count > 0)
    {
        _direction = _turns.Dequeue();
    }

    Vector2I head = _body[0] + _direction;
    bool hasEaten = head == _food;

    if (!hasEaten)
    {
        _body.RemoveAt(_body.Count - 1);
    }

    if (!IsInside(head) || _body.Contains(head))
    {
        EmitSignal(SignalName.Ended);
        return;
    }

    _body.Insert(0, head);

    if (hasEaten)
    {
        PlaceFood();
    }

    QueueRedraw();
}
```

A falnak ütközés négy összehasonlítás, az önmagába harapás egyetlen kérdés: benne van-e az új fej a listában? A rácson ennyi az egész.

**A sorrend számít.** Először eltűnik a farok vége, és csak utána nézzük meg, szabad-e az új mező. Így a fej odaléphet, ahonnan a farok épp ellép. Ha fordítva csinálnánk, a szorosan körbe tekeredő kígyó egy üres mezőn halna meg.

A `PlaceFood` végén is van egy új feltétel, a sorsolás előtt:

```csharp
private void PlaceFood()
{
    List<Vector2I> freeCells = [];

    for (int x = 0; x < Columns; x++)
    {
        for (int y = 0; y < Rows; y++)
        {
            Vector2I cell = new(x, y);

            if (!_body.Contains(cell))
            {
                freeCells.Add(cell);
            }
        }
    }

    // Nincs hová tenni: a kígyó betöltötte a táblát.
    if (freeCells.Count == 0)
    {
        EmitSignal(SignalName.Ended);
        return;
    }

    _food = freeCells[GD.RandRange(0, freeCells.Count - 1)];
}
```

Erre azért van szükség, mert egyszer elfogyhatnak a szabad mezők. A 446. alma után a kígyó betölti a táblát, és nincs hová tenni a következőt. Valószínűtlen? Igen, de a feltétel nélkül épp a tökéletes játék végén állna meg hibaüzenettel a program.

![Egyetlen ütem](img/step-flow.svg)

A rajz már a kész lépést mutatja. A pontozás és az `Ate` jelzés a következő pontban kerül a helyére.

A `Game.cs` iratkozzon fel a jelzésre. A `_Ready` metódusba, a `Timeout` sora fölé:

```csharp
_board.Ended += OnBoardEnded;
```

Az osztály végére:

```csharp
private void OnBoardEnded()
{
    _stepTimer.Stop();
}
```

Futtasd. A kígyó megáll a falnál és önmagánál is.

## 4.8. A játék menete

A Flappyban az újrakezdés az egész scene újratöltése volt. Itt elég visszaállítani egy listát és egy sort, ezért most a másik utat választjuk: a `Board` kap egy `Reset` metódust. Mindkét módszer jó. Ha sok a node, az újratöltés a biztosabb, ha kevés az adat, a visszaállítás a gyorsabb.

### A felirat

1. A `Game` alá egy `CanvasLayer`, a neve `Hud`.
2. A `Hud` alá egy `Label`, a neve `ScoreLabel`, a **Text** `PONT 000`. A **Position** `36` és `8`, a **Size** `300` és `52`, a **Vertical Alignment** **Center**. A **Theme Overrides** részben: **Font** `Jersey10.ttf`, **Font Size** `48`, **Font Color** `2b3a1c`.
3. **Ctrl+D**: a másolat neve `BestLabel`, a **Text** `REKORD 000`, a **Position** `816` és `8`, a **Horizontal Alignment** **Right**.
4. A `Hud` alá egy `PanelContainer`, a neve `MessagePanel`. A **Theme Overrides > Styles > Panel** mellett válaszd a **StyleBoxFlat** típust, és kattints rá. A **BG Color** `bccb8d`, a **Border Width** mind a négy oldalon `4`, a **Border > Color** `2b3a1c`. A **Content Margins** részben bal és jobb `32`, fent `16`, lent `20`.
5. A `MessagePanel` alá egy `Label`, a neve `MessageLabel`, ugyanazzal a betűvel, mérettel és színnel. A **Text** két sor: `Nyilak: fordulás`, `Szóköz: indulás`. Mindkét **Alignment** **Center**.
6. Jelöld ki a `MessagePanel` node-ot. A **Layout > Custom Minimum Size** legyen `400` és `140`, utána az anchor menüben válaszd a **Center** elrendezést.
7. A két felső felirat, a `MessagePanel` és a `MessageLabel` kapjon egyedi nevet (**Access as Unique Name**).

![A feliratok és a panel](img/hud.png)

A képen a 4.11. pont hangjai is ott vannak már.

### Indulás, vége, újra

A `Board.cs` elejére még egy signal:

```csharp
[Signal] public delegate void AteEventHandler();
```

A `_direction` mező elveszíti a kezdőértékét, mert mostantól a `Reset` állítja be:

```csharp
private Vector2I _direction;
```

A `_Ready` tartalma átkerül a `Reset` metódusba:

```csharp
public override void _Ready()
{
    Reset();
}

/// <summary>Kezdőállás: rövid kígyó a tábla bal oldalán, és egy alma valahol.</summary>
public void Reset()
{
    _body.Clear();
    _turns.Clear();
    _direction = Vector2I.Right;

    for (int i = 0; i < StartLength; i++)
    {
        _body.Add(new Vector2I(8 - i, Rows / 2));
    }

    PlaceFood();
    QueueRedraw();
}
```

A `Step` pedig jelez az evésről. Csak a végén lévő feltétel bővül egy sorral:

```csharp
if (hasEaten)
{
    EmitSignal(SignalName.Ate);
    PlaceFood();
}
```

A jelzés megelőzi a `PlaceFood` hívását. Ha ez volt az utolsó szabad mező, a pont így még a játék vége előtt megérkezik.

A `Game.cs` elejére az állapotok, a mezők közé a feliratok és a pontszám:

```csharp
private enum GameState { Waiting, Playing, GameOver }
```

```csharp
private Label _scoreLabel;
private Label _messageLabel;
private PanelContainer _messagePanel;

private GameState _state = GameState.Waiting;
private int _score;
```

A `_Ready` megkeresi a feliratokat, és mindkét jelzésre feliratkozik. Az időzítőt viszont már nem ő indítja el:

```csharp
public override void _Ready()
{
    _board = GetNode<Board>("Board");
    _stepTimer = GetNode<Timer>("StepTimer");
    _scoreLabel = GetNode<Label>("%ScoreLabel");
    _messageLabel = GetNode<Label>("%MessageLabel");
    _messagePanel = GetNode<PanelContainer>("%MessagePanel");

    _board.Ate += OnBoardAte;
    _board.Ended += OnBoardEnded;
    _stepTimer.Timeout += _board.Step;
}
```

A Szóköz az állapottól függően mást csinál. A fordulások csak játék közben számítanak, máskor a `TurnSnake` meg sem hívódik:

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event.IsActionPressed("action"))
    {
        OnActionPressed();
    }
    else if (_state == GameState.Playing)
    {
        TurnSnake(@event);
    }
}

private void OnActionPressed()
{
    switch (_state)
    {
        case GameState.Waiting:
            StartGame();
            break;
        case GameState.GameOver:
            _board.Reset();
            StartGame();
            break;
    }
}
```

Három dolog történhet: elindul a játék, elfogy egy alma, vagy vége van. Mindegyiknek jut egy metódus:

```csharp
private void StartGame()
{
    _score = 0;
    ShowScore();
    _state = GameState.Playing;
    _messagePanel.Hide();
    _stepTimer.Start();
}

private void OnBoardAte()
{
    _score++;
    ShowScore();
}

private void OnBoardEnded()
{
    _state = GameState.GameOver;
    _stepTimer.Stop();
    ShowMessage($"Vége: {_score} pont\nSzóköz: új játék");
}
```

És a kettő, amelyik a képernyőre ír:

```csharp
private void ShowScore()
{
    _scoreLabel.Text = $"PONT {_score:000}";
}

private void ShowMessage(string text)
{
    _messageLabel.Text = text;
    _messagePanel.Show();
}
```

A `{_score:000}` három számjegyre egészíti ki a számot: `7` helyett `007` jelenik meg, ahogy a régi kijelzőkön.

Futtasd. Kerek játék: indul, számol, véget ér, újrakezdhető.

### Szünet és gyorsulás

Még egy állapot, és két szám, amelyet az Inspectorban hangolhatsz:

```csharp
private enum GameState { Waiting, Playing, Paused, GameOver }

[Export] private double _shortestStepTime = 0.07;
[Export] private double _speedUp = 0.002;
```

A `_score` alá:

```csharp
private double _firstStepTime;
```

A `_Ready` végére:

```csharp
_firstStepTime = _stepTimer.WaitTime;
```

A Szóköznek két új esete van, a szünet és a folytatás:

```csharp
private void OnActionPressed()
{
    switch (_state)
    {
        case GameState.Waiting:
            StartGame();
            break;
        case GameState.Playing:
            Pause();
            break;
        case GameState.Paused:
            Continue();
            break;
        case GameState.GameOver:
            _board.Reset();
            StartGame();
            break;
    }
}
```

A szünet annyi, hogy megáll az óra. A kígyó magától nem mozog, ezért mást nem kell leállítani. Az indulás és a folytatás is közös, a `StartGame` csak előkészít, és átadja a stafétát a `Continue` metódusnak:

```csharp
private void StartGame()
{
    _score = 0;
    ShowScore();
    _stepTimer.WaitTime = _firstStepTime;
    Continue();
}

private void Continue()
{
    _state = GameState.Playing;
    _messagePanel.Hide();
    _stepTimer.Start();
}

private void Pause()
{
    _state = GameState.Paused;
    _stepTimer.Stop();
    ShowMessage("Szünet\nSzóköz: folytatás");
}
```

Végül a gyorsulás:

```csharp
private void OnBoardAte()
{
    _score++;
    ShowScore();
    _stepTimer.WaitTime = Mathf.Max(_stepTimer.WaitTime - _speedUp, _shortestStepTime);
}
```

Minden alma 0,002 másodperccel rövidíti az ütemet, 0,16-ról indulva. A 45. alma után elérjük a 0,07-et, annál gyorsabb már nem lesz. A `Mathf.Max` a két érték közül a nagyobbat adja, ezért nem csökkenhet tovább.

> **Hogyan áll meg egy nagyobb játék?** Ahol száz node mozog, ott nem egyenként állítjuk le őket. A Godotban a `GetTree().Paused = true` mindent megállít, és te jelölöd meg, mi működjön szünetben is. A Túlélő arénában ezt használjuk majd.

## 4.9. A rekord fájlba kerül

A Flappyban a rekord a kilépésig élt. Ami tovább kell, azt a lemezre kell írni.

Nem mindegy, hová. A `res://` a projekt mappája, de a kész, exportált játékban ez már csak olvasható. A `user://` ezzel szemben minden játéknak saját, írható mappa a játékos gépén. Windowson a `Snake` projekté itt van: `%APPDATA%\Godot\app_userdata\Snake`. Nem kell megjegyezned, a **Project > Open User Data Folder** megnyitja.

A mentés JSON lesz, mint A Ködhágó története, csak most írjuk is, nem csak olvassuk. Hozz létre egy új osztályt [`SaveData.cs`](snake/SaveData.cs) néven, ugyanúgy, ahogy ott a `Story.cs` készült. Az első fele a beolvasás:

```csharp
using System.Text.Json;
using Godot;

/// <summary>Ami két indítás között is megmarad. A lemezen egy JSON-fájl.</summary>
public class SaveData
{
    private const string FilePath = "user://save.json";

    public int BestScore { get; set; }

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
}
```

Ez nem node, csak egy hétköznapi C#-osztály. Három dologra figyelj benne:

- **A fájl hiányozhat.** Az első indításkor még nincs mentés, ez nem hiba. Olyankor üres `SaveData` jön létre, nulla rekorddal.
- **A fájl sérült is lehet.** Kikapcsolták a gépet írás közben, vagy valaki belenyúlt. A `JsonSerializer` ilyenkor kivételt dob, mi pedig figyelmeztetünk, és tiszta lappal indulunk. A játékos inkább elveszít egy rekordot, mint hogy el se induljon a játék.
- **A beolvasás most nem szigorú.** A történetnél minden ismeretlen vagy hiányzó név hiba volt, mert azt mi írtuk. A mentést viszont a játék egy régebbi változata is írhatta. Amit nem ismer, azt átugorja, ami hiányzik, az az alapértékén marad.

A másik fele a mentés:

```csharp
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
```

**A `using` lezárja a fájlt.** Amíg nyitva van, a tartalma nem biztos, hogy a lemezen van. A `using` a metódus végén mindenképp bezárja.

A `Game.cs` új mezői:

```csharp
private Label _bestLabel;
```

```csharp
private SaveData _saveData;
```

A `_Ready` metódusba, a többi felirat közé, illetve a végére:

```csharp
_bestLabel = GetNode<Label>("%BestLabel");
```

```csharp
_saveData = SaveData.Load();
ShowScore();
```

Két metódus változik:

```csharp
private void OnBoardEnded()
{
    _state = GameState.GameOver;
    _stepTimer.Stop();

    if (_score > _saveData.BestScore)
    {
        _saveData.BestScore = _score;
        _saveData.Save();
        ShowScore();
        ShowMessage($"Új rekord: {_score}\nSzóköz: új játék");
    }
    else
    {
        ShowMessage($"Vége: {_score} pont\nSzóköz: új játék");
    }
}

private void ShowScore()
{
    _scoreLabel.Text = $"PONT {_score:000}";
    _bestLabel.Text = $"REKORD {_saveData.BestScore:000}";
}
```

![Új rekord](img/record.png)

Futtasd, szerezz pár pontot, zárd be, és indítsd újra. A rekord megmaradt. Nyisd meg a `save.json` fájlt a jegyzettömbbel, ennyi van benne:

```json
{"BestScore":26}
```

> **Csalni is lehet vele.** Írd át 999-re, és a játék elhiszi. Egyjátékos rekordnál ez nem baj, a saját gépén mindenki azt csinál, amit akar. Ha a pontszám egy közös ranglistára kerülne, azt már nem lehetne a játékos gépére bízni.

## 4.10. Arcot a kígyónak

A játék kész, most legyen szép. Három változás: a kockákból összefüggő test lesz, minden kap egy halvány árnyékot, a fej pedig szemet.

A `Board.cs` színei közé:

```csharp
private static readonly Color ShadowColor = new("9fae76");
private static readonly Color EyeColor = new("bccb8d");
```

A `_Draw` végéről kikerül az alma és a `foreach`, helyettük két új metódust hívunk:

```csharp
Rect2 frame = new(0, 0, Columns * CellSize, Rows * CellSize);
DrawRect(frame.Grow(4), InkColor, false, 4);

DrawSetTransform(new Vector2(4, 4));
DrawPieces(ShadowColor);
DrawSetTransform(Vector2.Zero);
DrawPieces(InkColor);
DrawEyes();
```

**Az árnyék.** A `DrawSetTransform` eltolja mindazt, amit utána rajzolunk. Előbb négy képponttal arrébb, halványan, aztán a helyén, sötéten. Ugyanaz a metódus kétszer, más színnel:

```csharp
private void DrawPieces(Color color)
{
    DrawTextureRect(_foodTexture, GetCellRect(_food), false, color);

    for (int i = 1; i < _body.Count; i++)
    {
        Rect2 link = GetCellRect(_body[i - 1]).Merge(GetCellRect(_body[i]));
        DrawRect(link.Grow(-4), color);
    }
}
```

**Az összefüggő test.** Két szomszédos kockát egyetlen téglalappal rajzolunk ki. A `Merge` azt a legkisebb téglalapot adja, amelyben mindkettő benne van. Az első és a második, a második és a harmadik, és így tovább: a téglalapok átfedik egymást, ezért a kanyarokban sem marad hézag.

**A szem.** A `forward.Orthogonal()` a haladási irányra merőleges irány. A két szem ennek mentén kerül jobbra és balra, így magától fordul a fejjel:

```csharp
private void DrawEyes()
{
    Vector2 forward = _direction;
    Vector2 center = GetCellRect(_body[0]).GetCenter() + forward * 5;
    Vector2 side = forward.Orthogonal() * 6;
    Vector2 eyeSize = new(6, 6);

    DrawRect(new Rect2(center + side - eyeSize / 2, eyeSize), EyeColor);
    DrawRect(new Rect2(center - side - eyeSize / 2, eyeSize), EyeColor);
}
```

## 4.11. Hang

A `Game` alá három `AudioStreamPlayer` kerül: `EatSound` (`eat.wav`), `CrashSound` (`crash.wav`) és `RecordSound` (`record.wav`).

A lejátszást már ismered. A három mező, a három `GetNode` a `_Ready` metódusban, és a három `Play()` helye:

| Hang | Hol szólal meg? |
|---|---|
| `_eatSound` | az `OnBoardAte` végén |
| `_recordSound` | az `OnBoardEnded` metódusban, ha megdőlt a rekord |
| `_crashSound` | ugyanott, az `else` ágban |

Írd meg egyedül, és hasonlítsd össze a mintaprojekttel.

## 4.12. Kacsamama

A szabályok készen vannak, és sehol nincs bennük leírva, hogy kígyót kell látnunk. Ugyanez a lista egy tavon úszó kacsacsalád is lehet: elöl a mama, mögötte libasorban a kicsik. Az alma helyén egy elkóborolt kiskacsa vár, és ha odaérsz, csipogva beáll a sor végére.

![Ugyanaz a játék, másik ruhában](img/ducks.png)

Az ilyen cserélhető kinézet neve **skin**. A játékos az elején választ közülük, a nyilakkal.

### Saját erőforrás

Mi változik a két kinézet között? A neve, négy szín, három kép és egy hang. Ezt a kilenc adatot fogjuk össze egy új osztályba, a [`BoardSkin.cs`](snake/BoardSkin.cs) fájlban:

```csharp
using Godot;

/// <summary>Egy kinézet: színek, képek és egy hang. A játék szabályaihoz semmi köze.</summary>
[GlobalClass]
public partial class BoardSkin : Resource
{
    [Export] public string Title { get; private set; } = "";

    [Export] public Color BackgroundColor { get; private set; } = Colors.White;
    [Export] public Color CellColor { get; private set; } = Colors.White;
    [Export] public Color InkColor { get; private set; } = Colors.White;
    [Export] public Color ShadowColor { get; private set; } = Colors.White;

    [Export] public Texture2D FoodTexture { get; private set; }
    [Export] public Texture2D HeadTexture { get; private set; }
    [Export] public Texture2D BodyTexture { get; private set; }

    [Export] public AudioStream EatSound { get; private set; }
}
```

- A **`Resource`** a Godotban minden betölthető adat őse. A képek, a hangok és a betűtípusok is ilyenek. Most sajátot készítünk.
- A **`[GlobalClass]`** miatt az osztály megjelenik a szerkesztő listáiban, ugyanúgy, mint a beépítettek.
- Az `[Export]` tulajdonságra is tehető, nem csak mezőre. A `private set` miatt a kód csak olvassa őket, az Inspector mégis tudja írni.

> **Miért nem egyszerűen `Skin`?** Mert olyan már van: a Godot 3D-s csontvázaihoz tartozik. Ha a saját osztályod neve egyezik egy beépítettével, a szerkesztő a sajátját használja, és te csak annyit látsz, hogy nem a te mezőid jelennek meg.

Fordíts (kalapács), aztán készítsd el a két skint:

1. Nézd meg, hogy az `images` mappában ott van-e a `duckling.svg` és a `mother-duck.svg`, a `sounds` mappában pedig a `peep.wav`. Ha az elején nem az egész mappákat másoltad át, most hozd át őket a mintaprojektből.
2. A **FileSystem** ablakban hozz létre egy `skins` mappát.
3. Jobb gomb a mappán, **Create New > Resource…**. Keresd meg a `BoardSkin` sort, **Create**, a neve pedig [`display.tres`](snake/skins/display.tres). Ugyanígy a másik: [`ducks.tres`](snake/skins/ducks.tres).
4. Kattints duplán az egyikre. Az Inspectorban most nem egy node, hanem a skin adatai látszanak. Töltsd ki, és mentsd el fent a lemez ikonnal (**Save**). Aztán jöhet a másik.

| Tulajdonság | `display.tres` | `ducks.tres` |
|---|---|---|
| **Title** | `Kijelző` | `Kacsamama` |
| **Background Color** | `bccb8d` | `a9dcec` |
| **Cell Color** | `b5c486` | `93cfe4` |
| **Ink Color** | `2b3a1c` | `17445c` |
| **Shadow Color** | `9fae76` | `6fb3cc` |
| **Food Texture** | `apple.svg` | `duckling.svg` |
| **Head Texture** | *üres* | `mother-duck.svg` |
| **Body Texture** | *üres* | `duckling.svg` |
| **Eat Sound** | `eat.wav` | `peep.wav` |

A kacsák nem vetnek árnyékot, ezért náluk a **Shadow Color** nem látszik. Akkor sem baj, ha elhagyod.

![Balra a ducks.tres az Inspectorban, jobbra a Game node Skins listája](img/skin-inspector.png)

> **JSON vagy resource?** A Ködhágó története JSON-ba került, mert szöveg: bárki megírhatja, Godot nélkül is. A skin képekre, hangra és színekre mutat. Ezeket a szerkesztő ismeri: színválasztót ad hozzájuk, a képet be lehet húzni, és ha a Godotban átnevezed a fájlt, a hivatkozás követi.

### A tábla átöltözik

A `Board` innentől semmit nem tud a színekről, mindent a skintől kérdez. A `Board.cs` elejéről töröld a `_foodTexture` mezőt és a négy színt, helyettük ez kell:

```csharp
private BoardSkin _skin;
```

A `Reset` alá:

```csharp
/// <summary>Átöltözteti a táblát. A játék állása nem változik.</summary>
public void SetSkin(BoardSkin skin)
{
    _skin = skin;
    QueueRedraw();
}
```

A rajzolás kettéválik. Ha a skinnek nincs képe a testhez, a `DrawSnake` fut le, különben a `DrawDucks`:

```csharp
public override void _Draw()
{
    for (int x = 0; x < Columns; x++)
    {
        for (int y = 0; y < Rows; y++)
        {
            DrawRect(GetCellRect(new Vector2I(x, y)).Grow(-1), _skin.CellColor);
        }
    }

    Rect2 frame = new(0, 0, Columns * CellSize, Rows * CellSize);
    DrawRect(frame.Grow(4), _skin.InkColor, false, 4);

    if (_skin.BodyTexture is null)
    {
        DrawSnake();
    }
    else
    {
        DrawDucks();
    }
}
```

A `DrawSnake` a régi `_Draw` vége:

```csharp
private void DrawSnake()
{
    DrawSetTransform(new Vector2(4, 4));
    DrawPieces(_skin.ShadowColor);
    DrawSetTransform(Vector2.Zero);
    DrawPieces(_skin.InkColor);
    DrawEyes();
}
```

A `DrawPieces` és a `DrawEyes` marad a régi, csak a képet és a szem színét is a skintől kérik. Három sor változik bennük:

```csharp
DrawTextureRect(_skin.FoodTexture, GetCellRect(_food), false, color);
```

```csharp
DrawRect(new Rect2(center + side - eyeSize / 2, eyeSize), _skin.BackgroundColor);
DrawRect(new Rect2(center - side - eyeSize / 2, eyeSize), _skin.BackgroundColor);
```

A kacsák rajzolása egészen új:

```csharp
private void DrawDucks()
{
    DrawTextureRect(_skin.FoodTexture, GetCellRect(_food), false);

    // Hátulról előre, hogy a mama legyen legfelül.
    for (int i = _body.Count - 1; i > 0; i--)
    {
        DrawDuck(_skin.BodyTexture, _body[i], _body[i - 1] - _body[i]);
    }

    DrawDuck(_skin.HeadTexture, _body[0], _direction);
}

private void DrawDuck(Texture2D texture, Vector2I cell, Vector2 direction)
{
    DrawSetTransform(GetCellRect(cell).GetCenter(), direction.Angle());
    DrawTexture(texture, -texture.GetSize() / 2);
}
```

**Merre nézzen a kacsa?** Mindegyik arra, amerre az előtte úszó van: `_body[i - 1] - _body[i]`. A képeken jobbra néznek, ez a nulla fok, a többit az `Angle` adja meg. A `DrawSetTransform` most nemcsak eltolja a rajzot, hanem el is forgatja. A nullpont a mező közepére kerül, ezért kell a képet a saját mérete felével visszahúzni.

**Miért visszafelé számol a ciklus?** Amit később rajzolunk, az takarja a korábbit. A mama nagyobb egy mezőnél, ezért ő jön utoljára.

Futtatni még ne futtasd: a tábla most várja a skint, de senki sem ad neki.

### A választó

A `SaveData` egy új tulajdonságot kap, hogy a játék emlékezzen a választásodra:

```csharp
public int SkinIndex { get; set; }
```

A régi mentésedben ez nincs benne, mégis használható marad: a hiányzó szám nulla lesz, vagyis az első skin.

A `Game.cs` új mezői, és ami a `_Ready` metódusban változik (az első sor a többi `GetNode` közé, a második a legvégére kerül):

```csharp
[Export] private BoardSkin[] _skins = [];
```

```csharp
private ColorRect _background;
```

```csharp
_background = GetNode<ColorRect>("Background");
```

```csharp
WearSkin(_saveData.SkinIndex);
```

Játék közben a nyilak a kígyót fordítják, előtte és szünetben viszont a skint váltják. A vége után nem: ott a játékos még javában nyomkodja a nyilakat.

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event.IsActionPressed("action"))
    {
        OnActionPressed();
    }
    else if (_state == GameState.Playing)
    {
        TurnSnake(@event);
    }
    else if (_state is GameState.Waiting or GameState.Paused)
    {
        ChooseSkin(@event);
    }
}

private void ChooseSkin(InputEvent @event)
{
    if (@event.IsActionPressed("turn_left"))
    {
        WearSkin(_saveData.SkinIndex - 1);
        _saveData.Save();
    }
    else if (@event.IsActionPressed("turn_right"))
    {
        WearSkin(_saveData.SkinIndex + 1);
        _saveData.Save();
    }
}
```

Az öltözés sorra veszi mindazt, ami a skintől függ: a táblát, a hátteret, a hangot, a feliratokat és a panelt:

```csharp
private void WearSkin(int index)
{
    // Az utolsó után az első jön, az első előtt az utolsó.
    _saveData.SkinIndex = Mathf.PosMod(index, _skins.Length);
    BoardSkin skin = _skins[_saveData.SkinIndex];

    _board.SetSkin(skin);
    _background.Color = skin.BackgroundColor;
    _eatSound.Stream = skin.EatSound;

    foreach (Label label in new[] { _scoreLabel, _bestLabel, _messageLabel })
    {
        label.AddThemeColorOverride("font_color", skin.InkColor);
    }

    StyleBoxFlat panelStyle = (StyleBoxFlat)_messagePanel.GetThemeStylebox("panel");
    panelStyle.BgColor = skin.BackgroundColor;
    panelStyle.BorderColor = skin.InkColor;

    ShowMenu();
}
```

- A **`Mathf.PosMod`** osztási maradék, de sosem negatív. Két skinnél a 2-ből 0 lesz, a -1-ből 1. Így a lista körbeér, és az sem baj, ha valaki 99-et ír a mentésbe.
- Az **`AddThemeColorOverride`** ugyanaz, mint az Inspectorban a **Theme Overrides > Colors > Font Color**, csak kódból.
- A panel kerete és háttere a `StyleBoxFlat` két tulajdonsága. A `GetThemeStylebox` azt adja vissza, amelyet a felirat elkészítésekor beállítottál.

A panel szövege a választott skin nevét is kiírja, szünetben is:

```csharp
private void ShowMenu()
{
    string title = _skins[_saveData.SkinIndex].Title;

    ShowMessage(_state == GameState.Paused
        ? $"Szünet\n< {title} >\nSzóköz: folytatás"
        : $"< {title} >\nNyilak: fordulás\nSzóköz: indulás");
}

private void Pause()
{
    _state = GameState.Paused;
    _stepTimer.Stop();
    ShowMenu();
}
```

Fordíts, jelöld ki a `Game` node-ot, és nyisd le a **Skins** listát. Kétszer **Add Element**, aztán húzd bele a `display.tres` és a `ducks.tres` fájlt.

![A választó](img/skin-menu.png)

Futtasd! Indíts egy játékot, gyűjts pár almát, állítsd meg a tábla szélén, ahol a felirat nem takarja a kígyót, és nyomj egy jobbra nyilat. Ugyanaz a kígyó, ugyanott, csak most kiskacsákból áll. Ennél jobban semmi sem mutatja meg, hogy a szabályok és a kinézet tényleg külön vannak.

## Próbáld ki

1. Hangold a sebességet: mi történik, ha a **Speed Up** `0.01`? És ha `0`?
2. Legyen kisebb a tábla: 20 × 10 mező, 54 képpontos mezőkkel. Hány számot kell átírnod? (Hármat. Az alma képe magától nő, mert a `GetCellRect` adja a méretét. A szemeké viszont nem: melyik számok miatt? A kacsák is kicsik maradnak, mert a `DrawDuck` a képet a saját méretében rajzolja. Cseréld benne a `DrawTexture` hívást `DrawTextureRect`-re.)
3. Tedd átjárhatóvá a falat: aki jobbra kimegy, bal oldalt jöjjön vissza. A `head` kiszámítása után kell egy sor, és a [`%` operátor](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators) segít. Vigyázz, C#-ban a `-1 % 30` értéke `-1`, nem `29`. A `Mathf.PosMod` épp erre való. Utána két meglepetés vár: a kígyó átéréskor egy egész sornyi csíkká nyúlik, mert a `Merge` a tábla két szélét is összeköti, a kacsák közül pedig az egyik hátrafelé néz. Mindkettőn ugyanaz a kérdés segít: szomszédos-e a két mező?
4. Írd bele a `save.json` fájlba, hogy `alma`, és indítsd el a játékot. Mit látsz a **Debugger** panelen?
5. A mentésbe kerüljön be az is, hány játszmát játszottál. Hová kell ehhez új tulajdonság, és hol nő eggyel?
6. Készíts egy harmadik skint, például éjszakait, sötét háttérrel és világos kígyóval. Egyetlen sor kód sem kell hozzá.

## Ellenőrizd

- ☐ Két gyors gombnyomás szűk kanyar, és nem a játék vége.
- ☐ Az alma soha nem a kígyó testén jelenik meg.
- ☐ A kígyó ráléphet arra a mezőre, amelyről a farka épp ellép.
- ☐ Szünetben semmi sem mozog, és a fordulások sem számítanak.
- ☐ Újrakezdéskor a sebesség is visszaáll.
- ☐ A rekord kilépés után is megmarad, és a mentés törlése után is elindul a játék.
- ☐ A skin szünetben is átváltható, és a következő indításkor is megmarad.
- ☐ El tudod mondani, miért nem kellett egyetlen `CollisionShape2D` sem.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| A tábla üres a szerkesztőben. | A `_Draw` csak futás közben hívódik meg. | Ez nem hiba. Futtasd a játékot. |
| A kígyó nem mozdul, hibaüzenet sincs. | Nem indul az óra, vagy hiányzik a `QueueRedraw`. | Nézd meg a `StartGame` és a `Step` metódust. |
| `Required object "p_texture" is null.`, és az alma nem látszik. | Üres a **Food Texture** mező. | Húzd rá az `apple.svg` képet. |
| `ArgumentOutOfRangeException` a `PlaceFood` metódusban | Nincs szabad mező. | Kell a `freeCells.Count == 0` feltétel. |
| Az első lépésnél vége a játéknak. | Fordított a sorrend: a fej előbb került a listába, és csak utána jött az ellenőrzés. | Az `Insert` az `if` után jöjjön. |
| `Attempted to divide by zero.` a `WearSkin` metódusban | Üres a **Skins** lista. | `Game` node, **Skins**: két elem, a két `.tres` fájllal. |
| A `BoardSkin` nincs a **Create New Resource** listában. | Kimaradt a `[GlobalClass]`, vagy nem fordítottál. | Pótold, és kattints a kalapácsra. |
| Az Inspectorban nem változik a skin, hiába írtad át. | Csak a scene-t mentetted, a skint nem. | Lemez ikon az Inspector tetején, **Save**. |
| `CS0104: 'FileAccess' is an ambiguous reference…` | A fájl elején ott a `using System.IO;` is. | Vedd ki. A Godot `FileAccess` osztálya kell, az ismeri a `user://` utat. |
| A rekord nem marad meg. | Nem hívódik meg a `Save`, vagy a `BestScore` nem `public`. | A `JsonSerializer` csak a nyilvános tulajdonságokat írja ki. |

## Ha tovább építenéd

- **Akadályok:** néhány mezőn fal áll. Egy `List<Vector2I>` elég hozzá, és egy-egy feltétel két helyen: a `Step` ne engedjen rájuk lépni, a `PlaceFood` pedig ne tegyen rájuk almát.
- **Aranyalma:** ritkán jelenik meg, öt pontot ér, de harminc ütem után eltűnik.
- **Két kígyó egy billentyűzeten:** a test, az irány és a sor egy külön `Snake` osztályba kerül, és abból kettő lesz.
- **Automatikus szünet:** ha a játékos másik ablakra vált, álljon meg az óra. A `_Notification` metódus és a `NotificationApplicationFocusOut` érték kell hozzá.
- **Pályák fájlból:** az akadályok helye JSON-ban, ahogy A Ködhágó oldalai.

## Merre tovább?

- [Custom drawing in 2D](https://docs.godotengine.org/en/4.8/tutorials/2d/custom_drawing_in_2d.html): vonal, kör, sokszög, szöveg a `_Draw` metódusban
- [Using InputEvent](https://docs.godotengine.org/en/4.8/tutorials/inputs/inputevent.html): milyen úton jut el egy gombnyomás a kódodig
- [File paths in Godot projects](https://docs.godotengine.org/en/4.8/tutorials/io/data_paths.html): a `res://` és a `user://`
- [Resources](https://docs.godotengine.org/en/4.8/tutorials/scripting/resources.html): a saját erőforrásokról bővebben
- [Saving games](https://docs.godotengine.org/en/4.8/tutorials/io/saving_games.html): mentés sok node-dal
- A következő fejezet: **5. A Ködhágó 2.** Visszatérünk az első játékhoz. A mágus ajtajában eldől, ki lesz a futárból: varázsló, zsivány, harcos vagy pap.
