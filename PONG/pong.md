# 2. Pong: az első igazi játék

Két ütő, egy labda, és egy fél évszázados ötlet, amely ma is működik. Az Atari Pongja 1972-ben jelent meg, és az első igazán sikeres videojáték lett. Ketten játsszátok egy billentyűzeten, és ha épp nincs kivel, a gép is beáll ellenfélnek.

![A kész játék](img/game.png)

Itt mozog először valami a kezed alatt. Megtanulod kezelni a billentyűzetet, ütközéseket figyelni, és egy scene-t többször felhasználni. A következő fejezetek mindegyike ezekre épül.

**C#-elemek, amelyek előkerülnek:**

- [`const`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/const)
- [`struct` és az értéktípusok](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/value-types): a `Vector2` is ilyen
- [mintaillesztés (`is null`, `is Paddle paddle`)](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [cél szerinti típusú `new`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/new-operator)
- [feltételes operátor (`?:`)](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/conditional-operator)
- [típuskonverzió (`(float)delta`)](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/casting-and-type-conversions)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **input action** (bemeneti művelet) | Egy név, például `left_up`, amelyhez billentyűket rendelsz. A kód a nevet figyeli, nem a billentyűt. |
| **physics body** (fizikai test) | Olyan node, amely ütközni tud. |
| **`StaticBody2D`** | Test, amely nem mozog: fal, padló. |
| **`CharacterBody2D`** | Test, amelyet te mozgatsz kódból: szereplő, ütő. |
| **`CollisionShape2D`** | A test alakja. Enélkül a test nem ütközik semmivel. |
| **instance** (példány) | Egy scene felhasznált másolata egy másik scene-ben. |
| **normal** (normálvektor) | A felületre merőleges irány. Ebből számolható ki a visszapattanás. |
| **`CanvasLayer`** | Külön réteg a pontszámnak és a feliratoknak, a játéktér fölött. |

## 2.1. A terv

![A pálya mértani adatai](img/court.svg)

A koordináta-rendszer kezdőpontja a bal felső sarok, és az `y` **lefelé** nő. Ezt érdemes az elején megjegyezni, mert a matekórán fordítva volt. Egy node helyét a közepével adjuk meg, ezért van a felső fal `y` értéke 12-nél, a 24 magas fal felénél.

A szabályok:

- A bal ütő a **W** és **S**, a jobb a **fel** és **le** nyíl.
- A **Szóköz** indítja a labdát. Az kapja, aki az előző pontot elvesztette.
- A labda a falakról tükröződve pattan. Az ütőről viszont oda megy, ahová célzol: a szélével élesebben lősz.
- Minden ütés 5%-kal gyorsít.
- Aki előbb ér el 5 pontot, megnyeri a meccset.

**Mi nem kerül bele?** Menü, zene, nehézségi szint. A fejezet végén kapsz ötleteket, mivel bővítsd.

## 2.2. Új projekt és beállítások

1. Hozz létre egy új projektet: **Project Name:** `Pong`, **Renderer:** **Compatibility**.
2. A [mintaprojektből](pong) másold át a `fonts` és a `sounds` mappát a saját projekted mappájába.
3. Nyisd meg a **Project > Project Settings…** ablakot. A **General** fülön írd a keresőbe, hogy `clear color`. A **Rendering > Environment** oldalon a **Default Clear Color** legyen `0f1219`. Ez a játék háttérszíne.
4. A keresőbe most ezt írd: `stretch`. A **Display > Window** oldalon az **Aspect** legyen **keep**.

A **keep** megtartja a képarányt. Ha a játékos átméretezi az ablakot, a pálya vele nő, és fekete csíkok kerülnek mellé. A kalandkönyvnél jó volt, hogy a felület kitölti a helyet. Itt nem lenne az, mert a pálya széle számít.

### Billentyűk helyett műveletek

A kódba írhatnánk, hogy „ha a W le van nyomva”. Ehelyett műveleteket hozunk létre, és azokhoz rendelünk billentyűt. Így ugyanaz a kód mozgatja mindkét ütőt, és egy billentyű cseréjéhez nem kell a kódhoz nyúlni.

1. A **Project Settings** ablakban válts az **Input Map** fülre.
2. Az **Add New Action** mezőbe írd be: `left_up`, majd nyomj **Entert**.
3. A `left_up` sor végén kattints a **+** jelre. A megnyíló ablakban nyomd meg a **W** billentyűt, majd kattints az **OK** gombra.

![A W billentyű hozzárendelése](img/key-event.png)

4. Vedd fel ugyanígy a többit:

| Művelet | Billentyű |
|---|---|
| `left_up` | W |
| `left_down` | S |
| `right_up` | fel nyíl |
| `right_down` | le nyíl |
| `serve` | Szóköz |

![A kész Input Map](img/input-map.png)

> **Háttér:** a **Physical** azt jelenti, hogy a Godot a billentyű helyét jegyzi meg, nem a rajta lévő betűt. Egy francia billentyűzeten a W helyén Z van, a játék mégis ugyanazzal a gombbal irányítható. Ez akkor jó, ha a *hely* számít. Ha a *betű* számít, mert például ki is írod a képernyőre, hogy „Z: vissza”, akkor a dialógus alján a **Physical Keycode** helyett a **Keycode (Latin Equivalent)** kell.

## 2.3. Az ütő

Két ütő lesz, de csak egyszer építjük meg. Az ütő külön scene-t kap, a pályára pedig kétszer tesszük fel.

1. A **Create Root Node** alatt kattints az **Other Node** gombra, és válaszd a `CharacterBody2D` típust. Nevezd át: `Paddle`.
2. Adj hozzá (**Ctrl+A**) egy `CollisionShape2D` node-ot. Az Inspectorban a **Shape** mellett már ott van egy **RectangleShape2D**. Kattints rá, és a **Size** legyen `x: 20`, `y: 120`.
3. Jelöld ki újra a `Paddle` node-ot, és adj hozzá egy `ColorRect` node-ot is. Ez fog látszani. A **Layout > Transform** részben a **Size** legyen `20` és `120`, a **Position** `-10` és `-60`.
4. Mentsd el (**Ctrl+S**): `paddle.tscn`.

A `ColorRect` helyét a bal felső sarkával adod meg, ezért kell a méret felével eltolni. Így kerül az ütő közepe a scene kezdőpontjába.

![Az ütő scene-je. Jobb oldalt már a script beállításai is látszanak.](img/paddle-scene.png)

> **Tipikus hiba:** a `CollisionShape2D` és a `ColorRect` mérete két külön adat. Az egyik az, aminek a labda nekimegy, a másik az, amit látsz. Ha eltérnek, a labda a levegőről pattan vissza. A **Debug > Visible Collision Shapes** bekapcsolva futás közben is megmutatja az ütközési alakokat.

Csatolj scriptet a `Paddle` node-hoz ([`Paddle.cs`](pong/Paddle.cs)), és cseréld le a tartalmát:

```csharp
using Godot;

/// <summary>Egy ütő, amely fel és le mozog a pályán.</summary>
public partial class Paddle : CharacterBody2D
{
    [Export(PropertyHint.InputName)] private StringName _upAction = "left_up";
    [Export(PropertyHint.InputName)] private StringName _downAction = "left_down";
    [Export] private float _speed = 500f;

    private const float TopLimit = 112f;
    private const float BottomLimit = 536f;

    public override void _PhysicsProcess(double delta)
    {
        float direction = Input.GetAxis(_upAction, _downAction);
        float newY = Position.Y + direction * _speed * (float)delta;
        Position = new Vector2(Position.X, Mathf.Clamp(newY, TopLimit, BottomLimit));
    }
}
```

Három dolog új benne:

- **`Input.GetAxis`**: két műveletből egy számot csinál. Ha csak az első van lenyomva, −1, ha csak a második, 1, ha egyik sem vagy mindkettő, 0. Mivel az `y` lefelé nő, a −1 jelenti a felfelét.
- **`_PhysicsProcess`**: ugyanaz a szerepe, mint a `_Process` metódusnak, de nem képkockánként fut, hanem másodpercenként mindig 60-szor. Ami ütközik, azt itt mozgatjuk.
- **`Mathf.Clamp`**: két határ közé szorítja az értéket. A 112 így jön ki: 24 a fal, 28 a rés, 60 az ütő fele. A rést szándékosan hagytuk meg: a 20 képpontos labda elfér benne, ezért nem szorul be az ütő és a fal közé.

Az `[Export(PropertyHint.InputName)]` ugyanaz az `[Export]`, amelyet a bevezetőben láttál, csak itt az Inspector nem üres mezőt ad, hanem listát a műveletekről. Fordíts egyet (kalapács ikon), és meg is jelenik.

> **Tipikus hiba:** a `Position.Y = newY;` nem fordul le (`CS1612`). A `Vector2` `struct`, a `Position` tulajdonság pedig a *másolatát* adja vissza. A másolatot hiába módosítanád. Ezért adunk a `Position` tulajdonságnak egy teljesen új vektort.

Próbáld ki magában az ütőt: **F6** a megnyitott scene-t futtatja. Az ütő fele kilóg a bal szélen, de a W és az S már mozgatja.

## 2.4. A pálya

Nyiss egy új scene-t (**Scene > New Scene**), a gyökere **2D Scene** legyen, a neve `Game`. Mentsd el: `game.tscn`.

### A falak

1. A `Game` alá tegyél egy `StaticBody2D` node-ot, a neve `TopWall`. A **Transform > Position** legyen `576` és `12`.
2. A `TopWall` alá kerüljön egy `CollisionShape2D`, a **Size** legyen `1152` és `24`.
3. A `TopWall` alá kerüljön egy `ColorRect` is: a **Color** `6b7488`, a **Size** `1152` és `24`, a **Position** `-576` és `-12`.
4. Jelöld ki a `TopWall` node-ot, és nyomj **Ctrl+D**-t. A másolat neve legyen `BottomWall`, a **Position** `y` értéke pedig `636`.

### A két ütő

1. Jelöld ki a `Game` node-ot, és kattints a láncszem ikonra (**Instantiate Child Scene**, **Ctrl+Shift+A**). Válaszd a `paddle.tscn` fájlt.

![Kész scene beillesztése](img/instantiate.png)

2. Nevezd át: `LeftPaddle`. A **Position** legyen `48` és `324`. A **Visibility > Modulate** színe `5cd6c7`.
3. Illeszd be még egyszer. Ennek a neve `RightPaddle`, a **Position** `1104` és `324`, a **Modulate** `ffa84d`.
4. A `RightPaddle` Inspectorában, legfelül: az **Up Action** legyen `right_up`, a **Down Action** `right_down`.

A **Modulate** megszorozza a node és a gyerekei színét. A fehér ütőből így lesz színes, és a `paddle.tscn` fájlhoz nem kellett hozzányúlni.

Futtasd a játékot (**F5**, majd **Select Current**). Mindkét ütő mozog, egymástól függetlenül.

> **Miért jó ez?** Ha holnap 140 magas ütőt szeretnél, egyetlen helyen, a `paddle.tscn` fájlban írod át, és mindkét példány követi. Ami példányonként eltér (hely, szín, billentyűk), azt a pályán állítod be. Az eltérő értékek mellett az Inspectorban egy visszaállító nyíl jelenik meg.

## 2.5. A labda

1. Új scene, a gyökere `CharacterBody2D`, a neve `Ball`.
2. Kerüljön alá egy `CollisionShape2D`. Az alapméret, a 20 × 20, most épp jó.
3. Kerüljön alá egy `ColorRect`: a **Size** `20` és `20`, a **Position** `-10` és `-10`.
4. Mentsd el: `ball.tscn`.
5. Csatolj hozzá scriptet ([`Ball.cs`](pong/Ball.cs)):

```csharp
using Godot;

/// <summary>A labda: egyenesen repül, és visszapattan mindenről, aminek nekimegy.</summary>
public partial class Ball : CharacterBody2D
{
    public override void _Ready()
    {
        Velocity = new Vector2(450f, 200f);
    }

    public override void _PhysicsProcess(double delta)
    {
        KinematicCollision2D collision = MoveAndCollide(Velocity * (float)delta);

        if (collision is not null)
        {
            Velocity = Velocity.Bounce(collision.GetNormal());
        }
    }
}
```

6. Illeszd be a labdát a `game.tscn` scene-be, a **Position** legyen `576` és `324`. Futtasd.

A labda pattog a falak és az ütők között. A `MoveAndCollide` elmozdítja a testet, és megáll, ha közben nekimegy valaminek. Ilyenkor visszaadja az ütközés adatait, egyébként `null` az eredmény. A `Velocity` a test beépített tulajdonsága: merre és milyen gyorsan megy, képpont/másodpercben.

> **Háttér: miért nem `RigidBody2D`?** Az a node a valódi fizikát utánozza: tömege van, lassul, forog, és a motor mozgatja. Egy biliárdgolyóhoz jó. A Pong labdája nem ilyen, soha nem lassul le, és pontosan úgy kell pattannia, ahogy mi akarjuk. Ezért mi mozgatjuk.

## 2.6. Visszaütés

Játssz pár labdamenetet. Hamar unalmas lesz: a labda mindig ugyanabban a két szögben pattan, és teljesen mindegy, hogyan ütsz bele. Az eredeti játékban az volt az ötlet, hogy az ütő különböző pontjai más irányba lőnek.

![A kétféle visszapattanás](img/bounce.svg)

A `Ball.cs` elejére új mezők kerülnek:

```csharp
[Export] private float _speedUp = 1.05f;

private const float HalfPaddleHeight = 60f;
private const float DistanceFromPaddle = 21f;
```

A `_PhysicsProcess` megkérdezi, minek ment neki a labda:

```csharp
public override void _PhysicsProcess(double delta)
{
    KinematicCollision2D collision = MoveAndCollide(Velocity * (float)delta);

    if (collision is null)
    {
        return;
    }

    if (collision.GetCollider() is Paddle paddle)
    {
        BounceFromPaddle(paddle);
    }
    else
    {
        Velocity = Velocity.Bounce(collision.GetNormal());
    }
}
```

Az osztály végére pedig ez kerül:

```csharp
private void BounceFromPaddle(Paddle paddle)
{
    // Az ütő közepétől számítva hol talált el? -1: a tetején, 1: az alján.
    float offset = (Position.Y - paddle.Position.Y) / HalfPaddleHeight;
    float directionX = Mathf.Sign(Position.X - paddle.Position.X);

    Velocity = new Vector2(directionX, offset).Normalized() * Velocity.Length() * _speedUp;

    // Kitesszük az ütő elé, különben a mozgó ütő a szélével többször is eltalálná.
    Position = new Vector2(paddle.Position.X + directionX * DistanceFromPaddle, Position.Y);
}
```

A számolás négy lépés:

1. Az `offset` megmondja, az ütő melyik részén talált a labda. A két középpont különbségét elosztjuk az ütő magasságának felével, így nagyjából −1 és 1 közötti számot kapunk.
2. A `directionX` a labda oldala az ütőhöz képest: a bal ütőről jobbra kell mennie, a jobbról balra.
3. A kettőből lesz az irány. A `Normalized` egységnyi hosszúra állítja, különben a ferde labda gyorsabb lenne az egyenesnél. Ezt szorozzuk a mostani sebességgel és a gyorsítással.
4. A labdát kitesszük az ütő elé. A 21 képpont a két félszélesség (10 + 10) és egy ráadás.

> **Miért kell a 4. lépés?** Az ütő is mozog. Ha épp ráhúzod a labdára, a következő lépésben megint összeérnek, és a labda „ragadna”. A kipróbáláskor enélkül egyetlen ütésből tizenhárom ütközés is lett, és mindegyik gyorsított 5%-ot.

Futtasd, és próbálj célozni. Ha elengeded a labdát, még eltűnik örökre. Most ezt javítjuk.

## 2.7. Pontszám és adogatás

### A feliratok

A `game.tscn` scene-ben tegyél a `Game` alá egy `CanvasLayer` node-ot, a neve `Hud` (*heads-up display*, a játék közben látható kijelző). Alá három `Label` kerül:

| Node | Text | Hely | Igazítás | Betűméret |
|---|---|---|---|---|
| `LeftScoreLabel` | `0` | **Position** `376`, `60`, **Size** `100`, `70` | **Horizontal Alignment:** Right | 64 |
| `RightScoreLabel` | `0` | **Position** `676`, `60`, **Size** `100`, `70` | Left | 64 |
| `MessageLabel` | `Szóköz: adogatás` | előbb az anchor menüben **Bottom Wide**, utána **Size** `y: 90`, végül **Position** `y: 468` | Center | 24 |

A betűtípust mindháromnál a **Theme Overrides** részben állítod be: **Fonts > Font** a `PressStart2P.ttf`, a méret pedig a **Font Sizes > Font Size**. Ez egy 8 × 8-as rácsra rajzolt betűtípus, ezért a 8 többszöröseinél a legélesebb.

Jelöld ki a három feliratot, és kapcsold be rajtuk az **Access as Unique Name** beállítást.

![A kész felület. A képen a 2.9. és a 2.10. pont beállításai is látszanak.](img/hud.png)

### A labda elindítása és visszaállítása

Mostantól nem a labda indítja saját magát, hanem a játék. A `Ball.cs` mezői közé kerüljön be ez a kettő:

```csharp
[Export] private float _startSpeed = 450f;
```

```csharp
private Vector2 _startPosition;
```

A `_Ready` már csak megjegyzi, hol volt a labda a pályán:

```csharp
public override void _Ready()
{
    _startPosition = Position;
}
```

És két új metódus, ezúttal `public`, mert kívülről hívjuk őket:

```csharp
/// <summary>Középről elindítja a labdát. Az irány -1: balra, 1: jobbra.</summary>
public void Serve(float directionX)
{
    float directionY = (float)GD.RandRange(-0.6, 0.6);
    Velocity = new Vector2(directionX, directionY).Normalized() * _startSpeed;
}

/// <summary>Visszateszi a labdát középre, és megállítja.</summary>
public void Reset()
{
    Position = _startPosition;
    Velocity = Vector2.Zero;
}
```

### A meccs

A pontszámot a `Game` tartja számon, nem a labda. A labda dolga a repülés, a játékszabály máshová tartozik. Csatolj scriptet a `Game` node-hoz ([`Game.cs`](pong/Game.cs)). Hosszabb lesz az eddigieknél, ezért három darabban írjuk meg. Az első az osztály, a mezőivel:

```csharp
using Godot;

/// <summary>A meccs: figyeli a labdát, számolja a pontokat, és kezeli az adogatást.</summary>
public partial class Game : Node2D
{
    private const float CourtWidth = 1152f;

    private Ball _ball;
    private Label _leftScoreLabel;
    private Label _rightScoreLabel;
    private Label _messageLabel;

    private int _leftScore;
    private int _rightScore;
    private float _serveDirection = 1f;
    private bool _isPlaying;

    public override void _Ready()
    {
        _ball = GetNode<Ball>("Ball");
        _leftScoreLabel = GetNode<Label>("%LeftScoreLabel");
        _rightScoreLabel = GetNode<Label>("%RightScoreLabel");
        _messageLabel = GetNode<Label>("%MessageLabel");
    }
}
```

A játék mindig két állapot egyikében van: vagy adogatásra vár, vagy megy a labdamenet. Ezt az `_isPlaying` tárolja. Várakozáskor csak a Szóközt figyeljük, labdamenetnél csak azt, kiment-e a labda. Ez a metódus a `_Ready` alá kerül, az osztály záró kapcsos zárójele elé:

```csharp
public override void _PhysicsProcess(double delta)
{
    if (!_isPlaying)
    {
        if (Input.IsActionJustPressed("serve"))
        {
            StartRound();
        }

        return;
    }

    if (_ball.Position.X < 0f)
    {
        _rightScore++;
        EndRound(-1f);
    }
    else if (_ball.Position.X > CourtWidth)
    {
        _leftScore++;
        EndRound(1f);
    }
}
```

Az `IsActionJustPressed` csak abban a pillanatban igaz, amikor a billentyűt lenyomják. A nyomva tartást az `IsActionPressed` jelzi.

Végül a két állapot közötti váltás, és az állás kiírása:

```csharp
private void StartRound()
{
    _isPlaying = true;
    _messageLabel.Text = "";
    _ball.Serve(_serveDirection);
}

private void EndRound(float nextServeDirection)
{
    _isPlaying = false;
    _serveDirection = nextServeDirection;
    _ball.Reset();
    ShowScore();
    _messageLabel.Text = "Szóköz: adogatás";
}

private void ShowScore()
{
    _leftScoreLabel.Text = _leftScore.ToString();
    _rightScoreLabel.Text = _rightScore.ToString();
}
```

Az `EndRound` azt is megjegyzi, merre induljon a következő labda: aki a pontot kapta, attól el.

Futtasd. Ez már egy teljes játék, csak soha nincs vége.

## 2.8. A meccs vége

![A meccs folyamata](img/match-flow.svg)

A `Game.cs` elejére, az első mező:

```csharp
[Export] private int _pointsToWin = 5;
```

A `StartRound` lenullázza az állást, ha az előző labdával vége lett a meccsnek:

```csharp
private void StartRound()
{
    if (_leftScore == _pointsToWin || _rightScore == _pointsToWin)
    {
        _leftScore = 0;
        _rightScore = 0;
        ShowScore();
    }

    _isPlaying = true;
    _messageLabel.Text = "";
    _ball.Serve(_serveDirection);
}
```

Az `EndRound` pedig megnézi, megvan-e valakinek az öt pont:

```csharp
private void EndRound(float nextServeDirection)
{
    _isPlaying = false;
    _serveDirection = nextServeDirection;
    _ball.Reset();
    ShowScore();

    if (_leftScore == _pointsToWin)
    {
        _messageLabel.Text = "A bal oldali játékos nyert!\n\nSzóköz: új meccs";
    }
    else if (_rightScore == _pointsToWin)
    {
        _messageLabel.Text = "A jobb oldali játékos nyert!\n\nSzóköz: új meccs";
    }
    else
    {
        _messageLabel.Text = "Szóköz: adogatás";
    }
}
```

Új állapotot nem kellett bevezetni. A meccs végén a játék ugyanúgy a Szóközre vár, csak más a felirat.

![Vége a meccsnek](img/won.png)

## 2.9. Hang

A hangot egy `AudioStreamPlayer` node játssza le.

1. A `ball.tscn` scene-ben tegyél egyet a `Ball` alá, a neve `HitSound`. A **Stream** legyen a `sounds` mappa `hit.wav` fájlja (húzd rá a **FileSystem** ablakból).
2. A `game.tscn` scene-ben tegyél egyet a `Game` alá, a neve `ScoreSound`, a **Stream** a `score.wav`.

A `Ball.cs` fájlban három sor kell. Egy mező, a kikeresése a `_Ready` végén, és a lejátszása a `_PhysicsProcess` végén:

```csharp
private AudioStreamPlayer _hitSound;
```

```csharp
_hitSound = GetNode<AudioStreamPlayer>("HitSound");
```

```csharp
_hitSound.Play();
```

A `Game.cs` fájlban ugyanígy, a lejátszás az `EndRound` metódusban a `_ball.Reset();` alá kerül:

```csharp
private AudioStreamPlayer _scoreSound;
```

```csharp
_scoreSound = GetNode<AudioStreamPlayer>("ScoreSound");
```

```csharp
_scoreSound.Play();
```

> **Egyetlen tizedmásodperc is sokat számít.** Kapcsold ki egy percre a hangot, és játssz úgy. Az ütés ugyanaz, mégis erőtlen. A legtöbb játék ettől érződik jónak: minden cselekvésre azonnal érkezik valami visszajelzés.

## 2.10. A középvonal

A szaggatott vonalhoz nem kell kép, sem húsz `ColorRect`. A node-ok rajzolni is tudnak. A `Game.cs` elejére még egy állandó:

```csharp
private const float CourtHeight = 648f;
```

A `_Ready` alá pedig:

```csharp
public override void _Draw()
{
    Vector2 top = new(CourtWidth / 2f, 0f);
    Vector2 bottom = new(CourtWidth / 2f, CourtHeight);
    DrawDashedLine(top, bottom, new Color(1f, 1f, 1f, 0.35f), 6f, 18f);
}
```

A `_Draw` nem fut le minden képkockában. A Godot egyszer meghívja, megjegyzi az eredményt, és azt mutatja. Ha a rajznak változnia kell, a `QueueRedraw` kér újat. A szülő rajza a gyerekei alá kerül, ezért megy a labda a vonal fölött.

A vonal áthalad a feliraton. Jelöld ki a `MessageLabel` node-ot, és a **Theme Overrides** részben adj neki háttérszínű körvonalat: **Colors > Font Outline Color** `0f1219`, **Constants > Outline Size** `16`.

## 2.11. Az ütők maguktól is játszanak

Ha nincs kivel játszanod, játsszon a gép. Ehhez nem kell menü: minden ütő magától mozog, amíg valaki hozzá nem nyúl. Az első **W** vagy **S** után a bal, az első nyíl után a jobb ütő a meccs végéig csak a billentyűkre hallgat.

| Ki nyúl a billentyűkhöz? | Mi történik? |
|---|---|
| Senki. | A gép önmaga ellen játszik. |
| Csak az egyik oldal. | Te a gép ellen. |
| Mindkét oldal. | Ketten egymás ellen. |

A `Paddle.cs` elején az `[Export]` mezők közé két új sor kerül, az állandók alá pedig egy harmadik:

```csharp
[Export] private float _computerSpeed = 300f;
[Export] private Ball _followedBall;
```

```csharp
private bool _isHuman;
```

A `_PhysicsProcess` most már két forrásból kaphat irányt, ezért átalakul. Alá két új metódus kerül:

```csharp
public override void _PhysicsProcess(double delta)
{
    float direction = Input.GetAxis(_upAction, _downAction);

    if (direction != 0f)
    {
        _isHuman = true;
    }

    float speed = _isHuman ? direction * _speed : GetComputerDirection() * _computerSpeed;
    float newY = Position.Y + speed * (float)delta;
    Position = new Vector2(Position.X, Mathf.Clamp(newY, TopLimit, BottomLimit));
}

/// <summary>Visszaadja az ütőt a gépnek, amíg valaki újra hozzá nem nyúl.</summary>
public void GiveToComputer()
{
    _isHuman = false;
}

/// <summary>-1: felfelé, 0: áll, 1: lefelé. A labda magasságát követi.</summary>
private float GetComputerDirection()
{
    float distance = _followedBall.Position.Y - Position.Y;
    return Mathf.Abs(distance) < 20f ? 0f : Mathf.Sign(distance);
}
```

Az `_isHuman` billentyűnyomásra igaz lesz, és az is marad. Hiába engeded el a gombot, az ütő megáll, és vár rád, a gép nem veszi vissza. Visszaadni csak a `GiveToComputer` tudja, azt pedig az új meccs elején a `Game` hívja meg. A `Game.cs` mezői közé:

```csharp
private Paddle _leftPaddle;
private Paddle _rightPaddle;
```

A `_Ready` metódusba, a labda sora alá:

```csharp
_leftPaddle = GetNode<Paddle>("LeftPaddle");
_rightPaddle = GetNode<Paddle>("RightPaddle");
```

A `StartRound` pedig így bővül:

```csharp
private void StartRound()
{
    if (_leftScore == _pointsToWin || _rightScore == _pointsToWin)
    {
        _leftScore = 0;
        _rightScore = 0;
        ShowScore();
        _leftPaddle.GiveToComputer();
        _rightPaddle.GiveToComputer();
    }

    _isPlaying = true;
    _messageLabel.Text = "";
    _ball.Serve(_serveDirection);
}
```

Fordíts egyet, majd a `game.tscn` scene-ben jelöld ki a `RightPaddle` node-ot. A **Followed Ball** mellett az **Assign…** gombbal válaszd ki a `Ball` node-ot. Tedd meg ugyanezt a `LeftPaddle` node-dal is.

![A jobb oldali ütő beállításai](img/followed-ball.png)

A gép a labda magasságát követi, ennél egyszerűbb ellenfél nincs. A tökéletes ellenfél viszont unalmas, mert legyőzhetetlen, ezért a **Computer Speed** kisebb, mint a te sebességed: az éles és a már felgyorsult labdákat nem éri utol. A 20 képpontos holtsáv azért kell, hogy a cél körül ne remegjen föl-le.

> **Vedd észre:** az `[Export]` nemcsak számot és szöveget tud, hanem másik node-ot is. Az ütőnek nem kell tudnia, hol van a labda a fában, a pálya összeállítója köti össze őket. Ez a módszer a legtöbb játékban előkerül majd.

## Próbáld ki

1. Indíts egy meccset, és a Szóközön kívül ne nyúlj semmihez: a gép önmagával játszik, neked csak az adogatásokat kell elindítanod. Aztán menet közben vedd át az egyik ütőt, végül hívj valakit a másikhoz.
2. Állítgasd a `Ball` **Start Speed** és **Speed Up** értékét. Hol van az a pont, ahol még izgalmas, de már majdnem játszhatatlan?
3. Vedd fel az **Input Map** fülön a `serve` művelethez az **Entert** is. A kódhoz nem kell nyúlnod.
4. Legyen kisebb mindkét ütő! Hány helyen kell átírnod a méretet? (Hat szám van: három a scene-ben, három a kódban. Melyik marad ki könnyen?) Csak az egyiket így nem tudod kicsinyíteni, mert a két példány ugyanazt az alakot és ugyanazokat az állandókat használja.
5. Írd át úgy, hogy a győzelemhez legalább két pont előny kelljen.

## Ellenőrizd

- ☐ Mindkét ütő megáll a falnál, és egyik sem lóg ki a pályáról.
- ☐ Az ütő szélével eltalált labda élesebben megy, mint a közepével.
- ☐ A labda ütésről ütésre gyorsul, új adogatásnál viszont az eredeti sebességről indul.
- ☐ Az adogatás mindig ahhoz megy, aki az előző pontot elvesztette.
- ☐ Öt pontnál megjelenik a győztes, és a Szóköz tiszta lappal kezd új meccset.
- ☐ Az ütők maguktól mozognak, de az első billentyűnyomás után a meccs végéig csak rád hallgatnak. Új meccsnél megint a gépé mindkettő.
- ☐ Átméretezett ablakban is látszik a teljes pálya.
- ☐ El tudod mondani, miért külön scene az ütő, és miért nem a labda számolja a pontokat.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `CS1612: Cannot modify the return value of 'Node2D.Position'…` | A `Position` egyik tagját próbálod átírni. | `Position = new Vector2(Position.X, newY);` |
| `The InputMap action "left_up" doesn't exist.` | Nincs ilyen művelet, vagy elírtad. | **Project Settings > Input Map**. A név betűre egyezzen. |
| Mindkét ütő ugyanarra a billentyűre mozog. | A `RightPaddle` az alapértékekkel fut. | Az Inspectorban állítsd be: **Up Action** `right_up`, **Down Action** `right_down`. |
| Az ütő nem mozdul, hibaüzenet sincs. | Nincs script a node-on, vagy nem mentetted a scene-t. | A `Paddle` mellett ott a script ikonja? Mentsd mindet: **Ctrl+Shift+Alt+S**. |
| A labda átmegy az ütőn vagy a falon. | Hiányzik vagy rossz méretű a `CollisionShape2D`. | **Debug > Visible Collision Shapes**, és nézd meg futás közben. |
| Sárga háromszög a test mellett. | Nincs alakja. | Kerüljön alá egy `CollisionShape2D`. |
| `Node not found: "%LeftScoreLabel"` | A felirat nem kapott egyedi nevet. | Jobb gomb, **Access as Unique Name**. |
| `NullReferenceException`, és a sor a `GetComputerDirection` metódusban van. | Az egyik ütőnél üres a **Followed Ball**. | Mindkét ütőnél válaszd ki a `Ball` node-ot. Ha a `paddle.tscn` scene-t magában futtatod (**F6**), a hiba természetes: ott nincs labda. |
| Az Inspectorban nincs **Followed Ball**. | A Godot még a régi kódot ismeri. | Fordíts: kalapács ikon. |

## Ha tovább építenéd

- **Nehézségi szintek:** a gép sebessége (`_computerSpeed`) nőjön, ahogy vezetsz.
- **Okosabb ellenfél:** ne a labdát kövesse, hanem számolja ki, hová fog érkezni.
- **Látványosabb ütés:** villanjon fel az ütő, vagy nyúljon meg egy pillanatra. A `Tween` nevű eszközzel ez néhány sor, egy későbbi fejezetben megismered.
- **Négyfős Pong:** a két fal helyére is ütő kerül.
- **Akadályok:** egy `StaticBody2D` a pálya közepén, és máris más játék.

## Merre tovább?

- [Creating instances](https://docs.godotengine.org/en/4.8/getting_started/step_by_step/instancing.html): scene-ek példányosítása
- [Using CharacterBody2D/3D](https://docs.godotengine.org/en/4.8/tutorials/physics/using_character_body_2d.html): a másik mozgató metódus, a `MoveAndSlide` is
- [Physics introduction](https://docs.godotengine.org/en/4.8/tutorials/physics/physics_introduction.html): a fizikai testek fajtái
- [Input examples](https://docs.godotengine.org/en/4.8/tutorials/inputs/input_examples.html): billentyűzet, egér, kontroller
- [Custom drawing in 2D](https://docs.godotengine.org/en/4.8/tutorials/2d/custom_drawing_in_2d.html): a `_Draw` lehetőségei
- Meg is mutatnád valakinek? A [függelékben](../SHARE-YOUR-GAME/share-your-game.md) épp ebből a játékból készül elküldhető `.exe`.
- A következő fejezet: **3. Flappy**. Gravitáció, egyetlen gomb és végtelen sok ceruza.
