"""
Generates the diagrams for the article "Другой Утешитель — Model View Controller, часть 6"
(public/images/articles/mvc-comforter-{human,god}.{ru,en}[.light].svg). Same template as mvc_bible.py.

Run:  python3 tools/diagrams/mvc_comforter.py
"""
from mvc_bible import diagram
from style import write

STAGES = {
    "human": {
        "ru": dict(title="MVC: человек-утешитель", object="Человек", blockH=130,
                   view=["Тело:", "утешитель"], model=["Душа:", "утешитель"], controller=["Дух:", "утешитель"]),
        "en": dict(title="MVC: a person who comforts", object="Human being", blockH=130,
                   view=["Body:", "a comforter"], model=["Soul:", "a comforter"], controller=["Spirit:", "a comforter"]),
    },
    "god": {
        "ru": dict(title="MVC: Бог-Утешитель", object="Бог", blockH=130,
                   view=["Сын:", "Утешитель"], model=["Отец:", "Утешитель"], controller=["Дух Святой:", "Утешитель"]),
        "en": dict(title="MVC: God the Comforter", object="God", blockH=130,
                   view=["The Son:", "Comforter"], model=["The Father:", "Comforter"], controller=["The Holy Spirit:", "Comforter"]),
    },
}

if __name__ == "__main__":
    for key, langs in STAGES.items():
        for lang, spec in langs.items():
            write(f"mvc-comforter-{key}.{lang}", lambda theme, spec=spec: diagram(spec, theme))
