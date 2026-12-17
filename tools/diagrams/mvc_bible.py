"""
Generates the MVC diagrams for the article "Model View Controller и Библия"
(public/images/articles/mvc-bible-*.{ru,en}.svg). One template, several stages —
only the text in the blocks changes, as in the author's video.

Run:  python3 tools/diagrams/mvc_bible.py
"""
from html import escape
from pathlib import Path

OUT = Path(__file__).resolve().parents[2] / "Client/pbchristian-client/public/images/articles"

# draw.io palette
VIEW = ("#d5e8d4", "#82b366", "#2d4a24")
MODEL = ("#dae8fc", "#6c8ebf", "#1f3b63")
CTRL = ("#fff2cc", "#d6b656", "#5c4a12")
EXT = ("#f5f5f5", "#666666", "#333333")


def lines(x, y, items, size, color, gap=None, weight="normal"):
    gap = gap or round(size * 1.35)
    out = []
    for i, t in enumerate(items):
        out.append(f'<text x="{x}" y="{y + i * gap}" text-anchor="middle" font-size="{size}" '
                   f'font-weight="{weight}" fill="{color}">{escape(t)}</text>')
    return "\n  ".join(out)


def block(x, y, w, h, palette, title, items):
    fill, stroke, ink = palette
    n = len(items)
    size = 20 if n <= 2 else 17 if n <= 4 else 14
    gap = round(size * 1.35)
    top = y + 34 + max(0, (h - 34 - n * gap) // 2) + size - 4
    return f'''<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="10" fill="{fill}" stroke="{stroke}" stroke-width="2" stroke-dasharray="8 5"/>
  <text x="{x + w / 2}" y="{y + 26}" text-anchor="middle" font-size="16" font-weight="bold" fill="{stroke}">{title}</text>
  {lines(x + w / 2, top, items, size, ink, gap)}'''


def diagram(s):
    ext = s.get("ext")
    height = 560 if ext else 440
    parts = [f'''<svg xmlns="http://www.w3.org/2000/svg" width="760" height="{height}" viewBox="0 0 760 {height}" font-family="Helvetica, Arial, sans-serif">
  <title>{escape(s["title"])}</title>
  <defs>
    <marker id="arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse">
      <path d="M0,0 L10,5 L0,10 z" fill="#c0392b"/>
    </marker>
  </defs>
  <rect width="760" height="{height}" fill="#ffffff"/>
  <rect x="30" y="20" width="700" height="400" rx="12" fill="#fbfbfb" stroke="#4a90a4" stroke-width="2.5"/>
  <text x="52" y="50" font-size="17" fill="#4a90a4"><tspan font-weight="bold">Object</tspan>  {escape(s["object"])}</text>''',
             block(55, 68, 300, 190, VIEW, "View", s["view"]),
             block(405, 68, 300, 190, MODEL, "Model", s["model"]),
             block(230, 295, 300, 105, CTRL, "Controller", s["controller"]),
             # Model -> View, Controller -> Model
             '<line x1="405" y1="200" x2="359" y2="200" stroke="#c0392b" stroke-width="3" marker-end="url(#arrow)"/>',
             '<line x1="500" y1="295" x2="530" y2="262" stroke="#c0392b" stroke-width="3" marker-end="url(#arrow)"/>']
    if ext:
        fill, stroke, ink = EXT
        parts.append(f'''<rect x="230" y="455" width="300" height="80" rx="10" fill="{fill}" stroke="{stroke}" stroke-width="2"/>
  <text x="380" y="480" text-anchor="middle" font-size="15" font-weight="bold" fill="{stroke}">{escape(s["extLabel"])}</text>
  {lines(380, 507, ext, 17 if len(ext) == 1 else 15, ink)}
  <line x1="380" y1="455" x2="380" y2="404" stroke="#c0392b" stroke-width="3" marker-end="url(#arrow)"/>''')
    parts.append("</svg>\n")
    return "\n  ".join(parts)


STAGES = {
    "tree": {
        "ru": dict(title="MVC: дерево", object="Дерево", view=["Дерево", "→ Доски", "→ Стол"], model=["Структура", "древесины"],
                   controller=["Дерево"], extLabel="Object 2", ext=["Топор"]),
        "en": dict(title="MVC: a tree", object="Tree", view=["Tree", "→ Boards", "→ Table"], model=["Structure", "of the wood"],
                   controller=["Tree"], extLabel="Object 2", ext=["Axe"]),
    },
    "bronze": {
        "ru": dict(title="MVC: бронзовые часы", object="Бронзовые часы", view=["Часы"], model=["Медь", "+ олово"], controller=["Бронза"]),
        "en": dict(title="MVC: a bronze clock", object="Bronze clock", view=["Clock"], model=["Copper", "+ tin"], controller=["Bronze"]),
    },
    "water": {
        "ru": dict(title="MVC: вода", object="Вода", view=["Лёд", "Вода", "Пар"], model=["Атомы водорода", "и кислорода (H₂O)"],
                   controller=["Вода"], extLabel="Воздействие", ext=["Холод / тепло"]),
        "en": dict(title="MVC: water", object="Water", view=["Ice", "Water", "Steam"], model=["Hydrogen and", "oxygen atoms (H₂O)"],
                   controller=["Water"], extLabel="Influence", ext=["Cold / heat"]),
    },
    "computer": {
        "ru": dict(title="MVC: компьютер", object="Компьютер", view=["Корпус", "и рабочий стол"], model=["Операционная система", "(хранит информацию)"],
                   controller=["Электричество"], extLabel="Object 2", ext=["Другой компьютер"]),
        "en": dict(title="MVC: a computer", object="Computer", view=["Case", "and desktop"], model=["Operating system", "(stores information)"],
                   controller=["Electricity"], extLabel="Object 2", ext=["Another computer"]),
    },
    "human": {
        "ru": dict(title="MVC: человек", object="Человек", view=["Тело", "(и одежда)"], model=["Душа:", "чувства, эмоции,", "характер"],
                   controller=["Дух человека"], extLabel="С кем общается", ext=["Человек / сатана / Бог"]),
        "en": dict(title="MVC: a human being", object="Human being", view=["Body", "(and clothing)"], model=["Soul:", "feelings, emotions,", "character"],
                   controller=["Human spirit"], extLabel="Whom they talk with", ext=["A person / Satan / God"]),
    },
    "god": {
        "ru": dict(title="MVC: Бог", object="Бог",
                   view=["Слово — Сын", "Сын Человеческий, Учитель,", "Агнец, Пророк, Мессия,", "облако, голос с неба,", "голубь, ангелы…"],
                   model=["Отец", "Яхве, Эль-Шаддай,", "Яхве-Рафа, Эль-Рои…"], controller=["Святой Дух"]),
        "en": dict(title="MVC: God", object="God",
                   view=["The Word — the Son", "Son of Man, Teacher,", "Lamb, Prophet, Messiah,", "cloud, voice from heaven,", "dove, angels…"],
                   model=["The Father", "Yahweh, El Shaddai,", "Yahweh Rapha, El Roi…"], controller=["The Holy Spirit"]),
    },
}

if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for name, langs in STAGES.items():
        for lang, s in langs.items():
            (OUT / f"mvc-bible-{name}.{lang}.svg").write_text(diagram(s), encoding="utf-8")
    print("written to", OUT)
