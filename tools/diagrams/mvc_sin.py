"""
Generates the diagram for the article "Как работает грех — Model View Controller и человек, часть 2"
(public/images/articles/mvc-sin.{ru,en}[.light].svg). The controller holds several spirits and the
outside world is split into the world and the Church.

Run:  python3 tools/diagrams/mvc_sin.py
"""
from style import Canvas, write


def diagram(s, theme):
    c = Canvas(760, 650, theme, s["title"])
    c.frame(24, 24, 712, 420, s["object"])
    c.card(46, 76, 322, 196, "view", "View", s["view"])
    c.card(392, 76, 322, 196, "model", "Model", s["model"])
    c.card(219, 300, 322, 124, "controller", "Controller", s["controller"])
    c.arrow([(392, 174), (374, 174)])
    c.arrow([(541, 362), (600, 362), (600, 280)])
    c.card(46, 484, 322, 104, "world", s["worldTitle"], s["world"])
    c.card(392, 484, 322, 104, "church", s["churchTitle"], s["church"])
    c.arrow([(300, 484), (300, 432)], role="world")
    c.arrow([(460, 484), (460, 432)], role="church")
    c.caption(380, 622, s["extLabel"])
    return c


STAGE = {
    "ru": dict(title="MVC: как работает грех", object="Человек",
               view=["Тело:", "разрушается или", "работает «по сценарию»", "духов в человеке"],
               model=["Душа:", "без Духа Божьего", "в ней формируется грех", "и она разрушается"],
               controller=["Дух человека", "Дух Божий", "другие духи"],
               extLabel="Внешняя среда — зависит от выбора человека",
               worldTitle="Мир", world=["всадники Апокалипсиса", "и другие духи"],
               churchTitle="Церковь", church=["Бог"]),
    "en": dict(title="MVC: how sin works", object="Human being",
               view=["Body:", "is destroyed or", "runs to the “script”", "of the spirits within"],
               model=["Soul:", "without the Spirit of God", "sin forms in it", "and it is destroyed"],
               controller=["The human spirit", "The Spirit of God", "other spirits"],
               extLabel="The outside world — depends on each person's choice",
               worldTitle="The world", world=["the horsemen of the Apocalypse", "and other spirits"],
               churchTitle="The Church", church=["God"]),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-sin.{lang}", lambda theme, spec=spec: diagram(spec, theme))
