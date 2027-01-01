# A. Exportálás: .exe a barátaidnak

A játékod eddig csak ott futott, ahol a Godot is volt. Ez a függelék arról szól, hogyan lesz belőle egy zip, amelyet bárkinek elküldhetsz. A Ponggal mutatjuk meg, mert azzal ketten is lehet játszani, de minden projekttel ugyanígy megy.

Kódot most nem írunk. Kattintani fogunk, és közben kiderül, mit kell egy játék mellé csomagolni.

## Új fogalmak

| Fogalom | Mit jelent? |
|---|---|
| **exportálás** | A projektből önállóan indítható program készül. |
| **export template** | A Godot szerkesztő nélküli változata. Csak futtatni tud, ebbe kerül bele a játékod. |
| **export preset** | Az exportálás elmentett beállításai egy rendszerhez, például a Windowshoz. |
| **PCK** | Egyetlen fájl, amelyben a játékod összes scene-je, képe és hangja benne van. |
| **trimming** | A kész programból kimarad a .NET-nek az a része, amelyet nem használ. |

## A.1. A terv

![Miből mi lesz?](img/what-goes-where.svg)

Az eredmény egy `.exe` és egy mappa. A mappában van a lefordított C#-kódod, és mellette az egész .NET, ezért a barátodnak semmit sem kell telepítenie.

> **Miért ekkora?** Egy exportált Pong nagyjából 190 MB, zipben 75. A labda és a két ütő ebből pár kilobájt, a többi a Godot és a .NET. A nagyobb játékaink sem lesznek sokkal nagyobbak. Az A.8. pontban lefaragunk belőle.

**Mi nem fér bele?** Weboldalra C#-os projektet a Godot 4 egyelőre nem tud exportálni. Telefonra igen, de ahhoz külön eszközök kellenek. Mi a Windowsnál maradunk.

## A.2. Az export template

Ezt gépenként egyszer kell megcsinálni, a Godot minden új változatánál újra.

1. Nyisd meg a Pong projektet, és válaszd az **Editor > Manage Export Templates…** menüpontot.
2. Ha alul az **Offline mode** felirat látszik, kattints mellette a **Go Online** szövegre. A Godot addig nem csatlakozik az internethez, amíg ezt meg nem engeded neki.
3. A **Desktop > Windows** alatt pipáld ki a **Windows x86_64** sort. A többi nem kell.
4. Kattints az **Install Selected Templates** gombra, és várd meg, amíg a **Windows x86_64** megjelenik az **Installed Templates** listában.

![Friss telepítésnél ezt látod. Előbb Go Online, utána a pipa.](img/template-manager.png)

## A.3. Egy preset a Windowshoz

1. **Project > Export…**
2. Fent **Add…**, majd **Windows Desktop**.

![Rendszerenként egy preset](img/add-preset.png)

3. Az **Options** fülön kapcsold be az **Embed PCK** beállítást. Így a scene-ek, a képek és a hangok magába az `.exe` fájlba kerülnek, nem egy külön `Pong.pck` fájlba. Eggyel kevesebb dolog, amit ki lehet hagyni.

![Egyetlen pipa a különbség](img/export-preset.png)

A többi maradhat. Az **Icon** mező üres, ezért az `.exe` a projekt ikonját kapja, azt a képet, amelyet a **Project Settings > Application > Config > Icon** mezőben állítasz be.

A preset a projekt mappájába kerül, az `export_presets.cfg` fájlba. Legközelebb már nem kell újra összerakni.

## A.4. Elkészül az .exe

1. Az **Export** ablakban kattints az **Export Project…** gombra.
2. Keress neki helyet **a projekten kívül**, például egy `exports\pong` mappában. A jobb felső sarokban lévő ikon új mappát készít.
3. A fájl neve legyen `Pong.exe`.
4. Vedd ki az **Export With Debug** pipát, és nyomj **Save**-et.

![A pipa nélkül kapod a kész, gyorsabb változatot](img/save-exe.png)

Az első alkalom eltarthat pár percig, és internet is kellhet hozzá, mert a gép ilyenkor tölti le a .NET csomagolható változatát. Amikor kész, a folyamatjelző egyszerűen eltűnik, külön üzenet nincs. A mappában ez van:

```text
exports\pong
├── Pong.exe
└── data_Pong_windows_x86_64\
```

Zárd be a Godotot, és indítsd el a `Pong.exe` fájlt az Intézőből. Ez már a te programod.

> **Miért a projekten kívül?** A Godot minden mappát átnéz, amely a projektben van. Ha az export is ott lenne, a következő exportba az előző is belekerülhetne.

> **Mire jó az Export With Debug?** Hibakereséshez. Ilyenkor egy `Pong.console.exe` is készül: ha azt indítod el, egy konzolablakban ott vannak a `GD.Print` sorai és a hibaüzenetek. Barátoknak a pipa nélküli változat való.

## A.5. Ami kimaradhat: a szövegfájlok

A Ponggal készen vagyunk, a Sokobannal viszont van egy buktató. Exportáld a `RunawayEggs` projektet pontosan ugyanígy, és indítsd el:

![Egy pingvin, akinek nincs mit tolnia](img/no-levels.png)

A címképernyő megvan, a pályák gombjai nincsenek sehol. A szerkesztőben minden jól működött.

A Godot azt csomagolja be, amit ismer: scene-eket, képeket, hangokat, betűtípusokat, `.json` fájlokat. A pályáink viszont a [`levels.txt`](../RUNAWAY-EGGS/runaway-eggs/levels.txt) fájlban vannak, és a `.txt` nem ilyen. A Godot nem szól érte, a program pedig csak annyit lát, hogy üres a fájl.

Meg kell mondani neki:

1. **Project > Export…**, bal oldalon a preset, jobb oldalon a **Resources** fül.
2. A **Filters to export non-resource files/folders** mezőbe írd be: `*.txt`
3. Exportáld újra. A tizenkét gomb a helyén van.

Ebből egy szabály is következik: **mindig az exportált játékot próbáld ki, mielőtt elküldöd**, elejétől a végéig. Ami a szerkesztőben jó, az csak a szerkesztőben biztos.

## A.6. Csomagold be, és küldd el

Emlékszel az 5. fejezetre? A Godot és a .NET ingyen van, de az MIT licenc annyit kér, hogy a szövege maradjon a program mellett. A betűtípusod licence ugyanezt kéri. Most jött el az ideje.

1. Másold a [`licenses`](licenses) mappát a `Pong.exe` mellé. A mintaprojektek között, a `SHARE-YOUR-GAME` mappában találod. Négy fájl van benne: a Godot és a .NET licence, meg azoké a programkönyvtáraké, amelyeket ők használnak.
2. Másold bele a játékod betűtípusának licencét is, a `fonts` mappából az `OFL.txt` fájlt.
3. Írj mellé egy `readme.txt` fájlt:

```text
PONG
Csomagold ki az egész zipet, és indítsd el a Pong.exe fájlt.

Szóköz: adogatás
Bal ütő: W és S, jobb ütő: fel és le nyíl

Készítette: a te neved
Godot Engine: MIT licenc. Godot-logó: Andrea Calabró, CC BY 4.0.
Betűtípus: Press Start 2P, SIL Open Font License 1.1.
```

4. Tömörítsd az egész `pong` mappát egyetlen zipbe, és azt küldd el.

A jegyzet rajzait, hangjait és történeteit a te játékodban is használhatod. A licencük CC BY-NC-SA: írd oda, honnan valók, és pénzt ne kérj érte.

**Mit lát, aki megkapja?** Az első indításkor a Windows valószínűleg közbelép egy kék ablakkal, hogy ismeretlen a kiadó. Ez minden olyan programmal így van, amelyen nincs digitális aláírás, az pedig pénzbe kerül. **További információ > Futtatás mindenképpen.** Szólj neki előre, hogy ne ijedjen meg.

A másik gyakori baj, hogy valaki a zipből csak az `.exe` fájlt húzza ki. Ilyenkor ez az üzenet fogadja: `Unable to find the .NET assemblies directory.` Az egész mappát ki kell csomagolni.

## A.7. Hol a rekordom?

Az exportált Snake ismeri a rekordodat, pedig frissen készült. A `user://` mappa ugyanis nem a projektben és nem is az `.exe` mellett van, hanem a játék nevéhez tartozik:

```text
%APPDATA%\Godot\app_userdata\<a projekt neve>
```

Az útvonalat beírhatod az Intéző címsorába. Ugyanezt nyitja meg a **Project > Open User Data Folder** is. A szerkesztőből indított és az exportált játék tehát egy mentésen osztozik, a barátodé viszont üresen indul.

Van itt még valami hasznos, a `logs` mappa. A `godot.log` fájlban a legutóbbi futás üzenetei vannak, a hibákkal együtt. Ha a barátod azt írja, hogy „nálam nem indul”, ezt a fájlt kérd el tőle.

## A.8. Kisebb csomag: trimming

A 75 MB-os Pong-zip fele a Godot, a másik fele a .NET. Abban viszont rengeteg olyasmi van, amihez egy játék hozzá sem nyúl: webes kapcsolatok, XML, titkosítás. A **trimming** (*nyesés*) exportáláskor végignézi, mire van tényleg szükség, és a többit kihagyja. A zip így nagyjából 49 MB.

Nem kötelező. A játék nem lesz tőle gyorsabb, csak kisebb.

1. Másold a [`Directory.Build.props`](trimming/Directory.Build.props) fájlt a projekt mappájába, a `.csproj` mellé. Ezt is a `SHARE-YOUR-GAME` mappában találod, a `trimming` mappában.
2. Exportáld újra a játékot egy új, üres mappába, megint az **Export With Debug** pipa nélkül. Pipával is elkészül, csak ugyanakkora marad.
3. Nézd meg a `data_…` mappa tulajdonságait: 83 MB helyett már csak 26.
4. Játszd végig az exportált játékot.

A `dotnet` minden fordításkor megnézi, van-e a projekt mellett ilyen nevű fájl. Ha van, úgy veszi, mintha a tartalma a `.csproj` elején állna:

```xml
<Project>
  <!-- Másold a projekt mappájába, a .csproj mellé. Csak a kész .exe exportálásakor számít, a szerkesztőben semmit sem változtat. -->
  <PropertyGroup Condition="'$(Configuration)' == 'ExportRelease'">
    <PublishTrimmed>true</PublishTrimmed>
    <TrimMode>partial</TrimMode>
    <JsonSerializerIsReflectionEnabledByDefault>true</JsonSerializerIsReflectionEnabledByDefault>
    <_EnableConsumingManagedCodeFromNativeHosting>true</_EnableConsumingManagedCodeFromNativeHosting>
  </PropertyGroup>

  <!-- A te kódodból semmi nem maradhat ki. -->
  <Target Name="KeepTheWholeGame" AfterTargets="PrepareForILLink">
    <ItemGroup>
      <TrimmerRootAssembly Update="@(TrimmerRootAssembly)" RootMode="All" />
    </ItemGroup>
  </Target>
</Project>
```

| Sor | Miért kell? |
|---|---|
| `Condition` | Csak az **Export With Debug** pipa nélküli exportnál számít. A szerkesztőből ugyanúgy futtatsz, mint eddig. |
| `PublishTrimmed` | Ez kapcsolja be a trimminget. |
| `TrimMode` | A `partial` csak azokhoz a könyvtárakhoz nyúl, amelyeket a készítőik felkészítettek rá. A .NET saját könyvtárai ilyenek, a Godoté nem. |
| `JsonSerializerIsReflectionEnabledByDefault` | A trimming alapból letiltja a `JsonSerializer` egyszerű használatát. Ebben a jegyzetben a mentések is azzal készülnek. |
| `_EnableConsumingManagedCodeFromNativeHosting` | A Godot nem C#-ban íródott, kívülről szólítja meg a kódodat. A trimming ezt az utat is lezárná. |
| `KeepTheWholeGame` | A trimming a program kezdőpontjától, a `Main` metódustól indulva keresi, mi kell. Egy Godot-játékban nincs `Main`, ezért megmondjuk neki, hogy a te kódodból mindent tartson meg. |

**Mi romolhat el?** A trimming a kódot nézi, nem a futását. Ha a programod csak futás közben, a neve alapján keres meg egy osztályt (*reflection*), a trimming nem tudja, hogy arra szükség lesz. A hiba ráadásul csak az exportált játékban jön elő, a szerkesztőben soha. Ezért van ott a 4. lépés.

A fordító az `IL2026` és az `IL2104` kódú figyelmeztetéssel szól, ha ilyen helyet lát. A mi játékainknál is ad ilyet. Ez várható, az export ettől még elkészül.

Az aláhúzásjellel kezdődő név azt jelzi, hogy ez a .NET belső kapcsolója, és egy későbbi változatban eltűnhet. Ha egyszer gond lenne vele, töröld a fájlt, és exportálj újra. Minden olyan lesz, mint előtte.

> **Nem maradhatna ki az egész .NET?** Egy WinForms-programnál igen: ha a gépen nincs .NET, induláskor egy ablak felajánlja a letöltését. A Godot viszont csak a saját `data_…` mappájában keresi, ezért mindig mellé kell csomagolni.

## Próbáld ki

1. Másold át az exportált mappát egy pendrive-ra, és indítsd el egy olyan gépen, amelyen nincs Godot.
2. Nevezd át a `data_…` mappát, és indítsd el a játékot. Mit ír ki? Nevezd vissza.
3. Cseréld le a projekt ikonját egy saját képre, és exportáld újra. Hol látszik az új ikon?
4. Kapcsold ki az **Embed PCK** beállítást, és exportálj egy másik mappába. Mi lett más?
5. Exportáld a Pongot trimminggel és anélkül is. Mely fájlok hiányoznak a kisebbik `data_…` mappából?
6. Exportáld a 0. fejezet `FirstSteps` projektjét az **Export With Debug** pipával, és indítsd el a `FirstSteps.console.exe` fájlt. Megvan a robot üzenete?

## Ellenőrizd

- ☐ A játék a Godot nélkül is elindul.
- ☐ Egy másik mappába átmásolva is elindul.
- ☐ Az elejétől a végéig kipróbáltad, a hangokkal együtt.
- ☐ A zipben ott van az `.exe`, a `data_…` mappa, a `licenses` mappa és a `readme.txt`.
- ☐ Meg tudod mondani, hol van a játék mentése, és hol a naplója.

## Ha valami nem megy

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `No export template found at the expected path`, és az **Export Project…** gomb szürke. | Nincs telepítve az export template, vagy egy másik Godot-változaté van meg. | **Editor > Manage Export Templates…** |
| Az **Install Selected Templates** gomb szürke. | A Godot offline módban van. | Ugyanabban az ablakban alul: **Go Online**. |
| `Exporting to Web is currently not supported in Godot 4 when using C#/.NET.` | A **Web** presetet választottad. | C#-os projekthez **Windows Desktop** kell. |
| `Unable to find the .NET assemblies directory.` | Az `.exe` mellől hiányzik a `data_…` mappa. | A két dolgot mindig együtt másold. |
| A pályák, a szövegek vagy más adatok hiányoznak. | Olyan fájlban vannak, amelyet a Godot nem ismer. | A **Resources** fül szűrőjébe: `*.txt`, vagy ami kell. |
| Elindul, és rögtön bezárul. | Hiba van az induláskor. | Nézd meg a `godot.log` fájlt, vagy exportáld az **Export With Debug** pipával. |
| Trimminggel nem indul, vagy máshogy működik, mint a szerkesztőben. | Kimaradt valami, amire szükség van. | Töröld a `Directory.Build.props` fájlt, és exportálj újra. |
| Az `.exe` ikonja a régi. | A Windows megjegyzi az ikonokat. | Másold a fájlt egy másik mappába, vagy adj neki új nevet. |

## Ha tovább építenéd

- **Az itch.io-n** ingyen megjelentetheted a játékodat, saját oldallal és képekkel. Ide teszik fel a legtöbb kezdő játékot is.
- **Linuxra** ugyanígy megy: másik export template, másik preset, a projekthez nem kell nyúlni.
- **Teljes képernyő:** **Project Settings > Display > Window > Mode**. Egy kilépés gomb ilyenkor már nem árt.
- **Verziószám:** a **Project Settings > Application > Config > Version** mező értéke az `.exe` tulajdonságai között is megjelenik.

## Merre tovább?

- [Exporting projects](https://docs.godotengine.org/en/4.8/tutorials/export/exporting_projects.html): az exportálás minden beállítása
- [Exporting for Windows](https://docs.godotengine.org/en/4.8/tutorials/export/exporting_for_windows.html): ikon, digitális aláírás
- [Complying with licenses](https://docs.godotengine.org/en/4.8/about/complying_with_licenses.html): mit kér a Godot a kész játékodtól
- [Data paths](https://docs.godotengine.org/en/4.8/tutorials/io/data_paths.html): a `res://` és a `user://` részletesen
- [Trim self-contained deployments](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/trim-self-contained): a trimming részletesen, a .NET dokumentációjában
