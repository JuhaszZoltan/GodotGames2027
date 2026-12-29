# Godot C#-ban, kis játékokon át

<!-- pdf-cover-begin -->
<!-- pdf-only
<p class="cover-title">Godot C#-ban,<br>kis játékokon át</p>
<p class="cover-sub">III.&nbsp;rész: Nagyobb falatok · Godot 4.8 (.NET)</p>
<div class="cover-shots">
<img src="SOCK-LAUNDRY/img/game.png" alt="">
<img src="EAT-SOME-MORE/img/game.png" alt="">
<img src="REST-IN-PEACE/img/game.png" alt="">
<img src="EAT-SOME-MORE/img/win.png" alt="">
<img src="REST-IN-PEACE/img/map.png" alt="">
<img src="MISTY-PASS-4/img/game.png" alt="">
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

**Kinek szól?** Annak, aki az első két részt (0–10. fejezet) végigcsinálta, vagy készített már néhány játékot Godotban, C#-ban. A C#-ot itt sem tanítjuk: minden fejezet elején ott vannak a Microsoft dokumentációjának azok az oldalai, amelyekre szükséged lehet.

**Hogyan épül fel?** Minden fejezet egy kész kis játék, más műfajban és más hangulatban. Mindegyik hoz néhány új fogalmat, és felhasználja a korábbiakat, ezért érdemes sorban haladni.

{{chapters}}

**Ez a III. rész, az utolsó.** Három nagyobb játék és a Ködhágó vége. A 14. fejezet a 10. fejezet projektjéből indul; ha a tiéd nincs meg, a mintaprojektek között ott van. Azt, hogy hogyan lesz a játékodból elküldhető `.exe`, az I. rész függeléke mutatja meg.

**A kész projektek.** Minden játék kész Godot-projektje letölthető, a képekkel, a betűtípusokkal és a hangokkal együtt: **GodotGamesFiles2027** néven, a [legfrissebb kiadás](https://github.com/JuhaszZoltan/GodotGames2027/releases/latest) oldaláról. A fejezetekben ezt hívjuk mintaprojektnek. Csomagold ki, és a Godot Project Managerében az **Import** gombbal nyisd meg a játék mappájában lévő `project.godot` fájlt.

**Hogyan olvasd a kódot?** A hosszabb scriptek darabokban jönnek: előbb az osztály a mezőivel, aztán a metódusok, mindegyik a saját magyarázata mellett. Az új darab az osztály záró kapcsos zárójele elé kerül, a már meglévő metódus új változata pedig a régi helyére. A fájlnevek linkek: a kész játék fájlja nyílik meg belőlük, amelyben menet közben több van, mint nálad.

**A szerkesztő nyelve.** A jegyzet az angol felületet mutatja, mert a dokumentáció és a legtöbb videó is azt használja. Az átállítás a 0. fejezetben, az I. részben van.

**Mi mit jelent?**

- **Félkövér**: menüpont, gomb, tulajdonság vagy billentyű, pontosan úgy írva, ahogy a képernyőn látod.
- `Kódbetű`: név a programban vagy a projektben, például `Game.cs`, `_Ready`, `Sprite2D`.
- **Háttér** és **Miért** doboz: magyarázat annak, akit érdekel. Elsőre átugorható.
- **Próbáld ki**, **Ellenőrizd**, **Ha valami nem megy**: minden fejezet végén megtalálod.

{{license}}
