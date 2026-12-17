"""
Generates the diagram for the article "Как работает грех — Model View Controller и человек, часть 2"
(public/images/articles/mvc-sin.{ru,en}.svg). Same draw.io template as mvc_bible.py, but the
controller holds several spirits and the outside world is split into the world and the Church.

Run:  python3 tools/diagrams/mvc_sin.py
"""
from html import escape

from mvc_bible import CTRL, MODEL, OUT, VIEW, block, lines

WORLD = ("#f8cecc", "#b85450", "#5a1f1d")
CHURCH = ("#e1d5e7", "#9673a6", "#3d2a4a")


def ext_box(x, y, w, h, palette, title, items):
    fill, stroke, ink = palette
    return f'''<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="10" fill="{fill}" stroke="{stroke}" stroke-width="2"/>
  <text x="{x + w / 2}" y="{y + 26}" text-anchor="middle" font-size="16" font-weight="bold" fill="{stroke}">{escape(title)}</text>
  {lines(x + w / 2, y + 56, items, 15, ink)}'''


def arrow(x1, y1, x2, y2):
    return (f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="#c0392b" stroke-width="3" '
            f'marker-end="url(#arrow)"/>')


def diagram(s):
    h = 620
    return "\n  ".join([
        f'''<svg xmlns="http://www.w3.org/2000/svg" width="760" height="{h}" viewBox="0 0 760 {h}" font-family="Helvetica, Arial, sans-serif">
  <title>{escape(s["title"])}</title>
  <defs>
    <marker id="arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse">
      <path d="M0,0 L10,5 L0,10 z" fill="#c0392b"/>
    </marker>
  </defs>
  <rect width="760" height="{h}" fill="#ffffff"/>
  <rect x="30" y="20" width="700" height="430" rx="12" fill="#fbfbfb" stroke="#4a90a4" stroke-width="2.5"/>
  <text x="52" y="50" font-size="17" fill="#4a90a4"><tspan font-weight="bold">Object</tspan>  {escape(s["object"])}</text>''',
        block(45, 68, 320, 200, VIEW, "View", s["view"]),
        block(395, 68, 320, 200, MODEL, "Model", s["model"]),
        block(230, 300, 300, 135, CTRL, "Controller", s["controller"]),
        arrow(395, 168, 369, 168),            # Model -> View
        arrow(500, 300, 530, 272),            # Controller -> Model
        f'<text x="380" y="598" text-anchor="middle" font-size="15" font-style="italic" fill="#555">{escape(s["extLabel"])}</text>',
        ext_box(45, 475, 320, 100, WORLD, s["worldTitle"], s["world"]),
        ext_box(395, 475, 320, 100, CHURCH, s["churchTitle"], s["church"]),
        arrow(300, 475, 300, 439),            # world -> controller
        arrow(460, 475, 460, 439),            # church -> controller
        "</svg>\n",
    ])


STAGE = {
    "ru": dict(title="MVC: как работает грех", object="Человек",
               view=["Тело:", "разрушается или", "работает «по сценарию»", "духов в человеке"],
               model=["Душа:", "без Духа Божьего", "в ней формируется грех", "и она разрушается"],
               controller=["Дух человека", "Дух Божий", "другие духи"],
               extLabel="Внешняя среда — зависит от выбора человека",
               worldTitle="Мир", world=["всадники Апокалипсиса", "и другие духи"],
               churchTitle="Церковь", church=["Бог"]),
    "en": dict(title="MVC: how sin works", object="Human being",
               view=["Body:", "is destroyed or", "runs to the \"script\"", "of the spirits within"],
               model=["Soul:", "without the Spirit of God", "sin forms in it", "and it is destroyed"],
               controller=["The human spirit", "The Spirit of God", "other spirits"],
               extLabel="The outside world — depends on each person's choice",
               worldTitle="The world", world=["the horsemen of the Apocalypse", "and other spirits"],
               churchTitle="The Church", church=["God"]),
}

if __name__ == "__main__":
    for lang, s in STAGE.items():
        path = OUT / f"mvc-sin.{lang}.svg"
        path.write_text(diagram(s), encoding="utf-8")
        print("written", path)
