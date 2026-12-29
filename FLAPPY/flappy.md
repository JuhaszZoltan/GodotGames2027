# 3. Flappy: dongó a ceruzák között

Egyetlen gomb, három másodperces kudarcok, és mégis mindenki újra megpróbálja. A Flappy Bird 2014 januárjának végén a legtöbbet letöltött ingyenes játék volt az App Store-ban, pedig egyetlen ember készítette, két-három nap alatt. Nálunk egy dongó repül radíros végű ceruzák között, egy négyzetrácsos füzetlapon.

![A kész játék](img/game.png)

A Pongban minden node ott volt a pályán az első pillanattól. Itt a ceruzák játék közben születnek és tűnnek el, és a scene-ek saját jelzésekkel beszélnek egymással. Erre a kettőre minden későbbi játékban szükséged lesz.

**C#-elemek, amelyek előkerülnek:**

- [`enum`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum)
- [tömbök](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/arrays) és a [`[]` gyűjteménykifejezés](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [`event` és feliratkozás (`+=`)](https://learn.microsoft.com/dotnet/csharp/programming-guide/events/how-to-subscribe-to-and-unsubscribe-from-events)
- [mintaillesztés (`is Bee bee`)](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [`static` tagok](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/static-classes-and-static-class-members)
- [`foreach`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements)
- [szöveg-interpoláció (`$"…"`)](https://learn.microsoft.com/dotnet/csharp/language-reference/tokens/interpolated)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **sprite** | Kép a játékban. A `Sprite2D` egy képet mutat, az `AnimatedSprite2D` képek sorozatát. |
| **`Area2D`** | Terület, amely érzékeli, ha belép valami, de nem állítja meg. |
| **saját signal** | Jelzés, amelyet te találsz ki. Aki feliratkozik rá, értesül róla. |
| **`PackedScene`** | Egy scene fájlja, mint adat. Bármikor készíthetsz belőle új példányt. |
| **`Timer`** | Óra, amely megadott időnként jelez. |
| **`Parallax2D`** | Réteg, amely a többitől eltérő sebességgel mozog, és a végtelenségig ismétli a képet. |
| **állapot** (state) | A játék egy szakasza, saját szabályokkal: várakozás, repülés, ütközés. |

## 3.1. A terv

- A dongó magától zuhan. A **Szóköz** vagy a **kattintás** egy szárnycsapás, amely fellendíti.
- A dongó nem megy előre. A ceruzák jönnek szembe, mi pedig azt látjuk, hogy repül.
- Ha ceruzának vagy a vonalzónak ütközik, vége. Minden rés egy pont.
- A játék megjegyzi a rekordot, amíg be nem zárod.

A játék három scene-ből áll, és így osztják fel a munkát:

![Ki kinek szól?](img/signals.svg)

Ez az elrendezés sok játékban bevált, és könnyű megjegyezni: **lefelé hívunk, felfelé jelzünk.** A `Game` ismeri a dongót és a ceruzákat, ezért közvetlenül hívhatja a metódusaikat. A dongó viszont nem tudja, milyen játékban repül. Csak annyit mond: „nekimentem valaminek”, és akit ez érdekel, feliratkozik rá.

Egyetlen nyíl mutat oldalra: a ceruza közvetlenül szól a dongónak. Megteheti, mert az ütközéskor a Godot épp a kezébe adja a dongót, nem kell megkeresnie.

**Mi nem kerül bele?** Gyorsulás, érmek, választható figura. A rekord mentése fájlba a következő fejezet témája.

## 3.2. Új projekt és beállítások

1. Hozz létre egy új projektet: **Project Name:** `Flappy`, **Renderer:** **Compatibility**.
2. A [mintaprojektből](flappy) másold át az `images`, a `fonts` és a `sounds` mappát.
3. **Project > Project Settings…**, **Display > Window**: az **Aspect** legyen **keep**, ahogy a Pongban.
4. Az **Input Map** fülön vedd fel a `flap` műveletet, és rendeld hozzá a **Szóközt**.
5. Kattints újra a `flap` sor végén a **+** jelre. A megnyíló ablakban kattints bele a **Listening for Input** mezőbe: ez a kattintás lesz a második esemény. Nyomj **OK**-t.

![Egy művelet, két esemény](img/input-map.png)

A kódban csak a `flap` név szerepel majd. Neki mindegy, hogy billentyűről vagy egérről érkezik.

## 3.3. A füzetlap

Legyen valami a képernyőn, mielőtt egyetlen sor kódot írnánk.

1. Új scene, a gyökere **2D Scene**, a neve `Game`. Mentsd el: `game.tscn`.
2. Tegyél alá egy `Parallax2D` node-ot, a neve `Paper`.
3. A `Paper` alá kerüljön egy `Sprite2D`. A **Texture** legyen az `images` mappa `paper.svg` fájlja (húzd rá a **FileSystem** ablakból), és az **Offset** részben kapcsold ki a **Centered** beállítást.
4. Jelöld ki a `Paper` node-ot. A **Repeat** részben a **Repeat Size** legyen `1152` és `0`, az **Autoscroll** `-60` és `0`.

Futtasd (**F5**, **Select Current**). A füzetlap lassan balra úszik, és soha nem ér véget. A `Repeat Size` mondja meg, mekkora lépésenként rajzolja ki újra a képet, az `Autoscroll` pedig a sebesség képpont/másodpercben. A trükk a képben van: a jobb széle pontosan illeszkedik a bal széléhez.

> **Miért kapcsoltuk ki a Centered beállítást?** Alapból a kép közepe kerül a node helyére. Háttérnél kényelmesebb, ha a bal felső sarka van a (0, 0) ponton.

## 3.4. A dongó

### A scene

1. Új scene, a gyökere `CharacterBody2D`, a neve `Bee`. Mentsd el: `bee.tscn`.
2. Kerüljön alá egy `CollisionShape2D`. A **Shape** mellett lévő nyílra kattintva válaszd a **CircleShape2D** típust, kattints rá, és a **Radius** legyen `24`.
3. Kerüljön a `Bee` alá egy `AnimatedSprite2D` is. Alul megnyílik a **SpriteFrames** panel.
4. A **FileSystem** ablakban jelöld ki a `bee-1.svg`, a `bee-2.svg` és a `bee-3.svg` fájlt, és húzd őket az üres **Animation Frames** területre. Utána húzd a végére még egyszer a `bee-2.svg` fájlt.
5. Az animációk fölött a sebesség legyen `16 FPS`, és kapcsold be az **Autoplay on Load** gombot (az **A** betűs címke).

![A szárnycsapás négy kockája](img/sprite-frames.png)

A szárny a négy kockán fent, középen, lent, majd megint középen van. Mivel az animáció ismétlődik (**Animation Looping**), folyamatos csapkodást látunk.

> **Az ütközési kör kisebb, mint a rajz.** A dongó csápja és fullánkja kilóg belőle. Ez szándékos: ha a csáp hegye miatt veszítesz, igazságtalannak érzed a játékot. Ha a csáp épp súrolja a ceruzát, és mégis megúszod, ügyesnek érzed magad.

### Zuhanás és szárnycsapás

Csatolj scriptet a `Bee` node-hoz ([`Bee.cs`](flappy/Bee.cs)):

```csharp
using Godot;

/// <summary>A dongó: zuhan, a szárnycsapástól fellendül.</summary>
public partial class Bee : CharacterBody2D
{
    [Export] private float _gravity = 1500f;
    [Export] private float _flapSpeed = 480f;

    private AnimatedSprite2D _sprite;

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity += Vector2.Down * _gravity * (float)delta;

        if (Input.IsActionJustPressed("flap"))
        {
            Velocity = Vector2.Up * _flapSpeed;
        }

        MoveAndSlide();

        // Felfelé menet az orrát emeli, zuhanás közben lefelé fordul.
        _sprite.RotationDegrees = Mathf.Clamp(Velocity.Y * 0.08f, -25f, 60f);
    }
}
```

A gravitáció egyetlen sor. A `_PhysicsProcess` másodpercenként 60-szor fut, és mindig hozzáad egy keveset a lefelé mutató sebességhez: 1500 / 60 = 25. Ennyi elég ahhoz, hogy a zuhanás egyre gyorsabb legyen.

![A dongó magassága és sebessége](img/flight.svg)

A szárnycsapás nem hozzáad a sebességhez, hanem **lecseréli**. Mindegy, mennyire zuhantál előtte, egy csapás mindig ugyanakkorát emel. Ettől kiszámítható az irányítás. Próbáld ki majd `Velocity +=` alakban is: gyors zuhanásból alig tudod megállítani.

A `MoveAndSlide` a `Velocity` alapján mozgatja a testet, és ha falba ütközik, végigcsúszik rajta. A `delta` szorzást magától elvégzi, a gravitációnál viszont nekünk kell.

Az utolsó sor a sebességből számol dőlésszöget. Csak a képet forgatjuk, a testet nem.

Illeszd be a dongót a `game.tscn` scene-be (**Ctrl+Shift+A**), a **Position** legyen `300` és `280`. Futtasd, és tartsd a levegőben.

## 3.5. A vonalzó

A talaj két részből áll. Az egyik látszik, a másiknak neki lehet menni.

1. A `Game` alá tegyél egy `Parallax2D` node-ot, a neve `Ruler`. A **Repeat Size** legyen `1200` és `0`, az **Autoscroll** `-240` és `0`.
2. Alá egy `Sprite2D`: a **Texture** a `ruler.svg`, a **Centered** kikapcsolva, a **Position** `0` és `576`.
3. A `Game` alá egy `StaticBody2D`, a neve `Floor`, a **Position** `576` és `612`.
4. A `Floor` alá egy `CollisionShape2D`, a **Size** `1152` és `72`.
5. Jelöld ki a `Floor` node-ot, és nyomj **Ctrl+D**-t. A másolat neve legyen `Ceiling`, a **Position** `576` és `-36`. Ez a láthatatlan plafon, hogy a dongó ne repülhessen ki felül.
6. Húzd a `Bee` node-ot a lista végére.

A vonalzó négyszer olyan gyors, mint a füzetlap. Ami közelebb van, gyorsabban suhan el, ami távolabb, lassabban. Ezt a hatást hívják **parallaxisnak**, és vonatablakból nézve te is láttad már.

A 6. lépés a sorrendről szól. A Godot fentről lefelé rajzolja ki a node-okat, ezért a listában lejjebb lévő takarja el a feljebb lévőt.

## 3.6. A ceruzák

![A ceruzapár felépítése](img/pencil-pair.svg)

### A scene

1. Új scene, a gyökere **2D Scene**, a neve `PencilPair`. Mentsd el: `pencil_pair.tscn`.
2. Alá egy `Area2D`, a neve `TopPencil`, a **Position** `0` és `-310`.
3. A `TopPencil` alá egy `Sprite2D`, a **Texture** a `pencil-red.svg`. Az **Offset** részben kapcsold be a **Flip V** beállítást, hogy a radír lefelé nézzen.
4. A `TopPencil` alá egy `CollisionShape2D`, a **Size** `84` és `420`.
5. Jelöld ki a `TopPencil` node-ot, és nyomj **Ctrl+D**-t. A másolat neve legyen `BottomPencil`, a **Position** `0` és `310`. A képén kapcsold ki a **Flip V** beállítást.

A scene kezdőpontja a rés közepe. Így elég egyetlen számot kisorsolnunk, a rés magasságát, és mindkét ceruza a helyére kerül.

> **Háttér: miért `Area2D`, és nem `StaticBody2D`?** A `StaticBody2D` megállítaná a dongót, ő pedig fennakadna a ceruza peremén. Az `Area2D` nem fal, hanem érzékelő: szól, ha belépett valaki, de átengedi. Nálunk a dongó ütközés után átesik a ceruzák előtt, és a vonalzóra pottyan.

### A mozgás

Csatolj scriptet a `PencilPair` node-hoz ([`PencilPair.cs`](flappy/PencilPair.cs)):

```csharp
using Godot;

/// <summary>Két ceruza egymás fölött. Balra csúszik, és eltűnik, ha kiért a képből.</summary>
public partial class PencilPair : Node2D
{
    [Export] private float _speed = 240f;
    [Export] private Texture2D[] _textures = [];

    private const float LeftLimit = -100f;

    public override void _Ready()
    {
        Texture2D texture = _textures[GD.RandRange(0, _textures.Length - 1)];
        GetNode<Sprite2D>("TopPencil/Sprite2D").Texture = texture;
        GetNode<Sprite2D>("BottomPencil/Sprite2D").Texture = texture;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Vector2.Left * _speed * (float)delta;

        if (Position.X < LeftLimit)
        {
            QueueFree();
        }
    }
}
```

Fordíts egyet, és jelöld ki a `PencilPair` node-ot. Az Inspectorban megjelent a **Textures**. A **FileSystem** ablakban jelöld ki mind a négy `pencil-…` képet, és húzd őket egyszerre erre a sorra.

![A ceruzapár és a négy lehetséges kép](img/pencil-scene.png)

A képen már a 3.10. pontban felvett `Gate` is ott van.

- A `GD.RandRange(0, 3)` a 0, 1, 2, 3 számok egyikét adja, mindkét határt beleértve. A tömb utolsó eleme a `Length - 1` helyen van, ezért kell a kivonás.
- A `QueueFree` törli a node-ot a gyerekeivel együtt, amint biztonságos. Enélkül minden elhagyott ceruza a memóriában maradna, és a gép a képernyőn kívül is számolna vele.

Próbáld ki: illessz be kézzel egy `pencil_pair.tscn` példányt a `game.tscn` scene-be, valahová a jobb szélre, és futtasd. A ceruza átúszik a képen, és minden indításnál más színű lehet. Utána **töröld ki a pályáról**, mert innentől a kód hozza létre őket.

## 3.7. Ceruzák futószalagon

1. A `Game` alá tegyél egy `Node2D` node-ot, a neve `Pencils`, és húzd a `Paper` alá, a `Ruler` fölé. Ebbe kerülnek a ceruzák. A sorrend miatt a füzetlap előtt, de a vonalzó mögött látszanak.
2. A `Game` alá egy `Timer`, a neve `PencilTimer`, a **Wait Time** `1.5`.
3. Csatolj scriptet a `Game` node-hoz ([`Game.cs`](flappy/Game.cs)):

```csharp
using Godot;

/// <summary>A játék menete: adagolja a ceruzákat, és kezeli a kezdést, a véget és az újrakezdést.</summary>
public partial class Game : Node2D
{
    [Export] private PackedScene _pencilPairScene;
    [Export] private float _highestGap = 160f;
    [Export] private float _lowestGap = 420f;

    private const float SpawnX = 1250f;

    private Node2D _pencils;
    private Timer _pencilTimer;

    public override void _Ready()
    {
        _pencils = GetNode<Node2D>("Pencils");
        _pencilTimer = GetNode<Timer>("PencilTimer");

        _pencilTimer.Timeout += AddPencilPair;
        _pencilTimer.Start();
    }

    private void AddPencilPair()
    {
        PencilPair pair = _pencilPairScene.Instantiate<PencilPair>();
        pair.Position = new Vector2(SpawnX, (float)GD.RandRange(_highestGap, _lowestGap));
        _pencils.AddChild(pair);
    }
}
```

4. Fordíts egyet, jelöld ki a `Game` node-ot, és a **FileSystem** ablakból húzd a `pencil_pair.tscn` fájlt a **Pencil Pair Scene** mezőre.

Új példány kódból mindig három lépés:

1. **`Instantiate`**: elkészül a scene egy másolata. Még nincs a fában, ezért nem látszik, és a `_Ready` sem futott le.
2. **Beállítás:** itt a helye. A képernyő 1152 széles, a ceruzák a 1250-nél, kívül születnek meg.
3. **`AddChild`**: bekerül a fába, lefut a `_Ready`, és elindul.

Másfél másodpercenként jön egy új pár, közben az előző 1,5 × 240 = 360 képpontot halad. Ez a két ceruza távolsága.

Futtasd, és közben nézz át a szerkesztőbe. A **Scene** ablak tetején megjelent egy **Remote** gomb. Ez a futó játék fáját mutatja: a `Pencils` alatt sorra születnek a ceruzapárok, és 1350 képpont után el is tűnnek. Ha valami „nem jelenik meg” a játékodban, itt nézd meg először, hogy létrejött-e egyáltalán.

![A Remote fül a futó játék fáját mutatja](img/remote.png)

A képen már a 3.9. pontban felvett `RestartTimer` is ott van.

Az első pár megkapja a scene nevét, a többinek a Godot ad egyedi nevet, például `@Node2D@4`. Ezzel nincs dolgod.

> **Tipikus hiba:** `NullReferenceException` az `AddPencilPair` metódusban. A **Pencil Pair Scene** mező üresen maradt. A kód hibátlan, az Inspectorban hiányzik az érték.

## 3.8. Ütközés

A dongó egyelőre szellem: átrepül mindenen. Most megtanul jelezni.

A `Bee.cs` elejére kerül a signal és egy új mező:

```csharp
[Signal] public delegate void CrashedEventHandler();
```

```csharp
private bool _hasCrashed;
```

A `_PhysicsProcess` két helyen változik: ütközés után nincs több szárnycsapás, és a talaj is ütközésnek számít.

```csharp
public override void _PhysicsProcess(double delta)
{
    Velocity += Vector2.Down * _gravity * (float)delta;

    if (!_hasCrashed && Input.IsActionJustPressed("flap"))
    {
        Velocity = Vector2.Up * _flapSpeed;
    }

    MoveAndSlide();

    // Felfelé menet az orrát emeli, zuhanás közben lefelé fordul.
    _sprite.RotationDegrees = Mathf.Clamp(Velocity.Y * 0.08f, -25f, 60f);

    if (IsOnFloor())
    {
        Crash();
    }
}
```

Az osztály végére:

```csharp
/// <summary>Vége a repülésnek: a dongó már csak zuhan. Másodszorra nem csinál semmit.</summary>
public void Crash()
{
    if (_hasCrashed)
    {
        return;
    }

    _hasCrashed = true;
    _sprite.Stop();
    EmitSignal(SignalName.Crashed);
}
```

A saját signal egy `delegate`, előtte a `[Signal]` jelöléssel. A `delegate` a jelzés alakját írja le: a zárójelbe az kerülne, amit a jelzés magával visz. A miénk nem visz semmit, ezért üres. A nevének `EventHandler` végződést kell adnod, a Godot viszont enélkül használja: `CrashedEventHandler` a neve a deklarációban, `Crashed` mindenhol máshol. Az `EmitSignal` küldi el, a `SignalName.Crashed` pedig megvéd az elgépeléstől.

A `_hasCrashed` azért kell, mert a dongó kétszer is ütközik: előbb a ceruzának, aztán a vonalzónak. Jelezni viszont csak egyszer szabad.

A ceruzák szólnak a dongónak. A `PencilPair.cs` fájlban a `_Ready` eleje két sorral bővül:

```csharp
public override void _Ready()
{
    GetNode<Area2D>("TopPencil").BodyEntered += OnPencilBodyEntered;
    GetNode<Area2D>("BottomPencil").BodyEntered += OnPencilBodyEntered;

    Texture2D texture = _textures[GD.RandRange(0, _textures.Length - 1)];
    GetNode<Sprite2D>("TopPencil/Sprite2D").Texture = texture;
    GetNode<Sprite2D>("BottomPencil/Sprite2D").Texture = texture;
}
```

Az osztály végére:

```csharp
private void OnPencilBodyEntered(Node2D body)
{
    if (body is Bee bee)
    {
        bee.Crash();
    }
}
```

A `BodyEntered` az `Area2D` beépített signalja, és átadja, ki lépett be. Megnézzük, hogy dongó-e, és ha igen, szólunk neki.

Futtasd, és repülj neki egy ceruzának. A dongó nem csapkod tovább, és lepottyan, a ceruzák viszont jönnek, mintha mi sem történt volna. A jelzés elment, csak még senki sem iratkozott fel rá. A dongó szempontjából ez nem hiba: ő szólt, a többi nem az ő dolga.

Iratkozzon fel a `Game`. Három új mező a `Game.cs` fájlban:

```csharp
private Bee _bee;
```

```csharp
private Parallax2D _paper;
private Parallax2D _ruler;
```

A `_Ready` és az új metódus:

```csharp
public override void _Ready()
{
    _bee = GetNode<Bee>("Bee");
    _pencils = GetNode<Node2D>("Pencils");
    _paper = GetNode<Parallax2D>("Paper");
    _ruler = GetNode<Parallax2D>("Ruler");
    _pencilTimer = GetNode<Timer>("PencilTimer");

    _bee.Crashed += OnBeeCrashed;
    _pencilTimer.Timeout += AddPencilPair;
    _pencilTimer.Start();
}

private void OnBeeCrashed()
{
    _pencilTimer.Stop();
    _paper.Autoscroll = Vector2.Zero;
    _ruler.Autoscroll = Vector2.Zero;

    foreach (Node pair in _pencils.GetChildren())
    {
        pair.SetPhysicsProcess(false);
    }
}
```

Ütközéskor nem jön több ceruza, megáll a két réteg, és a már kint lévő ceruzák `_PhysicsProcess` metódusát is kikapcsoljuk. Csak a dongó mozog tovább: leesik.

Futtasd, és ütközz neki valaminek. A világ megáll, de még nem lehet újrakezdeni.

## 3.9. Állapotok

Most a játék rögtön indul, és ütközés után örökre megáll. Négy szakasza kell, hogy legyen, mindegyikben mást jelent ugyanaz a gomb:

| Állapot | Mi történik? | Mit csinál a Szóköz? |
|---|---|---|
| `Waiting` | A dongó lebeg, a cetli a teendőt mutatja. | Elindítja a játékot. |
| `Flying` | Megy a játék. | Szárnycsapás. |
| `Crashed` | A dongó leesik, minden más áll. | Semmit. |
| `Finished` | A cetlin az eredmény. | Újrakezdi. |

A Pongban elég volt egy `bool`, mert két állapot volt. Négyhez az `enum` való: egyszerre pontosan egy érték lehet érvényes, és a neve elmondja, mi az.

![A játék menete](img/game-flow.svg)

Tedd mellé a Pong ábráját. A váz ugyanaz: várakozás, játék, eredmény, majd vissza az elejére. A nagy kör a játszmák ismétlődése, a belső a repülésé. A legtöbb játék így épül fel, csak a belső körbe kerül több.

> **Miért kell a `Crashed`?** Aki épp vadul nyomkodja a gombot, az ütközés utáni pillanatban is nyom még egyet. Ha rögtön újraindulna a játék, azt sem látná, mi történt. Ezért 0,8 másodpercig nem figyelünk a gombra.

Két lépésben építjük fel: előbb a várakozás és a repülés készül el, utána a vége és az újrakezdés.

### Várakozás és repülés

A dongó mostantól megvárja, amíg elindítják. A `Bee.cs` változásai:

```csharp
public override void _Ready()
{
    _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

    // A dongó az első szárnycsapásig egy helyben lebeg.
    SetPhysicsProcess(false);
}
```

A `_PhysicsProcess` metódusban a `Velocity = Vector2.Up * _flapSpeed;` sor helyére ez kerül:

```csharp
Flap();
```

És két új metódus:

```csharp
/// <summary>Elindítja a repülést, rögtön egy szárnycsapással.</summary>
public void StartFlying()
{
    SetPhysicsProcess(true);
    Flap();
}

private void Flap()
{
    Velocity = Vector2.Up * _flapSpeed;
}
```

A `SetPhysicsProcess(false)` kikapcsolja a node `_PhysicsProcess` hívását. Az animáció közben megy tovább, ezért a dongó lebegni látszik.

A `Game.cs` elejére az állapotok kerülnek, egyelőre csak kettő, a mezők végére pedig az, amelyikben épp vagyunk:

```csharp
private enum GameState { Waiting, Flying }
```

```csharp
private GameState _state = GameState.Waiting;
```

A `_Ready` végéről eltűnik a `_pencilTimer.Start();`, a másik két metódus új:

```csharp
public override void _Ready()
{
    _bee = GetNode<Bee>("Bee");
    _pencils = GetNode<Node2D>("Pencils");
    _paper = GetNode<Parallax2D>("Paper");
    _ruler = GetNode<Parallax2D>("Ruler");
    _pencilTimer = GetNode<Timer>("PencilTimer");

    _bee.Crashed += OnBeeCrashed;
    _pencilTimer.Timeout += AddPencilPair;
}

public override void _PhysicsProcess(double delta)
{
    if (_state == GameState.Waiting && Input.IsActionJustPressed("flap"))
    {
        StartFlying();
    }
}

private void StartFlying()
{
    _state = GameState.Flying;
    _bee.StartFlying();
    _pencilTimer.Start();
    AddPencilPair();
}
```

Az időzítőt most már a `StartFlying` indítja. Az első ceruzapárt külön kérjük, hogy ne kelljen rá másfél másodpercet várni.

Futtasd. A dongó lebeg, és az első gombnyomásra indul minden. Ütközés után még mindig nincs tovább.

### A cetli

1. A `Game` alá tegyél egy `Timer` node-ot, a neve `RestartTimer`. A **Wait Time** legyen `0.8`, és kapcsold be a **One Shot** beállítást, mert csak egyszer kell jeleznie.
2. A `Game` alá egy `CanvasLayer`, a neve `Hud`.
3. A `Hud` alá egy `PanelContainer`, a neve `Note`. A **Layout > Custom Minimum Size** legyen `340` és `220`, utána az anchor menüben válaszd a **Center** elrendezést. A **Transform > Rotation** legyen `-3`, hogy kézzel felragasztottnak tűnjön.
4. A **Theme Overrides > Styles > Panel** mellett válaszd a **StyleBoxFlat** típust, és kattints rá. A **BG Color** `ffe875`. A **Shadow** részben a **Size** `6`, az **Offset** `4` és `6`, a **Color** `3a2b4d40`. A színkód utolsó két jegye az átlátszóság, a `40` nagyjából negyed erejű árnyék.
5. A `Note` alá egy `Label`, a neve `MessageLabel`. A **Text** három sor: `Szóköz vagy`, `kattintás:`, `szárnycsapás`. Mindkét **Alignment** legyen **Center**. A **Theme Overrides** részben a **Font** a `TitanOne.ttf`, a **Font Size** `30`, a **Font Color** `3a2b4d`.
6. A `Note` és a `MessageLabel` kapjon egyedi nevet (**Access as Unique Name**).

### A vége és az újrakezdés

A `Game.cs` elején az állapotok listája teljes lesz:

```csharp
private enum GameState { Waiting, Flying, Crashed, Finished }
```

A többi `private` mező közé:

```csharp
private Timer _restartTimer;
private Label _messageLabel;
private PanelContainer _note;
```

Négy metódus bővül, és lesz egy új. A `_Ready` megkeresi az új node-okat, és az új időzítőre is feliratkozik:

```csharp
public override void _Ready()
{
    _bee = GetNode<Bee>("Bee");
    _pencils = GetNode<Node2D>("Pencils");
    _paper = GetNode<Parallax2D>("Paper");
    _ruler = GetNode<Parallax2D>("Ruler");
    _pencilTimer = GetNode<Timer>("PencilTimer");
    _restartTimer = GetNode<Timer>("RestartTimer");
    _messageLabel = GetNode<Label>("%MessageLabel");
    _note = GetNode<PanelContainer>("%Note");

    _bee.Crashed += OnBeeCrashed;
    _pencilTimer.Timeout += AddPencilPair;
    _restartTimer.Timeout += OnRestartTimerTimeout;
}
```

Ugyanaz a gomb az elején elindítja a játékot, a végén újrakezdi:

```csharp
public override void _PhysicsProcess(double delta)
{
    if (!Input.IsActionJustPressed("flap"))
    {
        return;
    }

    if (_state == GameState.Waiting)
    {
        StartFlying();
    }
    else if (_state == GameState.Finished)
    {
        GetTree().ReloadCurrentScene();
    }
}
```

Csak két állapottal foglalkozik. A `Flying` azért hiányzik belőle, mert repülés közben a dongó maga figyeli a gombot. A `Crashed` azért, mert akkor szándékosan senki.

Induláskor eltűnik a cetli, ütközéskor pedig elindul az új időzítő:

```csharp
private void StartFlying()
{
    _state = GameState.Flying;
    _note.Hide();
    _bee.StartFlying();
    _pencilTimer.Start();
    AddPencilPair();
}

private void OnBeeCrashed()
{
    _state = GameState.Crashed;
    _pencilTimer.Stop();
    _restartTimer.Start();
    _paper.Autoscroll = Vector2.Zero;
    _ruler.Autoscroll = Vector2.Zero;

    foreach (Node pair in _pencils.GetChildren())
    {
        pair.SetPhysicsProcess(false);
    }
}
```

Ha az is letelt, visszajön a cetli, más felirattal. Innentől lehet újrakezdeni:

```csharp
private void OnRestartTimerTimeout()
{
    _state = GameState.Finished;
    _messageLabel.Text = "Puff!\n\nSzóköz: újra";
    _note.Show();
}
```

A `ReloadCurrentScene` eldobja az egész scene-t, és tisztán újra betölti. A Pongban kézzel állítottunk vissza mindent. Ott ez két szám és egy labda volt, itt viszont a ceruzák, az időzítők, a rétegek és a dongó állapota is. Az újratöltésnél nem lehet semmit kifelejteni.

Futtasd. Ez már kerek játék, csak nem számolja, meddig jutottál.

## 3.10. Pontszám és rekord

### A kapu

1. A `pencil_pair.tscn` scene-ben a `PencilPair` alá tegyél egy `Area2D` node-ot, a neve `Gate`, a **Position** `43` és `0`.
2. Alá egy `CollisionShape2D`, a **Size** `10` és `200`.

A kapu láthatatlan, és a rés jobb szélén áll. Ha a dongó odaér, átjutott.

A `PencilPair.cs` elejére egy második signal, a `_Ready` metódusba egy újabb feliratkozás, az osztály végére egy metódus:

```csharp
[Signal] public delegate void PassedEventHandler();
```

```csharp
GetNode<Area2D>("Gate").BodyEntered += OnGateBodyEntered;
```

```csharp
private void OnGateBodyEntered(Node2D body)
{
    if (body is Bee)
    {
        EmitSignal(SignalName.Passed);
    }
}
```

Itt is megnézzük, ki lépett be. Ha valaki a **Highest Gap** vagy a **Lowest Gap** értékét úgy állítja át, hogy a kapu a plafonhoz vagy a vonalzóhoz ér, azok is „belépnek”, és ingyen pontot adnának.

### A felirat

A `game.tscn` scene-ben a `Hud` alá kerüljön egy `Label`, a neve `ScoreLabel`, a **Text** `0`. Az anchor menüben legyen **Top Wide**, a **Position** `y` értéke `24`, a **Size** `y` értéke `90`, a **Horizontal Alignment** **Center**. A **Theme Overrides** részben: **Font** `TitanOne.ttf`, **Font Size** `72`, **Font Outline Color** `3a2b4d`, **Outline Size** `20`. Kapjon egyedi nevet, és húzd a `Note` fölé, hogy a cetli takarja, ne fordítva.

### A számolás

A `Game.cs` új mezői:

```csharp
// A static mező az újratöltést is túléli.
private static int _bestScore;
```

```csharp
private Label _scoreLabel;
```

```csharp
private int _score;
```

A `_Ready` metódusba:

```csharp
_scoreLabel = GetNode<Label>("%ScoreLabel");
```

Az `AddPencilPair` feliratkozik minden új ceruzapár jelzésére, az eredményhirdetés pedig a rekordot is kiírja:

```csharp
private void AddPencilPair()
{
    PencilPair pair = _pencilPairScene.Instantiate<PencilPair>();
    pair.Position = new Vector2(SpawnX, (float)GD.RandRange(_highestGap, _lowestGap));
    pair.Passed += OnPencilPairPassed;
    _pencils.AddChild(pair);
}

private void OnPencilPairPassed()
{
    _score++;
    _scoreLabel.Text = _score.ToString();
}

private void OnRestartTimerTimeout()
{
    _state = GameState.Finished;
    _bestScore = Mathf.Max(_bestScore, _score);
    _messageLabel.Text = $"{_score} pont\nRekord: {_bestScore}\n\nSzóköz: újra";
    _note.Show();
}
```

![A cetlin az eredmény és a rekord](img/note.png)

> **Miért `static` a rekord?** A `ReloadCurrentScene` új `Game` objektumot hoz létre, a régi minden mezőjével együtt eltűnik. A pontszámnál ez épp jó, a rekordnál nem. A `static` mező nem az objektumhoz tartozik, hanem az osztályhoz, ezért megmarad, amíg a program fut. A kilépést viszont nem éli túl. Azt, hogyan kerül fájlba, a Snake fejezetben nézzük meg.

## 3.11. Hang

1. A `bee.tscn` scene-ben a `Bee` alá két `AudioStreamPlayer` kerül: `FlapSound` (`flap.wav`) és `CrashSound` (`crash.wav`).
2. A `game.tscn` scene-ben a `Game` alá egy, a neve `PointSound` (`point.wav`).

A lejátszást a Pongból már ismered: mező, kikeresés a `_Ready` metódusban, majd `Play()`. Próbáld meg egyedül beírni, mielőtt továbbolvasol.

A `Bee.cs` fájlban:

```csharp
private AudioStreamPlayer _flapSound;
private AudioStreamPlayer _crashSound;
```

```csharp
_flapSound = GetNode<AudioStreamPlayer>("FlapSound");
_crashSound = GetNode<AudioStreamPlayer>("CrashSound");
```

A `Flap` végére `_flapSound.Play();`, a `Crash` metódusban a `_sprite.Stop();` után `_crashSound.Play();` kerül.

A `Game.cs` fájlban:

```csharp
private AudioStreamPlayer _pointSound;
```

```csharp
_pointSound = GetNode<AudioStreamPlayer>("PointSound");
```

Az `OnPencilPairPassed` végére pedig `_pointSound.Play();`.

## Próbáld ki

1. Játssz tíz kört, és figyeld meg, mikor veszítesz. Túl korán vagy túl későn nyomsz?
2. Állítgasd a dongó **Gravity** és **Flap Speed** értékét. Melyik párosítással lesz nehézkes, és melyikkel ideges a repülés?
3. Szűkítsd a rést 200-ról 160-ra! Három node-ot kell átállítanod. Melyik az a három? (Az egyik a `Gate` alatti `CollisionShape2D`.)
4. Mi történik, ha a `Ruler` sebessége `-100`, a ceruzáké viszont marad 240? Miért zavaró?
5. Rajzolj saját ceruzát vagy akadályt, 96 × 420 képpontos képre, és vedd fel ötödiknek a **Textures** listába. A kódhoz nem kell nyúlnod.

## Ellenőrizd

- ☐ A dongó az első gombnyomásig egy helyben lebeg.
- ☐ A Szóköz és a kattintás is működik.
- ☐ Ceruzának, vonalzónak ütközve megáll a világ, és a dongó a vonalzóra esik.
- ☐ Ütközés után a gyors nyomkodás nem indítja újra a játékot, amíg meg nem jelenik a cetli.
- ☐ Minden rés pontosan egy pont.
- ☐ A rekord újrakezdés után is megmarad.
- ☐ A **Remote** fülön a `Pencils` alatt soha nincs négynél több pár.
- ☐ El tudod mondani, miért jelez a dongó, és miért nem ő állítja meg a ceruzákat.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `GD0201: The name of the delegate 'Bee.Crashed' must end with 'EventHandler'` | A signal nevéről lemaradt a végződés. | `CrashedEventHandler` |
| `NullReferenceException` az `AddPencilPair` metódusban | Üres a **Pencil Pair Scene** mező. | Húzd rá a `pencil_pair.tscn` fájlt. |
| `IndexOutOfRangeException` a `PencilPair._Ready` metódusban | Üres a **Textures** lista. | Húzd rá a négy ceruzaképet. |
| `The InputMap action "flap" doesn't exist.` | Nincs ilyen művelet, vagy elírtad. | **Project Settings > Input Map** |
| A dongó átrepül a ceruzákon. | Nincs feliratkozás a `BodyEntered` jelzésre, vagy hiányzik a `CollisionShape2D`. | Nézd meg a `PencilPair._Ready` metódusát, és futtasd **Visible Collision Shapes** mellett. |
| A ceruzák a vonalzó előtt látszanak. | A `Pencils` a `Ruler` alatt van a listában. | Húzd a `Paper` és a `Ruler` közé. |
| A dongó nem csapkod. | Nincs bekapcsolva az automatikus lejátszás. | **SpriteFrames** panel, **Autoplay on Load**. |

## Ha tovább építenéd

- **Gyorsulás:** tíz pontonként legyen gyorsabb minden. A ceruzák, a vonalzó és az időzítő értékét együtt kell változtatni.
- **Érmek a cetlin:** 10 pontnál bronz, 25-nél ezüst, 50-nél arany.
- **Mozgó ceruzák:** némelyik pár lassan föl-le jár. Elég a `PencilPair` helyét módosítani, a gyerekei vele mennek.
- **Virág a résben:** plusz egy pont annak, aki átrepül rajta. Egy új `Area2D` és egy harmadik signal.
- **Éjszakai füzetlap:** a `Paper` **Modulate** színével húsz pont fölött beesteledhet.

## Merre tovább?

- [Using signals](https://docs.godotengine.org/en/4.8/getting_started/step_by_step/signals.html) és [C# signals](https://docs.godotengine.org/en/4.8/tutorials/scripting/c_sharp/c_sharp_signals.html): a jelzések részletesen
- [Using Area2D](https://docs.godotengine.org/en/4.8/tutorials/physics/using_area_2d.html): mire jó még az érzékelő terület
- [2D sprite animation](https://docs.godotengine.org/en/4.8/tutorials/2d/2d_sprite_animation.html): animáció képsorozatból és sprite sheetből
- [2D Parallax](https://docs.godotengine.org/en/4.8/tutorials/2d/2d_parallax.html): több rétegű háttér
- A következő fejezet: **4. Snake**. A világ rácsra kerül, az idő pedig ütemekben telik.
