# 10. A Ködhágó 3.: harc, zsákmány, mentés

*„KI ENGEDTE KI?!”* Itt hagytuk abba, négy játékkal ezelőtt. A sárkánykölyök azóta is a hátad mögött áll, a ködben meg közeledik valaki, aki nagyon mérges.

![A főnök nem örül](img/boss-fight.png)

Ez a fejezet végigviszi a sárkánykölyök történetét. Harcolni fogsz, szintet lépsz, kifosztasz egy ládát, amelyhez semmi közöd, és kiderül, honnan jött a köd. Ugyanaz a projekt megy tovább, amelyet az 1. fejezetben kezdtél, és ugyanaz a szabálykönyv, amelyet az 5.-ben választottunk.

A programozónak is jut új feladat. Honnan tudod, hogy a főnök nem túl erős? Játszhatnál ellene húszszor, és akkor lenne egy megérzésed. Mi inkább lejátszatunk tízezer harcot a géppel, egy pillanat alatt.

**C#-elemek, amelyek előkerülnek:**

- [`int?`: szám, amely hiányozhat is](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/nullable-value-types)
- [elhagyható paraméterek (`int times = 1`)](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/named-and-optional-arguments)
- [`with`: egy `record` másolata, kicsit másképp](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/with-expression)
- [két `record` mikor egyenlő](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record#value-equality)
- [LINQ: `Last`, `Except`, `Where`, `Sum`](https://learn.microsoft.com/dotnet/csharp/linq/standard-query-operators/)
- [`TaskCompletionSource<T>`](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcompletionsource-1)
- [típusminta: `is SaveData save`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **életerő** (*hit points*) | Ennyi sebzést bír ki valaki. Nullánál vége a harcnak. |
| **páncél** (*armor class*) | Legalább ekkora támadás kell, hogy eltalálják. |
| **sebzés** (*damage*) | Amennyi életerőt egy találat elvesz. Ezt is kocka dönti el. |
| **előny** (*advantage*) | Két kockával dobsz, és a jobbik számít. |
| **kör** (*round*) | Mindkét fél sorra kerül egyszer. |
| **tapasztalat, szint** | Pont a megoldott helyzetekért. Ha elég gyűlt össze, a hős erősebb lesz. |
| **zsákmány** (*loot*) | Tárgy, amelyet út közben találsz, és ér is valamit. |
| **egyensúly** (*balance*) | Se túl könnyű, se reménytelen, és egyik kaszt sem érzi, hogy rosszul választott. |

## 10.1. A terv

> **Vigyázat:** a rajz most a történet végét is elárulja. Ha előbb játszanál, futtasd a mintaprojektet.

![A harmadik rész folyamatábrája](img/story-chart-3.svg)

A tábor és a ketrec az 5. fejezetből ismerős, új rajtuk csak a sárga doboz: a harc. A dupla vonal most is azt jelenti, hogy a részletek máshol vannak, ebben az esetben a 10.6. pontban.

Három döntés, mielőtt bármit leírnánk:

- **Majdnem mindig van más út.** Lopakodhatsz, kockázhatsz, elmagyarázhatod az őrnek, hogy álmodik. A harc egy lehetőség a többi között.
- **A tapasztalat a továbbjutásért jár, nem a verekedésért.** Aki kidumálja magát, ugyanannyit kap. Ha csak a legyőzött goblin érne pontot, a játék arra tanítana, hogy mindenkit üss le, aki az utadba kerül.
- **A vereség sem a vége.** A narancssárga nyilak visszavisznek. Kapsz egy pokrócot meg egy bögre langyos valamit, és újra megpróbálhatod.

A harc szabályai egy lapon elférnek:

1. Te kezdesz, utána felváltva jöttök.
2. **Támadás:** húszoldalú kocka, plusz a bónuszod. Ha eléri a másik páncélját, talált.
3. **A húszas** mindig talál, és kétszer annyi kockával sebez. **Az egyes** mindig mellémegy.
4. **Sebzés:** a mozdulat kockái, plusz a hozzájuk írt szám. A `2d6+3` két hatoldalú kocka, és hozzá három.
5. **Előnyben** két kockával dobsz, és a jobbik számít.
6. **A gyors mozdulat** után még mindig te jössz.

Az SRD harcai ennél jóval többet tudnak. A licenc azt kéri, hogy a változtatást jelezzük, úgyhogy itt a lista:

| A szabálykönyvben | Nálunk |
|---|---|
| Kockadobás dönti el, ki lép előbb. | Mindig te. |
| Számít, ki hol áll és milyen messze van. | Mindenki karnyújtásnyira van. |
| A varázslatok közös készletből fogynak, és pihenni kell utánuk. | Minden mozdulatnak saját készlete van, és harconként megtelik. |
| A második szinthez 300, a harmadikhoz 900 tapasztalat kell, és húsz szint van. | 100 és 200, és három szint. |
| Aki elesik, az életéért dob. | Aki elesik, felébred a takaró alatt. |
| Több száz szörny, saját lappal. | Három goblin, amelyek számait ehhez a történethez igazítottuk. |

## 10.2. Új projekt és beállítások

1. A Project Managerben jelöld ki a `MistyPass2` projektet, **Duplicate**, és legyen a neve `MistyPass3`.
2. A mintaprojekt `images` mappájából másold át a hét új képet: `boss`, `cart`, `clear`, `guard`, `lamps`, `mother`, `sealed`.
3. Másold át a `sounds` mappát is.
4. A `Game` node **First Page** értéke egyelőre legyen megint `delivered`, hogy ne kelljen mindig a fogadótól indulni.

Ha nincs meg a saját projekted, a `MISTY-PASS-2` mappa mintaprojektje ugyanez az állapot.

![Ki kivel beszél?](img/roles.svg)

A zöld osztályok egyikének sincs köze a képernyőhöz. Az aknakereső kertje és a sokoban táblája után ez már ismerős. Most az is kiderül, mire jó még: ami nem tud a képernyőről, azt képernyő nélkül is le lehet játszani.

## 10.3. Karakterlap

Az asztali szerepjátékosok előtt fekszik egy lap, amelyen rajta van minden szám, ami a hősükről tudható. Nálunk is ez lesz a harc alapja.

![A harcos lapja az első szinten](img/sheet.svg)

A lap közepén a mozdulatok vannak, kezdjük velük. `Move.cs`:

```csharp
/// <summary>Egy mozdulat a harcban: támadás, gyógyítás vagy csel.</summary>
/// <param name="Name">A gomb felirata.</param>
/// <param name="Bonus">Ennyi adódik a húszoldalú kockához. Ha hiányzik, mindig talál.</param>
/// <param name="Damage">A sebzés kockái, például „2d6+3”.</param>
/// <param name="SneakDamage">Ennyivel sebez többet, ha a támadó előnyben van.</param>
/// <param name="Healing">A gyógyítás kockái.</param>
/// <param name="Uses">Hányszor használható egy harcban. Ha hiányzik, akárhányszor.</param>
/// <param name="Attacks">Hány támadás fér bele.</param>
/// <param name="IsQuick">Gyors: utána még te jössz.</param>
/// <param name="GivesAdvantage">A következő támadásod előnyben lesz.</param>
public record Move(
    string Name, int? Bonus, string Damage, string SneakDamage, string Healing,
    int? Uses, int Attacks = 1, bool IsQuick = false, bool GivesAdvantage = false);
```

Egyetlen `record` ír le mindent, a kardvágástól az imáig. Ami egy mozdulatra nem igaz, azt egyszerűen nem írjuk bele a JSON-ba:

- **Az `int?`** olyan szám, amely hiányozhat. A sima `int` hiányzó adatnál nulla lenne, csakhogy a nulla mást jelent: a nulla bónusszal még dobni kell, a hiányzóval nem.
- **Az `Attacks = 1`** azt mondja meg, mennyi legyen, ha nincs a fájlban. Egy támadás a szokásos, ezt nem kell minden mozdulathoz odaírni.

`Sheet.cs`:

```csharp
/// <summary>Karakterlap: minden szám, amely a harchoz kell. Hősnek és ellenfélnek egyforma.</summary>
/// <param name="HitPoints">Életerő: ennyi sebzést bír ki.</param>
/// <param name="Armor">Páncél: legalább ekkora támadás kell, hogy eltalálják.</param>
/// <param name="Moves">A mozdulatok, a leggyengébbtől a legerősebbig.</param>
/// <param name="WeaponBonus">A tárgyak miatt ennyivel jobb a támadás és a sebzés.</param>
public record Sheet(int HitPoints, int Armor, Move[] Moves, int WeaponBonus = 0);
```

A `WeaponBonus` a 10.9. pontig nulla marad.

### Az ellenfelek

A lap jó hír: hősnek és goblinnak ugyanolyan van. Az `enemies.json` a projekt gyökerébe kerül:

```json
{
  "minion": {
    "name": "Kis goblin",
    "image": "goblin",
    "sheet": { "hitPoints": 7, "armor": 12, "moves": [{ "name": "fakanál", "bonus": 4, "damage": "1d4+2" }] }
  },

  "guard": {
    "name": "Az őr",
    "image": "guard",
    "sheet": { "hitPoints": 22, "armor": 14, "moves": [{ "name": "merőkanál", "bonus": 4, "damage": "1d6+2" }] }
  },

  "boss": {
    "name": "A főnök",
    "image": "boss",
    "sheet": { "hitPoints": 36, "armor": 15, "moves": [{ "name": "bárd", "bonus": 4, "damage": "1d4+2", "attacks": 2 }] }
  }
}
```

Mind a háromnak egyetlen mozdulata van, de semmi sem tiltja, hogy több legyen. Az `Enemy.cs` pedig a `HeroClass` testvére:

```csharp
using System.Collections.Generic;

/// <summary>Egy ellenfél: a neve, a képe és a karakterlapja.</summary>
public record Enemy(string Name, string Image, Sheet Sheet)
{
    public static Dictionary<string, Enemy> All { get; private set; } = [];

    /// <summary>Beolvassa az ellenfeleket az enemies.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, Enemy>>("res://enemies.json");
    }
}
```

### A hősök

Szintlépéskor több az életerő, és új mozdulatok jönnek. Ezt a legegyszerűbb úgy leírni, hogy minden szintnek *teljes* lapja van. A harcos a `classes.json` új változatában:

```json
  "fighter": {
    "name": "Harcos",
    "abilities": { "erő": 17, "ügyesség": 14, "állóképesség": 14, "intelligencia": 8, "bölcsesség": 10, "karizma": 12 },
    "levels": [
      {
        "hitPoints": 12, "armor": 16,
        "moves": [
          { "name": "Kardvágás", "bonus": 5, "damage": "2d6+3" },
          { "name": "Kifújod magad", "healing": "1d10+1", "uses": 1, "isQuick": true }
        ]
      },
      {
        "hitPoints": 20, "armor": 16,
        "moves": [
          { "name": "Kardvágás", "bonus": 5, "damage": "2d6+3" },
          { "name": "Roham", "bonus": 5, "damage": "2d6+3", "attacks": 2, "uses": 1 },
          { "name": "Kifújod magad", "healing": "1d10+2", "uses": 2, "isQuick": true }
        ]
      },
      {
        "hitPoints": 28, "armor": 16,
        "moves": [
          { "name": "Kardvágás", "bonus": 5, "damage": "2d6+3" },
          { "name": "Roham", "bonus": 5, "damage": "2d6+3", "attacks": 2, "uses": 1 },
          { "name": "Kifújod magad", "healing": "1d10+3", "uses": 2, "isQuick": true }
        ]
      }
    ]
  }
```

A teljes fájl túl hosszú ide. Másold át a mintaprojektből a `classes.json`-t a régi helyére.

Kicsit ismétlődik, igen. A Kardvágás háromszor is benne van. Cserébe egyetlen helyen látod, mit tud egy harmadik szintű harcos, és nem kell fejben összeadni. Egy szabályt viszont tarts be: **a mozdulatok a leggyengébbtől a legerősebbig jönnek.** A gép ebből fogja tudni, mit érdemes választania.

A `HeroClass` megkapja a lapokat:

```csharp
/// <summary>Egy kaszt: a neve, a hat képessége, és szintenként egy karakterlap.</summary>
public record HeroClass(string Name, Dictionary<string, int> Abilities, Sheet[] Levels)
{
    public static Dictionary<string, HeroClass> All { get; private set; } = [];

    /// <summary>Beolvassa a kasztokat a classes.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, HeroClass>>("res://classes.json");
    }
}
```

Fordíts, és futtasd. A játék ugyanaz, mint eddig, de ha elgépeltél valamit a kasztoknál, a szigorú beolvasó most szól.

## 10.4. A szabályok

A `Dice` osztály eddig egy kockát tudott. A `„2d6+3”` jelölést is meg kell értenie. A fájl elejére `using System.Linq;` kerül, az osztályba pedig egy második `Roll`:

```csharp
/// <summary>Több kocka: a „2d6+3” két hatoldalú kocka, és a végén hozzáadunk hármat.</summary>
/// <param name="times">Ennyiszer annyi kocka. A hozzáadott szám nem változik.</param>
public static int Roll(string notation, int times = 1)
{
    int[] numbers = [.. notation.Split('d', '+').Select(int.Parse)];
    int total = numbers.Length > 2 ? numbers[2] : 0;

    for (int i = 0; i < numbers[0] * times; i++)
    {
        total += Roll(numbers[1]);
    }

    return total;
}
```

A `Split('d', '+')` a `d` betűnél és a pluszjelnél is szétvágja a szöveget: `2`, `6` és `3` lesz belőle. Ha nincs pluszjel, csak két szám marad, ezért kell megnézni a `Length` értékét. A `times` a telitalálathoz van: ilyenkor a kockákból jár kétszer annyi, a hozzáadott számból nem.

Két metódusnak lehet ugyanaz a neve, ha más paramétert várnak. A `Dice.Roll(20)` és a `Dice.Roll("2d6+3")` ezért nem keveredik össze.

### Egy támadás

![Egy támadás menete](img/attack-flow.svg)

Aki harcol, annak a lapja nem változik. Ami változik, azt a `Combatant` tartja számon: a sebeit, és hogy miből mennyit használt el. `Combatant.cs`:

```csharp
using System;
using System.Collections.Generic;

/// <summary>Egy támadás eredménye.</summary>
/// <param name="Roll">Amit a húszoldalú kocka mutatott, vagy nulla, ha nem kellett dobni.</param>
/// <param name="Total">A dobás a módosítóval együtt.</param>
public record Attack(int Roll, int Total, bool IsHit, bool IsCritical, int Damage);

/// <summary>Valaki a harcban: a karakterlapja, és ami abból menet közben változik.</summary>
public class Combatant(string name, Sheet sheet)
{
    private readonly Dictionary<Move, int> _used = [];

    public string Name { get; } = name;

    public Sheet Sheet { get; } = sheet;

    public int HitPoints { get; private set; } = sheet.HitPoints;

    public bool HasAdvantage { get; private set; }

    public bool IsDown => HitPoints == 0;

    public int? GetUsesLeft(Move move)
    {
        return move.Uses - _used.GetValueOrDefault(move);
    }

    /// <summary>Van-e értelme most ennek a mozdulatnak?</summary>
    public bool CanUse(Move move)
    {
        bool isWasted = move.Damage is null
            && (move.Healing is not null ? HitPoints == Sheet.HitPoints : HasAdvantage);

        return !isWasted && (GetUsesLeft(move) is null or > 0);
    }

    /// <summary>Levonja a mozdulatot a készletből, és megadja, amit nem a támadás ad.</summary>
    public int Use(Move move)
    {
        _used[move] = _used.GetValueOrDefault(move) + 1;

        if (move.Damage is null)
        {
            HasAdvantage = HasAdvantage || move.GivesAdvantage;
        }

        if (move.Healing is null)
        {
            return 0;
        }

        int healing = Math.Min(Dice.Roll(move.Healing), Sheet.HitPoints - HitPoints);
        HitPoints += healing;
        return healing;
    }

    /// <summary>Egyetlen támadás: dobás, találat, sebzés.</summary>
    public Attack Attack(Combatant target, Move move)
    {
        bool hasAdvantage = HasAdvantage && move.Bonus is not null;
        int roll = 0;

        if (move.Bonus is not null)
        {
            roll = hasAdvantage ? Math.Max(Dice.Roll(20), Dice.Roll(20)) : Dice.Roll(20);
            HasAdvantage = false;
        }

        int total = roll + (move.Bonus ?? 0) + Sheet.WeaponBonus;
        bool isCritical = roll == 20;
        bool isHit = move.Bonus is null || isCritical || (roll > 1 && total >= target.Sheet.Armor);

        if (!isHit)
        {
            return new Attack(roll, total, false, false, 0);
        }

        int times = isCritical ? 2 : 1;
        int damage = Dice.Roll(move.Damage, times) + Sheet.WeaponBonus;

        if (hasAdvantage && move.SneakDamage is not null)
        {
            damage += Dice.Roll(move.SneakDamage, times);
        }

        target.HitPoints = Math.Max(0, target.HitPoints - damage);
        HasAdvantage = HasAdvantage || move.GivesAdvantage;
        return new Attack(roll, total, true, isCritical, damage);
    }
}
```

- **Az `Attack` metódus egy `Attack` rekordot ad vissza.** Az egyik ige, a másik főnév. A rekordban minden benne van, amit a képernyőnek majd meg kell mutatnia, pedig ez az osztály nem is tudja, hogy lesz képernyő.
- **A `_used` szótár kulcsa maga a mozdulat.** Mivel a `Combatant` minden harchoz újonnan készül, a készletek maguktól megtelnek, és a sebek is begyógyulnak.
- **A `GetUsesLeft`** `null`-t ad, ha a mozdulat korlátlan. Egy hiányzó számból bármit kivonva a végeredmény is hiányzik, ehhez nem kellett `if`.

### Mennyit ér az előny?

![Egy kockával és kettővel](img/advantage.svg)

Ha egy dobás hatvan százalékkal talál, akkor negyven százalékkal *nem*. Kettőből mindkettőnek mellé kell mennie, hogy baj legyen: 0,4 · 0,4 = 0,16. Az esély tehát 84 százalék. Ugyanez a `Combatant` egy új metódusában, mert ez a szám kerül majd a gombra:

```csharp
/// <summary>Hány százalék az esély, hogy egy támadás talál?</summary>
public int GetHitChance(Combatant target, Move move)
{
    if (move.Bonus is null)
    {
        return 100;
    }

    int lowestGoodRoll = target.Sheet.Armor - move.Bonus.Value - Sheet.WeaponBonus;
    double chance = Math.Clamp(21 - lowestGoodRoll, 1, 19) / 20.0;

    if (HasAdvantage)
    {
        chance = 1 - (1 - chance) * (1 - chance);
    }

    return (int)Math.Round(chance * 100);
}
```

A zsivány erre épít. Ha eltalál valakit, a következő támadása előnyben lesz, és előnyből nagyobbat is szúr (`SneakDamage`).

## 10.5. Tízezer harc

Még nincs egyetlen gombunk sem, de a szabályok készen vannak. Harcoltassuk meg őket egymással. Ehhez a gépnek is választania kell. A `Combatant.cs` elejére `using System.Linq;` kerül, a végére pedig a gép esze:

```csharp
/// <summary>A gép a legerősebb mozdulatát választja, amelynek van értelme. Csak félholtan gyógyít.</summary>
public Move PickMove()
{
    bool isWeak = HitPoints * 2 <= Sheet.HitPoints;
    return Sheet.Moves.Last(move => CanUse(move) && (move.Healing is null || isWeak));
}
```

A `Last` hátulról keres, ezért tettük a legerősebb mozdulatot a lista végére. Az ellenfél később is ezt hívja majd, most viszont a hőseink is.

1. Új scene, a gyökere egy sima `Node`, a neve `Balance`. Mentsd el: `balance.tscn`.
2. A scriptje (`Balance.cs`):

```csharp
using System.Collections.Generic;
using Godot;

/// <summary>Mérleg: rengeteg harcot lejátszik képernyő nélkül, és kiírja, ki hányszor győzött.</summary>
public partial class Balance : Node
{
    [Export] private int _fights = 10000;

    private int _rounds;

    public override void _Ready()
    {
        HeroClass.Load();
        Enemy.Load();

        int level = 0;

        foreach (Enemy enemy in Enemy.All.Values)
        {
            foreach (HeroClass heroClass in HeroClass.All.Values)
            {
                int wins = 0;
                _rounds = 0;

                for (int i = 0; i < _fights; i++)
                {
                    Combatant hero = new(heroClass.Name, heroClass.Levels[level]);

                    if (HasWon(hero, new Combatant(enemy.Name, enemy.Sheet)))
                    {
                        wins++;
                    }
                }

                double percent = 100.0 * wins / _fights;
                double averageRounds = (double)_rounds / _fights;
                GD.Print($"{enemy.Name}, {heroClass.Name}: {percent:F0}%, {averageRounds:F1} kör");
            }

            level++;
        }

        GetTree().Quit();
    }

    private bool HasWon(Combatant hero, Combatant enemy)
    {
        while (true)
        {
            _rounds++;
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

3. Fordíts, és futtasd **F6**-tal.

Felvillan egy üres ablak, és már be is zárul. Az eredmény alul, az **Output** panelen van:

```text
Kis goblin, Varázsló: 100%, 1.0 kör
Kis goblin, Zsivány: 94%, 1.9 kör
Kis goblin, Harcos: 100%, 1.5 kör
Kis goblin, Pap: 96%, 1.7 kör
Az őr, Varázsló: 96%, 2.5 kör
Az őr, Zsivány: 93%, 3.0 kör
Az őr, Harcos: 99%, 3.3 kör
Az őr, Pap: 95%, 3.8 kör
A főnök, Varázsló: 88%, 3.4 kör
A főnök, Zsivány: 86%, 3.5 kör
A főnök, Harcos: 92%, 5.9 kör
A főnök, Pap: 91%, 4.5 kör
```

Ez százhúszezer harc volt, nagyjából egy másodperc alatt. Nálad a számok egy-két százalékkal eltérnek, hiszen kockák.

Az első változatban a harcos száz harcból kilencvennyolcszor verte meg a főnököt, a pap hetvenháromszor. Játék közben ebből annyit vettem volna észre, hogy a pappal „valahogy nehéz”. A táblázatból viszont látszott, mennyivel, és minden javítás után egy másodperc alatt kiderült, elég volt-e. A harcos páncélja lejjebb ment, a pap Égi szikrája a harmadik szinten két kockát kapott, és a négy kaszt egymás mellé került.

Próbáld ki te is. A főnök bárdja `1d4+2`-t sebez. Írd át `1d6+2`-re, és futtasd újra. Egyetlen kocka két lappal több, és mind a négy hős nagyjából tíz százalékot veszít.

> **Ne higgy el mindent a számnak.** A gép mindig a legerősebb mozdulatot választja, akkor is, ha a goblinnak egy pofon is elég lenne. Te okosabban játszol majd. A táblázat arra jó, hogy a kasztokat *egymáshoz* hasonlítsd, és hogy észrevedd, ha valami nagyon elszállt.

## 10.6. A csata képernyője

### Életerőcsík

1. Új scene, a gyökere **ProgressBar**, a neve `HealthBar`. Mentsd el: `health_bar.tscn`.
2. A **Show Percentage** ki, a **Value** `70`, a **Layout > Custom Minimum Size** `y` értéke `38`.
3. **Theme Overrides > Styles**: a **Background** új **StyleBoxFlat**, a **BG Color** `0b0e16d9`, a **Corner Radius** mind a négy sarkon `6`. A **Fill** szintén új **StyleBoxFlat**, `9c3a33`, `6`.
4. Alá egy `Label`: **Anchor preset** **Full Rect**, a **Text** `Név: 7 / 10`, mindkét **Alignment** **Center**, a **Font Size** `22`.
5. A gyökér scriptje (`HealthBar.cs`):

```csharp
using Godot;

/// <summary>Életerőcsík: lassan csúszik az új értékre, hogy látsszon, mennyi ment el.</summary>
public partial class HealthBar : ProgressBar
{
    private Label _label;

    public override void _Ready()
    {
        _label = GetNode<Label>("Label");
    }

    /// <summary>Új harc: megmutatja, kié a csík, és hogy tele van.</summary>
    public void SetUp(Combatant combatant)
    {
        MaxValue = combatant.Sheet.HitPoints;
        Value = combatant.HitPoints;
        WriteLabel(combatant);
    }

    public void ShowHitPoints(Combatant combatant)
    {
        WriteLabel(combatant);
        CreateTween().TweenProperty(this, "value", combatant.HitPoints, 0.4);
    }

    private void WriteLabel(Combatant combatant)
    {
        _label.Text = $"{combatant.Name}: {combatant.HitPoints} / {combatant.Sheet.HitPoints}";
    }
}
```

A szám azonnal vált, a csík lassan csúszik utána. Így egyszerre látod, mennyi maradt, és mennyi ment el.

### Gombok, másodszor

A csatában is gombok lesznek egymás alatt, pont olyanok, mint a könyvben. Az `AddButton` és a `ClearButtons` viszont a `Game` belsejében van. Költöztessük át oda, ahová való: a gombok listájához. A `game.tscn` scene-ben csatolj scriptet a `ChoiceList` node-hoz (`ChoiceList.cs`):

```csharp
using System;
using Godot;

/// <summary>Gombok egymás alatt: a könyv választásai és a csata mozdulatai is ilyenek.</summary>
public partial class ChoiceList : VBoxContainer
{
    public void Clear()
    {
        foreach (Node oldButton in GetChildren())
        {
            oldButton.QueueFree();
        }
    }

    public Button Add(string text, Action onPressed)
    {
        Button button = new()
        {
            Text = text,
            Alignment = HorizontalAlignment.Left
        };

        button.Pressed += onPressed;
        AddChild(button);
        return button;
    }
}
```

A `Game.cs` fájlban:

1. Töröld a `ClearButtons` és az `AddButton` metódust, és a `using System;` sort.
2. A mező és a `GetNode` típusa `VBoxContainer` helyett `ChoiceList`:

```csharp
private ChoiceList _choiceList;
```

```csharp
_choiceList = GetNode<ChoiceList>("%ChoiceList");
```

3. A `ClearButtons();` hívásokból `_choiceList.Clear();` lesz, az `AddButton(…)` hívásokból `_choiceList.Add(…)`. A Visual Studio **Ctrl+H** cseréje ezt egy pillanat alatt elintézi.

Fordíts, és futtasd. Semmi sem változott, tehát jól csináltad.

### A scene

A csata képernyője ugyanúgy épül fel, mint a könyvé: balra kép, jobbra szöveg és gombok. Ne rakjuk össze még egyszer.

1. A **FileSystem** ablakban jobb gomb a `game.tscn` fájlon, **Duplicate…**, az új név `battle.tscn`. Nyisd meg.
2. A gyökér neve legyen `Battle`. Jobb gomb, **Detach Script**. A **Theme** mezőjét is ürítsd ki (**Clear**), a betűtípust majd a `Game`-től örökli.
3. A `Background` színe `191118`.
4. Az `Illustration` új neve `Picture`, a **Texture** a `goblin.svg`. A `Die` marad alatta, csak a **Number Changes** legyen `8`: itt sokat fogunk dobni, pörögjön gyorsabban.
5. A `PageLabel` új neve `LogLabel`, a szövege `Ide kerül, mi történt.` A `TitleLabel` szövege `Ellenfél`.
6. Töröld a `HeroLabel` és az `ItemsLabel` node-ot. A `ChoiceList` új neve `MoveList`.
7. Húzd rá a `health_bar.tscn` fájlt a `Picture` node-ra. A neve `EnemyBar`, egyedi névvel. **Anchor preset** **Top Wide**, **Offset Left** és **Top** `20`, **Right** `-20`, **Bottom** `58`.
8. Húzz egy másikat a `TextColumn` alá, a `LogLabel` és a `MoveList` közé. A neve `HeroBar`, ez is egyedi névvel. A **Fill** stílusa itt legyen egy új **StyleBoxFlat**: `3e7954`, a sarkai `6`.

![A battle.tscn. A két hang csak a fejezet végén kerül bele.](img/battle-scene.png)

### Várni egy kattintásra

A történetben a játékos kattintott, és a program válaszolt. A harc másképp működik: van egy menete, és ennek a közepén kell megvárni a játékost.

![Egy harc menete](img/round-flow.svg)

Eseményekkel ezt darabokra kellene szedni: az egyik metódus kirakja a gombokat, egy másik a kattintásnál folytatja, egy mező megjegyzi, hol tartottunk. Az `await` ennél jobbat tud. A kockánál már vártunk vele az animációra. Kattintásra is lehet várni, csak el kell készíteni azt a valamit, amire várunk. Ez a `TaskCompletionSource`: egy ígéret, hogy *majd* lesz válasz. A lényege három sor:

```csharp
TaskCompletionSource<Move> choice = new();                          // az ígéret
_moveList.Add("Kardvágás", () => choice.SetResult(swordStroke));    // a gomb majd beváltja
Move move = await choice.Task;                                      // addig itt várunk
```

Az `async` metódus típusa azt mondja meg, mit kapsz, ha megvártad. A `Task<bool>` egy majdani igen vagy nem, a sima `Task` csak annyi, hogy kész. A három sor a helyén, a `Battle.cs` fájlban:

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

/// <summary>A csata képernyője: felváltva lépteti a két felet, és megmutatja, mi történt.</summary>
public partial class Battle : Control
{
    [Export] private double _pause = 0.6;

    private static readonly Color HitColor = new("ff6b5e");
    private static readonly Color EnemyDieColor = new("ffb3a6");

    private TextureRect _picture;
    private Label _titleLabel;
    private Label _logLabel;
    private HealthBar _enemyBar;
    private HealthBar _heroBar;
    private ChoiceList _moveList;
    private Die _die;

    private Combatant _hero;
    private Combatant _enemy;

    public override void _Ready()
    {
        _picture = GetNode<TextureRect>("%Picture");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _logLabel = GetNode<Label>("%LogLabel");
        _enemyBar = GetNode<HealthBar>("%EnemyBar");
        _heroBar = GetNode<HealthBar>("%HeroBar");
        _moveList = GetNode<ChoiceList>("%MoveList");
        _die = GetNode<Die>("%Die");
        Hide();
    }

    /// <summary>Lejátszik egy teljes harcot. Igazat ad, ha a hős győzött.</summary>
    public async Task<bool> Fight(Combatant hero, Combatant enemy, Texture2D picture)
    {
        _hero = hero;
        _enemy = enemy;
        _picture.Texture = picture;
        _titleLabel.Text = enemy.Name;
        _logLabel.Text = "Te kezdesz.";
        _enemyBar.SetUp(enemy);
        _heroBar.SetUp(hero);
        _die.Hide();
        Show();

        bool hasWon = await PlayRounds();

        _die.Hide();
        _logLabel.Text += hasWon ? "\n\nGyőztél!" : "\n\nElfogyott az életerőd.";
        await WaitForContinue();

        Hide();
        return hasWon;
    }

    private async Task<bool> PlayRounds()
    {
        while (true)
        {
            Move move = await ChooseMove();
            _logLabel.Text = "";
            await PlayMove(_hero, _enemy, move);

            if (_enemy.IsDown)
            {
                return true;
            }

            if (move.IsQuick)
            {
                continue;
            }

            await PlayEnemyTurn();

            if (_hero.IsDown)
            {
                return false;
            }
        }
    }

    /// <summary>Az ellenfél köre. A gyors mozdulata után ő is folytathatja.</summary>
    private async Task PlayEnemyTurn()
    {
        Move move;

        do
        {
            move = _enemy.PickMove();
            await PlayMove(_enemy, _hero, move);
        }
        while (move.IsQuick && !_hero.IsDown);
    }

    /// <summary>Kirakja a gombokat, és megvárja, amíg a játékos rákattint az egyikre.</summary>
    private async Task<Move> ChooseMove()
    {
        TaskCompletionSource<Move> choice = new();

        foreach (Move move in _hero.Sheet.Moves)
        {
            Button button = _moveList.Add(GetMoveText(move), () => choice.SetResult(move));
            button.Disabled = !_hero.CanUse(move);
        }

        Move chosenMove = await choice.Task;
        _moveList.Clear();
        return chosenMove;
    }

    private async Task WaitForContinue()
    {
        TaskCompletionSource click = new();
        _moveList.Add("Tovább.", click.SetResult);
        await click.Task;
        _moveList.Clear();
    }

    private string GetMoveText(Move move)
    {
        List<string> details = [];

        if (move.Damage is not null)
        {
            string count = move.Attacks > 1 ? $"{move.Attacks} × " : "";
            details.Add($"{_hero.GetHitChance(_enemy, move)}%");
            details.Add($"sebzés: {count}{move.Damage}");
        }

        if (move.Healing is not null)
        {
            details.Add($"életerő: {move.Healing}");
        }

        if (move.IsQuick)
        {
            details.Add("gyors");
        }

        if (move.Uses is not null)
        {
            details.Add($"még {_hero.GetUsesLeft(move)}");
        }

        return $"{move.Name} ({string.Join(", ", details)})";
    }

    private async Task PlayMove(Combatant attacker, Combatant target, Move move)
    {
        int healing = attacker.Use(move);
        WriteLine($"{attacker.Name}: {move.Name}");

        if (move.Damage is null)
        {
            WriteLine(healing > 0 ? $"+{healing} életerő." : "A következő támadás előnyben lesz.");
            ShowBars();
            await Wait();
            return;
        }

        for (int i = 0; i < move.Attacks && !target.IsDown; i++)
        {
            await PlayAttack(attacker, target, move);
        }
    }

    private async Task PlayAttack(Combatant attacker, Combatant target, Move move)
    {
        Attack attack = attacker.Attack(target, move);
        string text = "";

        if (attack.Roll > 0)
        {
            _die.SelfModulate = attacker == _enemy ? EnemyDieColor : Colors.White;
            await _die.ShowRoll(attack.Roll);
            int bonus = attack.Total - attack.Roll;
            text = $"{attack.Roll} + {bonus} = {attack.Total}, és {target.Sheet.Armor} kellett. ";
        }

        if (attack.IsHit)
        {
            text += $"{(attack.IsCritical ? "Telitalálat" : "Talált")}, {attack.Damage} sebzés.";
            Flash(target == _enemy ? _picture : _heroBar);
        }
        else
        {
            text += "Mellé.";
        }

        WriteLine(text);
        ShowBars();
        await Wait();
    }

    private void WriteLine(string text)
    {
        _logLabel.Text += _logLabel.Text == "" ? text : $"\n{text}";
    }

    private void ShowBars()
    {
        _enemyBar.ShowHitPoints(_enemy);
        _heroBar.ShowHitPoints(_hero);
    }

    private void Flash(Control control)
    {
        Tween tween = control.CreateTween();
        tween.TweenProperty(control, "modulate", HitColor, 0.08);
        tween.TweenProperty(control, "modulate", Colors.White, 0.35);
    }

    private async Task Wait()
    {
        await ToSignal(GetTree().CreateTimer(_pause), SceneTreeTimer.SignalName.Timeout);
    }
}
```

- **A `ChooseMove`** elkészíti az ígéretet, kirakja a gombokat, és az `await choice.Task` sornál megáll. A játék közben fut tovább. Amikor a játékos kattint, a gomb `SetResult(move)` hívása váltja be az ígéretet, és a metódus onnan folytatja, a kiválasztott mozdulattal a kezében.
- **A `PlayRounds`** emiatt pontosan úgy néz ki, mint az ábra. Aki olvassa, annak nem kell tudnia, hogy a `ChooseMove` fél perce áll.
- **A `PlayMove`** ugyanaz a hősnek és az ellenfélnek. Ezért volt jó, hogy a lapjuk is egyforma. A `PlayEnemyTurn` ciklusa most még fölösleges, mert egyik goblinnak sincs gyors mozdulata. Neked viszont lehet, hogy lesz.
- **A `GetMoveText`** csak azt írja ki, ami az adott mozdulatra igaz. A százalék az ellenfél páncéljától és az előnyödtől is függ, ezért minden körben újraszámoljuk.

> **Miért nem váltunk scene-t?** Mert a könyvnek a harc után ott kell folytatódnia, ahol abbamaradt. A csata végig ott van a könyv fölött, csak nem látszik. A `Show` és a `Hide` elég hozzá.

Kipróbálni a következő pont végén fogjuk.

## 10.7. Harc a történetben

A `Story.cs` fájlban a harc a próba testvére: annak is van célja, ha sikerül, és másik, ha nem.

```csharp
/// <summary>Egy harc, amelyen múlik, melyik oldal jön.</summary>
/// <param name="Enemy">Az ellenfél neve az enemies.json fájlban.</param>
/// <param name="FailTarget">Az oldal, ahová a vereség visz.</param>
public record Fight(string Enemy, string FailTarget);
```

A választás és az oldal rögtön megkapja mindazt, ami ebben a fejezetben még kelleni fog. A tapasztalatot, a zsákmányt és az `IsAside` adatot egyelőre senki sem nézi, de így a történet fájlját csak egyszer kell kicserélni.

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
/// <param name="Experience">Ennyi tapasztalat jár érte, ha sikerül.</param>
/// <param name="HasLoot">Ha sikerül, véletlen zsákmány is jár.</param>
public record Choice(
    string Text, string Target,
    string Needs, string Gives, string Takes,
    string Becomes, string Only, Check Check,
    Fight Fight, int Experience, bool HasLoot)
{
    /// <summary>A tárgy, amelynek a játékosnál kell lennie, vagy null.</summary>
    public string RequiredItem => Needs ?? Takes;
}

/// <summary>A könyv egy oldala. Ha nincs rajta választás, itt véget ér a történet.</summary>
/// <param name="IsAside">Nem a történet része (ilyen a stáblista), ezért nem kap könyvjelzőt.</param>
public record Page(string Title, string Image, string Text, Choice[] Choices, bool IsAside);
```

A `FindProblems` két új sora, a többi `AddIfUnknown` közé:

```csharp
AddIfUnknown(problems, entry.Key, choice.Fight?.FailTarget, Pages.Keys);
AddIfUnknown(problems, entry.Key, choice.Fight?.Enemy, Enemy.All.Keys);
```

Másold át a mintaprojektből a `story.json` fájlt. Így néz ki benne egy harc:

```json
  "spotted": {
    "title": "Sárga szemek",
    "image": "goblin",
    "text": "Két tüsszentés, három kérdés, és már fut is utánad az egyik. Nem fut messzire: a ködben egyedül félni szokott.",
    "choices": [
      { "text": "Szembefordulsz vele.", "target": "cage", "fight": { "enemy": "minion", "failTarget": "minion-won" }, "experience": 50 },
      { "text": "Vársz egy kicsit, és visszalopakodsz.", "target": "camp" }
    ]
  }
```

És így, amikor más út is van:

```json
  "guard": {
    "title": "Az őr",
    "image": "guard",
    "text": "A szekér alól előmászik, aki eddig ott aludt. Nagyobb, mint a többiek. A fején fazék, a kezében merőkanál.\n– Egy pillanat – mondja, és ásít. – Mindjárt nagyon mérges leszek.",
    "choices": [
      { "text": "Megvárod, és megküzdötök.", "target": "cart", "fight": { "enemy": "guard", "failTarget": "guard-won" }, "experience": 100, "hasLoot": true },
      { "text": "Azt mondod neki, hogy álmodik.", "target": "cart", "check": { "ability": "karizma", "difficulty": 13, "failTarget": "guard-awake" }, "experience": 100, "hasLoot": true }
    ]
  }
```

A hősnek lapja is van, egyelőre mindig az első szinté. A `Hero.cs`, a `Class` sora alá:

```csharp
public Sheet Sheet => Class.Levels[0];
```

### A Game

A `game.tscn` scene-ben húzd rá a `battle.tscn` fájlt a `Game` node-ra. Legyen az utolsó gyerek, hogy mindent eltakarjon, az **Anchor preset** pedig **Full Rect**. A `Game.cs` új sorai:

```csharp
private Battle _battle;
```

```csharp
_battle = GetNode<Battle>("Battle");
```

```csharp
Enemy.Load();
```

Az utolsó a `Story.Load();` elé kerüljön. Az `AddChoiceButton` metódusba, a próba esélye után:

```csharp
if (choice.Fight is not null)
{
    button.Text += " (harc)";
}
```

A `Choose` és az új `StartFight`:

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

    if (choice.Check is not null)
    {
        RollCheck(choice);
    }
    else if (choice.Fight is not null)
    {
        StartFight(choice);
    }
    else
    {
        ShowPage(choice.Target);
    }
}

private async void StartFight(Choice choice)
{
    Enemy enemy = Enemy.All[choice.Fight.Enemy];
    Texture2D picture = GD.Load<Texture2D>($"res://images/{enemy.Image}.svg");
    Combatant hero = new("Te", _hero.Sheet);

    _choiceList.Clear();

    bool hasWon = await _battle.Fight(hero, new Combatant(enemy.Name, enemy.Sheet), picture);
    ShowPage(hasWon ? choice.Target : choice.Fight.FailTarget);
}
```

Az egész harc egyetlen `await`. A `Game` nem tudja, hány kör volt, és ki mit csinált. Annyit kérdez, hogy győztél-e.

> **Gyorsabban a harchoz:** a `morning` oldal választásában írd át ideiglenesen a `target` értékét `guard`-ra. A mágustól így három kattintás az őr.

Fordíts, és futtasd.

![Az őr merőkanállal is veszélyes](img/guard-fight.png)

Ha kikapsz, ne vedd magadra. Az őr a második szintre készült, te pedig még az elsőn vagy. A `{loot}` a szekérnél szintén nem hiba, csak még nem ért ide.

## 10.8. Szintlépés

A hős gyűjti a tapasztalatot, a szintje pedig ebből következik. Nem kell külön eltárolni: ha két szám ugyanazt mondja, előbb-utóbb ellentmondanak egymásnak. A `Hero.cs`:

```csharp
using System.Linq;
using Godot;

/// <summary>A hős: a kasztja és a tapasztalata, és amit ezekből ki lehet számolni.</summary>
public class Hero(string className)
{
    /// <summary>Ennyi tapasztalat kell az első, a második és a harmadik szinthez.</summary>
    private static readonly int[] LevelThresholds = [0, 100, 200];

    public string ClassName { get; } = className;

    public HeroClass Class { get; } = HeroClass.All[className];

    public int Experience { get; set; }

    public int Level => LevelThresholds.Count(threshold => Experience >= threshold);

    /// <summary>A mostani szint karakterlapja.</summary>
    public Sheet Sheet => Class.Levels[Level - 1];

    /// <summary>A képesség módosítója: 10-nél nulla, onnan kettőnként eggyel több vagy kevesebb.</summary>
    public int GetModifier(string ability)
    {
        return Mathf.FloorToInt((Class.Abilities[ability] - 10) / 2f);
    }
}
```

A `Count` megszámolja, hány határt értél már el. A 120 tapasztalat nagyobb a nullánál és a száznál is, tehát a szint kettő.

A `Game.cs` fájlban a hős adatai két sorba kerülnek. A `ShowPage` `_heroLabel` sorából kivehető a vizsgálat, mert átköltözött a metódusba:

```csharp
_heroLabel.Text = GetHeroText();
```

```csharp
private string GetHeroText()
{
    if (_hero is null)
    {
        return "";
    }

    Sheet sheet = _hero.Sheet;
    string title = $"{_hero.Class.Name}, {_hero.Level}. szint";
    IEnumerable<string> abilities = _hero.Class.Abilities.Keys
        .Select(ability => $"{ability} {_hero.GetModifier(ability):+0;-0;0}");

    return $"""
        {title}. Életerő: {sheet.HitPoints}, páncél: {sheet.Armor}, tapasztalat: {_hero.Experience}
        {string.Join(", ", abilities)}
        """;
}
```

Három helyen is lapoz a program, ha valami sikerült: próba nélkül, próba után és harc után. A tapasztalatnak mindháromnál járnia kell, tehát legyen erre egyetlen metódus:

```csharp
/// <summary>Sikerült: jár érte a tapasztalat, és jöhet a következő oldal.</summary>
private void Succeed(Choice choice)
{
    if (choice.Experience == 0)
    {
        ShowPage(choice.Target);
        return;
    }

    int oldLevel = _hero.Level;
    Sheet oldSheet = _hero.Sheet;
    _hero.Experience += choice.Experience;

    if (_hero.Level > oldLevel)
    {
        ShowLevelUp(oldSheet, choice.Target);
    }
    else
    {
        ShowPage(choice.Target);
    }
}

private void ShowLevelUp(Sheet oldSheet, string nextPage)
{
    Sheet newSheet = _hero.Sheet;
    IEnumerable<string> betterMoves = newSheet.Moves.Except(oldSheet.Moves).Select(move => move.Name);

    _titleLabel.Text = $"{_hero.Level}. szint!";
    _heroLabel.Text = GetHeroText();
    _die.Hide();
    WriteText($"""
        Valami megváltozott. Nem látszik, de te tudod.

        Életerő: {oldSheet.HitPoints} helyett {newSheet.HitPoints}
        Új vagy erősebb: {string.Join(", ", betterMoves)}
        """);

    _choiceList.Clear();
    _choiceList.Add("Tovább.", () => ShowPage(nextPage));
}
```

Innen hívjuk. A `Choose` végén a `ShowPage(choice.Target);` helyett `Succeed(choice);` áll, a másik két metódus pedig:

```csharp
private async void StartFight(Choice choice)
{
    Enemy enemy = Enemy.All[choice.Fight.Enemy];
    Texture2D picture = GD.Load<Texture2D>($"res://images/{enemy.Image}.svg");
    Combatant hero = new("Te", _hero.Sheet);

    _choiceList.Clear();

    if (await _battle.Fight(hero, new Combatant(enemy.Name, enemy.Sheet), picture))
    {
        Succeed(choice);
    }
    else
    {
        ShowPage(choice.Fight.FailTarget);
    }
}

private async void RollCheck(Choice choice)
{
    Check check = choice.Check;
    int roll = Dice.Roll(20);
    int modifier = _hero.GetModifier(check.Ability);
    int total = roll + modifier;
    bool hasSucceeded = total >= check.Difficulty;

    _choiceList.Clear();
    await _die.ShowRoll(roll);

    WriteText($"""
        {choice.Text}

        A kocka: {roll}
        Módosító ({check.Ability}): {modifier:+0;-0;0}
        Összesen {total}, és {check.Difficulty} kellett.

        {(hasSucceeded ? "Sikerült!" : "Nem sikerült.")}
        """);

    _choiceList.Add("Tovább.", () =>
    {
        if (hasSucceeded)
        {
            Succeed(choice);
        }
        else
        {
            ShowPage(check.FailTarget);
        }
    });
}
```

![Második szint](img/level-up.png)

**Honnan tudja a játék, mi az új?** Senki sem írta le neki. Az `Except` az új lap mozdulataiból kiveszi azokat, amelyek a régin is rajta voltak. Két `record` akkor egyenlő, ha minden adatuk az, ezért a Kardvágás kiesik, a `Roham` viszont új. A `Kifújod magad` is megjelenik, mert a gyógyítása `1d10+1`-ről `1d10+2`-re nőtt. Egy közönséges osztálynál ez nem működne: ott két külön példány sosem egyenlő, hiába van bennük ugyanaz.

A `morning` oldal `target` értékét írd vissza `gully`-ra, és játszd végig a tábort is. Mire az őrig érsz, második szintű leszel, és a harc is más lesz.

## 10.9. Zsákmány

Véletlen tárgyakkal könnyű elrontani egy játékot. A varázsló talál egy kétkezes kardot, a harcos egy varázspálcát, és mindketten csalódottak. Kíméletesebb szabályunk lesz: **mindenki a saját kasztjának való tárgyat kap, és egy tárgy egy dologban segít.**

`items.json`:

```json
{
  "repedt üveggömb": { "className": "wizard", "bonuses": { "támadás": 1 } },
  "csillagos süveg": { "className": "wizard", "bonuses": { "páncél": 1 } },
  "teli jegyzetfüzet": { "className": "wizard", "bonuses": { "intelligencia": 4 } },

  "ezüstözött tőr": { "className": "rogue", "bonuses": { "támadás": 1 } },
  "puha talpú csizma": { "className": "rogue", "bonuses": { "páncél": 1 } },
  "tolvajszerszám": { "className": "rogue", "bonuses": { "ügyesség": 4 } },

  "fenőkő": { "className": "fighter", "bonuses": { "támadás": 1 } },
  "bélelt sisak": { "className": "fighter", "bonuses": { "páncél": 1 } },
  "nagymama sálja": { "className": "fighter", "bonuses": { "életerő": 5 } },

  "harangkötél": { "className": "cleric", "bonuses": { "támadás": 1 } },
  "hímzett palást": { "className": "cleric", "bonuses": { "páncél": 1 } },
  "sosem hűlő tea": { "className": "cleric", "bonuses": { "életerő": 5 } }
}
```

A bónusz neve vagy a `támadás`, a `páncél` és az `életerő` egyike, vagy valamelyik képesség. A tolvajszerszám `ügyesség +4`, és ettől lesz jó a zárakhoz, külön szabály nélkül. `Item.cs`:

```csharp
using System.Collections.Generic;
using System.Linq;

/// <summary>Zsákmány: melyik kaszté, és miben segít. A lámpás nem ilyen, az csak a történethez kell.</summary>
public record Item(string ClassName, Dictionary<string, int> Bonuses)
{
    public static Dictionary<string, Item> All { get; private set; } = [];

    /// <summary>Amit egy tárgy növelhet: a harc három száma, vagy egy képesség.</summary>
    public static string[] BonusNames => ["támadás", "páncél", "életerő", .. HeroClass.All.Values.First().Abilities.Keys];

    /// <summary>Beolvassa a zsákmányt az items.json fájlból.</summary>
    public static void Load()
    {
        All = JsonFile.Load<Dictionary<string, Item>>("res://items.json");
    }

    /// <summary>A tárgy neve, és ha segít valamiben, az is, hogy miben.</summary>
    public static string Describe(string name)
    {
        return All.TryGetValue(name, out Item item)
            ? $"{name} ({string.Join(", ", item.Bonuses.Select(bonus => $"{bonus.Key} {bonus.Value:+0;-0}"))})"
            : name;
    }
}
```

A hős megkapja a tárgyak listáját is:

```csharp
using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>A hős: a kasztja, a tárgyai és a tapasztalata, és amit ezekből ki lehet számolni.</summary>
public class Hero(string className, List<string> items)
{
    /// <summary>Ennyi tapasztalat kell az első, a második és a harmadik szinthez.</summary>
    private static readonly int[] LevelThresholds = [0, 100, 200];

    public string ClassName { get; } = className;

    public HeroClass Class { get; } = HeroClass.All[className];

    public int Experience { get; set; }

    public int Level => LevelThresholds.Count(threshold => Experience >= threshold);

    /// <summary>A mostani szint karakterlapja, a tárgyakkal együtt.</summary>
    public Sheet Sheet
    {
        get
        {
            Sheet sheet = Class.Levels[Level - 1];

            return sheet with
            {
                HitPoints = sheet.HitPoints + GetBonus("életerő"),
                Armor = sheet.Armor + GetBonus("páncél"),
                WeaponBonus = GetBonus("támadás")
            };
        }
    }

    /// <summary>A képesség módosítója: 10-nél nulla, onnan kettőnként eggyel több vagy kevesebb, plusz a tárgyak.</summary>
    public int GetModifier(string ability)
    {
        return Mathf.FloorToInt((Class.Abilities[ability] - 10) / 2f) + GetBonus(ability);
    }

    private int GetBonus(string name)
    {
        return items
            .Where(Item.All.ContainsKey)
            .Sum(item => Item.All[item].Bonuses.GetValueOrDefault(name));
    }
}
```

- **A `with`** másolatot készít a lapról, néhány más számmal. Az eredeti lap érintetlen marad, és ez fontos: az az *összes* harmadik szintű harcosé.
- **A lista közös** a `Game` és a `Hero` között. Ha a játékos felvesz valamit, a hős magától tudja, nem kell szólni neki.
- **A `GetBonus`** kihagyja, ami nincs az `items.json` fájlban. A lámpás fontos, de verekedni nem segít.

A `Game.cs` `_Ready` metódusába, a `Story.Load();` elé:

```csharp
Item.Load();
```

A `GetBonus` egy elgépelt `pánclé` nevet szó nélkül kihagyna, és a sisak nem érne semmit. A `Story.cs` `FindProblems` metódusa viszont szólhat érte, ha a `return` elé odakerül ez:

```csharp
foreach (KeyValuePair<string, Item> entry in Item.All)
{
    AddIfUnknown(problems, entry.Key, entry.Value.ClassName, HeroClass.All.Keys);

    foreach (string bonus in entry.Value.Bonuses.Keys)
    {
        AddIfUnknown(problems, entry.Key, bonus, Item.BonusNames);
    }
}
```

A `Choose` metódusban a hős is a listával készül:

```csharp
_hero = new Hero(choice.Becomes, _items);
```

A `ShowPage` két sora megváltozik, és két új metódust hív:

```csharp
_itemsLabel.Text = GetItemsText();
```

```csharp
WriteText(GetText(page));
```

```csharp
/// <summary>Az oldal szövege. A {loot} helyére az utoljára talált tárgy kerül.</summary>
private string GetText(Page page)
{
    return _items.Count == 0 ? page.Text : page.Text.Replace("{loot}", Item.Describe(_items[^1]));
}

private string GetItemsText()
{
    return _items.Count == 0 ? "" : $"Nálad van: {string.Join(", ", _items.Select(Item.Describe))}";
}
```

A `{loot}` a `story.json` szövegében egy üres hely, amelyet a `Replace` tölt ki. A történet így megnevezheti a tárgyat, pedig íráskor még senki sem tudta, mi lesz az.

Végül a sorsolás, és a `Succeed` eleje. A régi lapot még a tárgy *előtt* kell elkérni, hogy a szintlépés oldalán a teli életerő mellett a nagymama sálja is beleszámítson a különbségbe:

```csharp
/// <summary>Véletlen tárgy a saját kasztja tárgyaiból, olyan, amilyen még nincs nála.</summary>
private void FindLoot()
{
    string[] candidates = [.. Item.All.Keys
        .Where(name => Item.All[name].ClassName == _hero.ClassName && !_items.Contains(name))];

    _items.Add(candidates[Dice.Roll(candidates.Length) - 1]);
}

/// <summary>Sikerült: jár érte a zsákmány és a tapasztalat, és jöhet a következő oldal.</summary>
private void Succeed(Choice choice)
{
    Sheet oldSheet = _hero?.Sheet;

    if (choice.HasLoot)
    {
        FindLoot();
    }

    if (choice.Experience == 0)
    {
        ShowPage(choice.Target);
        return;
    }

    int oldLevel = _hero.Level;
    _hero.Experience += choice.Experience;

    if (_hero.Level > oldLevel)
    {
        ShowLevelUp(oldSheet, choice.Target);
    }
    else
    {
        ShowPage(choice.Target);
    }
}
```

A `ShowLevelUp` metódusba is kerüljön be, a cím alá, az `_itemsLabel.Text = GetItemsText();` sor, mert az őrtől a szint és a tárgy egyszerre jön.

A `game.tscn` scene-ben hosszabb lett a szöveg, csináljunk neki helyet: a `TextColumn` **Separation** értéke `12`, az `ItemsLabel` **Autowrap Mode** beállítása **Word (Smart)**, a **Custom Minimum Size** `x` értéke `300`, a **Font Size** `18`.

![A tolvajszerszámmal hetven százalék az esély](img/cart.png)

A ládánál a zsivány szerszám nélkül ötven százalékkal boldogulna. A többi kaszt is a maga módján nyitja, és mindenkinek egyetlen próbálkozása van. A ládán egyébként ott áll, kié.

## 10.10. Könyvjelző

A történet már nem fér bele egy szünetbe. Aki közben elmegy vacsorázni, ne a fogadónál kezdje újra.

Előbb állítsd vissza a `Game` **First Page** értékét `pass`-ra. A könyvjelzőt a kezdőoldal kínálja fel, tehát onnan kell indulni.

Mit kell elmenteni? Négy dolgot: hol tartasz, ki vagy, mennyi a tapasztalatod, és mi van nálad. Az életerőd, a szinted és a mozdulataid ezekből kiszámolhatók, tehát nem kellenek. `SaveData.cs`:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>A könyvjelző: hol tart a játékos, ki ő, és mi van nála.</summary>
public record SaveData(string Page, string ClassName, int Experience, List<string> Items)
{
    private const string FilePath = "user://save.json";

    /// <summary>Hiánytalan, és minden neve létezik még.</summary>
    private bool IsValid => Items is not null
        && Page is not null && Story.Pages.ContainsKey(Page)
        && (ClassName is null || HeroClass.All.ContainsKey(ClassName));

    /// <summary>Beolvassa a könyvjelzőt. Null lesz, ha nincs, vagy ha nem használható.</summary>
    public static SaveData Load()
    {
        if (!FileAccess.FileExists(FilePath))
        {
            return null;
        }

        try
        {
            SaveData save = JsonFile.Load<SaveData>(FilePath);
            return save is { IsValid: true } ? save : null;
        }
        catch (JsonException exception)
        {
            GD.PushWarning($"Sérült a mentés. {exception.Message}");
            return null;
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

        file.StoreString(JsonSerializer.Serialize(this, JsonSerializerOptions.Web));
    }
}
```

A Snake mentése ugyanígy készült. Új benne az `IsValid`, amely a *régi* mentésre is gondol. Ha holnap átnevezel egy oldalt, a tegnapi könyvjelző a semmibe mutatna, ezért ilyenkor inkább nincs könyvjelző.

A hős most már tapasztalattal is születhet:

```csharp
public class Hero(string className, List<string> items, int experience = 0)
```

```csharp
public int Experience { get; set; } = experience;
```

A `Game.cs`:

```csharp
/// <summary>Kinyitja a könyvet ott, ahol a könyvjelző van.</summary>
private void Continue(SaveData save)
{
    _items.Clear();
    _items.AddRange(save.Items);
    _hero = save.ClassName is null ? null : new Hero(save.ClassName, _items, save.Experience);
    ShowPage(save.Page);
}

private void ShowPage(string pageName)
{
    Page page = Story.Pages[pageName];

    _illustration.Texture = GD.Load<Texture2D>($"res://images/{page.Image}.svg");
    _titleLabel.Text = page.Title;
    _itemsLabel.Text = GetItemsText();
    _heroLabel.Text = GetHeroText();
    _die.Hide();
    WriteText(GetText(page));
    _choiceList.Clear();

    if (pageName == Story.FirstPage && SaveData.Load() is SaveData save)
    {
        _choiceList.Add("Folytatod, ahol abbahagytad.", () => Continue(save));
    }

    foreach (Choice choice in page.Choices)
    {
        AddChoiceButton(choice);
    }

    if (page.Choices.Length == 0)
    {
        _choiceList.Add("Újrakezded.", StartStory);
    }
    else if (pageName != Story.FirstPage && !page.IsAside)
    {
        new SaveData(pageName, _hero?.ClassName, _hero?.Experience ?? 0, _items).Save();
    }
}
```

- **Mentés gomb nincs.** Minden lapozás ment. Aki kilép, annak nem jut eszébe előtte menteni, és egy lapozgatós könyvben ez pont elég sűrű.
- **Az `is SaveData save`** egyszerre két dolog: megnézi, hogy van-e mentés, és ha van, nevet is ad neki.
- **Ami nem kap könyvjelzőt:** a kezdőoldal, a befejezések és a stáblista. Ha valaki a történet közepén megnézi, kik készítették a könyvet, ne veszítse el a helyét. Erre való az `IsAside`.

![Van könyvjelző](img/continue.png)

> **Csalni ér, ha fejlesztő vagy.** A **Project > Open User Data Folder** megnyitja a mappát, ahová a játék ment. A `save.json` sima szöveg: írd át benne a `page` értékét `boss`-ra, az `experience`-t `200`-ra, és a főnöknél folytathatod. Olyan mentés kell hozzá, amelyben már van `className`, vagyis lapozz el előtte legalább a toronyig. Mostantól így próbálhatod ki leggyorsabban bármelyik oldalt.

## 10.11. Négy hang

A könyv eddig néma volt, és nem is kell neki zene. A kocka viszont zörögjön.

| Scene | Node | Hang | Volume dB | Mikor szól? |
|---|---|---|---|---|
| `die.tscn` | `RollSound` | `roll.wav` | `-6` | ha elindul a kocka |
| `battle.tscn` | `HitSound` | `hit.wav` | `-4` | találatnál |
| `battle.tscn` | `MissSound` | `miss.wav` | `-4` | ha mellément |
| `game.tscn` | `LevelUpSound` | `level-up.wav` | `-6` | szintlépéskor |

Mindegyik `AudioStreamPlayer`, a scene gyökere alatt. A mezőket és a `GetNode` sorokat már ismered. A lejátszás helye: `_rollSound.Play();` a `ShowRoll` metódusban, a `Scale` sora után, `_hitSound.Play();` és `_missSound.Play();` a `PlayAttack` két ágának végén, `_levelUpSound.Play();` a `ShowLevelUp` metódusban, a cím elé.

A `Die` a könyvben és a csatában is ugyanaz a scene. A hangja ezért egyszerre mindkét helyen megszólal, elég volt egyszer beletenni.

Kezdd elölről, a fogadónál. Most már van vége is. Majdnem.

## Próbáld ki

1. Állítsd a `Battle` **Pause** értékét `0.1`-re, aztán `1.5`-re. Melyiknél érzed, hogy te harcolsz, és melyiknél, hogy csak nézed?
2. Adj a főnöknek egy második mozdulatot: `üvöltés`, amely nem sebez, de előnyt ad neki, harconként egyszer. A `Balance` szerint *könnyebb* lett tőle a főnök. Miért? Melyik adattól lesz mégis nehezebb?
3. A `Balance` most tárgyak nélkül mér. Adj minden hősnek `+1` támadást (`heroClass.Levels[level] with { WeaponBonus = 1 }`), és nézd meg, mennyit ér egyetlen fenőkő!
4. Írj tesztet arra, hogy a húszas akkor is talál, ha az ellenfél páncélja száz! Mi akadályoz meg benne, és hogyan lehetne a kockát kívülről megadni?
5. Találj ki egy negyedik tárgyat minden kasztnak. Kód nem kell hozzá. Miért nem?
6. Írj a történetbe egy negyedik ellenfelet, akit nem lehet legyőzni, de nem is kell.

## Ellenőrizd

- ☐ A gombon lévő százalék megváltozik, ha előnyben vagy.
- ☐ A teli készletű mozdulat elfogy, és a következő harcban újra megvan.
- ☐ Teljes életerővel nem lehet gyógyulni.
- ☐ A gyors mozdulat után még te jössz.
- ☐ Vereség után is mindig van tovább.
- ☐ Tapasztalat akkor is jár, ha kidumáltad magad.
- ☐ Kétszer ugyanazt a tárgyat nem kapod meg.
- ☐ Kilépés és újraindítás után ugyanott, ugyanazzal a hőssel folytathatod.
- ☐ A stáblista megnyitása nem írja felül a könyvjelzőt.
- ☐ El tudod mondani, miért futhatott le tízezer harc képernyő nélkül.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `JsonException: The JSON property 'moves' could not be mapped…` | A `Sheet` vagy a `Move` egyik adatának más a neve, mint a fájlban. | A C#-ban `Moves`, a JSON-ban `moves`. |
| `KeyNotFoundException: The given key 'guard' was not present…` | Az ellenfeleket nem olvastuk be. | `Enemy.Load();` a `_Ready` metódusban, a `Story.Load();` elé. |
| A csata végig látszik, a könyv sosem. | Kimaradt a `Hide();` a `Battle` `_Ready` metódusából. | Ott a helye, a legvégén. |
| A gombra kattintva a harc nem megy tovább. | Hiányzik a `SetResult`. | `_moveList.Add(…, () => choice.SetResult(move));` |
| `InvalidOperationException: An attempt was made to transition a task to a final state…` | A gombok egy kattintás után is ott maradtak, és újra beváltották az ígéretet. | Az `await choice.Task` után `_moveList.Clear();` |
| A gombok már akkor megjelennek, amikor az ellenfél még dob. | Kimaradt az `await` a `PlayMove` vagy a `PlayEnemyTurn` elől. | `await PlayMove(…)`, a fordító `CS4014` figyelmeztetése is ezt mondja. |
| A csata betűje más, mint a könyvé. | A `battle.tscn` gyökerén ott maradt egy téma, vagy nem a `Game` alatt van. | A `Battle` **Theme** mezője legyen üres. |
| `{loot}` látszik a szövegben. | A `ShowPage` még a `page.Text`-et írja ki. | `WriteText(GetText(page));` |
| Nincs **Folytatod** gomb. | A **First Page** még `delivered`, vagy még nem lapoztál, vagy a mentett oldal neve megváltozott. | A **First Page** legyen `pass`, lépj tovább egyet, és indítsd újra. |
| A történet a régi, nincs benne harc. | A `story.json` az 5. fejezeté. | Másold át a mintaprojektből. |

## Ha tovább építenéd

- **Kezdeményezés:** dobjon mindkét fél, és a nagyobb kezdjen. Mérd meg, mennyit számít!
- **Több ellenfél egyszerre:** a `Fight` listát kap, és célpontot is választani kell.
- **Bájital:** tárgy, amely harcban mozdulat, és elfogy.
- **Hátrány:** az előny ellentéte. Ködben mindenkinek.
- **Három könyvjelző:** `save-1.json`, `save-2.json`, `save-3.json`, és a kezdőoldalon választhatsz.
- **A tábor a te szabályaid szerint:** negyedik szint, saját mozdulatokkal. Elég a `classes.json` és egy szám a `LevelThresholds` végén.

## Merre tovább?

- [Saving games](https://docs.godotengine.org/en/4.8/tutorials/io/saving_games.html): a Godot saját leírása a mentésről
- [ProgressBar](https://docs.godotengine.org/en/4.8/classes/class_progressbar.html): az életerőcsík összes beállítása
- [C# basics](https://docs.godotengine.org/en/4.8/tutorials/scripting/c_sharp/c_sharp_basics.html): a C# sajátosságai a Godotban
- [SRD 5.2.1](https://www.dndbeyond.com/srd): a szabálykönyv, amelyből a harc származik
- Ezzel a II. rész véget ért. A következő fejezet: **11. Match-3**. A lepecsételt levél a 14. fejezetig a zsebedben marad. Ne nyisd ki!
