"""A kész játékokból Windowson indítható csomagot készít, játékonként egy zipet a release mappába.
Használat: GODOT=<a Godot .NET-es változata> python3 tools/export_games.py <verzió> [játék...]
Kell hozzá az export template (Editor > Manage Export Templates…). A projektek a legutóbbi commitból készülnek."""
import os
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
GAMES_DIR = ROOT / "tools/games"
LICENSES_DIR = ROOT / "SHARE-YOUR-GAME/licenses"
TRIMMING = ROOT / "SHARE-YOUR-GAME/trimming/Directory.Build.props"
GODOT = os.environ.get("GODOT", "godot")

# mappa: (a program neve, cím, irányítás)
# A Ködhágóból csak a legújabb rész kell: abban az előzőek is benne vannak.
GAMES = {
    "MISTY-PASS-4/misty-pass-4": ("MistyPass", "A Ködhágó", "Egér: kattints a választásodra. Barlangban nyilak vagy WASD: lépés."),
    "PONG/pong": ("Pong", "Pong", "Szóköz: adogatás. Bal ütő: W és S, jobb ütő: fel és le nyíl.\r\n"
                  "Amelyik ütőhöz senki sem nyúl, azt a gép mozgatja."),
    "FLAPPY/flappy": ("Flappy", "Flappy", "Szóköz vagy kattintás: szárnycsapás."),
    # Snake.exe néven a próbagépen korlátlan képfrissítéssel futott a játék, más néven nem.
    # Valószínűleg a videokártya meghajtója kezeli külön ezt a fájlnevet.
    "SNAKE/snake": ("SnakeGame", "Snake", "Nyilak vagy WASD: fordulás. Szóköz: indítás, szünet, folytatás.\r\n"
                    "Indítás előtt és szünetben a nyilakkal kinézetet választasz."),
    "COW-INVADERS/cow-invaders": ("CowInvaders", "Nem adjuk Riskát!", "Nyilak vagy A és D: gurulás. Szóköz: kukorica. Enter: indítás."),
    "SLEEPING-HEDGEHOGS/sleeping-hedgehogs": ("SleepingHedgehogs", "Pszt, alszanak!", "Bal gomb: gereblye. Jobb gomb: tábla."),
    "LAST-CANDLE/last-candle": ("LastCandle", "Csonkig égve", "Nyilak vagy WASD: mozgás. Esc: szünet. Enter: indítás, folytatás."),
    "RUNAWAY-EGGS/runaway-eggs": ("RunawayEggs", "Elgurult a tojás!", "Nyilak vagy WASD: lépés. Z: vissza. R: elölről. Esc: pályák."),
    "SOCK-LAUNDRY/sock-laundry": ("SockLaundry", "Három láb, három zokni", "Egér: húzd a zoknit a szomszédja helyére."),
    "EAT-SOME-MORE/eat-some-more": ("EatSomeMore", "Egyél még!", "Bal gomb: kártya, mező, nagymama. Jobb gomb: mégsem."),
    "REST-IN-PEACE/rest-in-peace": ("RestInPeace", "Nyugodj már békében!", "Egér: a lapot felfelé húzva játszod ki. A jelvények és a lapok fölött megállva magyarázat jelenik meg."),
}

SRD = ("Szabályok: This work includes material from the System Reference Document 5.2.1 (“SRD 5.2.1”) by Wizards of the "
       "Coast LLC, available at https://www.dndbeyond.com/srd. The SRD 5.2.1 is licensed under the Creative Commons "
       "Attribution 4.0 International License, available at https://creativecommons.org/licenses/by/4.0/legalcode. "
       "A szabályokat egyszerűsítve és magyarra fordítva használjuk.\r\n")

TRACTOR = ("A traktor Kaszap Katinka (https://www.deviantart.com/auroradragonart) koncepciórajza alapján készült, "
           "személyes hozzájárulásával.\r\n")

# ami csak egy-egy játék readme.txt fájljába kell
CREDITS = {"MistyPass": SRD, "CowInvaders": TRACTOR}

PRESET = """[preset.0]
name="Windows Desktop"
platform="Windows Desktop"
runnable=true
export_filter="all_resources"
include_filter="*.json, *.txt"

[preset.0.options]
binary_format/embed_pck=true
binary_format/architecture="x86_64"
application/modify_resources=true
application/file_version="{version}.0"
application/product_version="{version}.0"
application/product_name="{title}"
application/file_description="{title}"
application/copyright="Juhász Zoltán"
application/export_d3d12=2
dotnet/include_debug_symbols=false
"""

README = """{title} {version}

INDÍTÁS
Csomagold ki a zip teljes tartalmát, és indítsd el a {name}.exe fájlt. Telepíteni nem kell.
A mellette lévő data_… mappára szüksége van, ne mozgasd el mellőle.

Az első indításkor a Windows figyelmeztethet, hogy ismeretlen a kiadó, mert a programnak nincs
digitális aláírása. További információ > Futtatás mindenképpen.

IRÁNYÍTÁS
{controls}

A JEGYZET, AMELYBEN EZ A JÁTÉK LÉPÉSRŐL LÉPÉSRE ELKÉSZÜL
https://github.com/JuhaszZoltan/GodotGames2027

LICENC
A játék kódja: MIT (licenses mappa, LICENSE-CODE). A rajzok, a hangok és a szövegek: CC BY-NC-SA 4.0,
https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu
A Godot Engine, a .NET és a betűtípus licence szintén a licenses mappában van.
Godot-logó az induláskor: © 2017 Andrea Calabró, CC BY 4.0.
{credits}"""


def run(*command, cwd=None):
    result = subprocess.run(command, cwd=cwd, text=True, capture_output=True, check=False)
    return result.returncode, result.stdout + result.stderr


def export(folder, version, work):
    name, title, controls = GAMES[folder]
    project, package = work / name / "project", work / name / "package"
    project.mkdir(parents=True)
    package.mkdir()
    archive = work / name / "source.tar"
    subprocess.run(["git", "archive", "-o", archive, f"HEAD:{folder}"], cwd=ROOT, check=True)
    shutil.unpack_archive(archive, project, filter="data")
    # az .exe ikonja és az ablak címe a játéké (a folytatások sorszáma nélkül)
    icon = re.sub(r"-\d+$", "", folder.split("/")[1])
    shutil.copy(GAMES_DIR / f"{icon}.svg", project / "icon.svg")
    settings = project / "project.godot"
    text = settings.read_text(encoding="utf-8")
    # A képfrissítést a V-Sync köti a monitorhoz. Ha a videokártya meghajtója kikapcsolja, a felső korlát akkor is véd.
    text = re.sub(r'config/name=".*"', f'config/name="{title}"\nrun/max_fps=240', text)
    settings.write_text(text, encoding="utf-8", newline="\n")
    (project / "export_presets.cfg").write_text(PRESET.format(version=version, title=title), encoding="utf-8")

    # A .NET nem használt része kimarad (A.8.), így a zip harmadával kisebb. Kiadás előtt minden játékot végig kell próbálni.
    shutil.copy(TRIMMING, project)

    code, log = run("dotnet", "build", "-v", "q", cwd=project)
    if code == 0:
        code, log = run(GODOT, "--headless", "--path", project, "--import")
        code, log = run(GODOT, "--headless", "--path", project, "--export-release", "Windows Desktop", package / f"{name}.exe")
    if code != 0 or not (package / f"{name}.exe").exists():
        sys.exit(f"{name}: sikertelen export\n{log}")

    shutil.copytree(LICENSES_DIR, package / "licenses")
    shutil.copy(project / "LICENSE-CODE", package / "licenses")
    for font_license in project.glob("fonts/OFL*.txt"):
        shutil.copy(font_license, package / f"licenses/font-{font_license.name.lower()}")
    readme = README.format(name=name, title=title, version=version, controls=controls,
                           credits=CREDITS.get(name, ""))
    (package / "readme.txt").write_text(readme.replace("\r\n", "\n"), encoding="utf-8", newline="\r\n")
    target = ROOT / "release" / f"{name}-v{version}-win-x64"
    shutil.make_archive(str(target), "zip", package)
    print(f"{target.name}.zip  {Path(f'{target}.zip').stat().st_size / 1e6:.0f} MB")


version, chosen = sys.argv[1], sys.argv[2:]
(ROOT / "release").mkdir(exist_ok=True)
with tempfile.TemporaryDirectory() as temporary:
    for game in GAMES:
        if not chosen or GAMES[game][0] in chosen:
            export(game, version, Path(temporary))
