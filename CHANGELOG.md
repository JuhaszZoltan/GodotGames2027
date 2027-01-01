# Változások

A formátum a [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) mintáját követi. A verziószám második tagja a legutolsó kész fejezet sorszáma.

## [Unreleased]

## [0.14.3] – 2027-01-01

A Nem adjuk Riskát! traktora oldalról látszik, és arra néz, amerre megy.

### Új

- A.8. Trimming: hogyan lesz a 75 MB-os játékból 49, és mire kell vigyázni. A hozzá való fájl: `SHARE-YOUR-GAME/trimming/Directory.Build.props`.
- 0.8. Az első commit előtt kell egy név és egy e-mail-cím, a branch neve pedig `main` legyen

### Változott

- 6.3. Új, oldalnézeti traktor. Balra a rajz tükörképe látszik (`Scale`), és a kép a kukoricaágyú csöve körül fordul (**Offset**), így fordulás közben sem ugrik el a célzás.
- 6.4. A `_Ready` és a `_PhysicsProcess` új sorai külön szerepelnek, nem a teljes metódus
- 6. fejezet: új képek a játékról

A Windowson indítható játékok mind trimminggel készültek, ezért egy zip 75 MB helyett nagyjából 50. A CowInvaders kivételével a játékok maguk nem változtak.

## [0.14.2] – 2026-12-29

Mind a tizennégy játék újra felépült a szerkesztőben, lépésről lépésre, csak a szöveg alapján. Ezek azok a helyek, ahol a szöveg nem volt elég.

### Javítva

- 8.5. Az ellenfél `Hurt` metódusa a szikra után jön, így a fejezet közepén is lefordul a projekt
- 13.4., 13.7. és 13.8. A beillesztett teljes képernyős scene-ek a példányon is **Full Rect** beállítást kapnak. Enélkül futás közben eltűnt a sötét háttér.
- 13.3., 14.5. és 14.7. Fordítás kell, mielőtt az Inspectorban megjelenik az új mező. A 14.7. pontban a **Battle** mező kitöltése a fejezetrész végére került.
- 14.5. A napló felirata felülről indul, nem középről
- 2.7. A felirat mérete előbb kap értéket, mint a helye, különben arrébb csúszik
- 7–9. és 11–13. fejezet: a téma beállítása után újra kell indítani a szerkesztőt (**Save & Restart**), különben a régi betűvel méri a feliratokat
- 11. és 13. fejezet: a feliratok magassága akkora, amekkora a betűhöz tényleg kell

### Pontosítva

- 7–10. fejezet: hol van az Inspectorban az **Anchor Offsets** rész, és mikor látszik
- 7.3. A `Garden.cs` három `using` sora oda került, ahol az elsőre már szükség van
- 8.3. A **Position Smoothing** kapcsolója a rész fejlécében van
- 11. és 13. fejezet: mikor kell a gyökérhez az **Other Node** a **User Interface** helyett
- 4., 6. és 7. fejezet: a keret színe az Inspectorban **Border > Color**

A játékok nem változtak. A Windowson indítható zipek ezért a 0.14.0-s kiadáséi.

## [0.14.1] – 2026-12-29

### Átalakítva

- 1–14. fejezet: a hosszú scriptek egyben álló kódja helyett rövid darabok, mindegyik a saját magyarázata mellett. Ha egy meglévő scriptben csak néhány sor változik, csak azok a sorok látszanak.
- 1. A Ködhágó: a teljes történet (`story.json`) helyett három oldal mutatja meg a szerkezetét, a többi átmásolható a mintaprojektből
- 11–14. fejezet: a mérőscriptet (`Balance.cs`) nem kell begépelni, a szövegben csak a lényege van
- 9., 12. és 13. fejezet: a korábbi játékokból átvett fájlok (`SaveData.cs`, `JsonFile.cs`) helyett a változás, vagy annyi, hogy honnan másold át

### Új

- A fejezetekben az első említésnél minden fájlnév link: a kész projekt fájlja nyílik meg belőle. A PDF-ben a kiadáshoz tartozó változat.
- 0. Bevezető: hogyan olvasd a darabokban érkező kódot

A játékok nem változtak. A Windowson indítható zipek ezért a 0.14.0-s kiadáséi.

## [0.14.0] – 2026-12-28

A II. és a III. rész: ezzel a jegyzet minden fejezete megvan.

### Új

- 6. Space Invaders: Nem adjuk Riskát! (csoportok, ütközési rétegek és maszkok, lövedékek, interface, részecskék)
- 7. Aknakereső: Pszt, alszanak! (a szabályok külön osztályban, rekurzió, rács a felületen, az első egységtesztek)
- 8. Túlélő aréna: Csonkig égve (fény és sötétség, a játék megállítása, fegyverek és fejlesztések, örökölt scene, főellenség)
- 9. Sokoban: Elgurult a tojás! (csempék, pályák szövegfájlból, visszavonás, autoload, tizenkét pálya)
- 10. A Ködhágó 3.: harc, zsákmány, mentés (karakterlap, harc `await`-tel, az egyensúly mérése tízezer harccal, szintlépés, könyvjelző)
- 11. Match-3: Három láb, három zokni (húzás egérrel, sorok keresése, láncreakció, véletlen magból, rendelések JSON-ból, robotjátékosok)
- 12. Tower defense: Egyél még! (út görbéből, menetrend szerint érkező vendégek, célzási szabályok, területre ható étel, építés rácsra, szintek, játéksebesség)
- 13. Pakliépítős: Nyugodj már békében! (a szabályok node nélkül, közös ősből származó hatások JSON-ból, kártyahúzás, térkép, shader, ezernyi próbajáték másodpercek alatt)
- 14. A Ködhágó 4.: a barlang mélye (generált barlang magból, távolságok szélességi kereséssel, látóvonal, köd egyetlen kis képből, ébredő szörnyek, egy robot ezernyi barlangban, és a történet vége)
- A. függelék: Exportálás, .exe a barátaidnak (export template, preset, ami kimaradhat, licencek a játék mellé, mentés és napló helye)

### Pontosítva

- 2. Pong: mikor számít a billentyű helye, és mikor a betűje (magyar billentyűzeten a Z és az Y miatt)
- A letölthető játékok legfeljebb 240 képkockát rajzolnak másodpercenként, akkor is, ha a videokártya beállítása kikapcsolja a V-Syncet

### Letölthető

- Három PDF, részenként egy, és tizenegy játék Windowson indítható változatban. A Ködhágó négy része egyetlen játék, az elejétől a végéig.

## [0.5.0] – 2026-12-28

Az első kiadás: a jegyzet I. része.

### Új

- 0. Bevezető: az első Godot-projekt, a szerkesztő, scene, node, script
- 1. A Ködhágó: lapozgatós kalandkönyv (felület, JSON-ból olvasott történet)
- 2. Pong: két játékosnak, vagy a gép ellen (ütközés, műveletek, hang)
- 3. Flappy: dongó a ceruzák között (saját jelzések, születő és eltűnő scene-ek, állapotok)
- 4. Snake: rács, mentés fájlba, cserélhető kinézet
- 5. A Ködhágó 2.: hős és kocka (kasztok, próbák, licencek, stáblista)
- Mindegyik mellett ott a kész Godot-projekt (Godot 4.8, .NET 10), és minden játék letölthető Windowson indítható változatban is. A Ködhágó két része egyetlen játék.

[0.14.3]: https://github.com/JuhaszZoltan/GodotGames2027/releases/tag/v0.14.3
[0.14.2]: https://github.com/JuhaszZoltan/GodotGames2027/releases/tag/v0.14.2
[0.14.1]: https://github.com/JuhaszZoltan/GodotGames2027/releases/tag/v0.14.1
[0.14.0]: https://github.com/JuhaszZoltan/GodotGames2027/releases/tag/v0.14.0
[0.5.0]: https://github.com/JuhaszZoltan/GodotGames2027/releases/tag/v0.5.0
