using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.SeedData;

/// <summary>
/// Starter categories and articles (a welcome article and the first real ones, based on the
/// author's videos "Что такое Библия", "Какая церковь правильная", "Как появилась нефть" and "Шум Перлина"), inserted only into an empty database so the
/// skeleton has something to show. Everything here is editable/deletable in the admin panel.
/// </summary>
public static class ContentSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, ILogger logger)
    {
        if (await db.Categories.AnyAsync()) return;

        Category Cat(string slug, string icon, string ru, string en, string descRu, string descEn, int order, Category? parent = null) => new()
        {
            Id = Guid.NewGuid(), ParentId = parent?.Id, Slug = slug, Icon = icon, NameRu = ru, NameEn = en,
            DescriptionRu = descRu, DescriptionEn = descEn, SortOrder = order,
        };

        var science = Cat("bible-and-science", "atom", "Библия и наука", "Bible & Science",
            "Где Писание пересекается с естественными науками.", "Where Scripture meets the natural sciences.", 1);
        var programming = Cat("bible-and-programming", "code", "Библия и программирование", "Bible & Programming",
            "Анализ текста Библии с помощью кода и данных.", "Analysing the Bible's text with code and data.", 2);
        var history = Cat("bible-and-history", "scroll", "Библия и история", "Bible & History",
            "Исторический и археологический контекст.", "Historical and archaeological context.", 3);
        var studies = Cat("text-studies", "book", "Изучение текста", "Text studies",
            "Толкование, переводы и языки оригинала.", "Interpretation, translations and the original languages.", 4);

        var categories = new[]
        {
            science, programming, history, studies,
            Cat("cosmology", "sparkles", "Космология", "Cosmology", "", "", 1, science),
            Cat("biology", "leaf", "Биология", "Biology", "", "", 2, science),
            Cat("text-analysis", "terminal", "Анализ текста", "Text analysis", "", "", 1, programming),
            Cat("data-visualization", "chart", "Визуализация данных", "Data visualization", "", "", 2, programming),
            Cat("archaeology", "landmark", "Археология", "Archaeology", "", "", 1, history),
            Cat("original-languages", "languages", "Языки оригинала", "Original languages", "", "", 1, studies),
        };
        db.Categories.AddRange(categories);

        var now = DateTime.UtcNow;
        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = programming.Id,
            Slug = "welcome",
            TitleRu = "О проекте",
            TitleEn = "About this project",
            SummaryRu = "Пробная статья каркаса: так выглядит статья с оглавлением, вики-ссылками и видео.",
            SummaryEn = "A placeholder article showing the layout: table of contents, wiki links and a video.",
            BodyRu = """
                Это **пробная статья**. Её можно отредактировать или удалить в админке (`/login`).

                ## Как устроены статьи

                Текст пишется в Markdown. Ссылка на другую статью в стиле вики: `[[slug]]` или `[[slug|текст ссылки]]`,
                например [[welcome|эта же статья]].

                ## Видео

                Ссылка на видео (YouTube, Vimeo, Rutube) указывается в отдельном поле и встраивается под заголовком.

                ## История правок

                Каждое сохранение в админке хранит предыдущую версию, её можно посмотреть и восстановить.
                """,
            BodyEn = """
                This is a **placeholder article**. Edit or delete it in the admin panel (`/login`).

                ## How articles work

                Text is Markdown. Wiki-style link to another article: `[[slug]]` or `[[slug|link text]]`,
                for example [[welcome|this very article]].

                ## Video

                A video link (YouTube, Vimeo, Rutube) goes in its own field and is embedded under the title.

                ## Edit history

                Every save in the admin panel keeps the previous version, which can be viewed and restored.
                """,
            VideoUrl = null,
            Tags = ["about"],
            Links =
            [
                new ArticleLink
                {
                    Url = "https://www.markdownguide.org/basic-syntax/",
                    TitleRu = "Шпаргалка по Markdown", TitleEn = "Markdown cheat sheet",
                    NoteRu = "Ссылки на доп. материалы хранятся в базе вместе со статьёй.",
                    NoteEn = "Additional-material links are stored in the database with the article.",
                },
            ],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = studies.Id,
            Slug = "what-is-the-bible",
            TitleRu = "Что такое Библия",
            TitleEn = "What is the Bible",
            SummaryRu = "Почему Библия — самая недооценённая книга: исторический документ, книга будущего, книга жизни и Слово Божие.",
            SummaryEn = "Why the Bible is the most underrated book: a historical document, a book of the future, a book of life and the Word of God.",
            BodyRu = """
                Библия — самая недооценённая книга. Она одновременно и **книга будущего**, и **исторический документ**, а её замысел, по словам самого Писания, принадлежит Богу.

                ## Как писалась Библия

                Библия создавалась на протяжении примерно **1500 лет** — начиная с Моисея и заканчивая учениками Иисуса Христа, которые видели Его дела и были их свидетелями. Каждое событие, описанное в Библии, охватывает реальность, а каждое слово исполняется с большой точностью.

                ## Библия и наука

                Библия всегда была впереди науки и стала одним из двигателей научного прогресса. В ней показаны устройство и происхождение Вселенной, а археологические находки последних лет подтверждают написанное в ней.

                ## Книга жизни

                Библия — это ещё и книга жизни. В ней показаны нормы морали, и она учит тому, что является добром, а что — злом. Изначальный автор этих норм — Бог.

                ## Слово Божие

                Библия описывает Бога как Автора и Творца всего мироздания. В ней буквально и с точностью записано Слово Божие, и каждое её слово — истина. Библия не нуждается в оправдании: она говорит сама за себя.
                """,
            BodyEn = """
                The Bible is the most underrated book there is. It is at once a **book of the future** and a **historical document**, and, as Scripture itself says, its design comes from God.

                ## How the Bible was written

                The Bible was written over roughly **1,500 years** — from Moses to the disciples of Jesus Christ, who saw His works and were their witnesses. Every event it describes is grounded in reality, and every word is fulfilled with great precision.

                ## The Bible and science

                The Bible has always been ahead of science and has been one of the engines of scientific progress. It shows how the universe is structured and where it came from, and recent archaeological finds confirm what is written in it.

                ## A book of life

                The Bible is also a book of life. It sets out moral standards and teaches what is good and what is evil. The original author of those standards is God.

                ## The Word of God

                The Bible describes God as the Author and Creator of all that exists. It records the Word of God literally and precisely, and every word of it is truth. The Bible needs no defence: it speaks for itself.
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16).
            VideoUrl = "https://youtube.com/shorts/oiwzjAas6ak",
            Tags = ["библия", "bible"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = studies.Id,
            Slug = "what-should-a-church-be",
            TitleRu = "Какой должна быть церковь",
            TitleEn = "What a church should be",
            SummaryRu = "Четыре ориентира из Нового Завета, с которыми можно сверить любую общину: Слово Божие, служения, основы учения и исполнение Божьей воли.",
            SummaryEn = "Four New Testament guideposts to compare any congregation with: the Word of God, ministries, the foundations of the teaching and doing God's will.",
            BodyRu = """
                Вопрос «какая церковь правильная» задают многие, и он часто вызывает споры. Эта статья не о том, чтобы судить конкретные общины или конфессии. Её цель — показать ориентиры, которые даёт само Писание, чтобы каждый мог спокойно сверить с ними то, что видит вокруг. Так поступали жители Верии, которые «ежедневно разбирали Писания, точно ли это так» (Деян. 17:11).

                ## От храма к людям

                В Ветхом Завете люди строили храм как место поклонения Богу. В Новом Завете Бог обитает в самих людях (1 Кор. 3:16), и церковью называется уже не здание, а собрание верующих во имя Его (Мф. 18:20).

                ## 1. Неискажённое Слово Божие

                Первое, на что опирается церковь, — Слово Божие без искажений (2 Тим. 3:16). Учения, которые добавляются к Писанию или противоречат ему, постепенно уводят от Бога, поэтому любое учение полезно проверять самим Писанием.

                ## 2. Служения, данные Богом

                Второе — духовное служение, которое поставляет Бог: апостолы, пророки, евангелисты, пастыри и учители (Еф. 4:11–12). Их задача — не власть ради власти, а созидание и наставление людей.

                ## 3. Основы учения

                Третье — начатки учения Христова: покаяние, вера в Бога, учение о крещениях, возложение рук, воскресение мёртвых и вечный суд (Евр. 6:1–2). Это фундамент, без которого трудно по-настоящему узнать Бога.

                ## 4. Исполнение Божьей воли

                Четвёртое — исполнение Божьей воли, прежде всего распространение неискажённого Евангелия по всему миру (Мф. 28:19–20). Живые отношения с Богом проявляются в том, что человек участвует в Его деле.

                ## Вместо вывода

                Идеальных общин нет, ведь они состоят из людей. Но эти четыре ориентира помогают честно посмотреть в свете Писания и на свою церковь, и на самого себя.
                """,
            BodyEn = """
                Many people ask "which church is the right one?", and the question often leads to arguments. This article is not about judging particular congregations or denominations. Its aim is to set out the guideposts Scripture itself gives, so that anyone can calmly compare what they see around them with it — just as the Bereans "examined the Scriptures every day to see if these things were so" (Acts 17:11).

                ## From a temple to people

                In the Old Testament people built a temple as the place to worship God. In the New Testament God dwells in people themselves (1 Corinthians 3:16), and the church is no longer a building but believers gathered in His name (Matthew 18:20).

                ## 1. The undistorted Word of God

                The first thing a church rests on is the Word of God without distortion (2 Timothy 3:16). Teachings that add to Scripture or contradict it gradually lead away from God, so every teaching is worth testing against Scripture itself.

                ## 2. Ministries given by God

                The second is the spiritual ministry God Himself appoints: apostles, prophets, evangelists, pastors and teachers (Ephesians 4:11–12). Their task is not power for its own sake, but building people up and teaching them.

                ## 3. The foundations of the teaching

                The third is the elementary teaching of Christ: repentance, faith in God, instruction about baptisms, the laying on of hands, the resurrection of the dead and eternal judgment (Hebrews 6:1–2). This is the foundation without which it is hard to truly know God.

                ## 4. Doing God's will

                The fourth is doing God's will, above all spreading the undistorted Gospel throughout the world (Matthew 28:19–20). A living relationship with God shows itself when a person takes part in His work.

                ## Instead of a conclusion

                There are no perfect congregations, because they are made of people. But these four guideposts help us look honestly, in the light of Scripture, both at our own church and at ourselves.
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16), "Какая церковь правильная".
            VideoUrl = "https://youtube.com/shorts/JcYY4ntbIjY",
            Tags = ["церковь", "church"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = science.Id,
            Slug = "how-oil-formed",
            TitleRu = "Как появилась нефть",
            TitleEn = "How oil came to be",
            SummaryRu = "Нефть можно получить за несколько часов при высокой температуре и давлении. Почему её так много по всей Земле и при чём здесь всемирный потоп.",
            SummaryEn = "Oil can be made in a few hours under high heat and pressure. Why there is so much of it all over the Earth, and what the worldwide Flood has to do with it.",
            BodyRu = """
                Нефть — горючее жидкое полезное ископаемое, сложная смесь различных веществ, основную часть которой составляют углеводороды. Из неё делают разные виды топлива, пластмассы и синтетические материалы, её используют даже в пищевой промышленности. Залегает нефть на глубине примерно от 1 до 6 км.

                ## Как образуется нефть

                Чтобы получить нефть, не нужны миллионы лет. В лабораторных опытах достаточно взять любые влажные органические вещества, нагреть их примерно до **350 °C** и выдержать под давлением около **250 бар** в течение нескольких часов (порядка **4 часов**).

                ## Почему нефть есть по всей Земле

                Чтобы нефть оказалась распространена по всей планете, нужно несколько условий:

                1. Изначально Земля должна быть наполнена органическими веществами — растениями и живыми существами.
                2. Подземные воды под действием высокой температуры должны резко вырваться наружу через разломы в земной коре (например, рифтовые зоны на дне океана, где плиты расходятся), образуя мощные шлейфы — столбы воды и пара, бьющие высоко в небо.
                3. Под высоким давлением все эти органические вещества должны быстро оказаться погребены в земле.

                ## Всемирный потоп

                Именно такую картину описывает Библия: во время всемирного потопа «разверзлись все источники великой бездны» (Быт. 7:11), а воды покрыли всю землю (Быт. 7:19–20). Огромные массы органики были быстро погребены под осадками, а тепло и давление сделали остальное. Поэтому, по мысли автора, всемирный потоп — единственное объяснение того, как на Земле образовалось столько нефти.
                """,
            BodyEn = """
                Oil (petroleum) is a flammable liquid mineral, a complex mixture of substances made up mostly of hydrocarbons. It is used to make many kinds of fuel, plastics and synthetic materials, and even in the food industry. Oil is found at depths of roughly 1 to 6 km.

                ## How oil forms

                Making oil does not require millions of years. In laboratory experiments it is enough to take any wet organic matter, heat it to about **350 °C** and keep it under a pressure of about **250 bar** for a few hours (around **4 hours**).

                ## Why oil is found all over the Earth

                For oil to be spread across the whole planet, several conditions have to be met:

                1. The Earth must first have been full of organic matter — plants and living creatures.
                2. Underground waters, driven by high temperature, must suddenly burst out to the surface through fractures in the Earth's crust (such as the rift zones on the ocean floor where tectonic plates move apart), forming huge plumes — columns of water and steam shooting high into the sky.
                3. Under high pressure, all that organic matter must be rapidly buried in the ground.

                ## The worldwide Flood

                This is exactly the picture the Bible describes: during the worldwide Flood "all the fountains of the great deep burst forth" (Genesis 7:11), and the waters covered the whole earth (Genesis 7:19–20). Huge masses of organic matter were quickly buried under sediment, and heat and pressure did the rest. That is why, in the author's view, the worldwide Flood is the only explanation for how so much oil formed on Earth.
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16), "Как появилась нефть".
            VideoUrl = "https://youtube.com/shorts/dX1JZkc7epQ",
            Tags = ["нефть", "потоп", "oil", "flood"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = programming.Id,
            Slug = "perlin-noise-and-the-origin-of-the-universe",
            TitleRu = "Шум Перлина и происхождение Вселенной",
            TitleEn = "Perlin noise and the origin of the universe",
            SummaryRu = "Алгоритм, который строит рельеф, звёзды и галактики «случайно», но по одному ключу всегда одинаково. Что он говорит об Авторе мироздания.",
            SummaryEn = "An algorithm that builds terrain, stars and galaxies \"at random\", yet always the same way from one key. What it says about the Author of creation.",
            BodyRu = """
                **Шум Перлина** — компьютерный алгоритм, который автоматически создаёт объекты или текстуры, расположенные псевдослучайно. Так можно получить рельеф Земли, залежи химических элементов под землёй, расположение молекул, звёзд и галактик относительно друг друга — и в 2D, и в 3D. Каждому созданному объекту можно задать ещё и собственный вектор движения.

                ## Главная особенность: один и тот же результат

                У алгоритма есть важное свойство: в определённом месте он всегда создаёт **один и тот же объект**, независимо от того, с какой точки начал работу. А таких точек в пространстве может быть бесконечное множество — мир можно «достраивать» в любом направлении, и он всегда будет одинаковым.

                ## Ключ

                Для этого в алгоритм изначально должен быть заложен **ключ** (в программировании его называют *seed*). Это может быть слово или любой другой набор символов. По одному и тому же ключу алгоритм каждый раз создаёт одну и ту же картину:

                ```
                noise(ключ, x, y)  →  всегда одно и то же значение для этой точки
                ```

                Поменяйте ключ — и получится совсем другой мир, но тоже неизменный.

                ## Кто проектирует отображение

                Само отображение напрямую зависит от того, кто его проектирует и какие элементы он закладывает в алгоритм. Случайность здесь только кажущаяся: за ней стоят замысел, правила и ключ, выбранные автором.

                ## Автор

                Если даже псевдослучайный мир в компьютере требует автора, правил и ключа, то тем более — настоящая Вселенная с её рельефом, элементами, звёздами и галактиками. Изначальный автор этого «алгоритма» — Бог, Которым всё сотворено: «Всё через Него начало быть, и без Него ничто не начало быть, что начало быть» (Ин. 1:3).
                """,
            BodyEn = """
                **Perlin noise** is a computer algorithm that automatically generates objects or textures arranged in a pseudo-random way. It can produce the Earth's terrain, deposits of chemical elements underground, and the arrangement of molecules, stars and galaxies relative to each other — in both 2D and 3D. Each generated object can also be given its own motion vector.

                ## The key property: the same result every time

                The algorithm has an important property: at a given location it always produces **the same object**, no matter where it started working. And there can be an infinite number of such points in space — the world can be "extended" in any direction, and it will always be the same.

                ## The key

                For this to work, a **key** (programmers call it a *seed*) has to be built into the algorithm from the start. It can be a word or any other set of characters. With the same key the algorithm produces the same picture every time:

                ```
                noise(key, x, y)  →  always the same value for this point
                ```

                Change the key and you get a completely different world — but one that is just as unchanging.

                ## Who designs the picture

                The picture itself depends directly on who designs it and which elements they put into the algorithm. The randomness is only apparent: behind it stand the design, the rules and the key chosen by the author.

                ## The Author

                If even a pseudo-random world inside a computer needs an author, rules and a key, how much more does the real universe, with its terrain, elements, stars and galaxies. The original author of this "algorithm" is God, through whom all things were made: "All things were made through Him, and without Him nothing was made that was made" (John 1:3).
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16), "Шум Перлина и происхождение вселенной".
            VideoUrl = "https://youtube.com/shorts/pxH0j00qotE",
            Tags = ["шум перлина", "алгоритмы", "perlin noise", "algorithms"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} starter categories and starter articles.", categories.Length);
    }
}
