# 13. Pakliépítős: Nyugodj már békében!

> **Éjszakai temetőőrt keresünk.** Könnyű munka, csendes környezet. A lakók nyugodtak.\*
>
> \* Többnyire.

Jelentkeztél. Este tíztől hajnalig sírról sírra jársz, és mindegyiknél ébren van valaki. Az egyiknek hiányzik egy csontja, a másik túl forrón mosta ki a lepedőjét, a harmadik 1742 óta forgolódik, mert nyikorog a koporsó. Nem kell legyőznöd őket. Csak el kell altatnod mindenkit, mielőtt elfogy a bátorságod.

![A Díva az elmaradt előadást pótolja](img/game.png)

**Pakliépítős** (*deck builder*): kártyákkal játszol, és a pakli játék közben változik. Gyenge lapokkal indulsz, minden győzelem után jön egy jobb, és az éjszaka végére olyan paklid lesz, amilyen senki másnak. A műfaj egy társasjátékkal indult, ez volt a *Dominion* 2008-ban. A számítógépen a *Slay the Spire* (2017 végétől készülő félben, 2019-től készen) tette hozzá a térképet, az egymás után következő csatákat és a legjobb ötletét: az ellenfél előre megmutatja, mire készül. Azóta nem az a kérdés, mekkorát tudsz ütni, hanem az, hogy most ütni érdemes-e.

Az aknakereső táblája és a Ködhágó harcosai már külön éltek a képernyőtől. Itt az egész játékot kettéválasztjuk. A csata, a pakli és az éjszaka olyan osztályokban van, amelyek életükben nem láttak node-ot. Ennek az lesz a jutalma, hogy a fejezet végén két robot négyezer éjszakát dolgozik le helyetted, pár másodperc alatt.

**C#-elemek, amelyek előkerülnek:**

- [`abstract`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/abstract) és [`override`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/override): egy közös ős, sok leszármazott
- [`record`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record), most örökléssel
- [JSON, amelyből többféle típus lesz](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/polymorphism): `JsonDerivedType`
- [bővítő metódus](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/extension-methods) (*extension method*)
- [indexelő](https://learn.microsoft.com/dotnet/csharp/programming-guide/indexers/) (*indexer*)
- [`async`, `await`](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/) és [`TaskCompletionSource<T>`](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcompletionsource-1), ahogy a 10. fejezetben
- [mintaillesztés](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns): `is`, `switch`
- [LINQ](https://learn.microsoft.com/dotnet/csharp/linq/): `Except`, `GroupBy`, `MaxBy`

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **húzópakli, kéz, dobott lapok** (*draw pile, hand, discard pile*) | A pakli három része csata közben. Ha az első elfogy, a harmadikból lesz új. |
| **szándék** (*intent*) | Amit az ellenfél a következő körében tenni fog. Előre látszik. |
| **állapot** (*status*) | Ami több körön át tart: ásítás, zavar, altatódal. |
| **változat egy témában** (*type variation*) | Saját nevű stílus a `Theme` fájlban. Nálunk a `TitleLabel` egy gót betűs `Label`. |
| **`RichTextLabel`**, **BBCode** | Szöveg, amelyben egyes részek vastagok, dőltek vagy színesek lehetnek: `[b]6[/b]`. |
| **shader** | Kis program, amely a videokártyán fut, és minden képpontnak kiszámolja a színét. |
| **`uniform`** | A shader kívülről állítható adata. Az `[Export]` rokona. |
| **zajtextúra** (*noise texture*) | Számolt, foltos kép. Felhő, füst, köd készül belőle. |

## 13.1. A terv

- Az éjszaka 22 órától hajnali 5-ig tart. Óránként egy helyre mész, a térképen te választod ki, melyikre.
- A **sírnál** egy könnyebb, a **síremléknél** egy nehezebb ellenfél vár. Ha elaludt, három lapból egyet eltehetsz.
- A **padon** teát iszol, vagy kidobsz egy lapot a paklidból.
- Csatában minden körben öt lapot kapsz és három csepp lámpaolajat. A lapok olajba kerülnek.
- Ami rajtad **bátorság**, az a halottakon **éberség**. Akié elfogy, annak vége: ő elalszik, te hazaszaladsz.
- A bátorságod csatáról csatára megmarad. A **kriptában** a Gróf vár.

![Egy éjszaka](img/night-flow.svg)

A térkép, a csata, a lapválasztás és a papírlap négy külön képernyő. A `Game` egyszerre mindig csak egynek szól, aztán megvárja, amíg az végez:

![Kétemeletes ház](img/roles.svg)

A szaggatott vonal alatt nincs egyetlen node sem, és onnan felfelé egyetlen nyíl sem indul. A `Battle` nem tudja, hogy van képernyő. Akár konzolon is le lehetne játszani.

## 13.2. Új projekt és beállítások

1. **Project Name:** `RestInPeace`, **Renderer:** **Compatibility**.
2. A mintaprojektből másold át az `images`, a `cards`, a `fonts` és a `sounds` mappát, a `cemetery_theme.tres` fájlt, meg a három `.json` fájlt.
3. **Project Settings > Display > Window**: a **Stretch > Mode** **canvas_items**.
4. **GUI > Theme**: a **Custom** mezőbe a `cemetery_theme.tres`.
5. Új scene, a gyökere **User Interface**, a neve `Game`. Mentsd el: `game.tscn`. Ez a főscene.
6. Alá egy `TextureRect`, a neve `Night`, a **Texture** a `cemetery.svg`, az anchor menüben **Full Rect**, a **Mouse > Filter** **Ignore**.

Futtasd. Holdfény, denevérek, sehol senki. Eddig igaz a hirdetés.

> **A `TitleLabel`.** Ha egy `Label` **Theme > Type Variation** mezőjébe beírod, hogy `TitleLabel`, gót betűs lesz. A betűtípus a témában van, nem az egyes node-okon, tehát egyszer kellett beállítani. Ha a node-táblázatok utolsó oszlopában `TitleLabel` áll, ezt a mezőt kell kitölteni.

## 13.3. Két szereplő, egy szabály

Kezdjük azzal, ami minden csatában ott lesz: két alak egymással szemben, mindkettőnek fogy valamije.

### Állapotok

`Status.cs`:

```csharp
using System.Text.Json.Serialization;

/// <summary>Állapotok, amelyek az őrön és az ellenfelén is lehetnek.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Status>))]
public enum Status
{
    /// <summary>Ásít: másfélszer annyi fogy belőle.</summary>
    Yawning,

    /// <summary>Zavarban van: negyedével gyengébb, amit csinál.</summary>
    Confused,

    /// <summary>Szól neki az altatódal: a köre elején ennyi fogy belőle, aztán eggyel halkabb.</summary>
    Lullaby,

    /// <summary>Bekuckózott: a köre elején ennyi takarást kap.</summary>
    Cozy,

    /// <summary>Magabiztos: ennyivel erősebb, amit csinál.</summary>
    Confident
}
```

A felső attribútum miatt a `.json` fájlokba a nevük kerülhet: `"Yawning"`, és nem az, hogy 0.

### Aki csatázik

Az őrnek a bátorsága fogy, a halottnak az ébersége. A képernyőn más ikon, a szabályokban ugyanaz. Ezért egy osztály elég. `Fighter.cs`:

```csharp
using System;
using System.Collections.Generic;

/// <summary>A csata egyik résztvevője. Az őrnek a bátorsága fogy, a halottnak az ébersége, de a szabály ugyanaz.</summary>
public class Fighter(int stamina, int maxStamina)
{
    private readonly Dictionary<Status, int> _statuses = [];

    public int MaxStamina => maxStamina;
    public int Stamina { get; private set; } = stamina;
    public int Cover { get; private set; }
    public bool IsOut => Stamina == 0;

    public int this[Status status] => _statuses.GetValueOrDefault(status);

    public void Add(Status status, int amount)
    {
        _statuses[status] = Math.Max(0, this[status] + amount);
    }

    public void AddCover(int amount)
    {
        Cover += amount;
    }

    /// <summary>Mennyi fogyna a másikból, ha most ekkora hatás érné.</summary>
    public int GetDrain(int amount, Fighter target)
    {
        double drain = amount + this[Status.Confident];

        if (this[Status.Confused] > 0)
        {
            drain *= 0.75;
        }

        if (target[Status.Yawning] > 0)
        {
            drain *= 1.5;
        }

        return (int)drain;
    }

    public void Lose(int amount)
    {
        int covered = Math.Min(Cover, amount);
        Cover -= covered;
        Stamina = Math.Max(0, Stamina - (amount - covered));
    }

    public void StartTurn()
    {
        Cover = this[Status.Cozy];
        Stamina = Math.Max(0, Stamina - this[Status.Lullaby]);
        Add(Status.Lullaby, -1);
    }

    public void EndTurn()
    {
        Add(Status.Yawning, -1);
        Add(Status.Confused, -1);
    }
}
```

A számolás sorrendje:

![Mennyi fogy?](img/drain.svg)

- **Az indexelő** (`this[Status status]`) miatt a `Fighter` úgy olvasható, mint egy szótár: `target[Status.Yawning]`. Ami nincs benne, az 0, és ehhez senkinek sem kell megkérdeznie, benne van-e.
- **A `GetDrain`** csak kiszámol, a `Lose` csak elvesz. Külön vannak, mert a számot a kártyára is ki kell írni, mielőtt bárki kijátszaná.
- **A takaró a kör elején lekerül**, és nem a végén. Amit a te körödben magadra húzol, az az ellenfél körében még rajtad van.

Az állapotoknak neve, magyarázata és képe is van. `StatusText.cs`:

```csharp
/// <summary>Az állapotok neve, képe és magyarázata.</summary>
public static class StatusText
{
    public static string GetName(this Status status)
    {
        return status switch
        {
            Status.Yawning => "Ásítás",
            Status.Confused => "Zavar",
            Status.Lullaby => "Altatódal",
            Status.Cozy => "Kuckó",
            _ => "Önbizalom"
        };
    }

    public static string GetHint(this Status status)
    {
        return status switch
        {
            Status.Yawning => "Másfélszer annyi fogy belőle. Körönként eggyel csökken.",
            Status.Confused => "Negyedével gyengébb, amit csinál. Körönként eggyel csökken.",
            Status.Lullaby => "A köre elején ennyi fogy belőle, aztán eggyel halkabb.",
            Status.Cozy => "A köre elején ennyi takarást kap, a csata végéig.",
            _ => "Ennyivel erősebb, amit csinál, a csata végéig."
        };
    }

    public static string GetIcon(this Status status)
    {
        return status.ToString().ToLowerInvariant();
    }
}
```

A `this Status status` paramétertől a metódus úgy hívható, mintha az `enum` része lenne: `status.GetName()`. Ez a **bővítő metódus**. Egy `enum` belsejébe nem lehet metódust írni, mellé viszont igen.

### Jelvény

Új scene, a gyökere `HBoxContainer`, a neve `Badge`, a **Separation** `4`. Mentsd el: `badge.tscn`. A gyerekei:

| Node | Típus | Egyéb |
|---|---|---|
| `Icon` | `TextureRect` | `cover.svg`, **Custom Minimum Size** `36` és `36`, **Expand Mode** **Ignore Size**, **Stretch Mode** **Keep Aspect Centered**, **Mouse > Filter** **Ignore** |
| `Label` | `Label` | **Text** `5`, **Font Size** `24` |

A scriptje (`Badge.cs`):

```csharp
using Godot;

/// <summary>Egy ikon, mellette egy szám. Ha fölé viszed az egeret, elmondja, mit jelent.</summary>
public partial class Badge : HBoxContainer
{
    public void Show(string icon, string text, string hint)
    {
        GetNode<TextureRect>("Icon").Texture = GD.Load<Texture2D>($"res://images/{icon}.svg");
        GetNode<Label>("Label").Text = text;
        TooltipText = hint;
    }
}
```

A **`TooltipText`** a buborék, amely akkor jelenik meg, ha az egér megáll valami fölött. Minden `Control` tudja, külön node nem kell hozzá. Egy pakliépítősben ez nem dísz: senki sem jegyzi meg elsőre, mit jelent a kérdőjel.

Több jelvény egymás mellett: új scene, a gyökere `HBoxContainer`, a neve `BadgeRow`, a **Separation** `12`. Mentsd el: `badge_row.tscn`. A scriptje (`BadgeRow.cs`):

```csharp
using Godot;

/// <summary>Jelvények egymás mellett.</summary>
public partial class BadgeRow : HBoxContainer
{
    [Export] private PackedScene _badgeScene;

    public void Clear()
    {
        foreach (Node badge in GetChildren())
        {
            badge.QueueFree();
        }
    }

    public void Add(string icon, string text, string hint)
    {
        Badge badge = _badgeScene.Instantiate<Badge>();
        badge.Show(icon, text, hint);
        AddChild(badge);
    }
}
```

Fordíts, és húzd a `badge.tscn` fájlt a **Badge Scene** mezőbe.

### A szereplő a képernyőn

Új scene, a gyökere `Control`, a neve `FighterView`, a **Size** `260` és `370`. Mentsd el: `fighter_view.tscn`. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Picture` | `TextureRect` | `20`, `24` | `220`, `262` | `skeleton.svg`, **Ignore Size**, **Keep Aspect Centered**, **Pivot Offset** `110` és `254`, **Mouse > Filter** **Ignore** |
| `StaminaBar` | `ProgressBar` | `40`, `294` | `180`, `26` | **Value** `70`, **Show Percentage** kikapcsolva |
| `StaminaBar/Label` | `Label` | | | **Full Rect**, **Text** `35 / 50`, **Font Size** `18`, mindkét **Alignment** **Center** |
| `StaminaIcon` | `TextureRect` | `4`, `286` | `42`, `42` | `alert.svg`, **Ignore Size**, **Keep Aspect Centered** |
| `Cover` | `badge.tscn` | `226`, `289` | `66`, `36` | |
| `StatusRow` | `badge_row.tscn` | `40`, `328` | `200`, `36` | |
| `LossLabel` | `Label` | `80`, `90` | `100`, `60` | `TitleLabel`, **Text** `–6`, **Font Size** `48`, **Font Color** `ff6b66`, **Font Outline Color** `171a2e`, **Outline Size** `10`, mindkét **Alignment** **Center**, **Visibility > Modulate** átlátszó (`ffffff00`) |

A scriptje (`FighterView.cs`):

```csharp
using System;
using Godot;

/// <summary>A csata egyik résztvevője a képernyőn.</summary>
public partial class FighterView : Control
{
    [Export] private Texture2D _staminaIcon;

    private TextureRect _picture;
    private ProgressBar _staminaBar;
    private Label _staminaLabel;
    private Badge _cover;
    private BadgeRow _statusRow;
    private Label _lossLabel;
    private Vector2 _pictureHome;
    private int _shownStamina;

    public override void _Ready()
    {
        _picture = GetNode<TextureRect>("Picture");
        _staminaBar = GetNode<ProgressBar>("StaminaBar");
        _staminaLabel = GetNode<Label>("StaminaBar/Label");
        _cover = GetNode<Badge>("Cover");
        _statusRow = GetNode<BadgeRow>("StatusRow");
        _lossLabel = GetNode<Label>("LossLabel");
        _pictureHome = _picture.Position;
        GetNode<TextureRect>("StaminaIcon").Texture = _staminaIcon;
    }

    /// <summary>Új csata: új arc, és ami az előzőből maradt, eltűnik.</summary>
    public void Introduce(Fighter fighter, string picture)
    {
        _picture.Texture = GD.Load<Texture2D>($"res://images/{picture}.svg");
        _picture.Position = _pictureHome;
        _picture.Modulate = Colors.White;
        _shownStamina = fighter.Stamina;
        Show(fighter);
    }

    public void Show(Fighter fighter)
    {
        if (fighter.Stamina < _shownStamina)
        {
            ShowLoss(_shownStamina - fighter.Stamina);
        }

        _shownStamina = fighter.Stamina;
        _staminaBar.MaxValue = fighter.MaxStamina;
        _staminaBar.Value = fighter.Stamina;
        _staminaLabel.Text = $"{fighter.Stamina} / {fighter.MaxStamina}";

        _cover.Visible = fighter.Cover > 0;
        _cover.Show("cover", $"{fighter.Cover}", "Ennyit felfog. A köre elején lekerül.");

        _statusRow.Clear();

        foreach (Status status in Enum.GetValues<Status>())
        {
            if (fighter[status] > 0)
            {
                _statusRow.Add(status.GetIcon(), $"{fighter[status]}", $"{status.GetName()}: {status.GetHint()}");
            }
        }
    }

    private void ShowLoss(int loss)
    {
        _lossLabel.Text = $"–{loss}";

        Tween tween = CreateTween();
        tween.TweenProperty(_lossLabel, "position:y", 40.0, 0.7).From(90.0);
        tween.Parallel().TweenProperty(_lossLabel, "modulate:a", 0.0, 0.7).From(1.0).SetEase(Tween.EaseType.In);

        Tween shake = CreateTween();
        shake.TweenProperty(_picture, "rotation_degrees", 5.0, 0.05);
        shake.TweenProperty(_picture, "rotation_degrees", -5.0, 0.08);
        shake.TweenProperty(_picture, "rotation_degrees", 0.0, 0.08);
    }
}
```

- **A `Show`** nem azt kapja meg, mi történt, hanem azt, *mi a helyzet most*. Ha kevesebb az éberség, mint amennyit legutóbb mutatott, abból magától tudja, mennyi fogyott, és kiírja.
- **A `From(90.0)`** megadja, honnan induljon az átmenet. Nélküle a második szám onnan szállna tovább, ahol az első megállt.
- **A Pivot Offset** a talpánál van, ezért a csontváz a földön állva billeg. A közepe körül forogva úgy nézne ki, mint egy szélkakas.

### Összeismerkednek

A `game.tscn` scene-ben a `Game` alá két `fighter_view.tscn`:

| Node | Position | Stamina Icon |
|---|---|---|
| `GuardView` | `24`, `104` | `courage.svg` |
| `EnemyView` | `850`, `104` | `alert.svg` |

Script a `Game` node-ra (`Game.cs`):

```csharp
using Godot;

/// <summary>Egyelőre csak két szereplő, és a szóköz.</summary>
public partial class Game : Control
{
    private readonly Fighter _guard = new(50, 50);
    private readonly Fighter _enemy = new(32, 32);

    private FighterView _guardView;
    private FighterView _enemyView;

    public override void _Ready()
    {
        _guardView = GetNode<FighterView>("GuardView");
        _enemyView = GetNode<FighterView>("EnemyView");

        _guard.AddCover(5);
        _enemy.Add(Status.Yawning, 2);

        _guardView.Introduce(_guard, "guard");
        _enemyView.Introduce(_enemy, "skeleton");
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent.IsActionPressed("ui_accept"))
        {
            _enemy.Lose(_guard.GetDrain(6, _enemy));
            _enemy.EndTurn();
            _enemyView.Show(_enemy);
        }
    }
}
```

A `ui_accept` a Godot beépített művelete: a szóköz és az Enter is az.

![Az első „Csitt!”](img/first-hush.png)

Futtasd, és vidd az egeret a két jelvény fölé: a buborék elmondja, mit jelentenek. Aztán nyomd meg a szóközt háromszor. Mindhárom „csitt” hat álmosítás, mégis előbb 9, aztán 9, aztán 6 fogy. Csontos úr az elején két körre valót ásított, és amíg ásít, másfélszer annyi hat rá.

## 13.4. Kártyák

### Miből áll egy kártya?

A `cards.json` legelső lapja:

```json
{
  "id": "hush",
  "name": "Csitt!",
  "oil": 1,
  "note": "Suttogva, de határozottan.",
  "effects": [ { "type": "drain", "amount": 6 } ],
  "rarity": "Basic"
}
```

A harmadik már két dolgot csinál egymás után:

```json
{
  "id": "big-yawn",
  "name": "Nagy ásítás",
  "oil": 2,
  "note": "Ragadós.",
  "effects": [ { "type": "drain", "amount": 8 }, { "type": "status", "status": "Yawning", "amount": 2 } ],
  "rarity": "Basic"
}
```

Egy kártya tehát **hatások** sora. Az egyik álmosít, a másik takar, a harmadik húz még egy lapot, és mindegyiknek más adata van. Kell egy közös ős, amelyik annyit tud, amennyi mindegyikben közös. `Effect.cs`:

```csharp
using System.Text.Json.Serialization;

/// <summary>Egy hatás: ezekből áll minden kártya, és minden, amit az ellenfél csinál.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(DrainEffect), "drain")]
[JsonDerivedType(typeof(CoverEffect), "cover")]
[JsonDerivedType(typeof(StatusEffect), "status")]
[JsonDerivedType(typeof(DrawEffect), "draw")]
[JsonDerivedType(typeof(OilEffect), "oil")]
public abstract record Effect
{
    /// <summary>Ez áll a kártyán a szám előtt.</summary>
    public abstract string Name { get; }

    /// <summary>Az ikon képének a neve.</summary>
    public abstract string Icon { get; }

    /// <summary>A hatás száma, a két fél mostani állapotával kiszámolva.</summary>
    public abstract string GetValue(Fighter user, Fighter target);
}
```

- **Az `abstract`** azt jelenti, hogy *csak úgy hatás* nincs a világon. Mindegyik valamilyen. Neve, ikonja és száma viszont mindegyiknek van, és a leszármazottnak kötelező megmondania.
- **A `JsonDerivedType`** a beolvasónak szól. Ha a `"type"` értéke `"drain"`, akkor `DrainEffect` készüljön belőle. Új hatásnál csak ide kell egy új sor.

Az öt hatás öt rövid fájl. `DrainEffect.cs`:

```csharp
/// <summary>Fogyaszt a másikból: az őr álmosít, a halott ijeszt.</summary>
public record DrainEffect(int Amount, int Times = 1) : Effect
{
    public override string Name => "Álmosítás";
    public override string Icon => "scare";

    public override string GetValue(Fighter user, Fighter target)
    {
        int drain = user.GetDrain(Amount, target);
        return Times == 1 ? $"{drain}" : $"{Times} × {drain}";
    }
}
```

`CoverEffect.cs`:

```csharp
/// <summary>Takarás: ennyit felfog a következő ijesztésből.</summary>
public record CoverEffect(int Amount) : Effect
{
    public override string Name => "Takarás";
    public override string Icon => "cover";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Amount}";
    }
}
```

`StatusEffect.cs`:

```csharp
/// <summary>Állapotot ad: a másiknak, vagy annak, aki csinálja.</summary>
public record StatusEffect(Status Status, int Amount) : Effect
{
    public override string Name => Status.GetName();
    public override string Icon => Status.GetIcon();

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Amount}";
    }
}
```

`DrawEffect.cs`:

```csharp
/// <summary>Újabb lapokat húz.</summary>
public record DrawEffect(int Count) : Effect
{
    public override string Name => "Húzás";
    public override string Icon => "draw-pile";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Count}";
    }
}
```

`OilEffect.cs`:

```csharp
/// <summary>Olajat tölt a lámpába.</summary>
public record OilEffect(int Amount) : Effect
{
    public override string Name => "Olaj";
    public override string Icon => "oil";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"+{Amount}";
    }
}
```

Egyelőre csak bemutatkozni tudnak. Hatni a következő szakaszban fognak, mert ahhoz csata is kell.

> A `"type"` legyen mindig az első kulcs a kapcsos zárójelben. A beolvasónak előbb tudnia kell, milyen hatást készítsen, és csak utána tudja, hová tegye a számokat.

### A lap és a fajtája

`Rarity.cs`:

```csharp
using System.Text.Json.Serialization;

/// <summary>Milyen gyakran kerül elő egy kártya jutalomként.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Rarity>))]
public enum Rarity
{
    /// <summary>Az induló pakli lapja, jutalomként nem jön.</summary>
    Basic,
    Common,
    Rare,

    /// <summary>Csak bajnak van, az ellenfél adja.</summary>
    Junk
}
```

`CardKind.cs`:

```csharp
using System.Linq;

/// <summary>Egy kártyafajta adatai.</summary>
/// <param name="Id">A képe neve.</param>
/// <param name="Name">A kártya felső sora.</param>
/// <param name="Oil">Ennyi olajba kerül. Ha nincs megadva, nem lehet kijátszani.</param>
/// <param name="Note">Megjegyzés a kártya alján.</param>
/// <param name="Effects">Amit csinál, sorrendben.</param>
/// <param name="Rarity">Milyen ritka. A kezdőlapokat nem lehet jutalomként kapni.</param>
/// <param name="IsOnce">Csatánként csak egyszer játszható ki.</param>
public record CardKind(
    string Id, string Name, int? Oil, string Note, Effect[] Effects, Rarity Rarity = Rarity.Common, bool IsOnce = false)
{
    public static CardKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<CardKind[]>("res://cards.json");
    }

    public static CardKind Get(string id)
    {
        return All.Single(kind => kind.Id == id);
    }
}
```

A `JsonFile.cs` ugyanaz, mint a zokniknál és a nagymamáknál, változtatás nélkül:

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

A `CardKind` azt mondja meg, milyen a *Csitt!* nevű kártya. A paklidban viszont öt darab *Csitt!* lesz, és ha az egyiket kijátszod, a másik négy a helyén marad. Ezért kell még egy osztály. `Card.cs`:

```csharp
/// <summary>Egyetlen lap a pakliban. Két egyforma lap két külön objektum.</summary>
public class Card(CardKind kind)
{
    public CardKind Kind => kind;
}
```

**Miért `class`, és miért nem `record`?** Két rekord egyenlő, ha az adataik egyformák. Öt egyforma *Csitt!* a programnak ötször ugyanaz a lap lenne, és amikor egyet keres a kézben, az elsőt találná meg. Két `class`-objektum csak akkor egyenlő, ha tényleg ugyanaz a kettő.

### Egy kártya a képernyőn

Új scene, a gyökere `Control`, a neve `CardView`. Mentsd el: `card_view.tscn`. A **Custom Minimum Size** és a **Size** is `152` és `212`, a **Pivot Offset** `76` és `212`. Alá egy `Control`, a neve `Front`: **Full Rect**, ugyanez a **Pivot Offset**, **Mouse > Filter** **Ignore**. A `Front` gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Frame` | `TextureRect` | | | **Full Rect**, `cards/frame-basic.svg`, **Ignore Size** |
| `Picture` | `TextureRect` | `8`, `34` | `136`, `85` | `cards/hush.svg`, **Ignore Size** |
| `NameLabel` | `Label` | `8`, `5` | `136`, `28` | `TitleLabel`, **Text** `Csitt!`, **Font Size** `17`, mindkét **Alignment** **Center** |
| `OilDrop` | `TextureRect` | `-8`, `22` | `40`, `44` | `oil.svg`, **Ignore Size**, **Keep Aspect Centered** |
| `OilLabel` | `Label` | `-8`, `29` | `40`, `34` | **Text** `1`, **Font Size** `22`, **Font Color** `171a2e`, mindkét **Alignment** **Center** |
| `EffectLabel` | `RichTextLabel` | `10`, `121` | `132`, `60` | **BBCode Enabled**, **Text** `Álmosítás: [b]6[/b]`, **Scroll Active** kikapcsolva, **Horizontal Alignment** **Center**, **Default Color** `171a2e`, **Line Separation** `-4`, **Normal Font Size** `16`, **Bold Font Size** `17` |
| `NoteLabel` | `Label` | `12`, `176` | `128`, `30` | **Text** `Suttogva, de határozottan.`, **Custom Minimum Size** `128` és `0`, **Autowrap Mode** **Word (Smart)**, **Font Size** `12`, **Line Spacing** `-5`, **Font Color** `615c6b`, mindkét **Alignment** **Center** |

A három `TextureRect` és az `EffectLabel` **Mouse > Filter** értéke is **Ignore**. A kattintás a gyökéré.

A scriptje (`CardView.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egy kártya a képernyőn. Rá lehet kattintani, és ha kézben van, húzni is lehet.</summary>
public partial class CardView : Control
{
    /// <summary>Csatán kívül nincs kire számolni: rajta nincs semmilyen állapot.</summary>
    private static readonly Fighter Nobody = new(1, 1);

    private const float LiftedScale = 1.3f;
    private const double LiftTime = 0.12;

    private Control _front;

    public event Action<CardView> Released;

    public Card Card { get; private set; }

    public override void _Ready()
    {
        _front = GetNode<Control>("Front");
        MouseEntered += () => Lift(true);
        MouseExited += () => Lift(false);
    }

    public override void _GuiInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
        {
            if (!click.Pressed)
            {
                Released?.Invoke(this);
            }
        }
    }

    public void Show(Card card)
    {
        Card = card;
        CardKind kind = card.Kind;

        GetNode<TextureRect>("Front/Frame").Texture = GD.Load<Texture2D>($"res://cards/frame-{kind.Rarity}.svg".ToLowerInvariant());
        GetNode<TextureRect>("Front/Picture").Texture = GD.Load<Texture2D>($"res://cards/{kind.Id}.svg");
        GetNode<Label>("Front/NameLabel").Text = kind.Name;
        GetNode<Label>("Front/NoteLabel").Text = kind.Note;
        GetNode<Label>("Front/OilLabel").Text = $"{kind.Oil}";
        GetNode<Control>("Front/OilDrop").Visible = kind.Oil is not null;
        GetNode<RichTextLabel>("Front/EffectLabel").Text = GetEffectText(kind);
        TooltipText = string.Join("\n", kind.Effects.OfType<StatusEffect>().Select(effect => effect.Status.GetHint()));
    }

    /// <summary>Kiemeli a többi közül, vagy visszaengedi. Csak a kép mozdul, az egeret figyelő terület marad.</summary>
    private void Lift(bool isLifted)
    {
        ZIndex = isLifted ? 1 : 0;
        CreateTween().TweenProperty(_front, "scale", Vector2.One * (isLifted ? LiftedScale : 1), LiftTime);
    }

    private string GetEffectText(CardKind kind)
    {
        List<string> lines = [];

        foreach (Effect effect in kind.Effects)
        {
            lines.Add($"{effect.Name}: [b]{effect.GetValue(Nobody, Nobody)}[/b]");
        }

        if (kind.IsOnce)
        {
            lines.Add("[i]Egyszeri[/i]");
        }

        return string.Join("\n", lines);
    }
}
```

Miért kell külön `Front`, ha úgyis az egész kártya nő meg?

![Csak a kép mozdul](img/front.svg)

Ha maga a `CardView` nőne, az egeret figyelő terület is vele nőne. A szomszéd kártya szélén állva az egyik kinyúlna az egér alá, ettől a másik összemenne, amitől az első is összemegy, és így tovább, másodpercenként sokszor. A terület ezért marad, és csak a kép mozdul.

- **A Z Index** a rajzolás sorrendjét változtatja meg: a kiemelt lap a szomszédai előtt van. Hogy az egér kit talál el, arra nincs hatással.
- **A `Nobody`** egy senki, akin nincs állapot. A `GetValue` mindig két szereplőt kér, csatán kívül pedig ő mindkettő.
- **Az `event Action<CardView>`** azért nem Godot-jelzés, mert mi iratkozunk fel rá, kódból, és így a paramétere bármi lehet.
- **A `TooltipText`** a kártyán lévő állapotokat magyarázza el. A *Nagy ásítás* fölött megtudod, mit tesz az ásítás.

### Kiterítve

Új scene, a gyökere `ColorRect`, a neve `CardChoice`. Mentsd el: `card_choice.tscn`. A **Color** `0d0f24d9`, az anchor menüben **Full Rect**. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `TitleLabel` | `Label` | `76`, `36` | `1000`, `60` | `TitleLabel`, **Text** `Melyik legyen?`, mindkét **Alignment** **Center** |
| `Scroll` | `ScrollContainer` | `56`, `100` | `1040`, `450` | **Horizontal Scroll Mode** **Disabled** |
| `Scroll/Margin` | `MarginContainer` | | | **Container Sizing > Horizontal** **Fill** és **Expand**, **Margin Top** `70`, **Margin Bottom** `10` |
| `Scroll/Margin/CardRow` | `HFlowContainer` | | | **H Separation** és **V Separation** `22`, **Alignment** **Center** |
| `SkipButton` | `Button` | `446`, `574` | `260`, `50` | **Text** `Egyiket sem` |

A `TitleLabel`, a `CardRow` és a `SkipButton` kapjon egyedi nevet. A `HFlowContainer` úgy tördeli a kártyákat, mint egy bekezdés a szavakat. A felső margó azért ilyen nagy, mert a megnőtt kártya felfelé nyúlik ki, és a `ScrollContainer` levágná a tetejét.

A scriptje (`CardChoice.cs`):

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>Kiterített lapok, amelyekből egyet lehet választani.</summary>
public partial class CardChoice : Control
{
    [Export] private PackedScene _cardScene;

    private Label _titleLabel;
    private HFlowContainer _cardRow;
    private Button _skipButton;
    private TaskCompletionSource<Card> _choice;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("%TitleLabel");
        _cardRow = GetNode<HFlowContainer>("%CardRow");
        _skipButton = GetNode<Button>("%SkipButton");
        _skipButton.Pressed += () => _choice.TrySetResult(null);
    }

    /// <summary>A választott lap, vagy <c>null</c>, ha a gombra kattintottál.</summary>
    public async Task<Card> Choose(string title, IEnumerable<Card> cards, string skipText)
    {
        _titleLabel.Text = title;
        _skipButton.Text = skipText;
        _choice = new TaskCompletionSource<Card>();

        foreach (Card card in cards)
        {
            CardView view = _cardScene.Instantiate<CardView>();
            view.Show(card);
            view.Released += OnCardReleased;
            _cardRow.AddChild(view);
        }

        Show();
        Card chosenCard = await _choice.Task;
        Hide();

        foreach (Node view in _cardRow.GetChildren())
        {
            view.QueueFree();
        }

        return chosenCard;
    }

    /// <summary>Aki a kártya mellett engedi el az egeret, az meggondolta magát.</summary>
    private void OnCardReleased(CardView view)
    {
        if (view.GetGlobalRect().HasPoint(view.GetGlobalMousePosition()))
        {
            _choice.TrySetResult(view.Card);
        }
    }
}
```

A `Choose` a 10. fejezet mozdulatválasztójának a rokona. Kiteríti a lapokat, aztán az `await _choice.Task` sornál megáll, akár egy órára is. Közben a játék megy tovább. Amikor a `TrySetResult` megkapja a választ, a metódus onnan folytatódik, összeszedi a lapokat, és visszaadja, amelyiket választottad.

A kártya mindig szól, ha elengeded, akkor is, ha közben lehúztad róla az egeret. Itt a választás végleges, ezért az `OnCardReleased` megnézi, a kártya fölött jársz-e még.

Fordíts, és húzd a `card_view.tscn` fájlt a **Card Scene** mezőbe.

### Lapozd át

A `game.tscn` scene-ben a két `FighterView` most útban lenne, töröld őket. Illeszd be a `card_choice.tscn` scene-t. A `Game.cs` erre a szakaszra:

```csharp
using System.Linq;
using Godot;

/// <summary>Egyelőre csak a kiterített kártyák.</summary>
public partial class Game : Control
{
    public override async void _Ready()
    {
        CardChoice cardChoice = GetNode<CardChoice>("CardChoice");
        CardKind.Load();

        while (true)
        {
            Card card = await cardChoice.Choose("Válassz egy lapot!", CardKind.All.Select(kind => new Card(kind)), "Egyiket sem");
            GD.Print(card?.Kind.Name ?? "Egyiket sem.");
        }
    }
}
```

![Húsz lap, görgetve](img/cards.png)

Futtasd. A görgővel lejjebb is jutsz, a kattintott lap neve az **Output** panelen jelenik meg. Olvasd el mind a húszat, mert itt a legkényelmesebb kitalálni, melyiket szeretnéd majd. A kék keretű gyakori, az arany ritka. A legutolsó, a *Libabőr*, nem csinál semmit. Azt nem te fogod választani.

## 13.5. A kéz

### Három kupac

![Három kupac](img/piles.svg)

`Deck.cs`:

```csharp
using System;
using System.Collections.Generic;

/// <summary>Három kupac: ahonnan húzol, ami a kezedben van, és amit már eldobtál.</summary>
public class Deck
{
    private readonly Random _random;
    private readonly List<Card> _drawPile;
    private readonly List<Card> _hand = [];
    private readonly List<Card> _discardPile = [];

    public Deck(IEnumerable<Card> cards, Random random)
    {
        _random = random;
        _drawPile = [.. cards];
        Shuffle(_drawPile);
    }

    public IReadOnlyList<Card> Hand => _hand;
    public int DrawCount => _drawPile.Count;
    public int DiscardCount => _discardPile.Count;

    public void Draw(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (_drawPile.Count == 0)
            {
                _drawPile.AddRange(_discardPile);
                _discardPile.Clear();
                Shuffle(_drawPile);
            }

            if (_drawPile.Count == 0)
            {
                return;
            }

            _hand.Add(_drawPile[^1]);
            _drawPile.RemoveAt(_drawPile.Count - 1);
        }
    }

    /// <summary>Kivesz egy lapot a kézből. Az egyszeri lap a csata végéig nem jön vissza.</summary>
    public void Discard(Card card)
    {
        _hand.Remove(card);

        if (!card.Kind.IsOnce)
        {
            _discardPile.Add(card);
        }
    }

    public void DiscardHand()
    {
        _discardPile.AddRange(_hand);
        _hand.Clear();
    }

    private void Shuffle(List<Card> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int other = _random.Next(i + 1);
            (cards[i], cards[other]) = (cards[other], cards[i]);
        }
    }
}
```

- **Csata közben lap nem vész el.** Ami kijátszva vagy eldobva a dobott lapok közé került, az keverés után visszajön. Kivétel az egyszeri lap: azt a `Discard` sehová sem teszi.
- **Mindig a végéről húzunk.** A `_drawPile[^1]` az utolsó elem. Ha a lista elejéről vennénk ki lapokat, az összes többinek eggyel előrébb kellene lépnie.
- **A `Shuffle`** hátulról indulva minden helyre kisorsol egyet azok közül, amelyek még nem kaptak helyet. A `(a, b) = (b, a)` a csere, segédváltozó nélkül.
- **Miért nem `Random.Shuffle`?** Lehetne az is, csak ahhoz tömb kell, nekünk pedig listánk van. Így legalább egyszer leírtuk.

### A hatások végre hatnak

Az `Effect` új sora:

```csharp
public abstract void Apply(Battle battle, Fighter user, Fighter target);
```

És az öt fájl öt metódusa. `DrainEffect.cs`:

```csharp
public override void Apply(Battle battle, Fighter user, Fighter target)
{
    for (int i = 0; i < Times; i++)
    {
        target.Lose(user.GetDrain(Amount, target));
    }
}
```

`CoverEffect.cs`:

```csharp
public override void Apply(Battle battle, Fighter user, Fighter target)
{
    user.AddCover(Amount);
}
```

`StatusEffect.cs`:

```csharp
private bool IsForUser => Status is Status.Cozy or Status.Confident;
```

```csharp
public override void Apply(Battle battle, Fighter user, Fighter target)
{
    (IsForUser ? user : target).Add(Status, Amount);
}
```

`DrawEffect.cs`:

```csharp
public override void Apply(Battle battle, Fighter user, Fighter target)
{
    battle.Deck.Draw(Count);
}
```

`OilEffect.cs`:

```csharp
public override void Apply(Battle battle, Fighter user, Fighter target)
{
    battle.Oil += Amount;
}
```

Mindegyik ugyanazt a három dolgot kapja: a csatát, azt, aki csinálja, és azt, akivel csinálják. A takaró a felhasználóé, az álmosítás a célponté. Az állapotok közül a kuckó és az önbizalom neked jó, azokat magadnak adod.

### Egy csata

Az ellenfél most még csak áll. `Battle.cs`:

```csharp
using System;
using System.Collections.Generic;

/// <summary>Egy csata szabályai. A képernyőről semmit sem tud.</summary>
public class Battle
{
    private const int OilPerTurn = 3;
    private const int HandSize = 5;

    public Battle(int courage, int alertness, IEnumerable<Card> cards, Random random)
    {
        Guard = new Fighter(courage, courage);
        Enemy = new Fighter(alertness, alertness);
        Deck = new Deck(cards, random);
    }

    public Fighter Guard { get; }
    public Fighter Enemy { get; }
    public Deck Deck { get; }
    public int Oil { get; set; }

    public bool IsOver => Guard.IsOut || Enemy.IsOut;

    public bool CanPlay(Card card)
    {
        return !IsOver && card.Kind.Oil <= Oil;
    }

    public void Play(Card card)
    {
        Oil -= card.Kind.Oil ?? 0;
        Deck.Discard(card);
        Use(card.Kind.Effects, Guard, Enemy);
    }

    /// <summary>A te köröd: friss olaj és öt új lap.</summary>
    public void StartTurn()
    {
        Guard.StartTurn();
        Oil = OilPerTurn;
        Deck.Draw(HandSize);
    }

    /// <summary>Vége a körödnek: eldobod, ami maradt, és hat az altatódal.</summary>
    public void EndTurn()
    {
        Deck.DiscardHand();
        Guard.EndTurn();
        Enemy.StartTurn();
    }

    private void Use(Effect[] effects, Fighter user, Fighter target)
    {
        foreach (Effect effect in effects)
        {
            effect.Apply(this, user, target);
        }
    }
}
```

A `Play` három sora a kártyajáték lelke: kifizeted, elteszed, hat. Nincs benne egyetlen `if` sem arról, hogy melyik kártya volt az. A kártya tudja, miből áll, a hatás tudja, mit csinál.

### Megfogni egy kártyát

A `CardView` eddig csak a kattintásra figyelt. Most húzni is lehet. Új mezők:

```csharp
private const double MoveTime = 0.25;
```

```csharp
[Export] private Color _changedColor;
```

```csharp
private Tween _moveTween;
private Vector2 _grabOffset;
private bool _isHeld;
```

```csharp
public bool CanDrag { get; set; }
```

A `_Ready` utolsó sora erre változik, hogy a megfogott kártya akkor se menjen össze, ha az egér egy pillanatra lecsúszik róla:

```csharp
MouseExited += () => Lift(_isHeld);
```

A `_GuiInput` új változata:

```csharp
public override void _GuiInput(InputEvent inputEvent)
{
    if (inputEvent is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
    {
        _isHeld = click.Pressed;

        if (click.Pressed)
        {
            _moveTween?.Kill();
            RotationDegrees = 0;
            _grabOffset = GetGlobalMousePosition() - GlobalPosition;
        }
        else
        {
            Released?.Invoke(this);
        }
    }
    else if (inputEvent is InputEventMouseMotion && _isHeld && CanDrag)
    {
        GlobalPosition = GetGlobalMousePosition() - _grabOffset;
    }
}
```

- **A `_grabOffset`** az egér és a kártya sarka közötti távolság a megfogás pillanatában. Nélküle a kártya sarka az egér alá ugrana.
- **A `Kill`** leállítja az átmenetet, ha a lap éppen úton volt. Különben a `Tween` is húzná, te is, és egyikőtök sem nyerne.
- **Miért nem veszíti el a kártyát, ha gyorsan rántod?** Mert amíg a gomb le van nyomva, a Godot annak a `Control`-nak küldi az eseményeket, amelyiken lenyomtad. A felengedést is ő kapja meg, bárhol jár az egér.

A `Show` kettéválik. Csatán kívül a nyomtatott szám látszik, csatában az, ami tényleg történne:

```csharp
/// <summary>Csatán kívül: a számok úgy, ahogy a kártyára nyomtatták.</summary>
public void Show(Card card)
{
    Show(card, Nobody, Nobody);
}

/// <summary>Csatában: a számok úgy, ahogy most hatnának.</summary>
public void Show(Card card, Fighter user, Fighter target)
{
    Card = card;
    CardKind kind = card.Kind;

    GetNode<TextureRect>("Front/Frame").Texture = GD.Load<Texture2D>($"res://cards/frame-{kind.Rarity}.svg".ToLowerInvariant());
    GetNode<TextureRect>("Front/Picture").Texture = GD.Load<Texture2D>($"res://cards/{kind.Id}.svg");
    GetNode<Label>("Front/NameLabel").Text = kind.Name;
    GetNode<Label>("Front/NoteLabel").Text = kind.Note;
    GetNode<Label>("Front/OilLabel").Text = $"{kind.Oil}";
    GetNode<Control>("Front/OilDrop").Visible = kind.Oil is not null;
    GetNode<RichTextLabel>("Front/EffectLabel").Text = GetEffectText(kind, user, target);
    TooltipText = string.Join("\n", kind.Effects.OfType<StatusEffect>().Select(effect => effect.Status.GetHint()));
}
```

A kettő eltérését a `GetEffectText` színnel jelzi:

```csharp
private string GetEffectText(CardKind kind, Fighter user, Fighter target)
{
    List<string> lines = [];

    foreach (Effect effect in kind.Effects)
    {
        string value = effect.GetValue(user, target);
        bool isChanged = value != effect.GetValue(Nobody, Nobody);
        string color = isChanged ? $"[color={_changedColor.ToHtml()}]" : "[color=black]";
        lines.Add($"{effect.Name}: {color}[b]{value}[/b][/color]");
    }

    if (kind.IsOnce)
    {
        lines.Add("[i]Egyszeri[/i]");
    }

    return string.Join("\n", lines);
}
```

Végül két mozgás:

```csharp
public void MoveTo(Vector2 position, float degrees)
{
    _moveTween?.Kill();
    _moveTween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
    _moveTween.TweenProperty(this, "position", position, MoveTime);
    _moveTween.TweenProperty(this, "rotation_degrees", degrees, MoveTime);
}

/// <summary>Odarepül, közben összemegy, és eltűnik.</summary>
public void FlyAway(Vector2 position)
{
    MouseFilter = MouseFilterEnum.Ignore;
    MoveTo(position, 0);
    _moveTween.TweenProperty(this, "scale", Vector2.One * 0.1f, MoveTime);
    _moveTween.Chain().TweenCallback(Callable.From(QueueFree));
}
```

Fordíts, és a `card_view.tscn` gyökerén állítsd be: **Changed Color** `8a2bc2`. Aztán futtasd: a húsz lapnak ugyanúgy kell kinéznie, mint eddig. Ez a szakasz sok kis darabból állt, tehát most érdemes megnézni, minden a helyére került-e. Ha valami hiányzik, a mintaprojekt `CardView.cs` fájljában egyben látod az egészet.

### Legyező

![Öt lap a kézben](img/fan.svg)

Új scene, a gyökere `Control`, a neve `HandView`, a **Size** `700` és `212`. Mentsd el: `hand_view.tscn`. A scriptje (`HandView.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A kezedben lévő lapok, legyezőben.</summary>
public partial class HandView : Control
{
    private const float MaxSpacing = 126;
    private const float MaxWidth = 700;
    private const float DegreesPerCard = 3;
    private const float DropPerCard = 5;
    private const float PlayHeight = 90;

    [Export] private PackedScene _cardScene;
    [Export] private Control _drawPile;
    [Export] private Control _discardPile;

    private readonly List<CardView> _views = [];
    private Battle _battle;

    public event Action<Card> CardPlayed;

    /// <summary>A képernyőt a szabályokhoz igazítja: ami nincs a kézben, elmegy, ami új, megjön, a többi odébb húzódik.</summary>
    public void Show(Battle battle)
    {
        _battle = battle;
        IReadOnlyList<Card> hand = battle.Deck.Hand;

        foreach (CardView view in _views.Where(view => !hand.Contains(view.Card)).ToArray())
        {
            _views.Remove(view);
            view.FlyAway(_discardPile.GlobalPosition - GlobalPosition);
        }

        foreach (Card card in hand.Except(_views.Select(view => view.Card)).ToArray())
        {
            AddView(card);
        }

        for (int i = 0; i < _views.Count; i++)
        {
            CardView view = _views[i];
            view.Show(view.Card, battle.Guard, battle.Enemy);
            view.Modulate = battle.CanPlay(view.Card) ? Colors.White : Colors.DarkGray;
            MoveHome(view, i);
        }
    }

    private void AddView(Card card)
    {
        CardView view = _cardScene.Instantiate<CardView>();
        view.Show(card);
        view.CanDrag = true;
        view.Released += OnCardReleased;
        view.Position = _drawPile.GlobalPosition - GlobalPosition;
        _views.Add(view);
        AddChild(view);
    }

    /// <summary>A középsőtől kifelé egyre lejjebb és egyre ferdébben.</summary>
    private void MoveHome(CardView view, int index)
    {
        float spacing = Mathf.Min(MaxSpacing, MaxWidth / _views.Count);
        float fromMiddle = index - (_views.Count - 1) / 2f;
        Vector2 middle = new((Size.X - view.Size.X) / 2, 0);
        Vector2 offset = new(fromMiddle * spacing, fromMiddle * fromMiddle * DropPerCard);
        view.MoveTo(middle + offset, fromMiddle * DegreesPerCard);
    }

    private void OnCardReleased(CardView view)
    {
        if (view.Position.Y < -PlayHeight && _battle.CanPlay(view.Card))
        {
            CardPlayed?.Invoke(view.Card);
        }
        else
        {
            MoveHome(view, _views.IndexOf(view));
        }
    }
}
```

- **A `Show` nem tudja, mi történt**, és nem is kérdezi. Megnézi, mi van most a kézben, és hozzáigazítja a képernyőt. Lapot húztál, dobtál, kijátszottál, vége lett a körnek: ugyanaz az egy metódus kezeli mindet.
- **Az `Except`** az, ami az egyikben benne van, a másikban nincs. Itt fizet vissza, hogy a `Card` osztály, és nem rekord.
- **A `ToArray`** azért kell a két ciklusban, mert közben módosítjuk a `_views` listát. Bejárás közben ezt a C# nem engedi.
- **A `fromMiddle`** a középső laptól számított távolság: –2, –1, 0, 1, 2. Ebből jön, mennyivel van arrébb, lejjebb és mennyire ferde. A négyzete miatt a legszélsők jobban lelógnak, és ettől lesz íve.
- **A `PlayHeight`**: ha ennél magasabbra húzod a lapot, kijátszottad. Ha nem, visszamegy a helyére. Célozni nem kell vele, hiszen egyetlen ellenfél van.

Fordíts, és húzd a `card_view.tscn` fájlt a **Card Scene** mezőbe. A **Draw Pile** és a **Discard Pile** egyelőre üres marad.

### A csata képernyője

A `FighterView` kap egy mozdulatot:

```csharp
/// <summary>Egyet lép a másik felé, aztán vissza.</summary>
public void Lunge(float distance)
{
    Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad);
    tween.TweenProperty(_picture, "position:x", _pictureHome.X + distance, 0.12);
    tween.TweenProperty(_picture, "position:x", _pictureHome.X, 0.2);
}
```

Új scene, a gyökere **User Interface**, a neve `BattleScreen`. Mentsd el: `battle_screen.tscn`. A **Mouse > Filter** **Ignore**. A gyerekei, ebben a sorrendben:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `NameLabel` | `Label` | `326`, `28` | `500`, `54` | `TitleLabel`, **Text** `Csontos úr`, **Font Size** `46`, mindkét **Alignment** **Center** |
| `ComplaintLabel` | `Label` | `366`, `86` | `420`, `60` | **Text** `Hiányzik egy csontja. Már kétszer átszámolta.`, **Custom Minimum Size** `420` és `0`, **Autowrap Mode** **Word (Smart)**, **Horizontal Alignment** **Center** |
| `GuardView` | `fighter_view.tscn` | `24`, `104` | | **Stamina Icon** `courage.svg` |
| `EnemyView` | `fighter_view.tscn` | `850`, `104` | | **Stamina Icon** `alert.svg` |
| `OilRow` | `TextureRect` | `24`, `500` | `144`, `48` | `oil.svg`, **Expand Mode** **Ignore Size**, **Stretch Mode** **Tile** |
| `OilLabel` | `Label` | `28`, `456` | `160`, `40` | **Text** `3 csepp`, **Vertical Alignment** **Bottom** |
| `DrawPile` | `badge.tscn` | `24`, `584` | `80`, `48` | |
| `DiscardPile` | `badge.tscn` | `1050`, `584` | `80`, `48` | |
| `EndTurnButton` | `Button` | `950`, `500` | `178`, `52` | **Text** `Kör vége` |
| `HandView` | `hand_view.tscn` | `226`, `438` | | |

A `HandView` node-on most már van mit húzni a két üres mezőbe: a `DrawPile` és a `DiscardPile` node-ot. Innen érkeznek a lapok, és ide mennek.

A scriptje (`BattleScreen.cs`):

```csharp
using System.Threading.Tasks;
using Godot;

/// <summary>A csata képernyője: megmutatja, ami a szabályokban történik, és hagy időt megnézni.</summary>
public partial class BattleScreen : Control
{
    private const int OilDropWidth = 48;
    private const int MostOilDrops = 4;
    private const float LungeDistance = 50;

    private FighterView _guardView;
    private FighterView _enemyView;
    private HandView _handView;
    private TextureRect _oilRow;
    private Label _oilLabel;
    private Badge _drawPile;
    private Badge _discardPile;
    private Button _endTurnButton;

    private Battle _battle;
    private TaskCompletionSource _turnEnd;

    public override void _Ready()
    {
        _guardView = GetNode<FighterView>("GuardView");
        _enemyView = GetNode<FighterView>("EnemyView");
        _handView = GetNode<HandView>("HandView");
        _oilRow = GetNode<TextureRect>("OilRow");
        _oilLabel = GetNode<Label>("OilLabel");
        _drawPile = GetNode<Badge>("DrawPile");
        _discardPile = GetNode<Badge>("DiscardPile");
        _endTurnButton = GetNode<Button>("EndTurnButton");

        _handView.CardPlayed += OnHandCardPlayed;
        _endTurnButton.Pressed += () => _turnEnd.TrySetResult();
    }

    /// <summary>Végigjátszik egy csatát, és csak akkor tér vissza, amikor vége.</summary>
    public async Task Play(Battle battle)
    {
        _battle = battle;
        _guardView.Introduce(battle.Guard, "guard");
        _enemyView.Introduce(battle.Enemy, "skeleton");

        while (!battle.IsOver)
        {
            battle.StartTurn();
            ShowBattle();
            await WaitForPlayer();

            battle.EndTurn();
            ShowBattle();
            await Wait(0.5);
        }

        await Wait(1.5);
    }

    /// <summary>A te köröd addig tart, amíg meg nem nyomod a gombot, vagy el nem dől a csata.</summary>
    private async Task WaitForPlayer()
    {
        _turnEnd = new TaskCompletionSource();
        _endTurnButton.Disabled = false;
        await _turnEnd.Task;
        _endTurnButton.Disabled = true;
    }

    private void OnHandCardPlayed(Card card)
    {
        _battle.Play(card);
        _guardView.Lunge(LungeDistance);
        ShowBattle();

        if (_battle.IsOver)
        {
            _turnEnd.TrySetResult();
        }
    }

    private void ShowBattle()
    {
        _guardView.Show(_battle.Guard);
        _enemyView.Show(_battle.Enemy);
        _handView.Show(_battle);

        _oilLabel.Text = $"{_battle.Oil} csepp";
        _oilRow.Size = new Vector2(OilDropWidth * Mathf.Min(_battle.Oil, MostOilDrops), _oilRow.Size.Y);
        _oilRow.Visible = _battle.Oil > 0;
        _drawPile.Show("draw-pile", $"{_battle.Deck.DrawCount}", "Innen húzol. Ha elfogy, az eldobott lapokból lesz új.");
        _discardPile.Show("discard-pile", $"{_battle.Deck.DiscardCount}", "Az eldobott lapok.");
    }

    private async Task Wait(double seconds)
    {
        await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
    }
}
```

A `Play` metódust olvasd úgy, mint egy receptet. Amíg nincs vége: kezdődjön a kör, mutasd meg, várd meg a játékost, zárd le a kört, mutasd meg, várj fél másodpercet. A szabályokat mindig a `Battle` hívásai végzik, egy pillanat alatt. A várakozás csak a szemednek kell.

**Az olaj** számmal is látszik. A *Második műszak* és a többi olajos lap után nyolc csepp is lehet, annyinak viszont a kártyák mellett már nincs helye: négynél több sosem látszik belőle.

**A `_turnEnd.Task`** kétféleképpen fejeződhet be: megnyomod a gombot, vagy a kijátszott lap eldönti a csatát. A `TrySetResult` a második hívásnál nem csinál semmit, és nem is hibázik.

A `game.tscn` scene-ben illeszd be a `battle_screen.tscn` scene-t a `CardChoice` **elé**, és a `CardChoice` **Visible** mezőjét kapcsold ki. A `Game.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Egyelőre egyik csata a másik után.</summary>
public partial class Game : Control
{
    public override async void _Ready()
    {
        BattleScreen battleScreen = GetNode<BattleScreen>("BattleScreen");
        CardKind.Load();

        while (true)
        {
            await battleScreen.Play(new Battle(50, 32, GetStartingCards(), Random.Shared));
        }
    }

    private static IEnumerable<Card> GetStartingCards()
    {
        string[] ids = ["hush", "hush", "hush", "hush", "hush", "blanket", "blanket", "blanket", "blanket", "big-yawn"];
        return ids.Select(id => new Card(CardKind.Get(id)));
    }
}
```

![Ha elég magasra húzod, kijátszottad](img/drag.png)

Futtasd. Csontos úr szótlanul tűri. Egyelőre nincs köre, ezért nem ijeszt, és az ásítása sem múlik el, mert az a saját köre végén csökkenne. Pár kör alatt elalszik, és jön elölről. Figyeld közben a két számlálót: amikor a húzópakli elfogy, a dobott lapok visszakerülnek.

## 13.6. Aki nem tud aludni

### Ugyanaz fordítva

Mit csinál egy ellenfél? Ijeszt, takarózik, összezavar. Ezek ugyanazok a hatások, mint a tieid:

![Ugyanazok az építőkockák](img/effects.svg)

Egyetlen dolog van, amit csak ők tudnak: libabőrt tesznek a paklidba. Ehhez új hatás kell, `JunkEffect.cs`:

```csharp
/// <summary>Használhatatlan lapot tesz a dobott lapok közé.</summary>
public record JunkEffect(string Card, int Count) : Effect
{
    public override string Name => CardKind.Get(Card).Name;
    public override string Icon => "junk";

    public override string GetValue(Fighter user, Fighter target)
    {
        return $"{Count}";
    }

    public override void Apply(Battle battle, Fighter user, Fighter target)
    {
        for (int i = 0; i < Count; i++)
        {
            battle.Deck.AddToDiscard(new Card(CardKind.Get(Card)));
        }
    }
}
```

A `Deck` osztályba, a `Draw` alá:

```csharp
public void AddToDiscard(Card card)
{
    _discardPile.Add(card);
}
```

Az `Effect` attribútumai közé pedig a hatodik:

```csharp
[JsonDerivedType(typeof(JunkEffect), "junk")]
```

Ennyi egy új hatás. A képernyőhöz, a csatához és a többi öthöz nem kellett hozzányúlni.

### Az ellenfelek

Az `enemies.json` harmadik lakója:

```json
{
  "id": "sheet-ghost",
  "name": "Lepedős",
  "complaint": "Túl forrón mosták. Azóta kilóg a lába.",
  "stamina": 28,
  "place": "Grave",
  "moves": [
    {
      "name": "Huhog",
      "effects": [ { "type": "drain", "amount": 5 }, { "type": "junk", "card": "goosebumps", "count": 1 } ]
    },
    { "name": "Átmegy rajtad", "effects": [ { "type": "drain", "amount": 9 } ] },
    {
      "name": "Sóhajt",
      "effects": [ { "type": "status", "status": "Confused", "amount": 2 }, { "type": "cover", "amount": 5 } ]
    }
  ]
}
```

Hogy hol lehet vele találkozni, azt a `PlaceKind.cs` sorolja fel:

```csharp
using System.Text.Json.Serialization;

/// <summary>Mi van a temető egyik pontján.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PlaceKind>))]
public enum PlaceKind
{
    /// <summary>Egy sír, könnyebb ellenféllel.</summary>
    Grave,

    /// <summary>Egy díszes síremlék: nehezebb ellenfél, ritka lap.</summary>
    Monument,

    /// <summary>Pad: tea vagy selejtezés.</summary>
    Bench,

    /// <summary>A kripta, az éjszaka végén.</summary>
    Crypt
}
```

`EnemyMove.cs`:

```csharp
/// <summary>Amit egy halott csinálni tud.</summary>
public record EnemyMove(string Name, Effect[] Effects);
```

`EnemyKind.cs`:

```csharp
/// <summary>Egy nyughatatlan halott adatai.</summary>
/// <param name="Id">A képe neve.</param>
/// <param name="Name">A sírkövén is ez áll.</param>
/// <param name="Complaint">Miért nem tud aludni.</param>
/// <param name="Stamina">Ennyire éber.</param>
/// <param name="Place">Milyen helyen lehet vele találkozni.</param>
/// <param name="Moves">Amiket csinálni szokott.</param>
public record EnemyKind(string Id, string Name, string Complaint, int Stamina, PlaceKind Place, EnemyMove[] Moves)
{
    public static EnemyKind[] All { get; private set; } = [];

    public static void Load()
    {
        All = JsonFile.Load<EnemyKind[]>("res://enemies.json");
    }
}
```

### Mire készül?

![Egy csata](img/turn-flow.svg)

A `Battle.cs` elejére `using System.Linq;`. A konstruktor mostantól tudja, ki az ellenfél, és a bátorságod sem feltétlenül teli:

```csharp
private readonly Random _random;

public Battle(EnemyKind enemyKind, int courage, int maxCourage, IEnumerable<Card> cards, Random random)
{
    _random = random;
    EnemyKind = enemyKind;
    Guard = new Fighter(courage, maxCourage);
    Enemy = new Fighter(enemyKind.Stamina, enemyKind.Stamina);
    Deck = new Deck(cards, random);
}

public EnemyKind EnemyKind { get; }
```

```csharp
/// <summary>Erre készül az ellenfél.</summary>
public EnemyMove NextMove { get; private set; }
```

```csharp
/// <summary>A te köröd: friss olaj, öt új lap, és kiderül, mire készül a másik.</summary>
public void StartTurn()
{
    Guard.StartTurn();
    Oil = OilPerTurn;
    Deck.Draw(HandSize);

    EnemyMove[] moves = [.. EnemyKind.Moves.Where(move => move != NextMove)];
    NextMove = moves[_random.Next(moves.Length)];
}
```

```csharp
/// <summary>Az ellenfél megteszi, amire készült, ha még ébren van.</summary>
public void PlayEnemyTurn()
{
    if (!IsOver)
    {
        Use(NextMove.Effects, Enemy, Guard);
        Enemy.EndTurn();
    }
}
```

Az ellenfél **a te köröd elején** sorsolja ki, mit fog tenni, és te ezt látod. Emiatt a csata nem szerencsejáték. Ha tudod, hogy most csak meghajol, minden olajat álmosításra költesz. Ha a *Magas C* jön, előkerül a dunyha. A `move != NextMove` miatt kétszer egymás után sosem csinálja ugyanazt.

Az utolsó kör végén még egy szépség: aki az altatódaltól a saját köre elején alszik el, az már nem ijeszt. A `PlayEnemyTurn` ezért kérdezi meg, vége van-e.

### Szándék a feje fölött

A `battle_screen.tscn` scene-ben az `EnemyView` után egy `VBoxContainer`, a neve `Intent`. A **Position** `850` és `20`, a **Size** `260` és `100`, a **Separation** `0`, az **Alignment** **End**. Két gyereke van, mindkettő egyedi névvel:

| Node | Típus | Egyéb |
|---|---|---|
| `MoveLabel` | `Label` | `TitleLabel`, **Text** `Zörög`, **Font Size** `24`, **Horizontal Alignment** **Center** |
| `MoveRow` | `badge_row.tscn` | **Alignment** **Center** |

A `BattleScreen` új mezői:

```csharp
private Control _intent;
private BadgeRow _moveRow;
private Label _moveLabel;
private Label _nameLabel;
private Label _complaintLabel;
```

A `_Ready` metódusba a párjuk:

```csharp
_intent = GetNode<Control>("Intent");
_moveRow = GetNode<BadgeRow>("%MoveRow");
_moveLabel = GetNode<Label>("%MoveLabel");
_nameLabel = GetNode<Label>("NameLabel");
_complaintLabel = GetNode<Label>("ComplaintLabel");
```

A `ShowBattle` végére:

```csharp
_intent.Visible = !_battle.IsOver;
_moveLabel.Text = _battle.NextMove.Name;
_moveRow.Clear();

foreach (Effect effect in _battle.NextMove.Effects)
{
    string hint = effect is StatusEffect statusEffect ? statusEffect.Status.GetHint() : "Erre készül.";
    _moveRow.Add(effect.Icon, effect.GetValue(_battle.Enemy, _battle.Guard), hint);
}
```

Az ikon mellé a `GetValue` írja a számot, felcserélt szereplőkkel: most az ellenfél csinálja, és te kapod. Ha zavarban van, a szám magától kisebb lesz. Az állapotok ikonja a buborékban a magyarázatot is megkapja, a kérdőjel tehát itt sem rejtély.

És a recept új lépései. A `Play` teljes egészében:

```csharp
/// <summary>Végigjátszik egy csatát, és csak akkor tér vissza, amikor vége.</summary>
public async Task Play(Battle battle)
{
    _battle = battle;
    EnemyKind enemyKind = battle.EnemyKind;
    _nameLabel.Text = enemyKind.Name;
    _complaintLabel.Text = enemyKind.Complaint;
    _guardView.Introduce(battle.Guard, "guard");
    _enemyView.Introduce(battle.Enemy, enemyKind.Id);

    while (!battle.IsOver)
    {
        battle.StartTurn();
        ShowBattle();
        await WaitForPlayer();

        battle.EndTurn();
        ShowBattle();
        await Wait(0.5);

        if (!battle.IsOver)
        {
            _enemyView.Lunge(-LungeDistance);
            await Wait(0.12);
            battle.PlayEnemyTurn();
            ShowBattle();
            await Wait(0.7);
        }
    }

    if (battle.Guard.IsOut)
    {
        _guardView.RunAway();
    }
    else
    {
        _enemyView.FallAsleep(enemyKind.Id);
    }

    await Wait(1.5);
}
```

A két búcsú a `FighterView` osztályban:

```csharp
public void FallAsleep(string picture)
{
    _picture.Texture = GD.Load<Texture2D>($"res://images/{picture}-asleep.svg");
}

public void RunAway()
{
    Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
    tween.TweenProperty(_picture, "position:x", _pictureHome.X - 400, 0.7);
}
```

A `Game.cs` most véletlen ellenfelet kér. A `CardKind.Load();` alá:

```csharp
EnemyKind.Load();
```

A `while` ciklus magja pedig:

```csharp
EnemyKind enemyKind = EnemyKind.All[Random.Shared.Next(EnemyKind.All.Length)];
await battleScreen.Play(new Battle(enemyKind, 50, 50, GetStartingCards(), Random.Shared));
```

![A Fejetlen Lovas körbe fog vágtatni: kétszer hat](img/intent.png)

Futtasd. Heten vannak, és mindegyik máshogy kellemetlen. Ha a Gróffal kezdesz, az sajnos nem lesz hosszú ismeretség: ő az éjszaka végére való, és a kezdőpakli kevés hozzá. Ha egy szám lila a kártyán, most más, mint amit rányomtattak. A *Nagy ásítás* után a *Csitt!* már kilencet ér.

## 13.7. A temető térképe

### Pontok és utak

A `night.json` első három pontja:

```json
  { "id": 0, "hour": 22, "kind": "Grave", "next": [2, 3] },
  { "id": 1, "hour": 22, "kind": "Grave", "next": [3, 4] },
  { "id": 2, "hour": 23, "kind": "Grave", "next": [5, 6] },
```

A `next` azt sorolja fel, hová lehet innen továbbmenni. Ennyi kell egy térképhez: pontok, és hogy melyikből melyikbe vezet út. `Place.cs`:

```csharp
/// <summary>Egy pont a temető térképén.</summary>
/// <param name="Id">Erre hivatkoznak a többi pontból.</param>
/// <param name="Hour">Ennyi óra van, mire odaérsz.</param>
/// <param name="Kind">Mi van ott.</param>
/// <param name="Next">Innen ezekre a pontokra lehet továbbmenni.</param>
public record Place(int Id, int Hour, PlaceKind Kind, int[] Next);
```

### Az éjszaka

Ami csatáról csatára megmarad, az az éjszakáé: a bátorságod, a paklid és a megtett út. `Night.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Egy éjszaka: a bátorságod, a paklid, és hogy hol jársz.</summary>
public class Night(Random random)
{
    public static readonly int MaxCourage = 50;
    public static readonly int TeaCourage = 18;

    private readonly Place[] _places = JsonFile.Load<Place[]>("res://night.json");
    private readonly List<EnemyKind> _metEnemies = [];

    public Random Random => random;
    public int Courage { get; private set; } = MaxCourage;
    public List<Card> Cards { get; } = [.. GetStartingCards()];
    public IReadOnlyList<Place> Places => _places;

    /// <summary>Ahol ma már jártál, sorrendben.</summary>
    public List<Place> Path { get; } = [];

    public Place Place => Path.LastOrDefault();

    /// <summary>Ahová most lehet menni.</summary>
    public IEnumerable<Place> NextPlaces => Place is null
        ? _places.Where(place => place.Hour == _places[0].Hour)
        : _places.Where(place => Place.Next.Contains(place.Id));

    public void GoTo(Place place)
    {
        Path.Add(place);
    }

    public void DrinkTea()
    {
        Courage = Math.Min(MaxCourage, Courage + TeaCourage);
    }

    /// <summary>Csata azzal, aki ezen a helyen lakik. Ha lehet, olyannal, akivel ma még nem találkoztál.</summary>
    public Battle StartBattle()
    {
        EnemyKind[] enemies = [.. EnemyKind.All.Where(enemy => enemy.Place == Place.Kind)];
        EnemyKind[] newEnemies = [.. enemies.Except(_metEnemies)];
        EnemyKind[] choices = newEnemies.Length > 0 ? newEnemies : enemies;
        EnemyKind enemy = choices[random.Next(choices.Length)];
        _metEnemies.Add(enemy);
        return new Battle(enemy, Courage, MaxCourage, Cards, random);
    }

    public void EndBattle(Battle battle)
    {
        Courage = battle.Guard.Stamina;
    }

    private static IEnumerable<Card> GetStartingCards()
    {
        string[] ids = ["hush", "hush", "hush", "hush", "hush", "blanket", "blanket", "blanket", "blanket", "big-yawn"];
        return ids.Select(id => new Card(CardKind.Get(id)));
    }
}
```

- **A `Path`** az eddigi út. Az utolsó eleme az a hely, ahol állsz. Az elején üres, ezért a `Place` ilyenkor `null`, és a `NextPlaces` az első óra pontjait adja.
- **Minden csata új `Battle`**, új `Fighter`-rel és új `Deck`-kel. A libabőr, az altatódal és a kijátszott egyszeri lapok ezzel maguktól eltűnnek, senkinek sem kell takarítania. Csak a bátorságot kell visszaírni, ezt teszi az `EndBattle`.
- **A `_metEnemies`** miatt nem futsz bele kétszer Csontos úrba, amíg van olyan, akit még nem ismersz.
- **A `random` kívülről jön.** Ugyanabból a **magból** ugyanaz az éjszaka lesz. Hibakereséshez aranyat ér.

### A térkép képernyője

Új scene, a gyökere `ColorRect`, a neve `MapScreen`. Mentsd el: `map_screen.tscn`. A **Color** `0f122e99`, az anchor menüben **Full Rect**. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Places` | `Control` | | | **Full Rect**, **Mouse > Filter** **Ignore** |
| `Guard` | `TextureRect` | `20`, `240` | `64`, `84` | `guard.svg`, **Ignore Size**, **Keep Aspect Centered**, **Mouse > Filter** **Ignore** |
| `Courage` | `badge.tscn` | `28`, `24` | `130`, `36` | |
| `DeckButton` | `Button` | `916`, `20` | `208`, `46` | **Text** `A paklid: 10 lap`, **Focus > Mode** **None** |

A scriptje (`MapScreen.cs`):

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>A temető térképe: balról jobbra telnek az órák.</summary>
public partial class MapScreen : Control
{
    private const float FirstX = 150;
    private const float HourWidth = 130;
    private const float MiddleY = 320;
    private const float RowHeight = 130;
    private const float HourLabelY = 590;
    private const double WalkTime = 0.6;

    [Export] private Color _pathColor;
    [Export] private Color _walkedColor;

    private Control _places;
    private TextureRect _guard;
    private Badge _courage;
    private Button _deckButton;
    private Night _night;

    public event Action DeckPressed;

    public override void _Ready()
    {
        _places = GetNode<Control>("Places");
        _guard = GetNode<TextureRect>("Guard");
        _courage = GetNode<Badge>("Courage");
        _deckButton = GetNode<Button>("DeckButton");
        _deckButton.Pressed += () => DeckPressed?.Invoke();
    }

    /// <summary>Az utak a pontok alá kerülnek, mert a szülő rajza mindig a gyerekei mögött van.</summary>
    public override void _Draw()
    {
        if (_night is null)
        {
            return;
        }

        foreach (Place place in _night.Places)
        {
            foreach (Place next in _night.Places.Where(next => place.Next.Contains(next.Id)))
            {
                bool isWalked = _night.Path.Contains(place) && _night.Path.Contains(next);
                DrawDashedLine(GetPoint(place), GetPoint(next), isWalked ? _walkedColor : _pathColor, isWalked ? 6 : 3, 10);
            }
        }

        foreach (IGrouping<int, Place> hour in _night.Places.GroupBy(place => place.Hour))
        {
            Vector2 position = new(GetPoint(hour.First()).X - HourWidth / 2, HourLabelY);
            DrawString(GetThemeDefaultFont(), position, $"{hour.Key}:00", HorizontalAlignment.Center, HourWidth, 22, _pathColor);
        }
    }

    /// <summary>Megvárja, amíg rákattintasz egy elérhető pontra, és odasétál az őrrel.</summary>
    public async Task<Place> Choose(Night night)
    {
        _night = night;
        QueueRedraw();
        TaskCompletionSource<Place> choice = new();

        foreach (Place place in night.Places)
        {
            AddButton(place).Pressed += () => choice.TrySetResult(place);
        }

        _guard.Position = GetGuardPosition(night.Place);
        _deckButton.Disabled = false;
        _courage.Show("courage", $"{night.Courage} / {Night.MaxCourage}", "A bátorságod. Csatáról csatára megmarad.");
        _deckButton.Text = $"A paklid: {night.Cards.Count} lap";
        Show();
        Place chosenPlace = await choice.Task;
        _deckButton.Disabled = true;

        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(_guard, "position", GetGuardPosition(chosenPlace), WalkTime);
        await ToSignal(tween, Tween.SignalName.Finished);
        Hide();

        foreach (Node button in _places.GetChildren())
        {
            button.QueueFree();
        }

        return chosenPlace;
    }

    private TextureButton AddButton(Place place)
    {
        bool isReachable = _night.NextPlaces.Contains(place);

        Texture2D picture = GD.Load<Texture2D>($"res://images/place-{place.Kind}.svg".ToLowerInvariant());

        TextureButton button = new()
        {
            TextureNormal = picture,
            Position = GetPoint(place) - picture.GetSize() / 2,
            Disabled = !isReachable,
            Modulate = isReachable ? Colors.White : Colors.DimGray,
            TooltipText = GetHint(place.Kind)
        };

        _places.AddChild(button);
        return button;
    }

    private Vector2 GetPoint(Place place)
    {
        int[] hours = [.. _night.Places.Select(other => other.Hour).Distinct()];
        Place[] sameHour = [.. _night.Places.Where(other => other.Hour == place.Hour)];
        float column = Array.IndexOf(hours, place.Hour);
        float row = Array.IndexOf(sameHour, place) - (sameHour.Length - 1) / 2f;
        return new Vector2(FirstX + column * HourWidth, MiddleY + row * RowHeight);
    }

    private Vector2 GetGuardPosition(Place place)
    {
        Vector2 point = place is null ? new Vector2(50, MiddleY) : GetPoint(place);
        return point - new Vector2(_guard.Size.X / 2, _guard.Size.Y);
    }

    private static string GetHint(PlaceKind kind)
    {
        return kind switch
        {
            PlaceKind.Grave => "Sír. Valaki motoszkál.",
            PlaceKind.Monument => "Díszes síremlék. Nehezebb ellenfél, ritkább lap.",
            PlaceKind.Bench => "Pad. Tea, vagy eggyel kevesebb lap.",
            _ => "A kripta."
        };
    }
}
```

Fordíts, és állítsd be a két színt: **Path Color** `b8c2eb`, **Walked Color** `f2c65a`.

- **A `_Draw`** szaggatott vonalat húz minden pontpár közé, amelyet út köt össze. Amerre jártál, az vastagabb és arany. A pontok `TextureButton` node-ok, és mivel a gyerekek a szülő rajza *fölé* kerülnek, a vonalak vége eltűnik alattuk.
- **A `GetPoint`** az adatból számolja ki a helyet: az óra adja az oszlopot, az azonos órájú pontok közötti sorszám a sort. A `night.json` fájlban ezért nincs egyetlen koordináta sem. Ha beszúrsz egy új pontot, a többi magától odébb húzódik.
- **A pont helye a kép méretéből jön**, és nem a gomb `Size` értékéből. A gomb a fába kerülésig 0 × 0 képpontos.
- **A `Choose`** megint ígéret: megvárja a kattintást, odasétál, eltünteti magát, és visszaadja a helyet.
- **A `DeckButton` nem kér fókuszt.** Egy megnyomott gomb különben magánál tartja a billentyűzetet, és a szóköz újra megnyomná, miközben a paklidat nézed.

### Összekötés

A csata mostantól csak akkor látszik, ha tart. A `BattleScreen` osztály `Play` metódusában az `_enemyView.Introduce(…)` alá:

```csharp
Show();
```

és a metódus legvégére, az utolsó `Wait` után:

```csharp
Hide();
```

A `game.tscn` scene-ben a `BattleScreen` **Visible** mezőjét kapcsold ki, és illeszd be elé a `map_screen.tscn` scene-t. A sorrend felülről: `Night`, `MapScreen`, `BattleScreen`, `CardChoice`. A `Game.cs`:

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>Az éjszaka menete, elejétől a végéig, abban a sorrendben, ahogy történik.</summary>
public partial class Game : Control
{
    /// <summary>Ugyanabból a magból mindig ugyanaz az éjszaka lesz. Nullánál mindig más.</summary>
    [Export] private int _seed;

    private MapScreen _mapScreen;
    private BattleScreen _battleScreen;
    private CardChoice _cardChoice;
    private Night _night;

    public override async void _Ready()
    {
        _mapScreen = GetNode<MapScreen>("MapScreen");
        _battleScreen = GetNode<BattleScreen>("BattleScreen");
        _cardChoice = GetNode<CardChoice>("CardChoice");
        _mapScreen.DeckPressed += OnMapDeckPressed;

        CardKind.Load();
        EnemyKind.Load();

        while (true)
        {
            await PlayNight();
        }
    }

    private async Task PlayNight()
    {
        int seed = _seed == 0 ? Random.Shared.Next() : _seed;
        GD.Print($"Az éjszaka magja: {seed}");
        _night = new Night(new Random(seed));

        while (_night.NextPlaces.Any())
        {
            _night.GoTo(await _mapScreen.Choose(_night));

            if (_night.Place.Kind == PlaceKind.Bench)
            {
                _night.DrinkTea();
            }
            else if (!await Fight())
            {
                return;
            }
        }
    }

    /// <summary>Igaz, ha az őr maradt talpon.</summary>
    private async Task<bool> Fight()
    {
        Battle battle = _night.StartBattle();
        await _battleScreen.Play(battle);
        _night.EndBattle(battle);
        return _night.Courage > 0;
    }

    private async void OnMapDeckPressed()
    {
        await _cardChoice.Choose("A paklid", _night.Cards, "Vissza");
    }
}
```

![Éjjel egy óra](img/map.png)

Olvasd el a `PlayNight` metódust hangosan. *Amíg van hová menni: menj oda, amit a térképen választottál. Ha pad, igyál teát. Ha nem, csatázz, és ha elfogyott a bátorságod, vége.* Ez az egész játék, és abban a sorrendben van leírva, ahogy történik. Az `await` nélkül ugyanez metódusokra, jelzésekre és egy „hol is tartunk” változóra esne szét.

A gomb jobb felül megmutatja a paklidat, ugyanazzal a képernyővel, amelyikkel később lapot választasz. A **Seed** mezőbe írt szám megismétli az éjszakát. Az utolsóét az **Output** panelről tudod kiolvasni.

## 13.8. Egy teljes éjszaka

Hiányzik, amitől a pakliépítős pakliépítős: a jutalom. És persze a hirdetés.

### Papírlap

Új scene, a gyökere `ColorRect`, a neve `MessagePanel`. Mentsd el: `message_panel.tscn`. A **Color** `0a0d1f99`, az anchor menüben **Full Rect**, a **Visible** kikapcsolva. A gyerekei:

| Node | Típus | Position | Size | Egyéb |
|---|---|---|---|---|
| `Letter` | `TextureRect` | `266`, `104` | `620`, `440` | `letter.svg`, **Ignore Size** |
| `Letter/TitleLabel` | `Label` | `40`, `34` | `540`, `60` | `TitleLabel`, **Text** `Éjszakai temetőőrt keresünk`, **Font Size** `42`, **Font Color** `171a2e`, mindkét **Alignment** **Center** |
| `Letter/TextLabel` | `Label` | `55`, `104` | `510`, `220` | **Text** `Könnyű munka, csendes környezet.`, **Custom Minimum Size** `510` és `0`, **Autowrap Mode** **Word (Smart)**, **Font Size** `23`, **Font Color** `171a2e`, mindkét **Alignment** **Center** |
| `Letter/AnswerRow` | `HBoxContainer` | `30`, `344` | `560`, `52` | **Separation** `20`, **Alignment** **Center** |

A `Letter` három gyereke kapjon egyedi nevet. A scriptje (`MessagePanel.cs`):

```csharp
using System.Threading.Tasks;
using Godot;

/// <summary>Egy papírlap szöveggel és egy vagy több válasszal.</summary>
public partial class MessagePanel : Control
{
    private Label _titleLabel;
    private Label _textLabel;
    private HBoxContainer _answerRow;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("%TitleLabel");
        _textLabel = GetNode<Label>("%TextLabel");
        _answerRow = GetNode<HBoxContainer>("%AnswerRow");
    }

    /// <summary>Megvárja a választ, és visszaadja a sorszámát.</summary>
    public async Task<int> Ask(string title, string text, params string[] answers)
    {
        _titleLabel.Text = title;
        _textLabel.Text = text;
        TaskCompletionSource<int> choice = new();

        for (int i = 0; i < answers.Length; i++)
        {
            int index = i;
            Button button = new() { Text = answers[i] };
            button.Pressed += () => choice.TrySetResult(index);
            _answerRow.AddChild(button);
        }

        Show();
        int answer = await choice.Task;
        Hide();

        foreach (Node button in _answerRow.GetChildren())
        {
            button.QueueFree();
        }

        return answer;
    }
}
```

A `params` miatt az `Ask` végére annyi választ írsz, ahányat akarsz, vesszővel elválasztva. Gombot is annyit készít, és azt adja vissza, hányadikra kattintottál.

### Három lapból egy

A `Night` két új állandója:

```csharp
private const int CardChoices = 3;
private const double RareChance = 0.15;
```

```csharp
/// <summary>Három különböző lap, amelyekből egyet el lehet tenni.</summary>
public CardKind[] GetReward()
{
    List<CardKind> reward = [];

    while (reward.Count < CardChoices)
    {
        bool isRare = Place.Kind == PlaceKind.Monument || random.NextDouble() < RareChance;
        Rarity rarity = isRare ? Rarity.Rare : Rarity.Common;
        CardKind[] kinds = [.. CardKind.All.Where(kind => kind.Rarity == rarity).Except(reward)];
        reward.Add(kinds[random.Next(kinds.Length)]);
    }

    return [.. reward];
}
```

A síremlék lakója mindig ritka lapot ad, a többieknél száz lapból tizenöt az. Az `Except` gondoskodik róla, hogy a három lap három különböző legyen.

### A Game összeáll

A `game.tscn` scene-ben a `Night` után egy `TextureRect`, a neve `Dawn`: `dawn.svg`, **Full Rect**, **Mouse > Filter** **Ignore**, a **Visible** kikapcsolva. A `MapScreen` **Visible** mezőjét is kapcsold ki, és a legvégére illeszd be a `message_panel.tscn` scene-t.

A `Game.cs` elejére két szöveg:

```csharp
private const string AdText = "Könnyű munka, csendes környezet.\nA lakók nyugodtak.*\n\n* Többnyire.";

private const string RulesText = "Egy lapot úgy játszol ki, hogy felfelé húzod. Olajba kerül, és egy körre három csepp jut.\n"
    + "Az ellenfél feje fölött látod, mire készül. A takaró felfogja, amit rád ijeszt.\n"
    + "Ha elálmosodik, nyertél. Ha elfogy a bátorságod, hazaszaladsz.";
```

A mezők és a `_Ready` metódus két új sora:

```csharp
private MessagePanel _messagePanel;
private CanvasItem _dawn;
```

```csharp
_messagePanel = GetNode<MessagePanel>("MessagePanel");
_dawn = GetNode<CanvasItem>("Dawn");
```

A `while (true)` elé a hirdetés és a szabályok:

```csharp
await _messagePanel.Ask("Éjszakai temetőőrt keresünk", AdText, "Jelentkezem");
await _messagePanel.Ask("A műszak rendje", RulesText, "Értem");
```

És a metódusok:

```csharp
private async Task PlayNight()
{
    int seed = _seed == 0 ? Random.Shared.Next() : _seed;
    GD.Print($"Az éjszaka magja: {seed}");
    _night = new Night(new Random(seed));
    _dawn.Hide();

    while (_night.NextPlaces.Any())
    {
        _night.GoTo(await _mapScreen.Choose(_night));

        if (_night.Place.Kind == PlaceKind.Bench)
        {
            await Rest();
        }
        else if (!await Fight())
        {
            return;
        }
    }

    _dawn.Show();
    await _messagePanel.Ask("Hajnalodik", "Csend van. Reggel megkérdezik, történt-e valami. „Semmi különös”, mondod.", "Holnap is jövök");
}

/// <summary>Igaz, ha az őr maradt talpon.</summary>
private async Task<bool> Fight()
{
    Battle battle = _night.StartBattle();
    await _battleScreen.Play(battle);
    _night.EndBattle(battle);
    string enemyName = battle.EnemyKind.Name;

    if (_night.Courage == 0)
    {
        string text = $"{enemyName} volt az utolsó csepp, {_night.Place.Hour} órakor. A hirdetés holnap megint megjelenik.";
        await _messagePanel.Ask("Hazaszaladtál", text, "Jelentkezem");
        return false;
    }

    if (_night.Place.Kind != PlaceKind.Crypt)
    {
        Card[] reward = [.. _night.GetReward().Select(kind => new Card(kind))];
        Card card = await _cardChoice.Choose($"{enemyName} elaludt. Mit tanultál tőle?", reward, "Semmit");

        if (card is not null)
        {
            _night.Cards.Add(card);
        }
    }

    return true;
}

private async Task Rest()
{
    string text = "Valaki itt felejtett egy termosz teát. Még meleg.\nVagy rendet tehetsz a lapjaid között, és eggyel kevesebbet cipelsz tovább.";
    int answer = await _messagePanel.Ask("Pad", text, $"Megiszom (+{Night.TeaCourage})", "Kidobok egy lapot");

    if (answer == 0)
    {
        _night.DrinkTea();
        return;
    }

    Card card = await _cardChoice.Choose("Melyik lap nem kell többé?", _night.Cards, "Mind kell");
    _night.Cards.Remove(card);
}
```

- **A `Remove(card)`** akkor is rendben van, ha a `card` értéke `null`, vagyis ha mind kell. A listában nincs `null`, tehát nem történik semmi.
- **Miért akarna bárki kidobni egy lapot?** Mert ötöt húzol, és a tizenötödik *Csitt!* elfoglalja egy jobbnak a helyét. A kis pakli gyorsabban körbeér. Ez a műfaj legfurább leckéje: néha attól leszel erősebb, hogy kevesebbed van.

![Mit tanultál tőle?](img/reward.png)

Futtasd, és próbáld meg megérni a hajnalt.

## 13.9. Köd, fény, hang

### Köd

Köd nélkül egy temető csak park. Készíthetnénk hozzá egy képet, amely lassan arrébb csúszik, de a köd nem így mozog. Az gomolyog, sosem ugyanolyan. Ezt a videokártya fogja kiszámolni, minden képpontra, minden képkockán.

A `Game` scene-ben a `Night` után egy `ColorRect`, a neve `Fog`. A **Position** `0` és `330`, a **Size** `1152` és `318`, a **Mouse > Filter** **Ignore**.

1. Az **Inspector** ablakban **CanvasItem > Material > Material**, a lenyílóból **New ShaderMaterial**.
2. Kattints a megjelent anyagra, hogy kinyíljon. A **Shader** mező lenyílójából **New Shader…**
3. A **Create Shader** ablakban a **Path** legyen `res://fog.gdshader`, a többi maradhat. **Create**.
4. Alul megnyílik a **Shader Editor**. A tartalma legyen ez:

```glsl
shader_type canvas_item;

uniform sampler2D noise : repeat_enable;
uniform vec4 color : source_color;
uniform float speed;

void fragment() {
	float slow = texture(noise, UV * vec2(2.0, 1.0) + vec2(TIME * speed, 0.0)).r;
	float fast = texture(noise, UV * vec2(3.0, 1.5) - vec2(TIME * speed * 2.0, 0.0)).r;
	float edge = smoothstep(0.0, 0.5, UV.y);
	COLOR = vec4(color.rgb, slow * fast * edge * color.a);
}
```

5. **Ctrl+S**. Az **Inspector** ablakban megjelent a **Shader Parameters** csoport a három `uniform` adattal.
6. **Noise**: **New NoiseTexture2D**. Kattints rá, és a belsejében a **Seamless** legyen bekapcsolva, a **Noise** pedig **New FastNoiseLite**.
7. **Color**: `b8c4f2`. **Speed**: `0.02`.

![A köd a szerkesztőben is gomolyog](img/fog-editor.png)

Ez nem C#, hanem a Godot saját shadernyelve, de el lehet olvasni. A `fragment` metódus **egyetlen képpontról** szól, és a videokártya egyszerre több ezret futtat belőle.

- **Az `UV`** megmondja, hol van ez a képpont: a bal felső sarok 0; 0, a jobb alsó 1; 1.
- **A `texture(noise, …).r`** kiolvassa a zajkép egyik pontját. A kép szürke, ezért elég a piros csatorna. A `TIME` miatt minden pillanatban egy kicsit arrébbról.
- **Két réteg** úszik egymással szemben, különböző méretben és sebességgel, és összeszorozzuk őket. Ott van köd, ahol épp mindkettő világos. Ettől gomolyog: egyik réteg sem változik, a kettő metszete mindig.
- **Az `edge`** felül 0, a kép felénél már 1. Így a köd nem vonallal kezdődik, hanem elfogy.
- **A `COLOR`** az eredmény: a színt te adtad meg, a sűrűség az átlátszóságba megy.
- **A `repeat_enable`** miatt a zajkép ismétlődik, ha túlszaladunk a szélén, a **Seamless** miatt pedig nem látszik, hol.

### Lámpafény

A `battle_screen.tscn` scene-ben a `BattleScreen` első gyereke legyen egy `TextureRect`, a neve `LampLight`: `lamp-light.svg`, **Ignore Size**, a **Position** `-16` és `30`, a **Size** `440` és `440`, a **Pivot Offset** `220` és `220`, a **Mouse > Filter** **Ignore**. Ha nem látod, a gyökér szeme van becsukva a **Scene** ablakban, szerkesztés közben kinyithatod.

A **Material** itt **New CanvasItemMaterial**, a belsejében a **Blend Mode** **Add**. A **Mix** rátenné a sárga foltot a képre, mint egy matricát. Az **Add** *hozzáadja* a színét ahhoz, ami alatta van, és a fény pont ezt csinálja.

A `BattleScreen` új állandója, mezője, és a párja a `_Ready` metódusban:

```csharp
private const float LightPerOil = 0.2f;
```

```csharp
private TextureRect _lampLight;
```

```csharp
_lampLight = GetNode<TextureRect>("LampLight");
```

A `ShowBattle` metódusba, az `_oilRow.Visible` sor alá:

```csharp
CreateTween().TweenProperty(_lampLight, "scale", Vector2.One * (0.5f + LightPerOil * _battle.Oil), 0.3);
```

Az olaj eddig egy szám volt. Mostantól ha költesz belőle, sötétebb lesz körülötted.

### Hangok

| Scene | Node (`AudioStreamPlayer`) | Hang | Volume dB |
|---|---|---|---|
| `battle_screen.tscn` | `CardSound` | `card.wav` | `-10` |
| `battle_screen.tscn` | `ScareSound` | `scare.wav` | `-6` |
| `battle_screen.tscn` | `AsleepSound` | `asleep.wav` | `-6` |
| `battle_screen.tscn` | `RunAwaySound` | `run-away.wav` | `-6` |
| `game.tscn` | `BellSound` | `bell.wav` | `-10` |
| `game.tscn` | `MorningSound` | `morning.wav` | `-6` |

A mezőket és a `GetNode` sorokat magadtól is megírod. A `Play` hívások helye:

| Hang | Hol szól? |
|---|---|
| `_cardSound` | `BattleScreen`, az `OnHandCardPlayed` metódusban, a `Lunge` után |
| `_scareSound` | `BattleScreen`, a `Play` metódusban, az ellenfél `Lunge` hívása után |
| `_runAwaySound`, `_asleepSound` | `BattleScreen`, a `Play` végén, a `RunAway` és a `FallAsleep` után |
| `_bellSound` | `Game`, a `PlayNight` ciklusában, a `GoTo` után |
| `_morningSound` | `Game`, a `PlayNight` végén, a `_dawn.Show();` után |

Aki elalszik, az Johannes Brahms bölcsődalának elejére alszik el. A toronyóra minden új helynél üt egyet.

![A Gróf 1742 óta először](img/asleep.png)

## 13.10. Melyik lap mennyit ér?

Húsz lap, hét ellenfél, nyolc óra. Honnan tudod, hogy a *Biztatás* megéri-e? És egyáltalán meg lehet-e nyerni?

A 12. fejezetben ehhez végig kellett játszani a robottal az egész falut. Itt a szabályoknak nem kell képernyő, tehát várni sem kell. Új scene, a gyökere egy sima `Node`, a neve `Balance`. Mentsd el: `balance.tscn`. A scriptje (`Balance.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>Robotok éjszakáznak a temetőben, hogy kiderüljön, melyik lap mennyit ér.</summary>
public partial class Balance : Node
{
    private const int NightCount = 2000;

    public override void _Ready()
    {
        CardKind.Load();
        EnemyKind.Load();
        PlayNights("Kapkodó", PickAnyCard);
        PlayNights("Figyelmes", PickBestCard);
        GetTree().Quit();
    }

    private static void PlayNights(string robotName, Func<Battle, Random, Card> pickCard)
    {
        int survivedCount = 0;
        List<(string CardName, bool IsSurvived)> results = [];

        for (int seed = 1; seed <= NightCount; seed++)
        {
            Night night = new(new Random(seed));
            PlayNight(night, pickCard);
            bool isSurvived = night.Courage > 0;
            survivedCount += isSurvived ? 1 : 0;
            results.AddRange(night.Cards.Select(card => (card.Kind.Name, isSurvived)).Distinct());
        }

        GD.Print($"{robotName}: {100.0 * survivedCount / NightCount:F0}%");

        var cards = results
            .GroupBy(result => result.CardName)
            .Select(group => (Name: group.Key, Percent: group.Average(result => result.IsSurvived ? 100 : 0)))
            .OrderByDescending(card => card.Percent);

        GD.Print(string.Join("\n", cards.Select(card => $"  {card.Percent:F0}% {card.Name}")));
    }

    private static void PlayNight(Night night, Func<Battle, Random, Card> pickCard)
    {
        while (night.Courage > 0 && night.NextPlaces.Any())
        {
            Place[] places = [.. night.NextPlaces];
            night.GoTo(places[night.Random.Next(places.Length)]);

            if (night.Place.Kind == PlaceKind.Bench)
            {
                night.DrinkTea();
                continue;
            }

            Battle battle = night.StartBattle();
            PlayBattle(battle, night.Random, pickCard);
            night.EndBattle(battle);

            if (night.Courage > 0 && night.Place.Kind != PlaceKind.Crypt)
            {
                CardKind[] reward = night.GetReward();
                night.Cards.Add(new Card(reward[night.Random.Next(reward.Length)]));
            }
        }
    }

    /// <summary>Ugyanaz a ciklus, mint a képernyőn, csak nem vár senkire.</summary>
    private static void PlayBattle(Battle battle, Random random, Func<Battle, Random, Card> pickCard)
    {
        while (!battle.IsOver)
        {
            battle.StartTurn();

            while (pickCard(battle, random) is { } card)
            {
                battle.Play(card);
            }

            battle.EndTurn();
            battle.PlayEnemyTurn();
        }
    }

    private static Card PickAnyCard(Battle battle, Random random)
    {
        Card[] cards = [.. battle.Deck.Hand.Where(battle.CanPlay)];
        return cards.Length == 0 ? null : cards[random.Next(cards.Length)];
    }

    /// <summary>Az a lap, amelyik a legtöbbet éri egy csepp olajért.</summary>
    private static Card PickBestCard(Battle battle, Random random)
    {
        return battle.Deck.Hand
            .Where(battle.CanPlay)
            .MaxBy(card => card.Kind.Effects.Sum(effect => Rate(effect, battle)) / (card.Kind.Oil + 0.3));
    }

    /// <summary>Durva becslés: nagyjából ennyi álmosítást ér a hatás.</summary>
    private static double Rate(Effect effect, Battle battle)
    {
        int scare = battle.NextMove.Effects
            .OfType<DrainEffect>()
            .Sum(drain => drain.Times * battle.Enemy.GetDrain(drain.Amount, battle.Guard));

        return effect switch
        {
            DrainEffect drain => drain.Times * battle.Guard.GetDrain(drain.Amount, battle.Enemy),
            CoverEffect cover => 1.3 * Math.Clamp(scare - battle.Guard.Cover, 0, cover.Amount),
            StatusEffect { Status: Status.Lullaby } lullaby => 2.5 * lullaby.Amount,
            StatusEffect { Status: Status.Confused } => 0.4 * scare,
            StatusEffect => 6,
            DrawEffect draw => 4 * draw.Count,
            OilEffect oil => 5 * oil.Amount,
            _ => 0
        };
    }
}
```

A `PlayBattle` ugyanaz a recept, mint a `BattleScreen` osztály `Play` metódusa, csak a `Wait` sorok hiányoznak belőle. A két robot egyetlen metódusban különbözik: melyik lapot játsszák ki. A **Kapkodó** bármit, amire telik. A **Figyelmes** megnézi, mire készül a másik, és azt a lapot választja, amelyik egy csepp olajért a legtöbbet éri.

Futtasd **F6**-tal. Kétszer kétezer éjszaka pár másodperc:

```text
Kapkodó: 8%
  15% Biztatás
  12% Egész kórus
  11% Meleg zokni
  10% Zseblámpa
  10% Plüssmackó
  9% Altatódal
  9% Esti mese
  9% Kínos kérdés
  9% Kakaó
  8% Bárányszámolás
  8% Csitt!
  8% Takaró
  8% Nagy ásítás
  7% Ásó
  6% Második műszak
  6% Néma csend
  6% Nagymama párnája
  5% Dunyha
  5% Mély levegő
Figyelmes: 41%
  50% Egész kórus
  50% Néma csend
  46% Zseblámpa
  46% Második műszak
  46% Nagymama párnája
  45% Esti mese
  44% Kínos kérdés
  43% Plüssmackó
  41% Csitt!
  41% Takaró
  41% Nagy ásítás
  41% Meleg zokni
  41% Kakaó
  40% Altatódal
  39% Mély levegő
  39% Dunyha
  38% Ásó
  35% Biztatás
  35% Bárányszámolás
```

Mit mond ez?

- **A figyelem ötször annyit ér, mint a szerencse.** Ugyanazok a lapok, ugyanazok a halottak, 8 helyett 41 százalék. Az ellenfél szándékát tényleg érdemes elolvasni.
- **A *Csitt!*, a *Takaró* és a *Nagy ásítás*** mindenkinél ott van, ezért a számuk ugyanaz, mint az átlagé. Ehhez hasonlítsd a többit.
- **Az *Egész kórus* és a *Néma csend*** megéri a várakozást. A *Dunyha* és az *Ásó* mindkét robotnál az átlag alatt van.
- **A robotot is méred, nemcsak a lapot.** A *Biztatás* a Kapkodónál a legjobb, a Figyelmesnél a két leggyengébb egyike. Nem a lap rossz: a Figyelmes keveset vár tőle, ezért a kör végére hagyja, amikor már nincs mit erősítenie. Ha a `Rate` metódusban 6 helyett 20-at ér az önbizalom, a *Biztatás* 35 százalékról 44-re ugrik.
- **Egyik lap sem nyeri meg helyetted.** Ha valamelyiknél 80 állna, a többi tizenkilencet ki lehetne dobni.

> **Vigyázz a számokkal!** Aki már az első sírnál hazaszalad, az egyetlen jutalmat sem kapott, és csak az alaplapok átlagát rontja. Aki sok lapot gyűjtött, az már attól túlélő. A jutalomlapok ezért mind kicsit jobbnak látszanak, mint amilyenek. Ez a **túlélési torzítás**. A ritka lapokra ez még jobban igaz, mert azok későn jönnek, és a számok maguk is ingadoznak két-három pontot.
>
> **A tisztább mérés:** tedd a lapot a kezdőpakliba (`GetStartingCards`), és nézd meg, mennyit változik *az összes* éjszaka. A *Dunyha* így 41-ről 48-ra, az *Ásó* 47-re, a *Biztatás* 46-ra viszi a Figyelmest, tehát egyikük sem rossz lap. Egy hatodik *Csitt!* viszont 36-ra rontja.

Kipróbáltam azt is, mi történik, ha a robotok soha nem fogadnak el új lapot. Négyezer éjszakából egyetlenegyszer jött el a reggel. A jutalom tehát nem ráadás, hanem maga a játék.

## Próbáld ki

1. Írj be egy számot a **Seed** mezőbe, és játszd végig kétszer ugyanazt az éjszakát, más döntésekkel. Mi marad ugyanaz, és mi nem? Miért?
2. Vedd ki a `StartTurn` metódusból a `Where(move => move != NextMove)` részt. Jobb lett a játék, vagy rosszabb?
3. Cseréld ki a `Card` osztályt rekordra: `public record Card(CardKind Kind);`, és indíts egy csatát. Hány lap látszik a kezedben, és hová lett a többi?
4. Írj be a `cards.json` fájlba egy saját lapot. Kód nem kell hozzá, kép viszont igen: a `cards` mappába egy `.svg`, amelynek a neve a lap `id`-je. A `Balance` scene megmondja, túl erős lett-e.
5. Készíts új hatást: **Bátorítás**, amely visszaad a felhasználó bátorságából. Hány fájlhoz kell hozzányúlni? A `Rate` metódusba is írj neki egy sort, különben a Figyelmes robot nullára becsüli, és mindig utoljára hagyja.
6. Tanítsd meg a robotot selejtezni: ha a padnál 30-nál több a bátorsága, tea helyett dobjon ki egy *Csitt!*-et. Előbb tippeld meg, mennyit javul. (Nálam 41-ről 31 százalékra *javult*.)

## Ellenőrizd

- ☐ Ha kijátszol egy lapot, a legyező összezárul. Ha lejjebb engeded el, a lap visszatalál a helyére.
- ☐ Amire nincs elég olaj, az szürke, és felhúzva is visszajön.
- ☐ Ha az ellenfél ásít, a kártyákon lila, nagyobb szám van. Ha nincs takarása, pontosan annyi fogy.
- ☐ Amikor a húzópakli elfogy, a dobott lapok száma nullára ugrik, a húzópaklié megnő.
- ☐ Az egyszeri lap a csata végéig nem jön vissza, a következő csatában viszont megint ott van.
- ☐ Az ellenfél azt teszi, ami a feje fölött állt, és kétszer egymás után sosem ugyanazt.
- ☐ A libabőr a csata után eltűnik a pakliból.
- ☐ A térképen csak azok a pontok világítanak, amelyekhez út vezet.
- ☐ A paklidat nézegetve nem választasz véletlenül semmit.
- ☐ Jutalomnál meggondolhatod magad: ha a lap mellett engeded el az egeret, nem történik semmi.
- ☐ Ugyanazzal a **Seed** értékkel az első ellenfél ugyanaz.
- ☐ El tudod mondani, miért nem kell a `BattleScreen` osztálynak tudnia, mit csinál az *Esti mese*.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `NotSupportedException: … must specify a type discriminator` | A `"type"` hiányzik, vagy nem az első kulcs. | Tedd a kapcsos zárójel elejére. |
| `JsonException: Read unrecognized type discriminator id 'drian'` | Elgépelt hatás. | Az idézőjelben lévő szó a hibás. A jók listája az `Effect` osztály fölött van. |
| A kártya remeg, ha a szélére viszed az egeret. | A `Lift` az egész kártyát nagyítja. | A `_front` nőjön, ne a `this`. |
| A kártyára nem lehet kattintani. | Valamelyik gyereke elkapja az egeret. | A `Front`, a három kép és az `EffectLabel` **Mouse > Filter** értéke **Ignore**. |
| A kártyán ez áll: `[b]6[/b]`. | Nincs bekapcsolva a **BBCode Enabled**. | Az `EffectLabel` node-on. |
| `NullReferenceException` a `HandView` `AddView` metódusában. | Üres a **Draw Pile** vagy a **Card Scene**. | Az előbbit a `battle_screen.tscn`, az utóbbit a `hand_view.tscn` scene-ben kell kitölteni. |
| Az első **Kör vége** után a körök maguktól peregnek. | A `_turnEnd` még a régi, és az már teljesült. | A `WaitForPlayer` minden hívása új `TaskCompletionSource`-szal kezdődjön. |
| A megnőtt kártya teteje le van vágva. | Kicsi a `Margin` felső margója. | **Theme Overrides > Constants > Margin Top** `70`. |
| A köd helyén egy világos téglalap van. | A `Fog` node-on nincs anyag, vagy üres a **Noise**. | **Material**, benne a shader, abban a zajtextúra. |
| A ködben függőleges vonal látszik. | A zajkép két széle nem illik össze. | **Seamless** bekapcsolva. |

## Ha tovább építenéd

- **Gondozott sírok:** virágot, mécsest, nyuszit formázó követ lehetne találni, és mindegyik egész éjszaka segítene valamit.
- **Bolt:** a kapunál a gondnok fáradt teát és használt lapokat árul.
- **Véletlen térkép:** a `night.json` helyett a `Night` rakja össze az órákat. A következő fejezet pont erről szól.
- **Második műszak:** ha megérted a hajnalt, a következő éjszakán mindenki éberebb.
- **Mentés:** a mag, a megtett út és a pakli elég hozzá.

**És tényleg nyugodtak a lakók?** Volt, aki nem bízta a véletlenre. Ferdinánd braunschweigi herceg 1792-ben olyan koporsót rendelt, amelyen ablak volt, levegőcső, a zár kulcsa pedig a szemfedője zsebében. Később harangos változatok is készültek: aki magához tér, meghúzza a zsinórt. A harangok néha meg is szólaltak. Ám egyetlen esetről sem tudunk, amikor bárkit így mentettek volna ki. A holttest magától is mozdul egy kicsit az első napokban, és ennyi elég a zsinórnak. Az éjszakai őr persze ezt nem tudta.

## Merre tovább?

- [Your first 2D shader](https://docs.godotengine.org/en/4.8/tutorials/shaders/your_first_shader/your_first_2d_shader.html): ha a köd tetszett
- [CanvasItem shaders](https://docs.godotengine.org/en/4.8/tutorials/shaders/shader_reference/canvas_item_shader.html): az `UV`, a `TIME` és a többi beépített név
- [BBCode in RichTextLabel](https://docs.godotengine.org/en/4.8/tutorials/ui/bbcode_in_richtextlabel.html): vastag, színes, hullámzó
- [Theme type variations](https://docs.godotengine.org/en/4.8/tutorials/ui/gui_theme_type_variations.html): saját stílusok egy témában
- [Custom drawing in 2D](https://docs.godotengine.org/en/4.8/tutorials/2d/custom_drawing_in_2d.html): mit tud még a `_Draw`
- A következő fejezet: **14. A Ködhágó 4.: a barlang mélye**. Vigyél lámpát!
