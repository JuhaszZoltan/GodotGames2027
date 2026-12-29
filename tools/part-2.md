# Godot C#-ban, kis játékokon át

<!-- pdf-cover-begin -->
<!-- pdf-only
<p class="cover-title">Godot C#-ban,<br>kis játékokon át</p>
<p class="cover-sub">II.&nbsp;rész: Klasszikusok, kicsit nagyobban · Godot 4.8 (.NET)</p>
<div class="cover-shots">
<img src="COW-INVADERS/img/game.png" alt="">
<img src="SLEEPING-HEDGEHOGS/img/game.png" alt="">
<img src="LAST-CANDLE/img/game.png" alt="">
<img src="RUNAWAY-EGGS/img/game.png" alt="">
<img src="MISTY-PASS-3/img/boss-fight.png" alt="">
<img src="COW-INVADERS/img/mother-ship.png" alt="">
</div>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2027</p>
-->
<!-- pdf-cover-end -->

## A jegyzetről

**Kinek szól?** Annak, aki az I. részt (0–5. fejezet) végigcsinálta, vagy máshonnan ismeri a Godot alapjait: a scene-t, a node-ot, a scriptet és a signalt. A C#-ot itt sem tanítjuk: minden fejezet elején ott vannak a Microsoft dokumentációjának azok az oldalai, amelyekre szükséged lehet.

**Hogyan épül fel?** Minden fejezet egy kész kis játék, más műfajban és más hangulatban. Mindegyik hoz néhány új fogalmat, és felhasználja a korábbiakat, ezért érdemes sorban haladni.

{{chapters}}

**Ez a II. rész.** Négy klasszikus műfaj és a Ködhágó folytatása. A 10. fejezet az 5. fejezet projektjéből indul; ha a tiéd nincs meg, a mintaprojektek között ott van. A III. részben match-3, tower defense, pakliépítős és a Ködhágó vége következik. Azt, hogy hogyan lesz a játékodból elküldhető `.exe`, az I. rész függeléke mutatja meg.

**A kész projektek.** Minden játék kész Godot-projektje letölthető, a képekkel, a betűtípusokkal és a hangokkal együtt: **GodotGamesFiles2027** néven, a [legfrissebb kiadás](https://github.com/JuhaszZoltan/GodotGames2027/releases/latest) oldaláról. A fejezetekben ezt hívjuk mintaprojektnek. Csomagold ki, és a Godot Project Managerében az **Import** gombbal nyisd meg a játék mappájában lévő `project.godot` fájlt.

**Hogyan olvasd a kódot?** A hosszabb scriptek darabokban jönnek: előbb az osztály a mezőivel, aztán a metódusok, mindegyik a saját magyarázata mellett. Az új darab az osztály záró kapcsos zárójele elé kerül, a már meglévő metódus új változata pedig a régi helyére. A fájlnevek linkek: a kész játék fájlja nyílik meg belőlük, amelyben menet közben több van, mint nálad.

**A szerkesztő nyelve.** A jegyzet az angol felületet mutatja, mert a dokumentáció és a legtöbb videó is azt használja. Az átállítás a 0. fejezetben, az I. részben van.

**Mi mit jelent?**

- **Félkövér**: menüpont, gomb, tulajdonság vagy billentyű, pontosan úgy írva, ahogy a képernyőn látod.
- `Kódbetű`: név a programban vagy a projektben, például `Game.cs`, `_Ready`, `Sprite2D`.
- **Háttér** és **Miért** doboz: magyarázat annak, akit érdekel. Elsőre átugorható.
- **Próbáld ki**, **Ellenőrizd**, **Ha valami nem megy**: minden fejezet végén megtalálod.

{{license}}
