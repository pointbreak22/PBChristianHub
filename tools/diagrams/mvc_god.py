"""
Generates the diagram for the article "Как устроен Бог — Model View Controller, часть 5"
(public/images/articles/mvc-god.{ru,en}[.light].svg). Same template as mvc_bible.py.

Run:  python3 tools/diagrams/mvc_god.py
"""
from mvc_bible import diagram
from style import write

STAGE = {
    "ru": dict(title="MVC: как устроен Бог", object="Бог", blockH=200,
               view=["Слово Божие:", "от начала, стало плотью —", "Иисус, Сын Божий"],
               model=["Бог Отец:", "от начала Сущий,", "Дух, Любовь, Святый"],
               controller=["Дух Святой:", "исполнение и дары"]),
    "en": dict(title="MVC: how God is", object="God", blockH=200,
               view=["The Word of God:", "from the beginning, made flesh —", "Jesus, the Son of God"],
               model=["God the Father:", "who is from the beginning,", "Spirit, Love, the Holy One"],
               controller=["The Holy Spirit:", "filling and gifts"]),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-god.{lang}", lambda theme, spec=spec: diagram(spec, theme))
