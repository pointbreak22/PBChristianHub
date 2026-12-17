"""
Generates the diagram for the article "Как меняется природа человека, часть 1: отношения"
(public/images/articles/mvc-relations.{ru,en}[.light].svg). Redraws the author's sketch: two people
shown as project trees (Romeo and Juliet). Through the relationship Juliet's controller (her spirit)
ends up inside Romeo's Controller folder.

Run:  python3 tools/diagrams/mvc_relations.py
"""
from html import escape

from style import DISPLAY, FONT, ROLES, Canvas, _rgba, write

ROW = 36
TOP = 86


def _color(c, role):
    return ROLES[role][0 if c.theme == "dark" else 1]


def tree(c, x, w, name, rows):
    """rows: [(kind, role, text, highlight)] with kind 'folder' or 'file'. Returns {key: y-centre}."""
    t = c.t
    h = TOP - 24 + len(rows) * ROW + 18
    c.frame(x, 24, w, h, name, kicker="Project")
    ys = {}
    for i, (kind, role, text, key, hl) in enumerate(rows):
        y = TOP + i * ROW
        cy = y + ROW / 2
        ys[key] = cy
        color = _color(c, role)
        if hl:
            g = _color(c, "good")
            c.parts.append(f'<rect x="{x + 34}" y="{y + 3}" width="{w - 52}" height="{ROW - 6}" rx="9" '
                           f'fill="{_rgba(g, t["fill"] + 0.06)}" stroke="{_rgba(g, t["line"])}" stroke-width="1.2"/>')
        if kind == "folder":
            fx = x + 22
            c.parts.append(
                f'<path d="M{fx},{cy - 6} q0,-3 3,-3 h5 l2,2.5 h8 q3,0 3,3 v9 q0,3 -3,3 h-15 q-3,0 -3,-3 z" '
                f'fill="{_rgba(color, 0.25)}" stroke="{color}" stroke-width="1.4"/>'
                f'<text x="{fx + 30}" y="{cy + 5}" font-family="{DISPLAY}" font-size="15" font-weight="700" fill="{t["fg"]}">{escape(text)}</text>')
        else:
            fx = x + 48
            c.parts.append(
                f'<rect x="{fx}" y="{cy - 9}" width="24" height="18" rx="5" fill="{_rgba(color, 0.18)}" stroke="{_rgba(color, 0.6)}" stroke-width="1"/>'
                f'<text x="{fx + 12}" y="{cy + 4}" text-anchor="middle" font-family="{FONT}" font-size="9.5" font-weight="800" fill="{color}">C#</text>'
                f'<text x="{fx + 34}" y="{cy + 5}" font-family="{FONT}" font-size="14" font-weight="500" fill="{t["fg"]}">{escape(text)}</text>')
    # thin guide lines under each folder
    return ys, h


def rows_for(s, own, extra=None):
    r = [("folder", "controller", s["controller"], "ctrl", False)]
    if extra:
        r.append(("file", "good", extra, "extra", True))
    r += [("file", "controller", own, "own", False),
          ("folder", "model", s["model"], "model", False),
          ("file", "model", s["emotions"], "emo", False),
          ("file", "model", s["feelings"], "feel", False),
          ("file", "model", s["character"], "char", False),
          ("folder", "view", s["view"], "view", False),
          ("file", "view", s["body"], "body", False)]
    return r


def diagram(s, theme):
    c = Canvas(760, 500, theme, s["title"])
    a, ha = tree(c, 24, 300, s["romeo"], rows_for(s, "RomeoController.cs", "JulietController.cs"))
    b, hb = tree(c, 436, 300, s["juliet"], rows_for(s, "JulietController.cs"))
    # Romeo's body -> Juliet's body (they meet)
    c.arrow([(250, a["body"]), (380, a["body"]), (380, b["body"]), (470, b["body"])], role="view")
    # Juliet's body -> her controller (the way inside)
    c.arrow([(660, b["body"]), (714, b["body"]), (714, b["own"]), (680, b["own"])], role="good", dashed=True)
    # Juliet's controller -> copied into Romeo's Controller folder
    c.arrow([(470, b["own"]), (380, b["own"]), (380, a["extra"]), (318, a["extra"])], role="good", dashed=True)
    c.pill(380, (a["body"] + b["body"]) / 2 + 2, s["meet"], _color(c, "view"))
    c.pill(380, (a["extra"] + b["own"]) / 2 + 26, s["copy"], _color(c, "good"))
    c.caption(380, 24 + max(ha, hb) + 40, s["caption"])
    return c


STAGE = {
    "ru": dict(title="MVC: как работают отношения", romeo="Ромео", juliet="Джульетта",
               controller="Controller (Дух)", model="Model (Душа)", view="View (Отображение)",
               emotions="Эмоции.cs", feelings="Чувства.cs", character="Характер.cs", body="Тело.cs",
               meet="общение", copy="дух",
               caption="Через отношения контроллер (дух) другого человека попадает в тебя"),
    "en": dict(title="MVC: how relationships work", romeo="Romeo", juliet="Juliet",
               controller="Controller (Spirit)", model="Model (Soul)", view="View (Display)",
               emotions="Emotions.cs", feelings="Feelings.cs", character="Character.cs", body="Body.cs",
               meet="contact", copy="spirit",
               caption="Through a relationship the other person's controller (spirit) gets into you"),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-relations.{lang}", lambda theme, spec=spec: diagram(spec, theme))
