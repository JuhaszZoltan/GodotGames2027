# Godot C#-ban, kis játékokon át

Jegyzet kezdőknek: minden fejezet egy kész kis játék, más műfajban és más hangulatban. A Godotot nulláról tanítja, az alapszintű C#-ot ismertnek veszi. Godot 4.8 (.NET), Windows.

Minden játéknak saját mappája van. Benne a fejezet szövege (`.md`), a képei (`img`) és a kész Godot-projekt. A szövegben a kód magyarázott darabokban jön, a fájlnevek pedig a kész projekt fájljára mutatnak. A Godotban a projektet a Project Manager **Import** gombjával nyitod meg, a benne lévő `project.godot` fájlt kiválasztva. Az első megnyitáskor a Godot feldolgozza a képeket és a betűtípusokat. Közben az **Output** ablakban megjelenhet néhány piros sor, a következő megnyitáskor már nem lesz ott.

**Verzió:** [0.14.3](https://github.com/JuhaszZoltan/GodotGames2027/releases/tag/v0.14.3) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

Legfrissebb verzió: https://github.com/JuhaszZoltan/GodotGames2027/releases/latest

A kiadás oldaláról letölthető:

- részenként egy PDF (`GodotGamesNotes…`),
- a játékok Godot-projektjei egy zipben (`GodotGamesFiles…`),
- és ha csak játszanál, minden játék Windowson indítható változata (`…-win-x64.zip`). A Ködhágó fejezetei egyetlen játékban vannak. Csomagold ki, és indítsd el az `.exe` fájlt, telepíteni nem kell. Digitális aláírása nincs, ezért a Windows az első indításkor rákérdez: **További információ > Futtatás mindenképpen**.

A „kész” fejezet megírt és kipróbált szöveg, lektorálásra vár.

| # | Fejezet | Mappa | Állapot |
|---|---|---|---|
| | **I. Első lépések** | | |
| 0 | [Bevezető: az első Godot-projekt](FIRST-STEPS/first-steps.md) | `FIRST-STEPS` | kész |
| 1 | [A Ködhágó: lapozgatós kalandkönyv](MISTY-PASS/misty-pass.md) | `MISTY-PASS` | kész |
| 2 | [Pong: az első igazi játék](PONG/pong.md) | `PONG` | kész |
| 3 | [Flappy: dongó a ceruzák között](FLAPPY/flappy.md) | `FLAPPY` | kész |
| 4 | [Snake: a világ rácsra kerül](SNAKE/snake.md) | `SNAKE` | kész |
| 5 | [A Ködhágó 2.: hős és kocka](MISTY-PASS-2/misty-pass-2.md) | `MISTY-PASS-2` | kész |
| | **II. Klasszikusok, kicsit nagyobban** | | |
| 6 | [Space Invaders: Nem adjuk Riskát!](COW-INVADERS/cow-invaders.md) | `COW-INVADERS` | kész |
| 7 | [Aknakereső: Pszt, alszanak!](SLEEPING-HEDGEHOGS/sleeping-hedgehogs.md) | `SLEEPING-HEDGEHOGS` | kész |
| 8 | [Túlélő aréna: Csonkig égve](LAST-CANDLE/last-candle.md) | `LAST-CANDLE` | kész |
| 9 | [Sokoban: Elgurult a tojás!](RUNAWAY-EGGS/runaway-eggs.md) | `RUNAWAY-EGGS` | kész |
| 10 | [A Ködhágó 3.: harc, zsákmány, mentés](MISTY-PASS-3/misty-pass-3.md) | `MISTY-PASS-3` | kész |
| | **III. Nagyobb falatok** | | |
| 11 | [Match-3: Három láb, három zokni](SOCK-LAUNDRY/sock-laundry.md) | `SOCK-LAUNDRY` | kész |
| 12 | [Tower defense: Egyél még!](EAT-SOME-MORE/eat-some-more.md) | `EAT-SOME-MORE` | kész |
| 13 | [Pakliépítős: Nyugodj már békében!](REST-IN-PEACE/rest-in-peace.md) | `REST-IN-PEACE` | kész |
| 14 | [A Ködhágó 4.: a barlang mélye](MISTY-PASS-4/misty-pass-4.md) | `MISTY-PASS-4` | kész |
| | **Függelék** | | |
| A | [Exportálás: .exe a barátaidnak](SHARE-YOUR-GAME/share-your-game.md) | `SHARE-YOUR-GAME` | kész |

## Felhasznált anyagok

- **`icon.svg`** (minden projektben): a Godot Engine logója, © 2017 Andrea Calabró, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
- **EB Garamond** (`MISTY-PASS`, `MISTY-PASS-2`, `MISTY-PASS-3`, `MISTY-PASS-4`): betűtípus, © 2017 The EB Garamond Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Press Start 2P** (`PONG`): betűtípus, © 2012 The Press Start 2P Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Titan One** (`FLAPPY`): betűtípus, © 2011 Rodrigo Fuenzalida, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Jersey 10** (`SNAKE`): betűtípus, © 2023 The Soft Type Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Bungee** (`COW-INVADERS`): betűtípus, © 2023 The Bungee Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Mali** (`SLEEPING-HEDGEHOGS`): betűtípus, © 2018 The Mali Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Grenze Gotisch** (`LAST-CANDLE`, `REST-IN-PEACE`): betűtípus, © 2020 The Grenze Gotisch Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`, illetve `OFL-GrenzeGotisch.txt`).
- **Grandstander** (`RUNAWAY-EGGS`, `EAT-SOME-MORE`): betűtípus, © 2020 The Grandstander Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Baloo 2** (`SOCK-LAUNDRY`): betűtípus, © 2019 The Baloo 2 Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **Alegreya** (`REST-IN-PEACE`): betűtípus, © 2011 The Alegreya Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL-Alegreya.txt`).
- **VT323** (`SOCK-LAUNDRY`): betűtípus, © 2011 The VT323 Project Authors, SIL Open Font License 1.1. A licenc szövege a betűtípus mellett van (`OFL.txt`).
- **SRD 5.2.1** (`MISTY-PASS-2`, `MISTY-PASS-3`, `MISTY-PASS-4`): a kasztok, a képességek, a próbák és a harc szabályai, egyszerűsítve és magyarra fordítva. This work includes material from the System Reference Document 5.2.1 (“SRD 5.2.1”) by Wizards of the Coast LLC, available at https://www.dndbeyond.com/srd. The SRD 5.2.1 is licensed under the Creative Commons Attribution 4.0 International License, available at https://creativecommons.org/licenses/by/4.0/legalcode.
- **A traktor** (`COW-INVADERS`): [Kaszap Katinka](https://www.deviantart.com/auroradragonart) koncepciórajza alapján készült, személyes hozzájárulásával.
- Minden más rajz, hang és szöveg (a Ködhágó története és jelenetképei, a többi játék rajzai és hangjai) ehhez a jegyzethez készült. Az aknakereső záró dallama és a temetőben az elalvás hangja Johannes Brahms bölcsődala (1868), közkincs.

## A PDF elkészítése

Kell hozzá: Python 3, [pandoc](https://pandoc.org/), Node.js és [Playwright](https://playwright.dev/) (Chromiummal), valamint az [Inter](https://rsms.me/inter/) és a [JetBrains Mono](https://www.jetbrains.com/lp/mono/) betűtípus.

```sh
sh tools/build.sh 1
```

Az eredmény a `godot-games-part-1.pdf`: az I. rész fejezetei egy fájlban, borítóval. A II. és a III. részhez a végére `2`, illetve `3` kerül.

A Windowson indítható játékokat a `tools/export_games.py` készíti, a Godot saját exportjával. Mindegyik zipben ott van a Godot és a .NET licence is.

## Verziószámozás

- **1.0:** minden fejezet kész és lektorált.
- **0.N:** N a legutolsó kész fejezet sorszáma. A 0.14 a 0–14. fejezetet tartalmazza.
- **0.N.x:** javítás a meglévő fejezetekben.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

## Licenc

- **A jegyzet szövege, ábrái, valamint a játékok saját rajzai, hangjai, történetei és pályái** (a `.json` fájlok és a `levels.txt`): [Creative Commons Nevezd meg! – Ne add el! – Így add tovább! 4.0 Nemzetközi](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu) (CC BY-NC-SA 4.0). A teljes szöveg a [LICENSE](LICENSE) fájlban van.
- **A játékok kódja** (a projektmappák C#-fájljai és scene-jei): MIT, a szövege minden projektmappában ott van (`LICENSE-CODE`). A saját játékodhoz szabadon felhasználhatod.
- A fent felsorolt idegen anyagokra a saját licencük érvényes.
