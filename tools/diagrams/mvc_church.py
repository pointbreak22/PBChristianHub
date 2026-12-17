"""
Generates the diagram for the article "Какую церковь строит Бог — Model View Presenter, часть 4"
(public/images/articles/mvc-church.{ru,en}.svg). Two levels: a renewed person (MVC #1) becomes
part of the Model ("people") of the Church, which follows the MVP form (Presenter instead of Controller).

Run:  python3 tools/diagrams/mvc_church.py
"""
from html import escape

from mvc_bible import CTRL, MODEL, OUT, VIEW, block

RED = "#c0392b"
GREEN = "#2e9e44"


def arrow(x1, y1, x2, y2, color=RED, mid="arrow"):
    return (f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{color}" stroke-width="3" '
            f'marker-end="url(#{mid})"/>')


def obj(x, y, w, h, label):
    return (f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="12" fill="#fbfbfb" stroke="#4a90a4" stroke-width="2.5"/>\n'
            f'  <text x="{x + 22}" y="{y + 30}" font-size="17" fill="#4a90a4"><tspan font-weight="bold">Object</tspan>  {escape(label)}</text>')


def diagram(s):
    h = 850
    return "\n  ".join([
        f'''<svg xmlns="http://www.w3.org/2000/svg" width="760" height="{h}" viewBox="0 0 760 {h}" font-family="Helvetica, Arial, sans-serif">
  <title>{escape(s["title"])}</title>
  <defs>
    <marker id="arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse">
      <path d="M0,0 L10,5 L0,10 z" fill="{RED}"/>
    </marker>
    <marker id="arrowG" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse">
      <path d="M0,0 L10,5 L0,10 z" fill="{GREEN}"/>
    </marker>
  </defs>
  <rect width="760" height="{h}" fill="#ffffff"/>''',
        obj(30, 20, 700, 400, s["church"]),
        block(45, 68, 320, 190, VIEW, "View", s["view"]),
        block(395, 68, 320, 190, MODEL, "Model", s["model"]),
        block(230, 300, 300, 105, CTRL, "Presenter", s["presenter"]),
        arrow(395, 163, 369, 163),
        arrow(470, 300, 470, 263),
        f'<text x="480" y="288" font-size="14" font-style="italic" font-weight="bold" fill="{RED}">{escape(s["exec"])}</text>',
        obj(130, 470, 500, 360, s["person"]),
        block(145, 518, 225, 150, VIEW, "View", s["pView"]),
        block(390, 518, 225, 150, MODEL, s["soul"], s["pModel"]),
        block(175, 690, 410, 125, CTRL, s["spirit"], s["pCtrl"]),
        arrow(390, 593, 374, 593),
        arrow(600, 690, 600, 672),
        arrow(660, 470, 660, 263, GREEN, "arrowG"),
        f'<text x="676" y="370" font-size="13" font-style="italic" fill="{GREEN}" transform="rotate(-90 676 370)" text-anchor="middle">{escape(s["found"])}</text>',
        "</svg>\n",
    ])


STAGE = {
    "ru": dict(title="MVP: какую церковь строит Бог", church="Церковь", person="Человек (MVC #1)",
               view=["Тело", "Иисуса Христа"], model=["Люди"], presenter=["Дух Святой"], exec="Исполнение",
               pView=["Иисус Христос"], soul="Model (душа)", pModel=["Слово Божие,", "единомыслие,", "единодушие"],
               spirit="Controller (дух)", pCtrl=["Дух Божий (Мф. 10:20),", "появляется при рождении", "свыше (Ин. 3:3–5)"],
               found="прочный фундамент"),
    "en": dict(title="MVP: the church God builds", church="Church", person="Human being (MVC #1)",
               view=["The body", "of Jesus Christ"], model=["People"], presenter=["The Holy Spirit"], exec="Fulfilment",
               pView=["Jesus Christ"], soul="Model (soul)", pModel=["The Word of God,", "one mind,", "one accord"],
               spirit="Controller (spirit)", pCtrl=["The Spirit of God (Matt. 10:20),", "given when one is born", "again (John 3:3–5)"],
               found="a firm foundation"),
}

if __name__ == "__main__":
    for lang, s in STAGE.items():
        path = OUT / f"mvc-church.{lang}.svg"
        path.write_text(diagram(s), encoding="utf-8")
        print("written", path)
