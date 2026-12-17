"""
Generates the diagram for the article "Model View Controller и строение человека" (part 1)
(public/images/articles/mvc-human.{ru,en}[.light].svg).

Run:  python3 tools/diagrams/mvc_human.py
"""
from style import Canvas, write


def diagram(s, theme):
    c = Canvas(760, 528, theme, s["title"])
    c.card(500, 24, 236, 70, "external", s["ext"], [s["extText"]], size=14)
    c.frame(24, 110, 712, 394, s["object"])
    c.card(46, 162, 322, 130, "model", "Model", s["model"])
    c.card(392, 162, 322, 130, "view", "View", s["view"])
    c.card(46, 356, 668, 124, "controller", "Controller", s["ctrl"])
    c.arrow([(618, 94), (618, 156)])
    c.arrow([(553, 292), (553, 350)], label=s["info"], label_at=(636, 322))
    c.arrow([(207, 356), (207, 298)], label=s["affects"], label_at=(345, 326))
    return c


STAGE = {
    "ru": dict(title="Model View Controller и строение человека", object="Человек", ext="Внешняя среда", extText="мир и люди вокруг",
               model=["Душа:", "чувства и эмоции"], view=["Тело:", "видно всем,", "взаимодействует с миром"],
               ctrl=["Дух человека / Дух Божий", "обрабатывает информацию из внешней среды"],
               info="информация", affects="влияет на внутреннее состояние"),
    "en": dict(title="Model View Controller and the structure of a human being", object="Human being", ext="The outside world",
               extText="the world and people around", model=["Soul:", "feelings and emotions"],
               view=["Body:", "seen by everyone,", "interacts with the world"],
               ctrl=["The human spirit / the Spirit of God", "processes information from outside"],
               info="information", affects="shapes the inner state"),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-human.{lang}", lambda theme, spec=spec: diagram(spec, theme))
