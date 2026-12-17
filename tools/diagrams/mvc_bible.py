"""
Generates the MVC diagrams for the article "Model View Controller и Библия"
(public/images/articles/mvc-bible-*.{ru,en}.svg). One template, several stages —
only the text in the blocks changes, as in the author's video.

Run:  python3 tools/diagrams/mvc_bible.py
"""
from style import Canvas, write


def diagram(s, theme):
    ext = s.get("ext")
    bh = s.get("blockH", 180)                    # View/Model card height; taller for long lists
    top = 76
    ctrl_y = top + bh + 48
    frame_bottom = ctrl_y + 110 + 26
    height = frame_bottom + (36 + 96 + 24 if ext else 24)
    c = Canvas(760, height, theme, s["title"])
    c.frame(24, 24, 712, frame_bottom - 24, s["object"])
    c.card(46, top, 322, bh, "view", "View", s["view"])
    c.card(392, top, 322, bh, "model", "Model", s["model"])
    c.card(219, ctrl_y, 322, 110, "controller", "Controller", s["controller"])
    c.arrow([(392, top + bh / 2), (374, top + bh / 2)])                                   # Model -> View
    c.arrow([(541, ctrl_y + 55), (600, ctrl_y + 55), (600, top + bh + 8)])               # Controller -> Model
    if ext:
        ey = frame_bottom + 36
        c.card(219, ey, 322, 96, "external", s["extLabel"], ext)
        c.arrow([(380, ey), (380, ctrl_y + 118)])
    return c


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
        "ru": dict(title="MVC: Бог", object="Бог", blockH=360,
                   view=["Слово (Откр. 19:13)", "Плоть Иисуса (Ин. 1:14)", "Сын (Лк. 1:35)", "Сын Человеческий", "(Дан. 7:13; Мф. 16:13)",
                         "Адонай (Пс. 109:1)", "Учитель (Ин. 13:13)", "Агнец (Ин. 1:29)", "Пророк (Мф. 21:11)", "Мессия (Ин. 1:41)", "Некто (Быт. 32:24–28)", "Подобный сыну Божию (Дан. 3:25)",
                         "Облако (Исх. 40:38)", "Голос с неба (Мф. 3:17)", "Дух в виде голубя (Мф. 3:16)", "Мелхиседек (Евр. 7:1–3)"],
                   model=["Отец (Втор. 32:6)", "Дух (Ин. 4:24)", "Святый (Ис. 57:15)", "Яхве (Исх. 3:15)", "Эль-Шаддай — Бог Всемогущий",
                          "(Быт. 17:1)", "Рафа-эль — Бог-целитель", "(Исх. 15:26)", "Эль-Рои — Бог видящий", "(Быт. 16:13)"],
                   controller=["Дух Святой"]),
        "en": dict(title="MVC: God", object="God", blockH=360,
                   view=["The Word (Rev. 19:13)", "The flesh of Jesus (John 1:14)", "The Son (Luke 1:35)", "Son of Man",
                         "(Dan. 7:13; Matt. 16:13)", "Adonai (Ps. 110:1)", "Teacher (John 13:13)", "Lamb (John 1:29)", "Prophet (Matt. 21:11)", "Messiah (John 1:41)", "A man (Gen. 32:24–28)",
                         "Like the Son of God (Dan. 3:25)", "The cloud (Ex. 40:38)", "Voice from heaven (Matt. 3:17)",
                         "Spirit like a dove (Matt. 3:16)", "Melchizedek (Heb. 7:1–3)"],
                   model=["Father (Deut. 32:6)", "Spirit (John 4:24)", "Holy (Isa. 57:15)", "Yahweh (Ex. 3:15)", "El Shaddai — God Almighty",
                          "(Gen. 17:1)", "Rapha-El — God who heals", "(Ex. 15:26)", "El Roi — the God who sees", "(Gen. 16:13)"],
                   controller=["The Holy Spirit"]),
    },
}

if __name__ == "__main__":
    for key, langs in STAGES.items():
        for lang, spec in langs.items():
            write(f"mvc-bible-{key}.{lang}", lambda theme, spec=spec: diagram(spec, theme))
