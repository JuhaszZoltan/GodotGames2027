# 1. A Ködhágó: lapozgatós kalandkönyv

Emlékszel a lapozgatós könyvekre? *Ha bemész a barlangba, lapozz a 112. oldalra. Ha inkább megfutamodsz, a 40. oldalra.* Ebben a fejezetben ilyet készítünk: a képernyő bal oldalán egy jelenet képe, jobb oldalán a szöveg, alatta a választásaid. Egy futár vagy, akinek hajnalra át kell vinnie egy lepecsételt levelet a hágón.

![A kész játék: a troll a hídnál](img/bridge.png)

Első játéknak azért jó, mert nincs benne sem mozgás, sem ütközés. Csak adat van, felület, és az a kevés kód, amely a kettőt összeköti. Közben megtanulsz ablakmérettől független felületet építeni, és elválasztani a tartalmat a programtól. Az utóbbi miatt a végén bárki írhat hozzá új oldalakat, az is, aki életében nem programozott.

**C#-elemek, amelyek előkerülnek:**

- [`record`](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/records): egyszerű adatosztály
- [JSON beolvasása (`JsonSerializer.Deserialize`)](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/deserialization)
- [`Dictionary`](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2) és [`HashSet`](https://learn.microsoft.com/dotnet/api/system.collections.generic.hashset-1)
- [objektum- és gyűjtemény-inicializáló](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers), [gyűjteménykifejezés (`[]`)](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [statikus osztály](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/static-classes-and-static-class-members) és [`const`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/const)
- [string-interpoláció (`$"…"`)](https://learn.microsoft.com/dotnet/csharp/language-reference/tokens/interpolated)
- [feliratkozás eseményre (`+=`)](https://learn.microsoft.com/dotnet/csharp/programming-guide/events/how-to-subscribe-to-and-unsubscribe-from-events) és [lambda](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions)
- [feltételes operátor (`?:`)](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/conditional-operator) és [`??`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/null-coalescing-operator)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **Control** | A felület node-jainak közös őse. Ilyen a gomb, a felirat és a kép is. |
| **anchor** (horgony) | Megmondja, a node a szülője melyik széleihez igazodjon. |
| **container** (konténer) | Olyan Control, amely a gyerekeit magától elrendezi. |
| **Theme** (téma) | A felület közös kinézete: betűtípus, betűméret, színek. |
| **unique name** (egyedi név) | A `%` jellel megjelölt node, amelyet a kódból a neve alapján, útvonal nélkül elérsz. |
| **resource** (erőforrás) | Betölthető adat: kép, betűtípus, téma. |
| **JSON** | Szöveges adatformátum: név–érték párok és listák. Jegyzettömbben is olvasható és írható. |
| **`QueueFree`** | Törli a node-ot, de csak a képkocka végén, amikor már biztonságos. |

## 1.1. A terv

A történet 14 oldalból áll. Mielőtt bármit programoznánk, rajzoljuk le! Egy elágazó történetnél a **folyamatábra** (*dialogue chart*) a legfontosabb terv: ezen látszik, hová lehet eljutni, és van-e zsákutca.

Ugyanazokat a jeleket használjuk, amelyekkel a programok menetét szokás lerajzolni. Ezeket az ISO 5807:1985 szabvány rögzíti:

![A folyamatábra jelei](img/flowchart-symbols.svg)

Nem véletlen, hogy működik: egy lapozgatós könyv és egy program ugyanúgy épül fel. Mindkettőben lépések követik egymást, a döntéseknél elágazik az út, és néha vissza kell ugrani egy korábbi pontra.

> **Vigyázat:** a rajz elárulja a befejezéseket. Ha előbb játszanál, nyisd meg és futtasd a fejezet mintaprojektjét.

![A történet folyamatábrája](img/story-chart.svg)

Nézd meg a hidat! Aki megpróbál elosonni a troll mellett, az visszakerül oda, ahonnan indult. A narancssárga nyilak körbeérnek, és ez a kör akárhányszor lejátszódhat. A programokban az ilyen kör neve **ciklus**. Ha nem lenne belőle kiút, **végtelen ciklus** volna. Itt kettő is van: fizetsz, vagy visszafordulsz.

Az oldal címe alatti angol szó az oldal neve. A programban ezzel hivatkozunk rá. A „nem” ág azt jelenti, hogy maradsz, ahol vagy: a gomb látszik, de nem nyomható meg.

A játék szabályai:

- Minden oldalnak van címe, képe, szövege és valahány választása.
- Egy választás tárgyat adhat, tárgyat kérhet, vagy el is veheti azt.
- Amihez nincs meg a tárgyad, az látszik, de nem választható. Így tudod, hogy érdemes keresni.
- Amit már megszereztél, azt a játék nem ajánlja fel újra.
- Ahol nincs választás, ott véget ér a történet.

**Mi nem kerül bele?** Kockadobás, életerő és harc. Az 5. fejezetben visszatérünk ugyanehhez a projekthez, és a futárból hőst csinálunk.

## 1.2. Új projekt, képek, betűtípus

1. Hozz létre egy új projektet a bevezetőben látott módon. **Project Name:** `MistyPass`, **Renderer:** **Compatibility**.
2. A fejezethez tartozó mintaprojektből másold át az `images` és a `fonts` mappát a saját projekted mappájába, a Windows Intézőjével.
3. Kattints vissza a Godot ablakába. A Godot észreveszi az új fájlokat, és importálja őket. A **FileSystem** ablakban megjelenik a két mappa.

> **Háttér:** a képek SVG-fájlok, vagyis nem képpontokból állnak, hanem alakzatok leírásából. A Godot importáláskor készít belőlük textúrát. A betűtípus az EB Garamond, amely szabadon használható (SIL Open Font License). A licenc szövege, az `OFL.txt`, maradjon a betűtípus mellett.

## 1.3. A felület

A felületet nem koordinátákkal rajzoljuk meg, hanem egymásba tett konténerekkel. Így akkor is jól néz ki, ha a játékos átméretezi az ablakot.

A **Scene** ablakban a **Create Root Node** alatt most a **User Interface** gombot válaszd. Egy `Control` típusú gyökér jön létre, nevezd át: `Game`. Ezután építsd fel ezt a fát. Mindig jelöld ki a szülőt, nyomj **Ctrl+A**-t, keresd meg a típust, majd **F2**-vel nevezd át:

| Node | Típus | Szülő | Mire való? |
|---|---|---|---|
| `Background` | ColorRect | `Game` | Sötét háttér. |
| `Margin` | MarginContainer | `Game` | Margót hagy az ablak szélén. |
| `Columns` | HBoxContainer | `Margin` | Egymás mellé teszi a gyerekeit. |
| `Illustration` | TextureRect | `Columns` | A jelenet képe. |
| `TextColumn` | VBoxContainer | `Columns` | Egymás alá teszi a gyerekeit. |
| `TitleLabel` | Label | `TextColumn` | Az oldal címe. |
| `PageLabel` | Label | `TextColumn` | Az oldal szövege. |
| `ItemsLabel` | Label | `TextColumn` | A nálad lévő tárgyak. |
| `ChoiceList` | VBoxContainer | `TextColumn` | Ide kerülnek majd a gombok. |

![A kész fa. A százalékjelek az 1.4. pontban kerülnek mellé.](img/node-tree.png)

Mentsd el (**Ctrl+S**) `game.tscn` néven.

### Teljes ablak: anchor

A `Background` és a `Margin` ne egy sarokban üljön, hanem töltse ki az ablakot. Jelöld ki előbb az egyiket, aztán a másikat, és mindkettőnél:

1. A nézet felett nyisd le az **Anchor preset** menüt (zöld kör, benne plusz).
2. Válaszd a jobb alsó négyzetet, a **Full Rect** beállítást.

![Az Anchor preset menü](img/anchor-full-rect.png)

A `Game` gyökérnél erre nincs szükség, az a **User Interface** gombbal eleve így jött létre.

### A többi beállítás

Jelöld ki sorban a node-okat, és állítsd be őket az Inspectorban. A **Filter Properties** mezővel gyorsan megtalálod, amit keresel.

| Node | Tulajdonság | Érték |
|---|---|---|
| `Background` | **Color** | `11151f` (a színválasztó **Hex** mezőjébe) |
| `Margin` | **Theme Overrides > Constants**: mind a négy margó | `40` |
| `Columns` | **Theme Overrides > Constants > Separation** | `40` |
| `Illustration` | **Expand Mode** | **Ignore Size** |
| | **Stretch Mode** | **Keep Aspect Covered** |
| | **Layout > Custom Minimum Size** | `x: 540` |
| | **Texture** (villámos mappaikon) | `pass.svg` |
| `TextColumn` | **Theme Overrides > Constants > Separation** | `16` |
| `TitleLabel` | **Text** | `Cím` |
| | **Theme Overrides > Font Sizes > Font Size** | `44` |
| `PageLabel` | **Text** | egy hosszabb próbamondat |
| | **Autowrap Mode** | **Word (Smart)** |
| | **Layout > Custom Minimum Size** | `x: 300` |
| `ItemsLabel` | **Text** | `Nálad van: semmi` |
| | **Theme Overrides > Colors > Font Color** | `9aa3b5` |

![A Texture mező villámos mappaikonja ezt az ablakot nyitja meg](img/select-texture.png)

Két helyen a konténernek is meg kell mondanunk, hogyan ossza el a helyet. Ehhez a nézet feletti eszköztáron a zöld, szaggatott négyzet menüjét használd:

- `TextColumn`: a **Horizontal alignment** alatt kapcsold be az **Expand** kapcsolót. A szövegoszlop így megkapja a kép melletti összes helyet.
- `PageLabel`: a **Vertical alignment** alatt válaszd az utolsó ikont (**Fill**), és kapcsold be az **Expand** kapcsolót. A szöveg így kitölti az oszlop közepét, a gombok pedig lecsúsznak az aljára.

![A konténeren belüli elhelyezés menüje](img/container-sizing.png)

> **Tipikus hiba:** egy Label konténerben alapból függőlegesen középre kerül. Ha a **Fill** kimarad, a szöveg az oszlop közepén lebeg.

### Betűtípus az egész felületnek

A betűtípust nem feliratonként állítjuk be, hanem egyszer, a gyökéren. A gyerekek öröklik.

1. Jelöld ki a `Game` node-ot, és az Inspectorban nyisd le a **Theme** részt.
2. A **Theme** sor végén lévő nyílra kattintva válaszd a **New** alatt a **Theme** sort.
3. Kattints az új témára, hogy lenyíljon. A **Default Font Size** legyen `24`, a **Default Font** pedig a `fonts` mappa `EBGaramond.ttf` fájlja (villámos mappaikon).

Közben alul megnyílik egy **Theme** panel is. Nem kell most, zárd be.

![A téma beállításai](img/theme.png)

Ha minden megvan, ezt látod. A nézetet a **Shift+F** igazítja a kijelölt node-hoz.

![A kész felület. A képen a script már csatolva van.](img/finished-ui.png)

## 1.4. Egyedi nevek

A kódból el kell érnünk öt node-ot. A `PageLabel` teljes útvonala ez: `Margin/Columns/TextColumn/PageLabel`. Ha később átrendezed a felületet, az útvonal megváltozik, és a kód elromlik. Ezért inkább egyedi nevet adunk nekik:

1. Tartsd lenyomva a **Ctrl** billentyűt, és jelöld ki ezt az ötöt: `Illustration`, `TitleLabel`, `PageLabel`, `ItemsLabel`, `ChoiceList`.
2. Jobb gomb, **Access as Unique Name**.

![Az Access as Unique Name menüpont](img/unique-name.png)

Mindegyik mellett megjelenik egy `%` jel. Mostantól a kódban `%PageLabel` a nevük, bárhol is vannak a scene-ben.

## 1.5. Az első oldal, kódból

Csatolj scriptet a `Game` node-hoz (**Language:** C#, `Game.cs`), és cseréld le a tartalmát:

```csharp
using Godot;

/// <summary>A könyv: megmutatja az aktuális oldalt.</summary>
public partial class Game : Control
{
    private TextureRect _illustration;
    private Label _titleLabel;
    private Label _pageLabel;
    private Label _itemsLabel;
    private VBoxContainer _choiceList;

    public override void _Ready()
    {
        _illustration = GetNode<TextureRect>("%Illustration");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _pageLabel = GetNode<Label>("%PageLabel");
        _itemsLabel = GetNode<Label>("%ItemsLabel");
        _choiceList = GetNode<VBoxContainer>("%ChoiceList");

        _titleLabel.Text = "A hágó lábánál";
        _pageLabel.Text = "Esteledik. A fogadó ablakában gyertya ég, mögötte a hágóút a ködbe vész.";
        _itemsLabel.Text = "";
    }
}
```

A `GetNode<Label>("%TitleLabel")` megkeresi a node-ot, és rögtön a megfelelő típusban adja vissza. A `_Ready` elején egyszer kikeressük mindet, és mezőkben tároljuk: így nem kell újra és újra keresgélni, és ha valamelyiket elírtad, az rögtön az indításkor kiderül.

Futtasd (**F5**, majd **Select Current**). A helyőrző szövegek helyén az első oldal áll.

## 1.6. A történet külön fájlban

A szöveget most a kódba írtuk. Tizennégy oldalnál ez követhetetlen lenne, és minden vessző javításához újra kellene fordítani a programot. A történet ezért saját fájlt kap, **JSON** formátumban, a program pedig indításkor beolvassa.

Hozz létre a projekt gyökerében egy `story.json` nevű fájlt. A Visual Studióban: jobb gomb a projekten, **Add > New Item…**. Ha máshogy hozod létre, a **Solution Explorerben** a **Show All Files** gomb után, jobb kattintással, az **Include In Project** veszi fel a projektbe. Első körben négy oldal kerül bele:

```json
{
  "pass": {
    "title": "A hágó lábánál",
    "image": "pass",
    "text": "Esteledik. A fogadó ablakában gyertya ég, mögötte a hágóút a ködbe vész. A táskádban lepecsételt levél lapul: hajnalra Sólyomvárra kell érnie. Azt mondták, ne kérdezz semmit. Azt is mondták, hogy ne nyisd ki.",
    "choices": [
      { "text": "Bemész a fogadóba.", "target": "inn" },
      { "text": "Nekivágsz az útnak.", "target": "crossroads" }
    ]
  },

  "inn": {
    "title": "A Három Varjú",
    "image": "inn",
    "text": "A fogadós végigmér, és törli tovább a kupát.\n– A hágón át, éjszaka? Lámpás nélkül el se indulj. És ha a hídnál megállítanak, ne alkudozz: fizess.",
    "choices": [
      { "text": "Kilépsz a ködbe.", "target": "crossroads" }
    ]
  },

  "crossroads": {
    "title": "Az elágazás",
    "image": "crossroads",
    "text": "Az út kettéválik. Balra egy barlang szája sötétlik, jobbról víz zúgását hozza a szél. A köd fölött egy pillanatra fény villan: Sólyomvár tornya. Légvonalban egészen közel van.",
    "choices": [
      { "text": "Letérsz az útról, toronyiránt.", "target": "lost" },
      { "text": "Visszafordulsz a fogadóhoz.", "target": "inn" }
    ]
  },

  "lost": {
    "title": "A köd",
    "image": "fog",
    "text": "A köd beenged, aztán becsukódik mögötted. Egy órája még tudtad, merre van a torony. Most már azt sem tudod, merre van az út. A levél sosem ér Sólyomvárra.",
    "choices": []
  }
}
```

Vesd össze a folyamatábrával: minden oldal (parallelogramma) egy bejegyzés. A bejegyzés neve (`"inn"`) az oldal neve, a választások `target` értéke pedig ezzel a névvel mutat a következő oldalra. A befejezésnél üres a `choices` lista. A szövegben a `\n` új sort kezd.

> **Három JSON-szabály, amelyen mindenki elcsúszik:** minden nevet és szöveget dupla idézőjel fog közre. Az elemek között vessző van, az utolsó után viszont **nincs**. Egy szövegen belül nem lehet sortörés, csak `\n`.

Ha hibát keresel, kattints duplán a `story.json` fájlra a Godot **FileSystem** ablakában. A beépített szerkesztő megjelöli azt a sort, ahol elakadt. Itt az előző sor végéről hiányzik a vessző:

![Hibás JSON a Godot szerkesztőjében](img/json-error.png)

Most jön a C#-oldal. Hozz létre egy új osztályt `Story.cs` néven:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>Egy választás: a gomb felirata és az oldal, ahová visz.</summary>
public record Choice(string Text, string Target);

/// <summary>A könyv egy oldala. Ha nincs rajta választás, itt véget ér a történet.</summary>
public record Page(string Title, string Image, string Text, Choice[] Choices);

/// <summary>A teljes történet: minden oldal a nevével együtt.</summary>
public static class Story
{
    public const string FirstPage = "pass";

    public static Dictionary<string, Page> Pages { get; private set; } = [];

    /// <summary>Beolvassa a történetet a story.json fájlból.</summary>
    public static void Load()
    {
        string json = FileAccess.GetFileAsString("res://story.json");
        Pages = JsonSerializer.Deserialize<Dictionary<string, Page>>(json, JsonSerializerOptions.Web);
    }
}
```

A `Choice` és a `Page` egy-egy `record`: csak adatot tárolnak, viselkedésük nincs. Az adattagjaik ugyanazok, mint a JSON-ban, ezért a `JsonSerializer.Deserialize` egyetlen hívással fel tudja tölteni őket. A `JsonSerializerOptions.Web` beállítás miatt nem gond, hogy a fájlban kisbetűs a `title`, a C#-ban pedig nagybetűs a `Title`.

A `FileAccess.GetFileAsString` a Godot saját fájlolvasója. A .NET-es `File.ReadAllText` a `res://` kezdetű útvonalat nem ismeri. A Godoté viszont a kész, exportált játékban is működik, ahol a projekt fájljai már egyetlen csomagban vannak.

Ez az osztály nem node, ezért nincs rajta `partial`, és nem is kell sehová csatolni. A Godot-projekt közönséges C#-projekt, bármilyen saját osztályod lehet benne.

A `Game.cs` fájlban a `_Ready` utolsó három sora helyére (ahol a szövegeket beállítottuk) ez a két sor kerül:

```csharp
Story.Load();
ShowPage(Story.FirstPage);
```

Alá pedig az új metódus:

```csharp
private void ShowPage(string pageName)
{
    Page page = Story.Pages[pageName];

    _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
    _titleLabel.Text = page.Title;
    _pageLabel.Text = page.Text;
    _itemsLabel.Text = "";
}
```

A `GD.Load` a projekt fájljai közül tölt be egyet. Az útvonal mindig `res://`-lel kezdődik, ez a projekt gyökere. Amíg egy kép használatban van, a Godot nem olvassa be újra. Ha már nincs, a memóriából is kikerülhet, és legközelebb újra betölti. Ezek a képek kicsik, ezért nem baj, hogy minden lapozáskor meghívjuk.

Futtasd: a kép is a történetből jön. Írj át valamit a `story.json` fájlban, mentsd el, és indítsd újra a játékot. Fordítani nem kellett.

## 1.7. Választások: gombok kódból

Ahány választás, annyi gomb, és ez oldalanként más. A gombokat ezért nem a szerkesztőben tesszük fel, hanem a kód készíti el őket. A `ShowPage` két ciklussal bővül:

```csharp
private void ShowPage(string pageName)
{
    Page page = Story.Pages[pageName];

    _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
    _titleLabel.Text = page.Title;
    _pageLabel.Text = page.Text;
    _itemsLabel.Text = "";

    foreach (Node oldButton in _choiceList.GetChildren())
    {
        oldButton.QueueFree();
    }

    foreach (Choice choice in page.Choices)
    {
        AddChoiceButton(choice);
    }
}
```

Az első ciklus kitakarítja az előző oldal gombjait, a második felteszi az újakat. Egy gomb így készül:

```csharp
private void AddChoiceButton(Choice choice)
{
    Button button = new()
    {
        Text = choice.Text,
        Alignment = HorizontalAlignment.Left
    };

    button.Pressed += () => ShowPage(choice.Target);
    _choiceList.AddChild(button);
}
```

Itt van a fejezet két legfontosabb sora:

- **`button.Pressed += …`**: a `Pressed` egy *signal*. A gomb akkor küldi, amikor megnyomják, és nem érdekli, ki figyeli. Mi feliratkozunk rá, és megmondjuk, mi történjen: lapozzunk a választás céloldalára.
- **`_choiceList.AddChild(button)`**: a `new` csak létrehozza a gombot a memóriában. Attól kerül a képernyőre, hogy a fába tesszük.

> **Háttér: miért `QueueFree`, és nem azonnali törlés?** Amikor rákattintasz egy gombra, a `Pressed` signal futtatja a `ShowPage` metódust, az pedig törli a gombokat, köztük azt is, amelyik éppen a signalt küldi. A `QueueFree` megvárja a képkocka végét, amikor már egyik gomb sincs használatban.

Futtasd, és járd be a négy oldalt. Ez már játék. A köd oldalán megakadsz, ezen az 1.9. pontban segítünk.

## 1.8. Tárgyak

A troll ezüstöt kér, a barlangba lámpás kell. Egy választás három új adatot kaphat a JSON-ban: `gives` (megkapod), `needs` (kell hozzá), `takes` (elveszik). Csak ott írjuk ki őket, ahol szükség van rájuk. A `needs` és a `takes` közül egyszerre csak az egyik szerepeljen.

A teljes `story.json`, a hiányzó tíz oldallal együtt:

```json
{
  "pass": {
    "title": "A hágó lábánál",
    "image": "pass",
    "text": "Esteledik. A fogadó ablakában gyertya ég, mögötte a hágóút a ködbe vész. A táskádban lepecsételt levél lapul: hajnalra Sólyomvárra kell érnie. Azt mondták, ne kérdezz semmit. Azt is mondták, hogy ne nyisd ki.",
    "choices": [
      { "text": "Bemész a fogadóba.", "target": "inn" },
      { "text": "Nekivágsz az útnak.", "target": "crossroads" }
    ]
  },

  "inn": {
    "title": "A Három Varjú",
    "image": "inn",
    "text": "A fogadós végigmér, és törli tovább a kupát.\n– A hágón át, éjszaka? Lámpás nélkül el se indulj. És ha a hídnál megállítanak, ne alkudozz: fizess.",
    "choices": [
      { "text": "Elkéred a falról a lámpást.", "target": "lantern", "gives": "lámpás" },
      { "text": "Fát vágsz egy ezüstpénzért.", "target": "firewood", "gives": "ezüstpénz" },
      { "text": "Kilépsz a ködbe.", "target": "crossroads" }
    ]
  },

  "lantern": {
    "title": "A lámpás",
    "image": "inn",
    "text": "A fogadós leakasztja a falról, és megtörli az üvegét.\n– Ezt még senki nem hozta vissza – mondja. – Légy te az első.",
    "choices": [
      { "text": "Megígéred, és visszaülsz a tűzhöz.", "target": "inn" },
      { "text": "Kilépsz a ködbe.", "target": "crossroads" }
    ]
  },

  "firewood": {
    "title": "A fásszín",
    "image": "inn",
    "text": "Egy óra, két tucat hasáb és három vízhólyag. A fogadós egy ezüstpénzt csúsztat eléd.\n– Vigyázz rá – mondja. – Odafent van, aki többre becsüli, mint te.",
    "choices": [
      { "text": "Zsebre teszed, és visszaülsz a tűzhöz.", "target": "inn" },
      { "text": "Kilépsz a ködbe.", "target": "crossroads" }
    ]
  },

  "crossroads": {
    "title": "Az elágazás",
    "image": "crossroads",
    "text": "Az út kettéválik. Balra egy barlang szája sötétlik, jobbról víz zúgását hozza a szél. A köd fölött egy pillanatra fény villan: Sólyomvár tornya. Légvonalban egészen közel van.",
    "choices": [
      { "text": "Bemész a barlangba.", "target": "cave", "needs": "lámpás" },
      { "text": "Elindulsz a víz zúgása felé.", "target": "bridge" },
      { "text": "Letérsz az útról, toronyiránt.", "target": "lost" },
      { "text": "Visszafordulsz a fogadóhoz.", "target": "inn" }
    ]
  },

  "bridge": {
    "title": "A híd",
    "image": "bridge",
    "text": "A kötélhíd előtt troll ül, és a körmét piszkálja.\n– Egy ezüst – mondja, és fel se néz.",
    "choices": [
      { "text": "Fizetsz.", "target": "ledge", "takes": "ezüstpénz" },
      { "text": "Megpróbálsz elosonni mellette.", "target": "caught" },
      { "text": "Visszamész az elágazáshoz.", "target": "crossroads" }
    ]
  },

  "caught": {
    "title": "A híd, másodszor",
    "image": "bridge",
    "text": "Megreccsen alattad egy deszka. A troll felsóhajt, a gallérodnál fogva felemel, és visszatesz az út közepére.\n– Egy ezüst – mondja.",
    "choices": [
      { "text": "Leporolod magad.", "target": "bridge" }
    ]
  },

  "cave": {
    "title": "A barlang",
    "image": "cave",
    "text": "A lámpás fényében ezer apró szem csillan: denevérek. A járat túlsó végéről hideg, tiszta levegő jön.",
    "choices": [
      { "text": "Letakarod a lámpást, és lábujjhegyen mész tovább.", "target": "ledge" },
      { "text": "Rájuk kiáltasz, hátha elrepülnek.", "target": "swarm", "takes": "lámpás" }
    ]
  },

  "swarm": {
    "title": "Szárnyak",
    "image": "swarm",
    "text": "Elrepülnek. Mind egyszerre, és feléd. Mire kitapogatod a kijáratot, a lámpásod valahol a barlang mélyén hever.",
    "choices": [
      { "text": "Visszabotorkálsz az elágazáshoz.", "target": "crossroads" }
    ]
  },

  "ledge": {
    "title": "A szirt",
    "image": "ledge",
    "text": "A köd fölé értél. Szemben, szinte karnyújtásnyira, Sólyomvár tornya áll. Köztetek szakadék, fölötte egy kidőlt fenyő.",
    "choices": [
      { "text": "Átegyensúlyozol a fenyőn.", "target": "gate" },
      { "text": "Inkább visszafordulsz.", "target": "crossroads" }
    ]
  },

  "gate": {
    "title": "Sólyomvár kapuja",
    "image": "gate",
    "text": "A kapu résnyire nyitva áll, a résben egy öreg mágus, kezében gyertya.\n– Hoztál nekem valamit – mondja. Nem kérdezi.",
    "choices": [
      { "text": "Átadod a levelet.", "target": "delivered" },
      { "text": "Hátrébb lépsz, és feltöröd a pecsétet.", "target": "opened" }
    ]
  },

  "delivered": {
    "title": "A tanítvány",
    "image": "gate",
    "text": "A mágus megnézi az ép pecsétet, és elmosolyodik.\n– Egyetlen mondat áll benne. Aki felbontatlanul elhozza, azt vegyem fel tanítványnak. Gyere be, hideg van.",
    "choices": []
  },

  "opened": {
    "title": "A levél",
    "image": "letter",
    "text": "Egyetlen mondat áll benne: „Ha felbontatlanul hozta el, vedd fel tanítványnak.” Mire felnézel, a kapu már csukva van.",
    "choices": []
  },

  "lost": {
    "title": "A köd",
    "image": "fog",
    "text": "A köd beenged, aztán becsukódik mögötted. Egy órája még tudtad, merre van a torony. Most már azt sem tudod, merre van az út. A levél sosem ér Sólyomvárra.",
    "choices": []
  }
}
```

A `Story.cs` fájlban csak a `Choice` változik:

```csharp
/// <summary>Egy választás. Amelyik adat hiányzik a fájlból, annak az értéke null lesz.</summary>
/// <param name="Text">A gomb felirata.</param>
/// <param name="Target">Az oldal, ahová visz.</param>
/// <param name="Needs">A tárgy, amely nélkül nem választható.</param>
/// <param name="Gives">A tárgy, amelyet a játékos megszerez vele.</param>
/// <param name="Takes">A tárgy, amelyet a játékos elveszít. Enélkül nem is választható.</param>
public record Choice(string Text, string Target, string Needs, string Gives, string Takes)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}
```

Ha egy adat hiányzik a fájlból, a C#-ban `null` lesz az értéke. A `RequiredItem` a `??` művelettel fogalmazza meg a szabályt: amire szükség van, vagy ha ilyen nincs, akkor amit elvesznek. Mindkét esetben nálad kell lennie.

A `Game.cs` elejére kell egy `using`, a mezők közé pedig egy lista:

```csharp
using System.Collections.Generic;
```

```csharp
private readonly List<string> _items = [];
```

A `ShowPage` metódusban az `_itemsLabel` sora erre változik:

```csharp
_itemsLabel.Text = _items.Count == 0 ? "" : $"Nálad van: {string.Join(", ", _items)}";
```

A gombnak több dolga lett:

```csharp
private void AddChoiceButton(Choice choice)
{
    // Amit már megszereztél, azt nem ajánljuk fel újra.
    if (choice.Gives is not null && _items.Contains(choice.Gives))
    {
        return;
    }

    Button button = new()
    {
        Text = choice.Text,
        Alignment = HorizontalAlignment.Left
    };

    if (choice.RequiredItem is not null && !_items.Contains(choice.RequiredItem))
    {
        button.Text += $" (kell hozzá: {choice.RequiredItem})";
        button.Disabled = true;
    }

    button.Pressed += () => Choose(choice);
    _choiceList.AddChild(button);
}
```

A letiltott gomb (`Disabled`) látszik, de nem nyomható meg, és kiírja, mi hiányzik.

A gomb már nem közvetlenül lapoz, hanem ezt hívja meg:

```csharp
private void Choose(Choice choice)
{
    if (choice.Takes is not null)
    {
        _items.Remove(choice.Takes);
    }

    if (choice.Gives is not null)
    {
        _items.Add(choice.Gives);
    }

    ShowPage(choice.Target);
}
```

![Lámpás nélkül a barlang nem választható](img/crossroads.png)

## 1.9. Vége, és elölről

Ha egy oldalon nincs választás, felteszünk egy gombot, amely újrakezdi a játékot. Kell hozzá egy metódus, amely mindent alaphelyzetbe állít:

```csharp
private void StartStory()
{
    _items.Clear();
    ShowPage(Story.FirstPage);
}
```

És egy, amely a gombot készíti:

```csharp
private void AddRestartButton()
{
    Button button = new()
    {
        Text = "Újrakezded.",
        Alignment = HorizontalAlignment.Left
    };

    button.Pressed += StartStory;
    _choiceList.AddChild(button);
}
```

A `ShowPage` végére:

```csharp
if (page.Choices.Length == 0)
{
    AddRestartButton();
}
```

Ezzel bezárult a kör. A program egész menete, ugyanazokkal a jelekkel, mint a történeté:

![A program folyamatábrája](img/program-flow.svg)

A játék az idő nagy részében a „Kattintás” jelnél áll. A kód csak akkor fut, amikor valaki megnyom egy gombot. „Vége” jel nincs, mert a programnak az ablak bezárása vet véget.

### A történet ellenőrzi magát

A JSON ára, hogy a fordító nem látja, mit írtál bele. Egy elgépelt oldalnév csak akkor derülne ki, amikor a játékos épp arra a gombra kattint. A `"needs"` helyett írt `"need"` pedig soha: a barlangba lámpás nélkül is be lehetne menni. Nézzük át inkább az egészet indításkor, két lépésben.

**Szigorúbb beolvasás.** A `Story.cs` elejére kell még egy `using`, az osztály elejére pedig, a `FirstPage` alá, egy saját beállítás:

```csharp
using System.Text.Json.Serialization;
```

```csharp
private static readonly JsonSerializerOptions StrictOptions = new(JsonSerializerOptions.Web)
{
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    AllowDuplicateProperties = false
};
```

Az első sora hibát ad minden olyan névre, amelyet sem a `Page`, sem a `Choice` nem ismer. A második arra, ha két oldalnak ugyanaz a neve. Enélkül az utóbbi csendben felülírná az előzőt. A `Load` ezt a beállítást használja:

```csharp
Pages = JsonSerializer.Deserialize<Dictionary<string, Page>>(json, StrictOptions);
```

**A hivatkozások ellenőrzése.** Az osztály végére:

```csharp
/// <summary>Megkeresi a nem létező oldalakat és a megszerezhetetlen tárgyakat.</summary>
public static List<string> FindProblems()
{
    List<string> problems = [];
    HashSet<string> obtainableItems = [];

    foreach (Page page in Pages.Values)
    {
        foreach (Choice choice in page.Choices)
        {
            obtainableItems.Add(choice.Gives);
        }
    }

    foreach (KeyValuePair<string, Page> entry in Pages)
    {
        foreach (Choice choice in entry.Value.Choices)
        {
            if (!Pages.ContainsKey(choice.Target))
            {
                problems.Add($"{entry.Key}: nincs ilyen oldal: {choice.Target}");
            }

            if (choice.RequiredItem is not null && !obtainableItems.Contains(choice.RequiredItem))
            {
                problems.Add($"{entry.Key}: sehol nem szerezhető meg: {choice.RequiredItem}");
            }
        }
    }

    return problems;
}
```

Az első ciklus összegyűjti, milyen tárgyakat lehet megszerezni valahol. A második minden választásnál megnézi, létezik-e a céloldal, és megszerezhető-e a kért tárgy. Így az is kiderül, ha egyszer `"lámpás"`, máskor `"lampás"` szerepel.

A `Game` osztály `_Ready` metódusának vége pedig ez legyen:

```csharp
Story.Load();

foreach (string problem in Story.FindProblems())
{
    GD.PushError(problem);
}

StartStory();
```

A `GD.PushError` pirossal ír a **Debugger** panel **Errors** fülére. Próbáld ki: írj át egy céloldalt `"crosroads"`-ra, és futtasd. Aztán javítsd vissza.

## 1.10. Írógép

A szöveg most egyszerre jelenik meg. Szebb, ha betűnként íródik ki, mintha valaki mesélné. A Label `VisibleRatio` tulajdonsága megmondja, a szöveg mekkora része látszik: `0` semmi, `1` az egész.

A mezők közé, legfelülre:

```csharp
[Export] private float _charactersPerSecond = 80f;
```

A `ShowPage` metódusban a szöveg beállítása után:

```csharp
_pageLabel.VisibleRatio = 0f;
```

És egy új metódus a `_Ready` alá:

```csharp
public override void _Process(double delta)
{
    if (_pageLabel.VisibleRatio < 1f)
    {
        _pageLabel.VisibleRatio += _charactersPerSecond * (float)delta / _pageLabel.Text.Length;
    }
}
```

A `_charactersPerSecond * delta` megadja, hány betű jut erre a képkockára. A szöveg hosszával elosztva ebből arány lesz. Így a rövid és a hosszú oldal is ugyanolyan tempóban íródik ki.

Fordíts (kalapács), és az Inspectorban a `Game` node-on beállíthatod a neked tetsző sebességet.

Ha futtatod, és figyeled a sorok végét, látsz egy szépséghibát: egyes szavak a sor végén kezdődnek, majd írás közben átugranak a következő sorba. A Label ugyanis alapból csak a már látható betűket tördeli, és menet közben derül ki, hogy a szó nem fér el. Tördelje inkább előre az egész szöveget:

1. Jelöld ki a `PageLabel` node-ot.
2. Az Inspectorban nyisd le a **Displayed Text** részt, és a **Visible Characters Behavior** legyen **Characters After Shaping**.

Így minden szó rögtön a végleges helyén jelenik meg.

## Próbáld ki

1. Játszd végig úgy, hogy mindhárom befejezést meglásd.
2. Méretezd át a futó játék ablakát. Mi marad a helyén, és mi nyúlik?
3. Írj egy új oldalt! Hová vezet például a barlang egy másik járata? Rajzold be előbb a folyamatábrába! Utána csak a `story.json` fájlhoz kell nyúlnod.
4. Tegyél a történetbe egy harmadik tárgyat, amely nélkül az egyik befejezés nem érhető el.
5. A `FindProblems` a képek nevét nem ellenőrzi. Egészítsd ki, hogy az elgépelt képnevet is jelezze! A `ResourceLoader.Exists("res://images/inn.svg")` megmondja, létezik-e egy fájl.

## Ellenőrizd

- ☐ Az első oldalon elindulva a levél eljuttatható Sólyomvárra a hídon és a barlangon át is.
- ☐ Lámpás nélkül a barlang gombja szürke, és kiírja, mi kell hozzá.
- ☐ A troll elveszi az ezüstpénzt, és az eltűnik a tárgyaid közül.
- ☐ Minden befejezés után újra lehet kezdeni, és ilyenkor nincs nálad semmi.
- ☐ Elgépelt oldalnévnél és tárgynévnél is hibaüzenetet kapsz indításkor.
- ☐ El tudod mondani, miért van külön a `Story` és a `Game`.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `Node not found: "%PageLabel"`, majd `NullReferenceException` | A node nem kapott egyedi nevet, vagy más a neve. | Nézd meg, ott van-e mellette a `%` jel, és betűre egyezik-e a neve. |
| `KeyNotFoundException: The given key '…' was not present in the dictionary.` | Nincs ilyen nevű oldal. | Az idézőjelek közti nevet keresd meg a `story.json` fájlban. |
| `Resource file not found: res://images/….svg` | Elírtad a kép nevét, vagy a kép nincs a projektben. | Az `image` a kép fájlneve, kiterjesztés nélkül. |
| `JsonException: '"' is invalid after a value. … LineNumber: 14` | Hibás a JSON, itt például hiányzik egy vessző az előző sor végéről. | Nézd meg a jelzett sort és az előtte lévőt. A számozás nulláról indul, tehát a 14 a **15.** sor. |
| `The JSON property 'need' could not be mapped to any .NET member contained in type 'Choice'.` | Elgépeltél egy nevet a JSON-ban. | A két idézőjel közti nevet keresd meg, és javítsd. |
| `Duplicate properties not allowed during deserialization.` | Két oldalnak ugyanaz a neve. | Lemásolt oldalnál a nevet is írd át. |
| `JsonException: The input does not contain any JSON tokens.` | Üres vagy hiányzik a `story.json`. | A fájl a projekt gyökerében legyen, pontosan ezen a néven. |
| `NullReferenceException` a `FindProblems` metódusban | Egy oldalról kimaradt a `choices`. | A befejezéseknél is kell: `"choices": []`. |
| Az oldal szövege egyetlen hosszú sor, és kilóg. | Kimaradt a tördelés. | `PageLabel`: **Autowrap Mode** legyen **Word (Smart)**. |
| Sárga háromszög a `PageLabel` mellett | A tördelt feliratnak kell legkisebb szélesség. | **Custom Minimum Size**, `x: 300`. |
| A kép egy vonallá zsugorodik, vagy eltűnik. | **Ignore Size** mellett a képnek nincs saját mérete. | `Illustration`: **Custom Minimum Size**, `x: 540`. |
| Lapozáskor a régi gombok is ott maradnak. | A `ShowPage` nem törli őket. | Nézd meg az első `foreach` ciklust. |

## Ha tovább építenéd

- **Türelmetlen olvasóknak:** kattintásra azonnal jelenjen meg a teljes szöveg.
- **Visszalapozás:** egy gomb, amely az előző oldalra visz. Gondold végig, mi legyen közben a tárgyakkal! A 9. fejezetben, a Sokobannál lesz rá egy általános módszer.
- **Térkép:** a szöveg helyett egy rajzolt térképen lépkedj a helyszínek között.
- **Varázslatok:** a játékos betűkből rakja össze a varázsszót, és az oldalak erre is figyelhetnek.
- **Hős és kocka:** ezt együtt csináljuk meg az 5. fejezetben.

## Merre tovább?

- [Using containers](https://docs.godotengine.org/en/4.8/tutorials/ui/gui_containers.html): az összes konténer egy helyen
- [Size and anchors](https://docs.godotengine.org/en/4.8/tutorials/ui/size_and_anchors.html): a horgonyok működése
- [Scene unique nodes](https://docs.godotengine.org/en/4.8/tutorials/scripting/scene_unique_nodes.html): az egyedi nevek
- [C# signals](https://docs.godotengine.org/en/4.8/tutorials/scripting/c_sharp/c_sharp_signals.html): a signalok C#-ban
- A következő fejezet: **2. Pong**. Ott már mozogni is fog valami.
