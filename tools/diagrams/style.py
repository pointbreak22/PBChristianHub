"""
Shared look for the article diagrams, matching the site's design tokens (src/styles.css):
dark surfaces + blue/cyan accent by default, and a light twin for [data-theme='light'].

Every diagram is written twice: `<name>.svg` (dark, default) and `<name>.light.svg`. The article
renderer (shared/markdown.ts) shows the one that matches the current site theme.
"""
from html import escape
from pathlib import Path

OUT = Path(__file__).resolve().parents[2] / "Client/pbchristian-client/public/images/articles"

FONT = "Inter, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif"
DISPLAY = "Manrope, Inter, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif"

THEMES = {
    "dark": dict(bg="#0c0e13", panel="#0f1117", border="#1e222b", strong="#272c37", fg="#f2f3f5",
                 muted="#9aa0ab", faint="#5b616d", dot="#1a1e27", fill=0.10, line=0.45, glow=0.10,
                 accent="#0ea5e9", accent2="#22d3ee"),
    "light": dict(bg="#ffffff", panel="#f8fafc", border="#e2e8f0", strong="#cbd5e1", fg="#10131a",
                  muted="#4b5563", faint="#8a93a2", dot="#edf1f5", fill=0.08, line=0.55, glow=0.07,
                  accent="#0284c7", accent2="#0891b2"),
}

# role → (dark-theme colour, light-theme colour)
ROLES = {
    "view": ("#22d3ee", "#0891b2"),
    "model": ("#60a5fa", "#2563eb"),
    "controller": ("#fbbf24", "#b45309"),
    "presenter": ("#fbbf24", "#b45309"),
    "external": ("#9aa0ab", "#4b5563"),
    "world": ("#f87171", "#dc2626"),
    "church": ("#a78bfa", "#7c3aed"),
    "good": ("#4ade80", "#16a34a"),
}


def _rgba(hex_color, alpha):
    h = hex_color.lstrip("#")
    r, g, b = int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16)
    return f"rgba({r},{g},{b},{alpha})"


class Canvas:
    def __init__(self, width, height, theme, title):
        self.w, self.h, self.t, self.title = width, height, THEMES[theme], title
        self.theme = theme
        self.parts = []
        self._arrow_ids = {}

    # ---------- primitives ----------
    def frame(self, x, y, w, h, name, kicker="Object"):
        t = self.t
        self.parts.append(
            f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="20" fill="{t["panel"]}" stroke="{t["strong"]}" stroke-width="1.5"/>'
            f'<text x="{x + 22}" y="{y + 32}" font-family="{FONT}" font-size="11" font-weight="600" letter-spacing="1.6" fill="{t["faint"]}">{escape(kicker.upper())}</text>'
            f'<text x="{x + 22 + 8.2 * len(kicker) + 10}" y="{y + 33}" font-family="{DISPLAY}" font-size="17" font-weight="700" fill="{t["fg"]}">{escape(name)}</text>')

    def card(self, x, y, w, h, role, title, lines, size=None, solid=False):
        t = self.t
        color = ROLES[role][0 if self.theme == "dark" else 1]
        n = len(lines)
        size = size or (19 if n <= 2 else 16 if n <= 4 else 14 if n <= 8 else 13)
        if any(len(s) * size * 0.55 > w - 28 for s in lines):
            size = max(12, int((w - 28) / (0.55 * max(len(s) for s in lines))))
        gap = round(size * 1.42)
        head = 40
        body_top = y + head + max(0, (h - head - 10 - n * gap) // 2) + size
        fill = _rgba(color, t["fill"] + (0.06 if solid else 0))
        self.parts.append(
            f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="16" fill="{t["bg"]}"/>'
            f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="16" fill="{fill}" stroke="{_rgba(color, t["line"])}" stroke-width="1.5"/>'
            f'<circle cx="{x + 20}" cy="{y + 21}" r="4" fill="{color}"/>'
            f'<text x="{x + 32}" y="{y + 25}" font-family="{FONT}" font-size="11.5" font-weight="700" letter-spacing="1.5" fill="{color}">{escape(title.upper())}</text>'
            f'<line x1="{x + 16}" y1="{y + head - 4}" x2="{x + w - 16}" y2="{y + head - 4}" stroke="{_rgba(color, t["line"] * 0.5)}" stroke-width="1"/>')
        for i, s in enumerate(lines):
            first = i == 0 and n > 1 and s.endswith(":")
            weight = "700" if first else "500"
            fam = DISPLAY if first else FONT
            self.parts.append(
                f'<text x="{x + w / 2}" y="{body_top + i * gap}" text-anchor="middle" font-family="{fam}" font-size="{size}" '
                f'font-weight="{weight}" fill="{t["fg"]}">{escape(s)}</text>')

    def _marker(self, color):
        if color not in self._arrow_ids:
            mid = f"a{len(self._arrow_ids)}"
            self._arrow_ids[color] = mid
        return self._arrow_ids[color]

    def arrow(self, points, label=None, label_at=None, role=None, dashed=False):
        """points: [(x, y), ...]; drawn as a smooth path with a chevron head at the end."""
        t = self.t
        color = ROLES[role][0 if self.theme == "dark" else 1] if role else t["accent"]
        mid = self._marker(color)
        d = f"M{points[0][0]},{points[0][1]}"
        if len(points) == 2:
            d += f" L{points[1][0]},{points[1][1]}"
        else:
            for (x1, y1), (x2, y2) in zip(points[1:-1:1], points[2::1]):
                d += f" Q{x1},{y1} {(x1 + x2) / 2},{(y1 + y2) / 2}"
            d += f" L{points[-1][0]},{points[-1][1]}"
        dash = ' stroke-dasharray="6 6"' if dashed else ""
        self.parts.append(
            f'<path d="{d}" fill="none" stroke="{color}" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"{dash} marker-end="url(#{mid})"/>')
        if label:
            lx, ly = label_at or ((points[0][0] + points[-1][0]) / 2, (points[0][1] + points[-1][1]) / 2)
            self.pill(lx, ly, label, color)

    def pill(self, cx, cy, text, color=None):
        t = self.t
        color = color or t["muted"]
        w = len(text) * 6.6 + 22
        self.parts.append(
            f'<rect x="{cx - w / 2}" y="{cy - 12}" width="{w}" height="24" rx="12" fill="{t["bg"]}" stroke="{_rgba(color, 0.55)}" stroke-width="1"/>'
            f'<text x="{cx}" y="{cy + 4}" text-anchor="middle" font-family="{FONT}" font-size="12" font-weight="600" fill="{color}">{escape(text)}</text>')

    def caption(self, cx, cy, text):
        w = len(text) * 6.4 + 24
        self.parts.append(f'<rect x="{cx - w / 2}" y="{cy - 16}" width="{w}" height="24" rx="12" fill="{self.t["bg"]}"/>')
        self.parts.append(
            f'<text x="{cx}" y="{cy}" text-anchor="middle" font-family="{FONT}" font-size="13" font-style="italic" fill="{self.t["muted"]}">{escape(text)}</text>')

    # ---------- output ----------
    def svg(self):
        t = self.t
        markers = "".join(
            f'<marker id="{mid}" viewBox="0 0 12 12" refX="9" refY="6" markerWidth="9" markerHeight="9" orient="auto-start-reverse">'
            f'<path d="M2,2 L10,6 L2,10" fill="none" stroke="{color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/></marker>'
            for color, mid in self._arrow_ids.items())
        return (
            f'<svg xmlns="http://www.w3.org/2000/svg" width="{self.w}" height="{self.h}" viewBox="0 0 {self.w} {self.h}">'
            f'<title>{escape(self.title)}</title>'
            f'<defs>{markers}'
            f'<pattern id="dots" width="22" height="22" patternUnits="userSpaceOnUse"><circle cx="1.5" cy="1.5" r="1.2" fill="{t["dot"]}"/></pattern>'
            f'<radialGradient id="glow" cx="18%" cy="0%" r="75%"><stop offset="0" stop-color="{t["accent"]}" stop-opacity="{t["glow"]}"/>'
            f'<stop offset="1" stop-color="{t["accent"]}" stop-opacity="0"/></radialGradient>'
            f'<radialGradient id="glow2" cx="95%" cy="100%" r="60%"><stop offset="0" stop-color="{t["accent2"]}" stop-opacity="{t["glow"] * 0.8}"/>'
            f'<stop offset="1" stop-color="{t["accent2"]}" stop-opacity="0"/></radialGradient></defs>'
            f'<rect width="{self.w}" height="{self.h}" rx="22" fill="{t["bg"]}"/>'
            f'<rect width="{self.w}" height="{self.h}" rx="22" fill="url(#dots)"/>'
            f'<rect width="{self.w}" height="{self.h}" rx="22" fill="url(#glow)"/>'
            f'<rect width="{self.w}" height="{self.h}" rx="22" fill="url(#glow2)"/>'
            + "".join(self.parts) + "</svg>\n")


def write(name, build):
    """build(theme) -> Canvas. Writes <name>.svg (dark) and <name>.light.svg."""
    for theme in ("dark", "light"):
        suffix = "" if theme == "dark" else ".light"
        path = OUT / f"{name}{suffix}.svg"
        path.write_text(build(theme).svg(), encoding="utf-8")
        print("written", path.name)
