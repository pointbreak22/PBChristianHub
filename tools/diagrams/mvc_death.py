"""
Generates the diagram for the article "Как работает смерть — Model View Controller и человек, часть 3"
(public/images/articles/mvc-death.{ru,en}[.light].svg). Same template as mvc_bible.py.

Run:  python3 tools/diagrams/mvc_death.py
"""
from mvc_bible import diagram
from style import write

STAGE = {
    "ru": dict(title="MVC: как работает смерть", object="Человек", blockH=190,
               view=["Тело:", "первая смерть —", "связь с душой", "и духом потеряна"],
               model=["Душа поражена:", "болезни, проклятия,", "адские муки"],
               controller=["Смерть и ад", "вселяются в человека"],
               extLabel="Внешняя среда", ext=["Всадник по имени «Смерть»", "и ад, следующий за ним"]),
    "en": dict(title="MVC: how death works", object="Human being", blockH=190,
               view=["Body:", "the first death —", "the bond with soul", "and spirit is lost"],
               model=["The soul is struck:", "diseases, curses,", "torments of hell"],
               controller=["Death and Hades", "enter the person"],
               extLabel="The outside world", ext=["The horseman named Death", "and Hades following him"]),
}

if __name__ == "__main__":
    for lang, spec in STAGE.items():
        write(f"mvc-death.{lang}", lambda theme, spec=spec: diagram(spec, theme))
