"""
Generates the diagrams for the article "Как меняется природа человека, часть 2: адаптация и формирование"
(public/images/articles/mvc-adaptation.* and mvc-formation.*). Redraws the author's sketches:
Person1 / Person2, each with View (body), Controller (spirit) and Model (soul).

Run:  python3 tools/diagrams/mvc_nature.py
"""
from style import ROLES, Canvas, _rgba, write

CX = 380                      # middle of the gap between the two people


def _color(c, role):
    return ROLES[role][0 if c.theme == "dark" else 1]


def person(c, x, name, s, ctrl, copy_row=None):
    c.frame(x, 24, 300, 464, name)
    c.card(x + 20, 76, 260, 96, "view", "View", [s["body"]])
    c.card(x + 20, 196, 260, 118, "controller", "Controller", ctrl)
    c.card(x + 20, 338, 260, 130, "model", "Model", s["soul"])
    if copy_row is not None:                     # highlight the spirit that came from the other person
        g = _color(c, "good")
        n = len(ctrl)
        size = 19 if n <= 2 else 16
        gap = round(size * 1.42)
        base = 196 + 40 + max(0, (118 - 40 - 10 - n * gap) // 2) + size + copy_row * gap
        y = base - size - 3
        c.parts.append(f'<rect x="{x + 36}" y="{y}" width="228" height="{size + 12}" rx="8" '
                       f'fill="{_rgba(g, 0.16)}" stroke="{_rgba(g, 0.7)}" stroke-width="1.2" stroke-dasharray="4 3"/>')


def crossed(c, y, x1=454, x2=310):
    """A blocked arrow from right to left: dashed, red, with a cross in the middle."""
    c.arrow([(x1, y), (x2, y)], role="world", dashed=True)
    col = _color(c, "world")
    c.parts.append(f'<circle cx="{CX}" cy="{y}" r="11" fill="{c.t["bg"]}" stroke="{col}" stroke-width="1.5"/>'
                   f'<path d="M{CX - 5},{y - 5} L{CX + 5},{y + 5} M{CX + 5},{y - 5} L{CX - 5},{y + 5}" '
                   f'stroke="{col}" stroke-width="2.2" stroke-linecap="round"/>')


def adaptation(s, theme):
    c = Canvas(760, 548, theme, s["titleA"])
    person(c, 24, "Person1", s, ["Person1Controller", s["copy"]], copy_row=1)
    person(c, 436, "Person2", s, ["Person2Controller"])
    c.arrow([(306, 112), (454, 112)], role="view")
    crossed(c, 142)
    c.pill(CX, 88, s["watch"], _color(c, "view"))
    c.caption(CX, 524, s["capA"])
    return c


def formation(s, theme):
    c = Canvas(760, 548, theme, s["titleF"])
    person(c, 24, "Person1", s, ["Person1Controller"])
    person(c, 436, "Person2", s, ["Person2Controller", "Person1Controller"], copy_row=1)
    c.arrow([(306, 112), (454, 112)], role="view")
    c.arrow([(454, 142), (306, 142)], role="view")
    c.arrow([(306, 238), (454, 238)], role="good")
    crossed(c, 272)
    c.pill(CX, 88, s["talk"], _color(c, "view"))
    c.pill(CX, 212, s["spirit"], _color(c, "good"))
    c.caption(CX, 524, s["capF"])
    return c


STAGE = {
    "ru": dict(titleA="MVC: адаптация", titleF="MVC: формирование", body="Тело",
               soul=["Чувства", "Эмоции", "Характер"], copy="копия духа Person2",
               watch="наблюдает", talk="взаимодействие", spirit="дух",
               capA="Без воздействия: человек наблюдает — и в нём формируется дух",
               capF="Сначала передаётся дух, потом душа и тело формируются по его подобию"),
    "en": dict(titleA="MVC: adaptation", titleF="MVC: formation", body="Body",
               soul=["Feelings", "Emotions", "Character"], copy="a copy of Person2's spirit",
               watch="observes", talk="interaction", spirit="spirit",
               capA="No influence needed: a person observes, and a spirit forms in them",
               capF="First the spirit passes on, then soul and body are formed in its likeness"),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-adaptation.{lang}", lambda theme, spec=spec: adaptation(spec, theme))
        write(f"mvc-formation.{lang}", lambda theme, spec=spec: formation(spec, theme))
