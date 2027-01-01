# 0. Bevezető: az első Godot-projekt

A Godot ingyenes, nyílt forráskódú játékmotor. Kicsi, gyorsan indul, telepíteni sem kell, és 2D-ben különösen kényelmes. Ez a jegyzet C#-ban tanítja, több kis játékon keresztül: mindegyik más műfaj, más hangulat, és mindegyikben van néhány új fogalom.

Ebben a fejezetben még nem játék készül, hanem egy forgó, a nyilakkal irányítható robot. Közben megismered a szerkesztőt és azt a négy fogalmat, amelyre minden Godot-játék épül: *node*, *scene*, *script* és *signal*. A signal igazi szerepet majd az 1. fejezetben kap.

![A fejezet végeredménye: a robot forog, és a nyilakkal irányítható](img/running.png)

> **Mire van szükséged?** Alapszintű C#-ra: változó, metódus, osztály, öröklés. Játékfejlesztői előismeret nem kell. Ha már dolgoztál Unityvel, a fejezet végén találsz egy megfeleltetési táblázatot.

**C#-elemek, amelyek előkerülnek** (ha valamelyik nem ismerős, itt utánanézhetsz):

- [`override`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/override): az ősosztály metódusának felülírása
- [`partial` osztály](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/partial-type): egy osztály több fájlban
- [típuskonverzió](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/casting-and-type-conversions): a `(float)delta` alak
- [attribútum](https://learn.microsoft.com/dotnet/csharp/advanced-topics/reflection-and-attributes/): a szögletes zárójeles `[Export]`

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **node** (csomópont) | A játék legkisebb építőköve. Minden node egy dolgot tud: képet mutat, hangot játszik le, szöveget ír ki, ütközést figyel. |
| **scene** (jelenet) | Node-okból épített fa, fájlba mentve (`.tscn`). Lehet egy egész pálya, de lehet egyetlen szereplő is. |
| **script** (szkript) | Egy node-hoz csatolt C#-osztály. Ez mondja meg, hogyan viselkedjen a node. |
| **signal** (jelzés) | Üzenet, amelyet egy node küld, ha történt vele valami, például megnyomták a gombot. |
| **Inspector** | A szerkesztő ablaka, amelyben a kijelölt node tulajdonságait állítod. |
| **`delta`** | Az előző képkocka óta eltelt idő, másodpercben. |

## 0.1. Telepítés

Két dolog kell: a .NET SDK és a Godot **.NET-es** kiadása.

1. **.NET SDK.** A Godot 4.8-hoz legalább a .NET 10 kell, 64 bites változatban. Ha Visual Studio 2026-ot használsz a **.NET desktop development** csomaggal, akkor az SDK már a gépeden van. Ha nem, töltsd le a [.NET letöltőoldaláról](https://dotnet.microsoft.com/download).
2. **Godot.** A [godotengine.org/download](https://godotengine.org/download/windows/) oldalon a **.NET** jelölésű változatot töltsd le. A sima változat nem ismeri a C#-ot.
3. Csomagold ki a zip teljes tartalmát egy állandó helyre, például a `C:\Tools\Godot` mappába. Telepítő nincs, az `.exe` rögtön indítható.

> **Tipikus hiba:** csak az `.exe` fájlt húzod ki a zipből. A mellette lévő `GodotSharp` mappára is szükség van, abban vannak a C#-hoz szükséges fájlok.

Ellenőrzésképpen nyiss egy parancssort, és írd be:

```text
dotnet --list-sdks
```

Ha a listában van 10-es vagy újabb verzió, kész vagy.

### A felület nyelve legyen angol

A Godot a Windows nyelvén indul, tehát magyar gépen magyarul. A magyar fordítás viszont nem teljes, ezért kevert felületet kapsz: egyes feliratok magyarok, mások angolok. Ez a jegyzet, a hivatalos dokumentáció és a legtöbb videó is az angol feliratokat használja, ezért érdemes átállítani.

A Godot indulásakor a **Project Manager** ablakot látod. A jobb felső sarokban kattints a **Beállítások** gombra, és a **Nyelv** sorban válaszd az **[en] English** lehetőséget. Azonnal átvált.

![A Beállítások gomb és a Nyelv sor a Project Manager ablakban](img/language.png)

## 0.2. Új projekt

1. A Project Manager ablakban kattints a **Create** gombra.
2. **Project Name:** `FirstSteps`. A névben ne legyen szóköz és ékezet, mert a C#-projekt is ezt a nevet kapja.
3. **Project Path:** válassz egy mappát a projektjeidnek. A **Create Folder** kapcsoló maradjon bekapcsolva: a Godot létrehoz benne egy `first-steps` nevű almappát.
4. **Renderer:** **Compatibility**.
5. **Version Control Metadata:** maradjon **Git**. Ettől még nem lesz Git-repó a projekt, csak a hozzá való két beállításfájl készül el. A 0.8. pontban folytatjuk.
6. **Create**.

![Az új projekt ablaka. Nálad az útvonal windowsos lesz.](img/create-project.png)

> **Háttér: melyik renderert válaszd?** A renderer rajzolja a képet. A *Forward+* a látványos 3D-hez való, a *Compatibility* pedig a legrégebbi és leggyengébb gépeken is elindul. A mi 2D-s játékainkhoz ez bőven elég. Később is átállítható.

## 0.3. Körbenézünk a szerkesztőben

Az új projekt 3D-nézettel nyílik meg. Kattints felül a **2D** feliratra.

![A szerkesztő részei. A képen már a fejezet végi állapot látszik.](img/editor-overview.png)

| | Rész | Mire való? |
|---|---|---|
| 1 | menü | Projekt- és szerkesztőbeállítások. |
| 2 | munkaterek | Váltás a **2D**, a **3D**, a **Script** és a **Game** nézet között. |
| 3 | futtatás | A kalapács lefordítja a C#-kódot, a ▶ elindítja a játékot (**F5**), a ■ leállítja (**F8**). A kalapács csak az első C#-script után jelenik meg. |
| 4 | **Scene** | A megnyitott scene node-jai, fában. |
| 5 | nézet | Itt látod és rendezed a node-okat. |
| 6 | **Inspector** | A kijelölt node tulajdonságai. |
| 7 | **FileSystem** | A projekt fájljai. A gyökér neve `res://`. |
| 8 | alsó panel | **Output**: a játék üzenetei. **Debugger**: a hibák. |

> **Jó tudni:** az Inspector tetején lévő **Filter Properties** mező a leggyorsabb út bármelyik tulajdonsághoz. Írd be a nevének egy részét, például hogy `position`, és csak az marad a listában.

### Hol írjuk a kódot?

A Godotnak van saját kódszerkesztője. Azonnal nyílik, ezért apró javításhoz kényelmes. C#-hoz viszont nincs benne kódkiegészítés, és a hibákat sem húzza alá, így hosszabb kódhoz jobb a Visual Studio. Úgy állítjuk be, hogy mindkettő kéznél legyen:

- **dupla kattintás** a scripten: a Godot szerkesztője,
- **jobb gomb > Open in External Program** (**Ctrl+Alt+E**): a Visual Studio, benne a teljes projekttel.

Az első magától így működik. A másodikhoz egyszer kell beállítani valamit:

1. Másold a fejezet mappájából az [`open-in-visual-studio.cmd`](open-in-visual-studio.cmd) fájlt oda, ahol a Godot `.exe` fájlja van.
2. Nyisd meg az **Editor > Editor Settings…** ablakot, és írd a keresőbe: `exec path`.
3. A **Text Editor > External** oldalon az **Exec Path** mezőbe tallózd be ezt a fájlt.

![Az Exec Path beállítás](img/external-editor.png)

Ez a szerkesztő beállítása, nem a projekté, ezért elég egyszer elvégezni.

> **Mit csinál a `.cmd` fájl?** Megkeresi a scripthez tartozó `.sln` fájlt, és átadja a Godottal együtt érkező segédprogramnak. Az megnézi, fut-e már a Visual Studio ezzel a projekttel. Ha igen, abban nyitja meg a scriptet, ha nem, elindítja. A 2026-os változatot keresi, utána a 2022-est.

> **Ha mindig a Visual Studióban dolgoznál:** a **Dotnet > Editor > External Editor** beállításnál válaszd a **Visual Studio** értéket. Ilyenkor már a dupla kattintás is azt nyitja meg. Itt állítható be a Visual Studio Code és a JetBrains Rider is.

## 0.4. Az első scene

A Godotban minden node-okból áll, és a node-ok fába rendeződnek. A fa tetején egyetlen *gyökér* van, a többi az ő gyereke. Ha a szülő elmozdul, a gyerekei vele mennek.

1. A **Scene** ablakban a **Create Root Node** alatt kattints a **2D Scene** gombra. Létrejön egy `Node2D` nevű gyökér.
2. Nyomj **F2**-t, és nevezd át: `Main`.
3. Nyomj **Ctrl+A**-t. A megjelenő ablakban írd be: `Sprite2D`, majd kattints a **Create** gombra. A `Sprite2D` olyan node, amely egy képet mutat.
4. Nevezd át (**F2**) erre: `Robot`.

![A Create New Node ablak](img/create-node.png)

A robotnak még nincs képe:

5. A `Robot` legyen kijelölve. Az Inspectorban a **Texture** sorban kattints a villámos mappaikonra, és válaszd az `icon.svg` fájlt. Ez a Godot kabalája, minden új projektben benne van.
6. Nyisd le a **Transform** részt, és a **Position** legyen `x: 576`, `y: 324`. Ez az ablak közepe, mert az alapméret 1152 × 648 képpont.
7. Mentsd el a scene-t: **Ctrl+S**, a neve maradjon `main.tscn`.

> **Jó tudni:** a képernyőn az origó a **bal felső** sarok, és az `y` tengely **lefelé** nő. Matekórán fordítva szoktuk, ezért eleinte ez a legtöbb előjelhiba oka.

## 0.5. Az első script

1. Jelöld ki a `Robot` node-ot, és a **Scene** ablak tetején kattints a zöld pluszos papírtekercsre (*Attach a new or existing script to the selected node*).
2. A **Language** legyen **C#**. Alapból GDScript, ez a Godot saját nyelve.
3. A **Path** magától `res://Robot.cs` lesz. Hagyd így, és kattints a **Create** gombra.

![Balra az alapállapot, jobbra a helyes beállítás](img/attach-script.png)

A script a Godot szerkesztőjében nyílik meg. Cseréld le a tartalmát erre:

```csharp
using Godot;

public partial class Robot : Sprite2D
{
    public override void _Ready()
    {
        GD.Print("A robot elindult.");
    }
}
```

Három dolgot érdemes megfigyelni:

- A `Robot` osztály a `Sprite2D` leszármazottja. A script nem *mellette* van a node-nak, hanem ő maga a node: a képe, a helye, a forgása mind a saját tulajdonsága.
- Az osztály neve **egyezzen meg a fájl nevével**, kis- és nagybetűre pontosan.
- A `partial` kötelező. A Godot a háttérben hozzáír az osztályodhoz egy másik fájlt, ezen keresztül látja a kódodat.

A `_Ready` metódust a Godot hívja meg egyszer, amikor a node és az összes gyereke bekerült a játékba. A `GD.Print` az **Output** panelre ír.

Mentsd el a fájlt (**Ctrl+S**), és nyomj **F5**-öt. A Godot indítás előtt magától lefordítja a kódot. Az első indításkor a Godot megkérdezi, melyik legyen a fő scene. Válaszd a **Select Current** gombot.

![A fő scene kiválasztása](img/main-scene.png)

Elindul a játék, középen a robottal, az Outputban pedig ott a sor: `A robot elindult.` A játékot az **F8** állítja le.

> **Jó tudni:** a játék alapból a szerkesztő **Game** nézetében fut. Ha jobban szereted külön ablakban, a Game nézet tetején a beágyazás gombjaival átállíthatod. A változás a következő indításkor érvényes.

## 0.6. Mozgás: `_Process` és `delta`

A mozgás a játékokban úgy készül, mint a rajzfilm: sok állókép, és mindegyiken egy kicsit máshol van a szereplő. A Godot minden képkocka előtt meghívja a `_Process` metódust, itt mozdítunk egy keveset a roboton. Írd a `_Ready` alá:

```csharp
public override void _Process(double delta)
{
    RotationDegrees += 90f * (float)delta;
}
```

Futtasd: a robot forog, másodpercenként 90 fokot.

A `delta` nélkül a sebesség a gép gyorsaságától függne. Egy 60 képkockás kijelzőn a `_Process` másodpercenként 60-szor fut le, egy 144-esen 144-szer. A `delta` az előző képkocka óta eltelt idő, így a `90f * (float)delta` pont annyi, amennyi *erre* a képkockára jut. Másodpercenként összeadva mindenhol 90 fok jön ki.

> **Szabály:** ami a `_Process`-ben folyamatosan változik, azt szorozd meg `delta`-val.

> **Háttér: miért kell a `(float)`?** A Godot a `delta` értékét `double` típusként adja át, a helyzet és a forgás viszont `float`. A C# magától nem alakít `double`-t `float`-tá, mert közben pontosság veszhet el.

> **Jó tudni: így olvasd a kódot.** A következő fejezetektől a hosszabb scriptek darabokban jönnek. Előbb az osztály a mezőivel, aztán a metódusok, mindegyik a saját magyarázata mellett.
>
> - Az új darab az osztály záró kapcsos zárójele **elé** kerül. A metódusok sorrendje mindegy.
> - Ha a metódus már megvolt, az új változat a régi **helyére** kerül.
> - Amíg az utolsó darab nincs a helyén, a kód piros is lehet. Elég a végén fordítani.
> - A fájlnevek linkek, a kész játék fájlja nyílik meg belőlük. Ha elakadtál, ott egyben látod az egészet. Menet közben ne lepődj meg, ha több van benne, mint nálad: az már a játék vége.

## 0.7. Irányítás és állítható értékek

A teljes script:

```csharp
using Godot;

public partial class Robot : Sprite2D
{
    [Export] private float _degreesPerSecond = 90f;
    [Export] private float _speed = 300f;

    public override void _Ready()
    {
        GD.Print("A robot elindult.");
    }

    public override void _Process(double delta)
    {
        RotationDegrees += _degreesPerSecond * (float)delta;

        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Position += direction * _speed * (float)delta;
    }
}
```

- **`Input.GetVector`**: négy irányból egyetlen `Vector2` irányt készít. A `ui_left`, `ui_right`, `ui_up` és `ui_down` a Godot beépített műveletnevei, alapból a nyilak tartoznak hozzájuk. Ha nem nyomsz semmit, az eredmény `(0, 0)`. Átlósan sem lesz gyorsabb a robot, mert az irány hossza sosem nagyobb 1-nél.
- **`[Export]`**: a mező megjelenik az Inspectorban, így a kód módosítása nélkül is állítható.

Kattints a jobb felső sarokban a kalapácsra (*Build*), majd jelöld ki a `Robot` node-ot. Az Inspector tetején ott a **Degrees Per Second** és a **Speed** mező. Írd át a sebességet, és futtasd újra.

> **Tipikus hiba:** az új `[Export]` mező nem látszik. Az Inspector csak a lefordított kódot ismeri, ezért ilyenkor *This inspector might be out of date* üzenetet ír ki. Nyomd meg a kalapácsot.

> **Jó tudni:** ha az Inspectorban átírtál egy értéket, onnantól az számít, nem a kódban lévő kezdőérték. A tulajdonság melletti kanyar nyíllal állíthatod vissza az eredetit.

## 0.8. Verziókövetés Gittel

Ez a rész nem kötelező, de egy játéknál hamar megtérül: bármikor visszatérhetsz az utolsó működő állapothoz. Ha még nem használtál Gitet, nyugodtan ugord át, a jegyzet többi része nem épít rá.

A Godot a projekt létrehozásakor két fájlt tett a mappába. A `.gitignore` azt sorolja fel, mit ne kövessen a Git, a `.gitattributes` pedig egységes sorvégeket állít be. A Visual Studio fájljaira viszont nem gondol. Nyisd meg a `.gitignore` fájlt (például Jegyzettömbbel), és egészítsd ki erre:

```text
# Godot 4+ specific ignores
.godot/
/android/

# Visual Studio
.vs/
*.user
*.csproj.old
```

A repót neked kell létrehoznod. Nyiss egy parancssort a projekt mappájában, vagyis ott, ahol a `project.godot` van:

```text
git init -b main
git add .
git commit -m "Forgó robot"
```

Ha a harmadik parancsra `Author identity unknown` a válasz, a Git még nem tudja, ki vagy. Gépenként egyszer kell megmondani neki, utána add ki újra a `git commit` parancsot:

```text
git config --global user.name "A neved"
git config --global user.email "te@example.com"
```

Ez a név és cím minden commitba bekerül. Ha a projektet nyilvános helyre is feltöltöd, bárki láthatja. A feltöltésről a [GitHub-útmutató](https://github.com/JuhaszZoltan/GitHubGuide2026) szól.

Innentől a Visual Studióban is dolgozhatsz vele: a **View > Git Changes** ablak a scene-ek és a képek változásait is mutatja, nem csak a kódét.

- **Kell a repóba:** a `.uid` és a `.import` végű fájl is. Az első a script azonosítója, ez alapján akkor is megtalálják a scene-ek, ha máshová kerül. A második azt írja le, hogyan importálja a Godot a képet vagy a hangot.
- **Nem kell:** a `.godot` mappa. Ez gyorsítótár, a Godot bármikor újra létrehozza.

> **Már van egy projekted, és kimaradt a két fájl?** A **Project > Version Control > Create/Override Version Control Metadata…** menüpont pótolja őket. Vigyázz, a meglévő `.gitignore` fájlt felülírja.

> **Háttér:** a Godothoz van hivatalos [Git-plugin](https://github.com/godotengine/godot-git-plugin/wiki/Git-plugin-v3) is, amellyel a szerkesztőből commitolhatsz. Visual Studio mellett nincs rá szükség.

## Próbáld ki

1. Írj a `_degreesPerSecond` mezőbe negatív számot. Merre forog?
2. Jelöld ki a `Robot` node-ot, és nyomj **Ctrl+D**-t. A másolatot húzd arrébb, és adj neki más sebességet. Egy script, két robot, különböző értékekkel.
3. Húzd rá a második robotot az elsőre a **Scene** ablakban, hogy a gyereke legyen. Mi történik futás közben?

## Ellenőrizd

- ☐ A projekt F5-re elindul, és az Outputban megjelenik az `A robot elindult.` sor.
- ☐ A robot egyenletesen forog, és a nyilakkal mozog.
- ☐ Az Inspectorban átállítható a **Speed** és a **Degrees Per Second**.
- ☐ El tudod mondani, mi a különbség a node és a scene között.
- ☐ El tudod mondani, miért szorzunk `delta`-val.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| Az Attach Node Script ablakban nincs C#. | A Godot sima változatát töltötted le. | Töltsd le a **.NET** jelölésűt. |
| A FileSystemben `robot.gd` jött létre. | A **Language** GDScript maradt. | A node-ról a piros x-es papírtekerccsel válaszd le a scriptet, töröld a `robot.gd` fájlt, és csatolj újat C#-ban. |
| `GD0001: Missing partial modifier…` | Kimaradt a `partial`. | `public partial class Robot : Sprite2D` |
| `Cannot instantiate C# script because the associated class could not be found.` | Az osztály és a fájl neve eltér. | Legyen mindkettő `Robot`. |
| `Unable to find package Godot.NET.Sdk` | Hibás a NuGet beállítása. | Az `%AppData%\NuGet` mappában nevezd át a `NuGet.Config` fájlt, és fordíts újra. A fájl magától újra létrejön. |
| Megjelent egy `FirstSteps.csproj.old` fájl. | A Godot az első fordításkor egyszerűsítette a projektfájlt, és másolatot hagyott az eredetiről. | Nem hiba, a fájl törölhető. |
| Az **Open in External Program** nem a Visual Studiót nyitja meg. | Üres az **Exec Path**, ezért a Windowsban társított program indul. | **Editor Settings > Text Editor > External > Exec Path** |
| Az **Open in External Program** után nem történik semmi. | A `.cmd` nem a Godot `.exe` mellett van. | A `GodotSharp` mappával egy helyen kell lennie. |
| A nyilak nem mozgatják a robotot. | Nem a játék kapja a billentyűket. | Kattints bele a futó játék képébe. |

## Merre tovább?

- [Nodes and scenes](https://docs.godotengine.org/en/4.8/getting_started/step_by_step/nodes_and_scenes.html): a hivatalos leírás a node-okról és a scene-ekről
- [C# basics](https://docs.godotengine.org/en/4.8/tutorials/scripting/c_sharp/c_sharp_basics.html): a C# beállítása, a Visual Studio hibakeresőjével együtt
- [Version control systems](https://docs.godotengine.org/en/4.8/tutorials/best_practices/version_control_systems.html): a Godot és a Git
- [Pro Git](https://git-scm.com/book/en/v2): ha most ismerkedsz a Gittel, az első két fejezete elég
- A következő fejezet: **1. A Ködhágó**, egy lapozgatós kalandkönyv

---

## Ha Unityből jössz

| Unity | Godot | Mi a különbség? |
|---|---|---|
| GameObject + komponensek | node | Egy node egy dolgot tud. Ami Unityben három komponens egy objektumon, az itt három node egymás alatt. |
| Scene és Prefab | scene | A kettő itt ugyanaz: bármelyik scene betehető egy másikba. |
| MonoBehaviour | a node-hoz csatolt script | Egy node-on egyetlen script lehet, és az osztály a node típusából öröklődik. |
| `Start` | `_Ready` | Előbb a gyerekek `_Ready` metódusa fut le, utána a szülőé. |
| `Update` + `Time.deltaTime` | `_Process(double delta)` | Az eltelt időt paraméterként kapod. |
| `FixedUpdate` | `_PhysicsProcess(double delta)` | |
| `[SerializeField]` | `[Export]` | |
| `GetComponent<T>()` | `GetNode<T>("útvonal")` | Nem komponenst keresel, hanem egy másik node-ot a fában. |
| `Instantiate(prefab)` | `scene.Instantiate<T>()`, majd `AddChild` | A példány csak az `AddChild` után kerül a játékba. |
| `Destroy(gameObject)` | `QueueFree()` | |
| UnityEvent, C#-esemény | signal | A C#-kódban ugyanúgy a `+=` művelettel iratkozol fel rá. |
| ScriptableObject | Resource | |
| `y` felfelé nő, 1 egység ≈ 1 méter | 2D-ben `y` lefelé nő, 1 egység = 1 képpont | |
