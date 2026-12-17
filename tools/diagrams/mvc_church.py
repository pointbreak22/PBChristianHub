"""
Generates the diagram for the article "Какую церковь строит Бог — Model View Presenter, часть 4"
(public/images/articles/mvc-church.{ru,en}[.light].svg). Two levels: a renewed person (MVC #1) becomes
part of the Model ("people") of the Church, which follows the MVP form (Presenter instead of Controller).

Run:  python3 tools/diagrams/mvc_church.py
"""
from style import Canvas, write


def diagram(s, theme):
    c = Canvas(760, 910, theme, s["title"])
    c.frame(24, 24, 712, 424, s["church"])
    c.card(46, 76, 322, 180, "view", "View", s["view"])
    c.card(392, 76, 322, 180, "model", "Model", s["model"])
    c.card(219, 324, 322, 104, "presenter", "Presenter", s["presenter"])
    c.arrow([(392, 166), (374, 166)])
    c.arrow([(470, 324), (470, 264)], label=s["exec"], label_at=(560, 294), role="presenter")
    c.frame(110, 494, 540, 392, s["person"])
    c.card(130, 546, 240, 152, "view", "View", s["pView"])
    c.card(390, 546, 240, 152, s["soulRole"], s["soul"], s["pModel"])
    c.card(160, 730, 440, 130, "controller", s["spirit"], s["pCtrl"])
    c.arrow([(390, 622), (378, 622)])
    c.arrow([(600, 795), (640, 795), (640, 706)])
    c.arrow([(700, 494), (700, 264)], role="good", label=s["found"], label_at=(700, 466))
    return c


STAGE = {
    "ru": dict(title="MVP: какую церковь строит Бог", church="Церковь", person="Человек (MVC #1)",
               view=["Тело", "Иисуса Христа"], model=["Люди"], presenter=["Дух Святой"], exec="Исполнение",
               pView=["Иисус Христос"], soulRole="model", soul="Model · душа", pModel=["Слово Божие,", "единомыслие,", "единодушие"],
               spirit="Controller · дух", pCtrl=["Дух Божий (Мф. 10:20),", "появляется при рождении", "свыше (Ин. 3:3–5)"],
               found="фундамент"),
    "en": dict(title="MVP: the church God builds", church="Church", person="Human being (MVC #1)",
               view=["The body", "of Jesus Christ"], model=["People"], presenter=["The Holy Spirit"], exec="Fulfilment",
               pView=["Jesus Christ"], soulRole="model", soul="Model · soul", pModel=["The Word of God,", "one mind,", "one accord"],
               spirit="Controller · spirit", pCtrl=["The Spirit of God (Matt. 10:20),", "given at the new birth", "(John 3:3–5)"],
               found="foundation"),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-church.{lang}", lambda theme, spec=spec: diagram(spec, theme))
