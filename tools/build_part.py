"""Egy rész fejezeteit fűzi össze a PDF-hez. Használat: python3 tools/build_part.py <rész> <ki.md>
A fejezetek a saját mappájukban maradnak, a képek útvonala elé kerül a mappa neve."""
import posixpath
import re
import sys
from pathlib import Path

PARTS = {
    "1": ["FIRST-STEPS/first-steps.md", "MISTY-PASS/misty-pass.md", "PONG/pong.md",
          "FLAPPY/flappy.md", "SNAKE/snake.md", "MISTY-PASS-2/misty-pass-2.md",
          "SHARE-YOUR-GAME/share-your-game.md"],
    "2": ["COW-INVADERS/cow-invaders.md", "SLEEPING-HEDGEHOGS/sleeping-hedgehogs.md",
          "LAST-CANDLE/last-candle.md", "RUNAWAY-EGGS/runaway-eggs.md", "MISTY-PASS-3/misty-pass-3.md"],
    "3": ["SOCK-LAUNDRY/sock-laundry.md", "EAT-SOME-MORE/eat-some-more.md",
          "REST-IN-PEACE/rest-in-peace.md", "MISTY-PASS-4/misty-pass-4.md"],
}
# A legmagasabb folyamatábra egy lapon olvashatatlanul apró lenne: a PDF-ben két oldalra kerül,
# és a szekér mindkettőn rajta van. A számok az ábra y koordinátái: mettől meddig.
SPLIT_CHARTS = {"story-chart-3.svg": [(0, 1392), (1304, 2730)]}
ROOT = Path(__file__).resolve().parent.parent
part, target = sys.argv[1], Path(sys.argv[2])


def split_chart(match):
    """Egy magas ábra helyére a szeletei kerülnek, külön fájlban a cél mellett."""
    title, name = match.groups()
    if name not in SPLIT_CHARTS:
        return match[0]
    svg, images = (ROOT / folder / "img" / name).read_text(encoding="utf-8"), []
    for index, (top, bottom) in enumerate(SPLIT_CHARTS[name], 1):
        piece = target.with_name(f"{target.stem}-{index}.svg")
        size = rf'viewBox="0 {top} \1 {bottom - top}" width="\1" height="{bottom - top}"'
        piece.write_text(re.sub(r'viewBox="0 0 (\d+) \d+" width="\d+" height="\d+"', size, svg, count=1), encoding="utf-8")
        images.append(f"![{title} ({index}/{len(SPLIT_CHARTS[name])})](../{piece.name}){{.chart .piece-{index}}}")
    return "\n\n".join(images)


def outside_code(text, change):
    """A változtatást csak a kódblokkokon kívülre alkalmazza."""
    pieces = re.split(r"(?ms)^(```.*?^```$)", text)
    return "".join(p if p.startswith("```") else change(p) for p in pieces)


def repo_link(match):
    """Ami a mintaprojekt egyik fájljára mutat, az a PDF-ben a kiadás címkéjére visz: mappára tree, fájlra blob."""
    path = posixpath.normpath(match[2])
    if not (ROOT / path).exists():
        sys.exit(f"nincs ilyen fájl: {path}")
    return f"[{match[1]}]({REPO}/{'tree' if (ROOT / path).is_dir() else 'blob'}/v{VERSION}/{path})"


REPO = "https://github.com/JuhaszZoltan/GodotGames2027"
VERSION = re.search(r"(?m)^## \[(\d+\.\d+\.\d+)\]", (ROOT / "CHANGELOG.md").read_text(encoding="utf-8"))[1]
chapters, rows = [], []
for path in PARTS[part]:
    text = (ROOT / path).read_text(encoding="utf-8").strip()
    folder = path.split("/")[0]
    number, title = re.match(r"# (\d+|[A-Z])\. (.*)", text).groups()
    text = re.sub(r"\A(# .*)", rf"\1 {{#ch-{number}}}", text)
    # a képernyőképek vékony keretet kapnak, a két nagy folyamatábra egy teljes oldalt
    text = re.sub(r"(?m)^(!\[.*\]\(img/\S+\.png\))$", r"\1{.shot}", text)
    text = re.sub(r"(?m)^!\[(.*)\]\(img/(story-chart\S*\.svg)\)$", split_chart, text)
    text = re.sub(r"(?m)^(!\[.*\]\(img/story-chart\S*\.svg\))$", r"\1{.chart}", text)
    # a táblázatok számpárjai (Position, Size) egy sorban maradnak
    text = re.sub(r"(?<=\| )(`-?\d+`, `-?\d+`)(?= \|)", r"[\1]{.pair}", text)
    text = outside_code(text, lambda t: re.sub(r"\]\((?!https?:|#)([^)]+)\)", rf"]({folder}/\1)", t))
    chapters.append(outside_code(text, lambda t: re.sub(r"(?<!!)\[([^\[\]]*)\]\((?!https?:|#)([^)\s]+)\)", repo_link, t)))
    rows.append(f"| {number}. | [{title}](#ch-{number}) | `{folder}` |")

readme = (ROOT / "README.md").read_text(encoding="utf-8")
used = re.search(r"(?ms)^## Felhasznált anyagok\n(.*?)^## ", readme)[1].strip()
# csak az ebben a részben használt anyagok kellenek: ha egy sor mappákat sorol fel, legyen köztük idevaló
folders = {path.split("/")[0] for path in PARTS[part]}
all_folders = {path.split("/")[0] for paths in PARTS.values() for path in paths}
lines = []
for line in used.splitlines():
    named = set(re.findall(r"`([A-Z0-9-]+)`", line)) & all_folders
    if not named or named & folders:
        for other in named - folders:
            line = line.replace(f", `{other}`", "").replace(f"`{other}`, ", "")
        lines.append(line)
used = "\n".join(lines)
license_part = "## Felhasznált anyagok\n\n" + used + "\n\nA jegyzet szövege, ábrái, valamint a játékok saját rajzai, hangjai és történetei: CC BY-NC-SA 4.0. A játékok kódjának licence (MIT) a projektmappákban van."

intro = (ROOT / f"tools/part-{part}.md").read_text(encoding="utf-8")
intro = intro.replace("{{chapters}}", "| | Fejezet | A projekt mappája |\n|---|---|---|\n" + "\n".join(rows)).replace("{{license}}", license_part)
target.write_text(intro.strip() + "\n\n" + "\n\n".join(chapters) + "\n", encoding="utf-8")
