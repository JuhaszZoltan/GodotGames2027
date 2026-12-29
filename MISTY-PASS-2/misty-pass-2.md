# 5. A Ködhágó 2.: hős és kocka

Az 1. fejezet azzal ért véget, hogy a mágus kinyitotta az ajtót. Most kiderül, ki lép be rajta. Ugyanazt a projektet visszük tovább: a futárból hős lesz, és ha valami nehéz dologba fog, a kocka dönti el, sikerül-e.

![A kész játék: a zsivány átugorja a vízmosást](img/gully-roll.png)

„Válassz karaktert” képernyő nem lesz. Hogy ki a hősöd, az abból derül ki, mit csinálsz a toronynál: leülsz a könyvek közé, zsebre teszel valamit, becsapod az ajtót, vagy inkább felnézel az égre.

A kocka szabályait nem mi találjuk ki, hanem egy szabadon használható szabálykönyvből vesszük át. Ehhez tudni kell, mire való egy licenc, és mit kér cserébe az, aki odaadja a munkáját. A fejezet erről is szól.

**C#-elemek, amelyek előkerülnek:**

- [generikus metódus (`Load<T>`)](https://learn.microsoft.com/dotnet/csharp/programming-guide/generics/generic-methods)
- [primary constructor (`class Hero(string className)`)](https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/primary-constructors)
- [LINQ (`Select`)](https://learn.microsoft.com/dotnet/csharp/linq/)
- [`?.` operátor](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/member-access-operators)
- [`Action`: metódus, amelyet paraméterként adsz át](https://learn.microsoft.com/dotnet/api/system.action)
- [többsoros szöveg (`"""`)](https://learn.microsoft.com/dotnet/csharp/language-reference/tokens/raw-string) és [számformátum (`:+0;-0;0`)](https://learn.microsoft.com/dotnet/standard/base-types/custom-numeric-format-strings)
- [`async` és `await`](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **kaszt** (*class*) | A hős mestersége: varázsló, zsivány, harcos vagy pap. Angolul ugyanaz a szó, mint a C#-osztály. |
| **képesség** (*ability*) | Hat szám, amely leírja, miben jó a hős: erő, ügyesség, állóképesség, intelligencia, bölcsesség, karizma. |
| **módosító** (*modifier*) | Amennyit a képesség a dobáshoz ad vagy elvesz belőle. |
| **próba** (*check*) | Kockadobás, amelyen múlik, sikerül-e valami. |
| **d20** | Húszoldalú kocka. A `d` a *die* (kocka) rövidítése, a szám az oldalaké. |
| **licenc** | A szerző engedélye: mit szabad a művével csinálni, és milyen feltétellel. |
| **Tween** | Segéd, amely egy tulajdonságot megadott idő alatt visz át egyik értékből a másikba. |
| **`await`** | „Várd meg, amíg kész.” A metódus megáll, a játék közben fut tovább. |

## 5.1. A terv

A történet ott folytatódik, ahol abbahagytuk.

> **Vigyázat:** a rajz megint elárulja, mi történik. Ha előbb játszanál, futtasd a [mintaprojektet](misty-pass-2).

![A második rész folyamatábrája](img/story-chart-2.svg)

A rajz tetején, a két szélén dupla vonallal, ott az 1. fejezet egész története. Ez a jel azt mondja: ezt a részt máshol már lerajzoltuk. Egy programban ugyanígy hívunk meg egy kész metódust.

Két dolgot érdemes megfigyelni rajta:

- **A négy út reggelre összefut.** Ha a négy hős végig külön úton járna, négyszer annyi történetet kellene megírni, és mindenki csak a negyedét látná. Így elég négy külön oldal. A ketrecnél viszont megint számít, ki vagy.
- **A kudarc nem a játék vége, hanem kitérő.** A két narancssárga kör visszavisz, és újra próbálkozhatsz. Aki akárhányszor dobhat, az előbb-utóbb dob egy jót. Itt ez így jó, mert legfeljebb egy goblint kell kivárni.

A próba szabálya:

1. Dobsz a húszoldalú kockával.
2. Hozzáadod a képesség módosítóját.
3. Ha az eredmény eléri a nehézséget, sikerült.

A módosító a képességből jön: a 10 nullát ér, és onnan minden két pont egyet jelent. A 14-es ügyesség +2, a 8-as erő −1. Ha nem jön ki egész szám, lefelé kerekítünk.

**Mi nem kerül bele?** Életerő, harc és szintlépés. A 10. fejezetben ezek is sorra kerülnek, addig viszont építünk még néhány másik játékot. A történet itt is a legizgalmasabb ponton szakad félbe.

## 5.2. Kié a szabály?

Eddig minden rajz, szöveg és szabály ehhez a jegyzethez készült. A mostani szabályok nem. Az **SRD 5.2.1** (*System Reference Document*) egy asztali szerepjáték szabályainak szabadon használható kivonata. Több száz oldalas, évek óta csiszolják, és sokkal jobb, mint amit egy délután alatt kitalálnánk.

„Szabadon használható.” Honnan lehet ezt tudni? Onnan, hogy oda van írva.

Ha valaki ír, rajzol vagy programoz valamit, az az övé, akkor is, ha kitette az internetre. Más csak annyit csinálhat vele, amennyit ő megenged. Ezt az engedélyt hívják **licencnek**, és szerencsére nem mindenki ír magának sajátot. Ezekkel fogsz a leggyakrabban találkozni:

| Licenc | Mit kér tőled? | Hol látod? |
|---|---|---|
| **CC0** | Semmit. | sok rajz és hang, amelyet kifejezetten játékokhoz készítettek |
| **CC BY** | Írd oda a szerzőt, a forrást és a licencet, és jelezd, ha változtattál rajta. | az SRD, a Godot logója |
| **CC BY-SA** | Ugyanezt, és ha átdolgozod, a te változatod is legyen CC BY-SA. | a Wikipédia szövege |
| **CC BY-NC** | Mint a CC BY, de üzleti célra nem használhatod. | sok ingyenes zene |
| **MIT** | A licenc szövege maradjon a program mellett. | a Godot, rengeteg programkönyvtár |
| **OFL** | A betűtípust használhatod és továbbadhatod, de önmagában nem árulhatod. A licenc szövege maradjon mellette. | az EB Garamond, a játékunk betűtípusa |
| *nincs odaírva semmi* | **Ne használd.** Engedély nélkül minden jog a szerzőé. | „az interneten találtam” |

Három tanács, mielőtt bármit letöltesz:

1. **Akkor írd fel, amikor letöltöd.** Név, honnan, melyik licenc. Fél év múlva már nem fogod tudni, honnan van az a remek ajtónyikorgás.
2. **Nézd meg a feltételt is.** Az ingyenes és a szabadon használható nem ugyanaz.
3. **Legyen stáblista a játékban.** A miénk az 5.8. pontban kerül bele.

Az SRD licence CC BY 4.0, és azt is megadja, pontosan milyen mondattal kell hivatkozni rá:

> This work includes material from the System Reference Document 5.2.1 (“SRD 5.2.1”) by Wizards of the Coast LLC, available at https://www.dndbeyond.com/srd. The SRD 5.2.1 is licensed under the Creative Commons Attribution 4.0 International License, available at https://creativecommons.org/licenses/by/4.0/legalcode.

Még egy feltétele van: ezen a mondaton kívül ne hivatkozz a kiadóra. Annyit írhatsz a játékodra, hogy „5E compatible”. Az engedély pedig csak erre a kivonatra szól, a teljes szabálykönyvekre és a kiadó más világaira, szereplőire nem.

Mivel változtattunk is rajta, ezt is oda kell írni. Magyarra fordítottuk, és egyszerűsítettük:

| A szabálykönyvben | Nálunk |
|---|---|
| A játékos maga osztja el a képességeit. | A kaszttal együtt jönnek: a szabálykönyv ajánlott számsora, és hozzá a +2 és a +1, amelyet ott a hős előélete ad. |
| A gyakorlott hős a próbához külön bónuszt is kap. | Csak a képesség módosítója számít. |
| A nehézséget és a kudarc árát a mesélő találja ki. | Mindkettő a [`story.json`](misty-pass-2/story.json) fájlban van. |

> **Ez nem jogi tanácsadás**, csak eligazodás. Ha egyszer pénzért adsz ki játékot, olvasd el magukat a licenceket is.

## 5.3. A projekt másolata

Az 1. fejezet játéka maradjon meg olyannak, amilyen. A folytatást egy másolaton írjuk.

1. Nyisd meg a Project Managert. Ha a szerkesztőben vagy, a **Project > Quit to Project List** visz oda.
2. Jelöld ki a `MistyPass` projektet, és kattints a **Duplicate** gombra.
3. **Project Name:** `MistyPass2`. A mappa nevét a Godot kitalálja belőle. **Duplicate**.

![A Duplicate Project ablak](img/duplicate-project.png)

4. A fejezethez tartozó mintaprojekt `images` mappájából másold át a tizenegy új képet: `cage`, `cloak`, `die`, `dragon`, `goblin`, `goblins`, `gully`, `library`, `star`, `sword`, `valley`.

> **Háttér:** a másolatban a `.sln` és a `.csproj` fájl neve `MistyPass` marad, kettes nélkül. Nem gond, a két projekt külön mappában van, és nem tudnak egymásról.

Ha nincs meg a saját projekted, a `MISTY-PASS` mappa mintaprojektjéből is indulhatsz.

## 5.4. Négy kaszt egy fájlban

A történet JSON-ból jön, a kasztok is onnan fognak. Hozz létre a projekt gyökerében egy [`classes.json`](misty-pass-2/classes.json) fájlt, ugyanúgy, mint annak idején a `story.json`-t:

```json
{
  "wizard": {
    "name": "Varázsló",
    "abilities": { "erő": 8, "ügyesség": 12, "állóképesség": 14, "intelligencia": 17, "bölcsesség": 14, "karizma": 10 }
  },

  "rogue": {
    "name": "Zsivány",
    "abilities": { "erő": 12, "ügyesség": 17, "állóképesség": 14, "intelligencia": 14, "bölcsesség": 10, "karizma": 8 }
  },

  "fighter": {
    "name": "Harcos",
    "abilities": { "erő": 17, "ügyesség": 14, "állóképesség": 14, "intelligencia": 8, "bölcsesség": 10, "karizma": 12 }
  },

  "cleric": {
    "name": "Pap",
    "abilities": { "erő": 14, "ügyesség": 8, "állóképesség": 13, "intelligencia": 10, "bölcsesség": 17, "karizma": 13 }
  }
}
```

### Közös beolvasó

Két JSON-fájlhoz ugyanaz a szigorú beolvasás kell. Ne másoljuk le, hanem költöztessük át a `Story` osztályból egy sajátba. [`JsonFile.cs`](misty-pass-2/JsonFile.cs):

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

A `T` helyére a hívó írja be, mit vár a fájlból. A történetnél ez oldalak szótára, a kasztoknál kasztoké, a beolvasás menete viszont ugyanaz.

A [`Story.cs`](misty-pass-2/Story.cs) elejéről most törölhető a `StrictOptions` és három `using` (`System.Text.Json`, `System.Text.Json.Serialization`, `Godot`). A `Load` egy sor lesz:

```csharp
/// <summary>Beolvassa a történetet a story.json fájlból.</summary>
public static void Load()
{
    Pages = JsonFile.Load<Dictionary<string, Page>>("res://story.json");
}
```

Fordíts, és futtasd. Ugyanaz a játék, mint eddig, csak a beolvasás költözött el.

### A kaszt és a hős

[`HeroClass.cs`](misty-pass-2/HeroClass.cs). Azért nem `Class`, mert a `class` a C#-ban foglalt szó, és egy nagybetűnyi különbség csak összezavarna:

```csharp
using System.Collections.Generic;

/// <summary>Egy kaszt: a neve és a hat képessége.</summary>
public record HeroClass(string Name, Dictionary<string, int> Abilities)
{
    public static Dictionary<string, HeroClass> All { get; private set; } = [];

    /// <summary>Beolvassa a kasztokat a classes.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, HeroClass>>("res://classes.json");
    }
}
```

[`Hero.cs`](misty-pass-2/Hero.cs):

```csharp
using Godot;

/// <summary>A hős: a kasztja, és amit abból ki lehet számolni.</summary>
public class Hero(string className)
{
    public string ClassName { get; } = className;

    public HeroClass Class { get; } = HeroClass.All[className];

    /// <summary>A képesség módosítója: 10-nél nulla, onnan kettőnként eggyel több vagy kevesebb.</summary>
    public int GetModifier(string ability)
    {
        return Mathf.FloorToInt((Class.Abilities[ability] - 10) / 2f);
    }
}
```

A kettő nem ugyanaz. A `HeroClass` azt írja le, milyen *egy* varázsló. Ebből egy van, és sosem változik. A `Hero` a *te* varázslód. Most még csak a kasztját tudja, de a 10. fejezetben sebei és tapasztalata is lesz.

> **Miért `2f`, és nem `2`?** Két egész szám osztásakor a C# levágja a törtrészt, vagyis nulla felé kerekít. A 9-es képességből így nulla lenne, a szabály szerint viszont −1. A `2f` miatt az osztás eredménye −0,5, és ezt a `FloorToInt` kerekíti lefelé.

### Négy válasz a mágusnak

A választás új adatot kap: `becomes`, vagyis kivé válik tőle a hős. A `Story.cs` fájlban:

```csharp
/// <summary>Egy választás. Amelyik adat hiányzik a fájlból, annak az értéke null lesz.</summary>
/// <param name="Text">A gomb felirata.</param>
/// <param name="Target">Az oldal, ahová visz.</param>
/// <param name="Needs">A tárgy, amely nélkül nem választható.</param>
/// <param name="Gives">A tárgy, amelyet a játékos megszerez vele.</param>
/// <param name="Takes">A tárgy, amelyet a játékos elveszít. Enélkül nem is választható.</param>
/// <param name="Becomes">A kaszt, amellyé a hős ettől válik.</param>
public record Choice(
    string Text, string Target,
    string Needs, string Gives, string Takes,
    string Becomes)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}
```

A `story.json` fájlban cseréld le a `delivered` oldalt. Eddig befejezés volt, most kérdés lesz belőle:

```json
  "delivered": {
    "title": "A tanítvány",
    "image": "gate",
    "text": "A mágus megnézi az ép pecsétet, és elmosolyodik.\n– Egyetlen mondat áll benne. Aki felbontatlanul elhozza, azt vegyem fel tanítványnak. Gyere be, hideg van.",
    "choices": [
      { "text": "Bemész, és leülsz a könyvek közé.", "target": "library", "becomes": "wizard" },
      { "text": "Bemész, és megakad a szemed egy köpenyen.", "target": "cloak", "becomes": "rogue" },
      { "text": "Megköszönöd, de a portól mindig tüsszentesz.", "target": "sword", "becomes": "fighter" },
      { "text": "Felnézel. Te inkább odafentről tanulnál.", "target": "star", "becomes": "cleric" }
    ]
  },
```

A négy válasz négy új oldal, rögtön a `delivered` után. A hős ekkor már tudja, kivé vált, itt csak elmeséljük:

```json
  "library": {
    "title": "A könyvtár",
    "image": "library",
    "text": "Estére megtanulod az első varázslatot, vacsorára felgyújtod vele a terítőt.\n– Haladunk – bólint a mágus, és kinyitja az ablakot. Odakint tejfehér köd ül a hágón.",
    "choices": [
      { "text": "Eloltod a terítőt, és reggelig olvasol.", "target": "morning" }
    ]
  },

  "cloak": {
    "title": "A köpeny",
    "image": "cloak",
    "text": "Könnyű, és nincs széle: ahol a félhomály kezdődik, ott a köpeny véget ér. Mire a mágus visszaér a teával, te már a kapun kívül jársz.\nA zsebében cédula lapul: „Kölcsönbe. Fagy ellen is jó.”",
    "choices": [
      { "text": "Elteszed a cédulát. Egyelőre.", "target": "morning" }
    ]
  },

  "sword": {
    "title": "Az ajtó",
    "image": "sword",
    "text": "Kicsit nagyobb lendülettel húzod be, mint akartad. A falról lezuhan egy régi, kétkezes kard, és megáll a földben, egy arasszal a csizmád előtt.\n– Vidd csak! – kiált le a mágus az ablakból. – Úgyis mindig ráesik valakire.",
    "choices": [
      { "text": "Kihúzod a kardot a földből.", "target": "morning" }
    ]
  },

  "star": {
    "title": "A csillag",
    "image": "star",
    "text": "Egy csillag odafent hunyorít. Aztán még egyet.\n– Ők ritkábban válaszolnak, mint én – mondja a mágus. – De ha igen, arra érdemes figyelni.\nÉs a kezedbe nyomja a buzogányt, amellyel a harangot szokta megkongatni.",
    "choices": [
      { "text": "Visszahunyorítasz.", "target": "morning" }
    ]
  },
```

Mind a négy út ugyanoda vezet. Ez az oldal még befejezés, a következő pontban folytatjuk:

```json
  "morning": {
    "title": "Reggel",
    "image": "valley",
    "text": "Hajnalban a torony alatt állsz. A hágón köd ül: pont akkora, mint tegnap, és pont ott.\n– A rendes köd délre felszáll – szól ki a mágus az ablakon. – Ez három éve nem. Ha arra jársz, nézz utána.",
    "choices": []
  },
```

A blokk végén vessző áll, mert a fájlban még az `opened` és a `lost` oldal következik.

![Négy út, egyik mellett sincs ott, hogy melyik kaszt](img/apprentice.png)

### A hős a képernyőn

Nyisd meg a `game.tscn` scene-t, és tegyél a `TextColumn` alá még egy `Label` node-ot, `HeroLabel` néven. Húzd a `PageLabel` és az `ItemsLabel` közé, aztán jobb gomb, **Access as Unique Name**. A beállításai:

| Tulajdonság | Érték |
|---|---|
| **Text** | `A hős` |
| **Autowrap Mode** | **Word (Smart)** |
| **Layout > Custom Minimum Size** | `x: 300` |
| **Theme Overrides > Colors > Font Color** | `e8cf9a` |
| **Theme Overrides > Font Sizes > Font Size** | `18` |

A [`Game.cs`](misty-pass-2/Game.cs) elejére kell egy `using`, a mezők közé pedig három új sor:

```csharp
using System.Linq;
```

```csharp
[Export] private string _firstPage = Story.FirstPage;
```

```csharp
private Label _heroLabel;
private Hero _hero;
```

A `_Ready` metódusban a `HeroLabel` is bekerül a többi `GetNode` közé, a `Story.Load();` elé pedig a kasztok beolvasása:

```csharp
_heroLabel = GetNode<Label>("%HeroLabel");
```

```csharp
HeroClass.Load();
```

A `StartStory` elfelejti a régi hőst, és már nem mindig a legelejéről indul:

```csharp
private void StartStory()
{
    _items.Clear();
    _hero = null;
    ShowPage(_firstPage);
}
```

A `ShowPage` metódusban, az `_itemsLabel` sora alá:

```csharp
_heroLabel.Text = _hero is null ? "" : GetHeroText();
```

Alá pedig az új metódus:

```csharp
private string GetHeroText()
{
    IEnumerable<string> abilities = _hero.Class.Abilities.Keys
        .Select(ability => $"{ability} {_hero.GetModifier(ability):+0;-0;0}");

    return $"{_hero.Class.Name}: {string.Join(", ", abilities)}";
}
```

A `Select` minden képességből egy szöveget készít, a `string.Join` pedig vesszővel összefűzi őket. A `:+0;-0;0` három formátum, pontosvesszővel elválasztva: mi legyen, ha a szám pozitív, ha negatív, és ha nulla. Enélkül a +3-nak nem lenne pluszjele.

Végül a `Choose` metódusba, a `ShowPage` hívása elé:

```csharp
if (choice.Becomes is not null)
{
    _hero = new Hero(choice.Becomes);
}
```

### Kipróbálni a közepétől

Ha minden próbához végig kellene járnod a hágót, hamar megunnád. Erre való az új `_firstPage` mező. Fordíts (kalapács), jelöld ki a `Game` node-ot, és írd át az Inspectorban a **First Page** értékét: `delivered`.

![A játék most a mágusnál kezdődik](img/first-page.png)

Futtasd, és nézd meg mind a négy utat. A választásod után megjelenik a hős neve és a hat módosítója.

> A fejezet végén majd állítsd vissza. A mező neve melletti nyíl az eredeti értéket hozza vissza, ami itt a `pass`.

## 5.5. Az első próba

Kocka kell hozzá. [`Dice.cs`](misty-pass-2/Dice.cs):

```csharp
using Godot;

/// <summary>Kockadobások.</summary>
public static class Dice
{
    /// <summary>Egyetlen kocka: véletlen szám 1 és a lapok száma között.</summary>
    public static int Roll(int sides)
    {
        return GD.RandRange(1, sides);
    }
}
```

A `RandRange` mindkét végét beleérti, tehát 1 és 20 is lehet. Egysoros osztály, mégis megéri: a `Dice.Roll(20)` úgy olvasható, ahogy egy szabálykönyvben állna.

A `Story.cs` elejére kerül a próba leírása, a `Choice` pedig megkapja utolsó adatként:

```csharp
/// <summary>Egy próba: kockadobás, amelyen múlik, melyik oldal jön.</summary>
/// <param name="Ability">A képesség, amelynek a módosítója a dobáshoz adódik.</param>
/// <param name="Difficulty">Legalább ennyi kell a sikerhez.</param>
/// <param name="FailTarget">Az oldal, ahová a kudarc visz.</param>
public record Check(string Ability, int Difficulty, string FailTarget);

/// <summary>Egy választás. Amelyik adat hiányzik a fájlból, annak az értéke null lesz.</summary>
/// <param name="Text">A gomb felirata.</param>
/// <param name="Target">Az oldal, ahová visz.</param>
/// <param name="Needs">A tárgy, amely nélkül nem választható.</param>
/// <param name="Gives">A tárgy, amelyet a játékos megszerez vele.</param>
/// <param name="Takes">A tárgy, amelyet a játékos elveszít. Enélkül nem is választható.</param>
/// <param name="Becomes">A kaszt, amellyé a hős ettől válik.</param>
/// <param name="Check">A próba, amelyen a siker múlik.</param>
public record Choice(
    string Text, string Target,
    string Needs, string Gives, string Takes,
    string Becomes, Check Check)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}
```

A `Check Check` nem elírás: az első a típus, a második az adat neve.

A `story.json` fájlban a `morning` innentől nem befejezés. Cseréld le, és tedd utána a három új oldalt:

```json
  "morning": {
    "title": "Reggel",
    "image": "valley",
    "text": "Hajnalban a torony alatt állsz. A hágón köd ül: pont akkora, mint tegnap, és pont ott.\n– A rendes köd délre felszáll – szól ki a mágus az ablakon. – Ez három éve nem. Ha arra jársz, nézz utána.",
    "choices": [
      { "text": "Elindulsz lefelé.", "target": "gully" }
    ]
  },

  "gully": {
    "title": "A vízmosás",
    "image": "gully",
    "text": "Az ösvényt elvitte a víz. Előtted széles, mély árok. A túloldalán egy kecske áll, és azt nézi, hogy most mi lesz.",
    "choices": [
      { "text": "Sziklát gurítasz bele lépcsőnek.", "target": "camp", "check": { "ability": "erő", "difficulty": 12, "failTarget": "slip" } },
      { "text": "Nekifutsz, és átugrod.", "target": "camp", "check": { "ability": "ügyesség", "difficulty": 12, "failTarget": "slip" } },
      { "text": "Kiszámolod, melyik kő bír el.", "target": "camp", "check": { "ability": "intelligencia", "difficulty": 12, "failTarget": "slip" } },
      { "text": "Megvárod, merre megy a kecske.", "target": "camp", "check": { "ability": "bölcsesség", "difficulty": 12, "failTarget": "slip" } }
    ]
  },

  "slip": {
    "title": "A vízmosás alja",
    "image": "gully",
    "text": "Lefelé gyorsabb, mint tervezted. A kecske odafentről nézi, ahogy kimászol, aztán átsétál a hídon, amelyet eddig nem vettél észre.",
    "choices": [
      { "text": "Leporolod magad, és továbbmész.", "target": "camp" }
    ]
  },

  "camp": {
    "title": "A tábor",
    "image": "goblins",
    "text": "Tűz a ködben. Két goblin kockázik mellette, mögöttük szekér, rajta egy egész rakás lámpás.\nHát ezért nem hozta vissza őket soha senki.",
    "choices": []
  },
```

A `check` nem szöveg, hanem három adat kapcsos zárójelben: egy JSON-elem másik elemet is tartalmazhat. A C#-ban ebből egy `Check` lesz a `Choice` belsejében. A `target` a siker oldala, a `failTarget` a kudarcé.

### Rendrakás

A próba után is kell majd szöveg a képernyőre és gomb alá. Ezeket most a `ShowPage`, az `AddChoiceButton` és az `AddRestartButton` intézi, mindegyik a maga módján. Mielőtt negyedszer is leírnánk ugyanazt, emeljük ki a közös részeket.

A `Game.cs` legelejére:

```csharp
using System;
```

Három új metódus:

```csharp
private void WriteText(string text)
{
    _pageLabel.Text = text;
    _pageLabel.VisibleRatio = 0f;
}

private void ClearButtons()
{
    foreach (Node oldButton in _choiceList.GetChildren())
    {
        oldButton.QueueFree();
    }
}

private Button AddButton(string text, Action onPressed)
{
    Button button = new()
    {
        Text = text,
        Alignment = HorizontalAlignment.Left
    };

    button.Pressed += onPressed;
    _choiceList.AddChild(button);
    return button;
}
```

Az `AddButton` második paramétere egy `Action`: maga a teendő, amely majd a kattintáskor fut le. Átadhatsz neki egy metódust a nevével, vagy egy lambdát.

A `ShowPage` ezekkel rövidebb lesz, az `AddRestartButton` pedig törölhető:

```csharp
private void ShowPage(string pageName)
{
    Page page = Story.Pages[pageName];

    _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
    _titleLabel.Text = page.Title;
    _itemsLabel.Text = _items.Count == 0 ? "" : $"Nálad van: {string.Join(", ", _items)}";
    _heroLabel.Text = _hero is null ? "" : GetHeroText();
    WriteText(page.Text);
    ClearButtons();

    foreach (Choice choice in page.Choices)
    {
        AddChoiceButton(choice);
    }

    if (page.Choices.Length == 0)
    {
        AddButton("Újrakezded.", StartStory);
    }
}
```

Fordíts, és futtasd. Semmi sem változott, és ez most jó hír: ugyanazt tudja, csak rendezettebben.

### Mekkora az esélyem?

A jó döntéshez tudni kell, mire számíthatsz. A gombra ezért odaírjuk az esélyt is:

![Húsz lap, mindegyik öt százalék](img/chance.svg)

```csharp
/// <summary>Hány százalék az esély, hogy a húszoldalú kocka legalább annyit mutat, amennyi kell?</summary>
private int GetChance(Check check)
{
    int lowestGoodRoll = check.Difficulty - _hero.GetModifier(check.Ability);
    int goodRolls = Mathf.Clamp(21 - lowestGoodRoll, 0, 20);
    return goodRolls * 5;
}
```

Az `AddChoiceButton` így készíti a gombot:

```csharp
private void AddChoiceButton(Choice choice)
{
    // Amit már megszereztél, azt nem ajánljuk fel újra.
    if (choice.Gives is not null && _items.Contains(choice.Gives))
    {
        return;
    }

    Button button = AddButton(choice.Text, () => Choose(choice));

    if (choice.Check is not null)
    {
        button.Text += $" ({choice.Check.Ability}, {GetChance(choice.Check)}%)";
    }

    if (choice.RequiredItem is not null && !_items.Contains(choice.RequiredItem))
    {
        button.Text += $" (kell hozzá: {choice.RequiredItem})";
        button.Disabled = true;
    }
}
```

![Ugyanaz az árok a zsivány szemével](img/gully.png)

Futtasd: a vízmosásnál már minden gombon ott az esély, és kasztonként más. A kattintás még dobás nélkül, egyenesen a siker oldalára visz.

### Dobj!

A `Choose` vége szétválik: ha nincs próba, lapozunk, ha van, dobunk.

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

    if (choice.Becomes is not null)
    {
        _hero = new Hero(choice.Becomes);
    }

    if (choice.Check is null)
    {
        ShowPage(choice.Target);
    }
    else
    {
        RollCheck(choice);
    }
}
```

A dobás új metódus. Összeadja a kockát és a módosítót, összeveti a nehézséggel, és kiírja, mi lett belőle:

```csharp
private void RollCheck(Choice choice)
{
    Check check = choice.Check;
    int roll = Dice.Roll(20);
    int modifier = _hero.GetModifier(check.Ability);
    int total = roll + modifier;
    bool hasSucceeded = total >= check.Difficulty;

    ClearButtons();
    WriteText($"""
        {choice.Text}

        A kocka: {roll}
        Módosító ({check.Ability}): {modifier:+0;-0;0}
        Összesen {total}, és {check.Difficulty} kellett.

        {(hasSucceeded ? "Sikerült!" : "Nem sikerült.")}
        """);

    AddButton("Tovább.", () => ShowPage(hasSucceeded ? choice.Target : check.FailTarget));
}
```

A dobás eredménye nem külön oldal a JSON-ban, hanem ugyanazon az oldalon jelenik meg, a szöveg helyén. A „Tovább.” gomb visz a siker vagy a kudarc oldalára.

A három idézőjel közé írt szövegben valódi sortörések lehetnek, nem kell `\n`. A lezáró `"""` helye mutatja meg, hol kezdődik a sor: ami tőle balra van, az csak a kód behúzása, és nem kerül a képernyőre.

Futtasd, és ugorj neki az ároknak. Működik, csak még nem elég izgalmas: az eredmény azonnal ott van.

## 5.6. A kocka gurul

Egy igazi kockánál a legjobb rész az a fél másodperc, amíg még bármi lehet. Ezt csináljuk meg.

### A kocka scene-je

1. **Scene > New Scene**, aztán az **Other Node** gombbal egy `TextureRect`. A neve `Die`.
2. **Texture:** `die.svg`.
3. **Layout > Transform > Pivot Offset Ratio:** `0.5` és `0.5`. Ez a forgás középpontja. Alapból a bal felső sarok, most a kép közepe.
4. Alá egy `Label`, a neve `NumberLabel`. Az **Anchor preset** menüben **Full Rect**, a többi beállítása:

| Tulajdonság | Érték |
|---|---|
| **Text** | `20` |
| **Horizontal Alignment**, **Vertical Alignment** | **Center** |
| **Theme Overrides > Colors > Font Color** | `4a331f` |
| **Theme Overrides > Font Sizes > Font Size** | `44` |

5. Mentsd el: `die.tscn`.

![A kocka a saját scene-jében. A képen a script már csatolva van.](img/die-scene.png)

A szám itt még a Godot alapbetűjével látszik. Nem kell átállítani: ha a kocka bekerül a `Game` alá, onnan örökli a témát, és vele az EB Garamondot.

Csatolj scriptet a `Die` node-hoz ([`Die.cs`](misty-pass-2/Die.cs)):

```csharp
using System.Threading.Tasks;
using Godot;

/// <summary>A guruló húszoldalú kocka. Nem ő dob, csak megmutatja a dobást.</summary>
public partial class Die : TextureRect
{
    [Export] private int _numberChanges = 12;
    [Export] private double _changeTime = 0.06;

    private Label _numberLabel;

    public override void _Ready()
    {
        _numberLabel = GetNode<Label>("NumberLabel");
        Hide();
    }

    /// <summary>Megpörgeti a kockát, és a megadott számmal felfelé állítja meg.</summary>
    public async Task ShowRoll(int result)
    {
        double rollTime = _numberChanges * _changeTime;

        Show();
        Rotation = -Mathf.Tau * 2;
        Scale = Vector2.One * 0.3f;

        Tween tween = CreateTween().SetParallel();
        tween.SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "rotation", 0f, rollTime);
        tween.TweenProperty(this, "scale", Vector2.One, rollTime);

        for (int i = 0; i < _numberChanges; i++)
        {
            _numberLabel.Text = Dice.Roll(20).ToString();
            await ToSignal(GetTree().CreateTimer(_changeTime), SceneTreeTimer.SignalName.Timeout);
        }

        _numberLabel.Text = result.ToString();
    }
}
```

**A Tween.** Azt mondod meg neki, melyik tulajdonság hová érjen, és mennyi idő alatt. A közbenső értékeket ő számolja ki, képkockánként. Eddig ilyesmit a `_Process` metódusban írtunk, `delta` szorzással.

- A tulajdonság nevét a Godot saját írásmódjával kell megadni: `"rotation"`, nem `"Rotation"`.
- A `SetParallel` miatt a forgás és a növekedés egyszerre zajlik. Enélkül egymás után jönnének.
- A `SetTrans` és a `SetEase` a mozgás ritmusa. Az `EaseType.Out` gyorsan indul és lassan áll meg, ahogy egy kocka is.
- A `Mathf.Tau` egy teljes fordulat. A kocka két fordulattal visszább kezdi, és pont egyenesen áll meg.

**Az `await`.** A `ToSignal` egy signalra vár, itt arra, hogy leteljen egy 0,06 másodperces időzítő. Az `await` megállítja a metódust, de csak ezt az egyet. A játék közben fut tovább, és amikor a signal megérkezik, a metódus onnan folytatódik, ahol abbahagyta. A ciklus így 0,06 másodpercenként ír ki egy új számot, összesen tizenkétszer.

### A kocka a képen

1. Nyisd meg a `game.tscn` scene-t, és jelöld ki az `Illustration` node-ot.
2. A **Scene** ablak tetején a lánc ikonnal (**Instantiate Child Scene**) tedd alá a `die.tscn`-t.
3. Az **Anchor preset** menüben válaszd a **Center Bottom** pontot.
4. **Layout > Transform > Position**: `y: 368`. Így nem ül egészen a kép szélén.
5. Jobb gomb a `Die` node-on, **Access as Unique Name**.

![A Center Bottom az alsó szél közepéhez köti a kockát](img/center-bottom.png)

Azért az `Illustration` alá került, mert az nem konténer. Egy konténer a saját rendje szerint tenné arrébb, itt viszont ott marad, ahová tetted.

### `Game.cs`

Egy új mező, és egy sor a `_Ready` metódusba, a többi `GetNode` közé:

```csharp
private Die _die;
```

```csharp
_die = GetNode<Die>("%Die");
```

A `ShowPage` metódusban, a `WriteText` hívása elé:

```csharp
_die.Hide();
```

És a lényeg, a `RollCheck` két változással: a közepére kerül egy `await`, az első sorába pedig az `async`. A kettő összetartozik, `await` csak `async` metódusban állhat:

```csharp
private async void RollCheck(Choice choice)
{
    Check check = choice.Check;
    int roll = Dice.Roll(20);
    int modifier = _hero.GetModifier(check.Ability);
    int total = roll + modifier;
    bool hasSucceeded = total >= check.Difficulty;

    ClearButtons();
    await _die.ShowRoll(roll);

    WriteText($"""
        {choice.Text}

        A kocka: {roll}
        Módosító ({check.Ability}): {modifier:+0;-0;0}
        Összesen {total}, és {check.Difficulty} kellett.

        {(hasSucceeded ? "Sikerült!" : "Nem sikerült.")}
        """);

    AddButton("Tovább.", () => ShowPage(hasSucceeded ? choice.Target : check.FailTarget));
}
```

![Ki vár kire?](img/await.svg)

- **A dobás a gurulás előtt eldől.** A kocka csak eljátssza, amit a `Dice` már kimondott. Ha a szabály és a látvány külön van, a szabályt animáció nélkül is ki lehet próbálni. Az előző pontban épp ezt tettük.
- **A gombokat még a gurulás előtt eltüntetjük.** Az `await` alatt a játék él, tehát kattintani is lehetne. Aki kétszer kattint, az kétszer dobna.
- **Az `await` után már eltelt egy kis idő.** Ami előtte igaz volt, utána nem biztos, hogy az. Nálunk a gombok hiánya miatt közben nem történhet semmi. Egy pörgősebb játékban az `await` utáni első sor gyakran egy ellenőrzés: megvan-e még, akivel dolgoznék?
- **`async Task` vagy `async void`?** A `ShowRoll` `Task`-ot ad vissza, hogy meg lehessen várni. A `RollCheck` hívóját nem érdekli, mikor lesz vége, ezért az `void`. Alapszabálynak jó: `Task`, ha valaki várhat rá, `void` csak a legkülső metódusnál, amelyet egy gombnyomás indít.

Futtasd. Most már van az a fél másodperc.

## 5.7. Mindenki a maga módján

A ketrecnél a varázsló olvaszt, a zsivány hajtűvel piszkál, a harcos feszít, a pap segítséget kér. Mindenki csak a saját választását lássa. Ez az utolsó új adat, az `only`:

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
public record Choice(
    string Text, string Target,
    string Needs, string Gives, string Takes,
    string Becomes, string Only, Check Check)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}
```

Az `AddChoiceButton` eleje már két okból hagyhat ki egy gombot. Külön változóban mindkettőnek neve van, így megjegyzés sem kell hozzá:

```csharp
private void AddChoiceButton(Choice choice)
{
    bool isAlreadyOwned = choice.Gives is not null && _items.Contains(choice.Gives);
    bool isForOthers = choice.Only is not null && choice.Only != _hero.ClassName;

    if (isAlreadyOwned || isForOthers)
    {
        return;
    }

    Button button = AddButton(choice.Text, () => Choose(choice));

    if (choice.Check is not null)
    {
        button.Text += $" ({choice.Check.Ability}, {GetChance(choice.Check)}%)";
    }

    if (choice.RequiredItem is not null && !_items.Contains(choice.RequiredItem))
    {
        button.Text += $" (kell hozzá: {choice.RequiredItem})";
        button.Disabled = true;
    }
}
```

A `camp` oldal eddig befejezés volt, most ez a tábor. Cseréld le, és tedd utána a két oldalt, ahová vezethet:

```json
  "camp": {
    "title": "A tábor",
    "image": "goblins",
    "text": "Tűz a ködben. Két goblin kockázik mellette, mögöttük szekér, rajta egy egész rakás lámpás.\nHát ezért nem hozta vissza őket soha senki.",
    "choices": [
      { "text": "Megkerülöd őket a köd szélén.", "target": "cage", "check": { "ability": "ügyesség", "difficulty": 13, "failTarget": "spotted" } },
      { "text": "Leülsz közéjük kockázni.", "target": "dice-game", "check": { "ability": "karizma", "difficulty": 13, "failTarget": "spotted" } }
    ]
  },

  "spotted": {
    "title": "Sárga szemek",
    "image": "goblin",
    "text": "Két tüsszentés, három kérdés, és már fut is utánad az egyik. Nem fut messzire: a ködben egyedül félni szokott.",
    "choices": [
      { "text": "Vársz egy kicsit, és visszalopakodsz.", "target": "camp" }
    ]
  },

  "dice-game": {
    "title": "A játszma",
    "image": "goblins",
    "text": "Három kör után elfogy az aprójuk. A negyedikben felteszik a ketrec kulcsát. Az ötödikben már a tiéd.\n– Milyen ketrecé? – kérdezed. Erre nagyon elfoglaltak lesznek.",
    "choices": [
      { "text": "Zsebre teszed, és körülnézel a szekér mögött.", "target": "cage", "gives": "kulcs" }
    ]
  },
```

Utánuk jön a ketrec. Itt van mindenkinek saját választása, és itt ér véget a fejezet története:

```json
  "cage": {
    "title": "A ketrec",
    "image": "cage",
    "text": "A szekér mögött ketrec áll, benne egy ezüstpikkelyes sárkánykölyök, akkora, mint egy borjú. Rád néz, és csuklik egyet. Egy szekérnyi köd gurul ki az orrán.\nTizenegyet számolsz. Megint csuklik.",
    "choices": [
      { "text": "Kinyitod a kulccsal.", "target": "free", "takes": "kulcs" },
      { "text": "Tűznyíllal olvasztod le a lakatot.", "target": "free", "only": "wizard", "check": { "ability": "intelligencia", "difficulty": 13, "failTarget": "noise" } },
      { "text": "Hajtűvel nyitod ki a lakatot.", "target": "free", "only": "rogue", "check": { "ability": "ügyesség", "difficulty": 13, "failTarget": "noise" } },
      { "text": "A karddal feszíted szét a rácsot.", "target": "free", "only": "fighter", "check": { "ability": "erő", "difficulty": 13, "failTarget": "noise" } },
      { "text": "Segítséget kérsz odafentről.", "target": "free", "only": "cleric", "check": { "ability": "bölcsesség", "difficulty": 13, "failTarget": "noise" } }
    ]
  },

  "noise": {
    "title": "A lakat",
    "image": "cage",
    "text": "Megcsörren, de nem enged. A szekér alatt valaki nagyot horkant, és átfordul a másik oldalára. Eddig észre sem vetted, hogy ott alszik.",
    "choices": [
      { "text": "Visszatartott lélegzettel újra próbálod.", "target": "cage" }
    ]
  },

  "free": {
    "title": "Szabadon",
    "image": "dragon",
    "text": "A kölyök kilép, megráz magáról három évet, és homloktól állig végignyal. Jéghideg. Aztán levegőt vesz, hogy csukoljon egyet.\n– KI ENGEDTE KI?! – ordít valaki a ködből.\nA sárkánykölyök összerezzen. És többé nem csuklik.\n\nFolytatjuk.",
    "choices": []
  },
```

![A varázsló a ketrecnél. A másik három utat nem is látja.](img/cage.png)

Számold össze, mennyi kód kellett a két új helyszínhez: az `only` miatt egy adat és egy feltétel, minden más a JSON-ban van. Innentől a történetet az is folytathatja, aki nem programoz.

## 5.8. Hibakereső és stáblista

A `FindProblems` eddig oldalakat és tárgyakat keresett. Most már kasztot és képességet is el lehet gépelni, és a `failTarget` is egy oldal neve. Öt majdnem egyforma feltétel helyett legyen egy metódus, amely bármelyik névről megmondja, ismerjük-e:

```csharp
private static void AddIfUnknown(
    HashSet<string> problems, string pageName, string name, ICollection<string> knownNames)
{
    if (name is not null && !knownNames.Contains(name))
    {
        problems.Add($"{pageName}: ismeretlen név: {name}");
    }
}
```

A `FindProblems` ezzel már csak felsorolás: melyik nevet melyik listában keressük.

```csharp
/// <summary>Megkeresi a történet elgépelt neveit: oldalt, tárgyat, kasztot, képességet.</summary>
public static HashSet<string> FindProblems()
{
    HashSet<string> problems = [];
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
            AddIfUnknown(problems, entry.Key, choice.Target, Pages.Keys);
            AddIfUnknown(problems, entry.Key, choice.RequiredItem, obtainableItems);
            AddIfUnknown(problems, entry.Key, choice.Becomes, HeroClass.All.Keys);
            AddIfUnknown(problems, entry.Key, choice.Only, HeroClass.All.Keys);
            AddIfUnknown(problems, entry.Key, choice.Check?.FailTarget, Pages.Keys);

            foreach (HeroClass heroClass in HeroClass.All.Values)
            {
                AddIfUnknown(problems, entry.Key, choice.Check?.Ability, heroClass.Abilities.Keys);
            }
        }
    }

    return problems;
}
```

- Az `ICollection<string>` annyit ígér, hogy megkérdezhető tőle, mi van benne. A `HashSet` és egy szótár kulcsai (`Pages.Keys`) is ilyenek, ezért ugyanaz a metódus mindegyikhez jó.
- A `choice.Check?.FailTarget` értéke `null`, ha nincs próba. A kérdőjel nélkül ilyenkor leállna a program.
- A visszaadott lista is `HashSet` lett. Ha ugyanazt az elgépelt képességet mind a négy kasztnál jelezzük, akkor is csak egyszer kerül bele.

Próbáld ki: írd át az egyik `"erő"` képességet arra, hogy `"ero"`, és indítsd el a játékot. A **Debugger** panelen ez fogad: `gully: ismeretlen név: ero`.

### Ami jár, az jár

Az 5.2. pontban megígértük, hogy odaírjuk, mit kitől kaptunk. A `pass` oldal kap egy harmadik választást, a fájl végére pedig két új oldal kerül. Az utolsó után nincs vessző, a `lost` után viszont most már kell.

```json
  "pass": {
    "title": "A hágó lábánál",
    "image": "pass",
    "text": "Esteledik. A fogadó ablakában gyertya ég, mögötte a hágóút a ködbe vész. A táskádban lepecsételt levél lapul: hajnalra Sólyomvárra kell érnie. Azt mondták, ne kérdezz semmit. Azt is mondták, hogy ne nyisd ki.",
    "choices": [
      { "text": "Bemész a fogadóba.", "target": "inn" },
      { "text": "Nekivágsz az útnak.", "target": "crossroads" },
      { "text": "Megnézed, kik készítették a könyvet.", "target": "credits" }
    ]
  },
```

```json
  "credits": {
    "title": "A könyvről",
    "image": "letter",
    "text": "This work includes material from the System Reference Document 5.2.1 (“SRD 5.2.1”) by Wizards of the Coast LLC, available at\nhttps://www.dndbeyond.com/srd.\nThe SRD 5.2.1 is licensed under the Creative Commons Attribution 4.0 International License, available at\nhttps://creativecommons.org/licenses/by/4.0/legalcode.",
    "choices": [
      { "text": "Tovább.", "target": "credits-2" },
      { "text": "Vissza az elejére.", "target": "pass" }
    ]
  },

  "credits-2": {
    "title": "A könyvről",
    "image": "letter",
    "text": "A szabályokat egyszerűsítettük és magyarra fordítottuk.\n\nGodot Engine: MIT licenc, godotengine.org/license\nGodot-logó: Andrea Calabró, CC BY 4.0\nEB Garamond betűtípus: The EB Garamond Project Authors, SIL Open Font License 1.1\nTörténet és rajzok: ehhez a jegyzethez készültek.",
    "choices": [
      { "text": "Vissza az elejére.", "target": "pass" }
    ]
  }
```

![A stáblista is csak két oldal a könyvben](img/credits.png)

A stáblistához egyetlen sor kód sem kellett.

Állítsd vissza a **First Page** értékét `pass`-ra, és játszd végig az egészet, a fogadótól a ketrecig!

## Próbáld ki

1. Írd át a **Number Changes** értékét `40`-re, aztán `3`-ra. Meddig izgalmas a gurulás, és mikortól idegesítő?
2. Cseréld le a `Die.cs` fájlban a `TransitionType.Cubic` értéket `Bounce`-ra, majd `Back`-re. Mi változik?
3. Ha a kockán 20 van, a „Sikerült!” helyett írd ki: „Erről még az unokáidnak is mesélsz!”
4. A pontos százalék helyett legyen szöveg a gombon: 70 fölött „könnyű”, 40 alatt „reménytelen”, közte „necces”. Melyikkel jobb játszani?
5. Írj egy ötödik utat a toronynál: a hős inkább szakács lenne. Kód nem kell hozzá, csak egy kaszt a `classes.json`-ba, egy választás és egy oldal. És mivel nyitja ki a ketrecet, ha nem nyert kulcsot?
6. Keress egy szabadon használható képet vagy hangot, és írd meg a stáblista sorát hozzá: név, forrás, licenc.

## Ellenőrizd

- ☐ A négy út négy különböző hőst ad, és újrakezdéskor a hős eltűnik.
- ☐ A gombon lévő esély egyezik azzal, amit fejben kiszámolsz.
- ☐ Gurulás közben nincs mire kattintani.
- ☐ Kudarc után is mindig van tovább.
- ☐ A ketrecnél csak a saját kasztod módja látszik, és a kulcs, ha megszerezted.
- ☐ Az elgépelt kaszt és képesség már indításkor kiderül.
- ☐ A stáblistán ott a szabályok, a motor, a logó és a betűtípus forrása.
- ☐ El tudod mondani, mi a különbség az ingyenes és a szabadon használható között.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `JsonException: The JSON property 'abilites' could not be mapped…` | Elgépelt adatnév a JSON-ban. | Az üzenetben ott a rossz név. |
| `JsonException: The input does not contain any JSON tokens.` | A fájl üres, vagy nem ott van, ahol keressük. | A `classes.json` a projekt gyökerében legyen. |
| `KeyNotFoundException: The given key 'wizzard' was not present…` | Nincs ilyen nevű kaszt a `classes.json` fájlban. | A `becomes` és a `classes.json` nevei egyezzenek, kisbetűvel. |
| `NullReferenceException` a `GetChance` metódusban | Próba van egy oldalon, ahol még nincs hős. | A **First Page** `delivered` legyen, ne egy későbbi oldal. |
| A szöveg azonnal megjelenik, és a kocka csak utána gurul. A fordító figyelmeztet: `CS4014`. | Kimaradt az `await`. | `await _die.ShowRoll(roll);` |
| `CS4033: The 'await' operator can only be used within an async method.` | Kimaradt az `async` a metódus első sorából. | `private async void RollCheck(Choice choice)`. Az üzenet a `Task`-ot is ajánlja, itt a `void` a jó. |
| `CS8999: Line does not start with the same whitespace…` | A többsoros szöveg egyik sora kijjebb kezdődik, mint a lezáró `"""`. | Húzd be a sorokat legalább addig. |
| A kocka nem a közepe körül forog, hanem kileng. | A **Pivot Offset Ratio** nulla. | `0.5` és `0.5` a `die.tscn`-ben. |
| A kocka a bal felső sarokban gurul. | Kimaradt az **Anchor preset**. | `Die` node, **Center Bottom**. |
| A játék a mágusnál kezdődik. | A **First Page** még `delivered`. | A nyíl ikonnal állítsd vissza. |

## Ha tovább építenéd

- **Előny:** aki lámpással megy a vízmosáshoz, két kockával dob, és a jobbik számít. A szabálykönyvben *advantage* a neve.
- **Számbillentyűk:** az `1`–`4` ugyanazt tegye, mint a négy gomb.
- **Könyvjelző:** a hős kasztja, a tárgyai és az oldal neve kerüljön a `user://` mappába, ahogy a Snake rekordja.
- **Hang:** kockagurulás, és valami apró, ha sikerült.
- **Saját kaland:** cseréld le az egész `story.json`-t. A program ugyanaz marad.

## Merre tovább?

- [Tween](https://docs.godotengine.org/en/4.8/classes/class_tween.html): az összes lehetőség, láncolással és ismétléssel
- [C# signals](https://docs.godotengine.org/en/4.8/tutorials/scripting/c_sharp/c_sharp_signals.html): a signalokról C#-ban, bővebben
- [Random number generation](https://docs.godotengine.org/en/4.8/tutorials/math/random_number_generation.html): a véletlen számok a Godotban
- [Complying with licenses](https://docs.godotengine.org/en/4.8/about/complying_with_licenses.html): mit kér a Godot a kész játékodtól
- [Sharing Openly, Sharing Globally](https://creativecommons.org/share-your-work/cclicenses/): a Creative Commons hat licence, a legmegengedőbbtől a legszigorúbbig
- A következő fejezet: **6. Space Invaders**. A sárkánykölyökhöz a 10. fejezetben térünk vissza. Addig valahogy kibírja.
