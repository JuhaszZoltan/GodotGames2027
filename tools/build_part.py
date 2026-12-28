"""Egy rész fejezeteit fűzi össze a PDF-hez. Használat: python3 tools/build_part.py <rész> <ki.md>
A fejezetek a saját mappájukban maradnak, a képek útvonala elé kerül a mappa neve."""
import re
import sys
from pathlib import Path

PARTS = {
    "1": ["FIRST-STEPS/first-steps.md", "MISTY-PASS/misty-pass.md", "PONG/pong.md",
          "FLAPPY/flappy.md", "SNAKE/snake.md", "MISTY-PASS-2/misty-pass-2.md"],
}
ROOT = Path(__file__).resolve().parent.parent
part, target = sys.argv[1], Path(sys.argv[2])


def outside_code(text, change):
    """A változtatást csak a kódblokkokon kívülre alkalmazza."""
    pieces = re.split(r"(?ms)^(```.*?^```$)", text)
    return "".join(p if p.startswith("```") else change(p) for p in pieces)


chapters, rows = [], []
for path in PARTS[part]:
    text = (ROOT / path).read_text(encoding="utf-8").strip()
    folder = path.split("/")[0]
    number, title = re.match(r"# (\d+)\. (.*)", text).groups()
    text = re.sub(r"\A(# .*)", rf"\1 {{#ch-{number}}}", text)
    # a képernyőképek vékony keretet kapnak, a két nagy folyamatábra egy teljes oldalt
    text = re.sub(r"(?m)^(!\[.*\]\(img/\S+\.png\))$", r"\1{.shot}", text)
    text = re.sub(r"(?m)^(!\[.*\]\(img/story-chart\S*\.svg\))$", r"\1{.chart}", text)
    chapters.append(outside_code(text, lambda t: re.sub(r"\]\((?!https?:|#)([^)]+)\)", rf"]({folder}/\1)", t)))
    rows.append(f"| {number}. | [{title}](#ch-{number}) | `{folder}` |")

readme = (ROOT / "README.md").read_text(encoding="utf-8")
used = re.search(r"(?ms)^## Felhasznált anyagok\n(.*?)^## ", readme)[1].strip()
license_part = "## Felhasznált anyagok\n\n" + used + "\n\nA jegyzet szövege, ábrái, valamint a játékok saját rajzai, hangjai és történetei: CC BY-NC-SA 4.0. A játékok kódjának licence (MIT) a projektmappákban van."

intro = (ROOT / f"tools/part-{part}.md").read_text(encoding="utf-8")
intro = intro.replace("{{chapters}}", "| | Fejezet | A projekt mappája |\n|---|---|---|\n" + "\n".join(rows)).replace("{{license}}", license_part)
target.write_text(intro.strip() + "\n\n" + "\n\n".join(chapters) + "\n", encoding="utf-8")
