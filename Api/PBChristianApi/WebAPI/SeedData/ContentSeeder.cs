using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.SeedData;

/// <summary>
/// Starter categories and articles (based on the
/// author's videos "Что такое Библия", "Какая церковь правильная", "Как появилась нефть", "Шум Перлина", "Кто такие всадники апокалипсиса", "Нейросеть и душа", "Model View Controller и строение человека" and "Model View Controller и Библия"), inserted only into an empty database so the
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
            "Библия через понятия программирования.", "The Bible through programming concepts.", 2);
        var studies = Cat("text-studies", "book", "Изучение текста", "Text studies",
            "Толкование, переводы и языки оригинала.", "Interpretation, translations and the original languages.", 3);

        // Only sections that have articles; empty ones are added in the admin panel once content appears.
        var mvc = Cat("model-view-controller", "layers", "Шаблон Model View Controller", "Model View Controller pattern",
            "Цикл статей: человек, грех, смерть, церковь и Бог через шаблон MVC.",
            "A series: the human being, sin, death, the church and God through the MVC pattern.", 1, programming);
        var nature = Cat("how-human-nature-changes", "leaf", "Как меняется внутренняя природа человека", "How a person's inner nature changes",
            "Через шаблон MVC: отношения, адаптация и формирование.",
            "Through the MVC pattern: relationships, adaptation and formation.", 1, mvc);
        var foundations = Cat("foundations-of-the-teaching", "cross", "Начало учения", "Foundations of the teaching",
            "Основы, с которых начинается учение Христово (Евр. 6:1–2): покаяние и другие.",
            "The foundations the teaching of Christ starts from (Hebrews 6:1–2): repentance and the rest.", 4);
        var categories = new[] { science, programming, studies, foundations, mvc, nature };
        db.Categories.AddRange(categories);

        var now = DateTime.UtcNow;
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

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = studies.Id,
            Slug = "four-horsemen-of-the-apocalypse",
            TitleRu = "Кто такие всадники апокалипсиса",
            TitleEn = "Who are the four horsemen of the Apocalypse",
            SummaryRu = "Четыре всадника из Откровения 6: сатана, война, маммона и смерть — где они действуют сегодня и как устоять.",
            SummaryEn = "The four riders of Revelation 6 — Satan, war, mammon and death: where they are at work today and how to stand.",
            BodyRu = """
                В шестой главе Откровения, когда Агнец снимает первые четыре печати, появляются четыре всадника на конях разного цвета (Откр. 6:1–8). Ниже — моё понимание того, кого они олицетворяют и где их можно узнать сегодня.

                ## Первый всадник — сатана

                Всадник на белом коне имеет лук (Откр. 6:2). Это сатана, который способен обольщать людей, а его стрелы — «раскалённые стрелы лукавого» (Еф. 6:16). Он «не устоял в истине», он «лжец и отец лжи» (Ин. 8:44). Там, где на место Божьего слова ставят собственные мнения и разные теории, всегда действует он.

                ## Второй всадник — война

                Всадник на рыжем коне, которому «дан большой меч» и власть «взять мир с земли», чтобы люди убивали друг друга (Откр. 6:4). Где разногласия, там и он, и чем больше в мире ненависти, тем больше простора для него.

                ## Третий всадник — маммона

                Всадник на вороном коне с мерой в руке (Откр. 6:5). Это маммона — власть денег, способная подкупать людей. Он источник всех зол и скорбей: «корень всех зол есть сребролюбие», и предавшиеся ему «сами себя подвергли многим скорбям» (1 Тим. 6:10). Где алчность и жадность, там всегда он. Недаром сказано: «Не можете служить Богу и маммоне» (Мф. 6:24).

                ## Четвёртый всадник — смерть

                Всадник на бледном коне, «которому имя смерть; и ад следовал за ним» (Откр. 6:8). Он поглощает души людей. Где болезни и проклятия, там и он.

                ## Как устоять

                Избежать всего этого можно только через Слово Божие. Именно оно названо «мечом духовным» (Еф. 6:17) и «щитом веры», которым можно угасить все раскалённые стрелы лукавого (Еф. 6:16).

                Продолжение: [[fifth-horseman|пятый всадник — как избежать смерти]].
                """,
            BodyEn = """
                In the sixth chapter of Revelation, as the Lamb opens the first four seals, four riders appear on horses of different colours (Revelation 6:1–8). Below is my understanding of whom they represent and where they can be recognised today.

                ## The first rider — Satan

                The rider on the white horse holds a bow (Revelation 6:2). This is Satan, who is able to deceive people, and his arrows are "the flaming arrows of the evil one" (Ephesians 6:16). He "does not stand in the truth"; he is "a liar and the father of lies" (John 8:44). Wherever people put their own opinions and assorted theories in place of God's Word, he is always at work.

                ## The second rider — war

                The rider on the red horse, who "was given a large sword" and power "to take peace from the earth", so that people would kill each other (Revelation 6:4). Where there is division, he is there too, and the more hatred there is in the world, the more room he has.

                ## The third rider — mammon

                The rider on the black horse with a pair of scales in his hand (Revelation 6:5). This is mammon — the power of money, able to buy people. He is the source of all evils and sorrows: "the love of money is a root of all kinds of evil", and those who crave it "pierced themselves through with many sorrows" (1 Timothy 6:10). Where there is greed and avarice, he is always there. As it is written: "You cannot serve God and mammon" (Matthew 6:24).

                ## The fourth rider — death

                The rider on the pale horse, "whose name was Death, and Hades followed with him" (Revelation 6:8). He devours people's souls. Where there are diseases and curses, he is there too.

                ## How to stand

                The only way to escape all this is through the Word of God. It is called "the sword of the Spirit" (Ephesians 6:17), together with "the shield of faith" that extinguishes all the flaming arrows of the evil one (Ephesians 6:16).

                Continued in [[fifth-horseman|the fifth horseman — how to escape death]].
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16), "Кто такие всадники апокалипсиса".
            VideoUrl = "https://youtube.com/shorts/mIEesiTy0ek",
            Tags = ["откровение", "всадники апокалипсиса", "revelation", "four horsemen"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = programming.Id,
            Slug = "neural-network-and-the-soul",
            TitleRu = "Нейросеть и душа",
            TitleEn = "The neural network and the soul",
            SummaryRu = "Компьютер и нейросеть устроены как копия человека: электричество — душа, процессор — мозг, нейросеть — нейроны. Все совпадения и что из них следует о Создателе.",
            SummaryEn = "The computer and the neural network are built as a copy of the human being: electricity — soul, processor — brain, neural network — neurons. All the parallels, and what they say about the Creator.",
            BodyRu = """
                **Нейронная сеть** — компьютерная технология, на которой строится искусственный интеллект. Она работает на основе выбора и приоритетов: шаг за шагом взвешивает варианты, пока не придёт к определённому результату.

                Но если присмотреться, не только нейросеть, а весь компьютер устроен как **копия человека**. Создавая технику, люди раз за разом повторяют то, как устроены сами, — и почти у каждой части компьютера есть своё соответствие в нас.

                ## Компьютер — копия человека

                | Компьютер | Человек |
                |---|---|
                | **Электричество** — без него железо мёртвое | **Душа** — дыхание жизни, благодаря которому мы живём |
                | **Процессор** — выполняет вычисления | **Мозг** — обрабатывает то, что мы воспринимаем |
                | **Нейросеть** — связи, которые складываются в комбинации и выбирают результат | **Нейроны** — связи, через которые мы выбираем и расставляем приоритеты |
                | **Оперативная память** — то, с чем компьютер работает прямо сейчас | **Кратковременная память** — то, что мы держим в уме в данный момент |
                | **Жёсткий диск** — хранит всё надолго | **Долговременная память** — опыт и знания на годы |
                | **Устройства ввода** — камера, микрофон, клавиатура, датчики | **Органы чувств** — зрение, слух, осязание |
                | **Устройства вывода** — экран, динамики | **Речь, мимика и поступки** |
                | **Операционная система** — правила, по которым работает всё остальное | **Совесть** — закон, «написанный в сердцах» (Рим. 2:15) |
                | **Программы** — готовые сценарии действий | **Навыки и привычки** |
                | **Сеть и интернет** — обмен данными с другими компьютерами | **Общение** с другими людьми |
                | **Вирусы** — чужой код, который портит систему | **Ложь и соблазны**, от которых «повреждаются умы» (2 Кор. 11:3) |
                | **Разработчик** — тот, кто всё это спроектировал | **Создатель** — Бог |

                Компьютер без электричества — просто набор деталей. Так же и «тело без духа мертво» (Иак. 2:26).

                ## Нейроны — посредник между знанием и делом

                Между тем, что мы знаем и помним, и тем, что видно снаружи — нашими словами и поступками, — есть слой посередине. Он берёт то, что накоплено внутри, взвешивает, расставляет приоритеты и решает, что в итоге проявится. Эту роль и выполняют нейроны.

                Внутри нейросети множество связей, и у каждой свой **вес**, то есть приоритет. Во время обучения веса подстраиваются под примеры, и сеть начинает выбирать так, как её научили.

                Похоже и у человека: то, чем мы наполняем себя, со временем становится нашими приоритетами, а они определяют, что проявится в словах и поступках. Поэтому Писание говорит: «Больше всего хранимого храни сердце твоё, потому что из него источники жизни» (Притч. 4:23).

                ## Душа — дыхание жизни

                Душа — это дыхание жизни: «И создал Господь Бог человека из праха земного, и вдунул в лице его дыхание жизни, и стал человек душою живою» (Быт. 2:7). Она имеет доступ к духовному измерению.

                Как и нейросеть, душа не может возникнуть сама по себе. Её невозможно собрать из материи — она передаётся только через естественное рождение. Отсюда вывод: если даже копию — компьютер и нейросеть — кто-то спроектировал, то тем более оригинал, человека и его душу.

                ## Где сходство заканчивается

                Копия повторяет оригинал, но не равна ему:

                - в компьютере электричество — просто энергия, а душа живая;
                - нейросеть выбирает так, как её обучили, а человеку Бог дал свободу выбора: «Жизнь и смерть предложил я тебе… избери жизнь» (Втор. 30:19);
                - нейросеть служит задаче, которую поставил разработчик, а человек сам решает, кому служить.

                ## Куда вы вкладываете свою душу?

                Вопрос в том, куда вы вкладываете свою душу — в себя или в своего Создателя. «Какая польза человеку, если он приобретёт весь мир, а душе своей повредит?» (Мф. 16:26).

                Создатель изначально задумал нашу жизнь без распрей и разногласий, без болезней и проклятий, без войн и разрушений — и обещает такую жизнь, где «не будет уже ни смерти, ни плача, ни вопля, ни болезни» (Откр. 21:4). Познайте Создателя, чтобы получить то, что Он для вас запланировал.
                """,
            BodyEn = """
                A **neural network** is the computer technology on which artificial intelligence is built. It works by choice and priority: step by step it weighs the options until it arrives at a particular result.

                But look closer, and it is not only the neural network — the whole computer is built as a **copy of the human being**. In creating technology, people again and again reproduce the way they themselves are made, and almost every part of a computer has its counterpart in us.

                ## The computer — a copy of the human being

                | Computer | Human being |
                |---|---|
                | **Electricity** — without it the hardware is dead | **The soul** — the breath of life by which we live |
                | **Processor** — carries out the computation | **Brain** — processes what we perceive |
                | **Neural network** — connections that form combinations and choose a result | **Neurons** — connections through which we choose and set priorities |
                | **RAM** — what the computer is working with right now | **Short-term memory** — what we hold in mind at the moment |
                | **Hard drive** — stores everything for the long term | **Long-term memory** — experience and knowledge kept for years |
                | **Input devices** — camera, microphone, keyboard, sensors | **The senses** — sight, hearing, touch |
                | **Output devices** — screen, speakers | **Speech, expressions and actions** |
                | **Operating system** — the rules by which everything else runs | **Conscience** — the law "written in their hearts" (Romans 2:15) |
                | **Programs** — ready-made scripts of action | **Skills and habits** |
                | **Network and internet** — exchanging data with other computers | **Communication** with other people |
                | **Viruses** — foreign code that corrupts the system | **Lies and temptations** by which "minds are corrupted" (2 Corinthians 11:3) |
                | **Developer** — the one who designed it all | **The Creator** — God |

                A computer without electricity is just a set of parts. In the same way, "the body without the spirit is dead" (James 2:26).

                ## Neurons — the go-between of knowing and doing

                Between what we know and remember and what is visible from outside — our words and actions — there is a layer in the middle. It takes what has been stored inside, weighs it, sets priorities and decides what will finally show. That is the role the neurons play.

                Inside a neural network there are many connections, each with its own **weight** — its priority. During training the weights adjust to the examples, and the network learns to choose the way it was taught.

                People are similar: whatever we fill ourselves with becomes, over time, our priorities, and those decide what shows in our words and actions. That is why Scripture says: "Keep your heart with all diligence, for out of it spring the issues of life" (Proverbs 4:23).

                ## The soul — the breath of life

                The soul is the breath of life: "And the Lord God formed man of the dust of the ground, and breathed into his nostrils the breath of life; and man became a living soul" (Genesis 2:7). It has access to the spiritual dimension.

                Like a neural network, the soul cannot come into being by itself. It cannot be assembled from matter — it is passed on only through natural birth. From this we can conclude: if even the copy — the computer and the neural network — had to be designed by someone, how much more the original, the human being and the soul.

                ## Where the likeness ends

                A copy follows the original, but it is not equal to it:

                - in a computer electricity is just energy, whereas the soul is alive;
                - a neural network chooses the way it was trained, whereas God gave people freedom of choice: "I have set before you life and death… therefore choose life" (Deuteronomy 30:19);
                - a neural network serves the task its developer set, whereas a person decides for himself whom to serve.

                ## Where do you invest your soul?

                The question is where you invest your soul — in yourself or in your Creator. "For what profit is it to a man if he gains the whole world, and loses his own soul?" (Matthew 16:26).

                The Creator originally planned our life without strife and division, without disease and curses, without war and destruction — and He promises a life where "there shall be no more death, nor sorrow, nor crying, nor pain" (Revelation 21:4). Come to know the Creator, so that you may receive what He has planned for you.
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16), "Нейросеть и душа". Draft, to be revised.
            VideoUrl = "https://youtube.com/shorts/b2ESFX2lALM",
            Tags = ["нейросеть", "душа", "искусственный интеллект", "neural network", "soul", "AI"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "model-view-controller-and-the-human-being",
            TitleRu = "Model View Controller и строение человека",
            TitleEn = "Model View Controller and the structure of a human being",
            SummaryRu = "Шаблон MVC и человек: модель — душа, вид — тело, контроллер — дух человека или Дух Божий. От того, чей дух управляет, зависит внутреннее состояние.",
            SummaryEn = "The MVC pattern and the human being: model — soul, view — body, controller — the human spirit or the Spirit of God. Whose spirit is in control shapes the inner state.",
            BodyRu = """
                **Model–View–Controller (MVC)** — шаблон программирования, который разделяет логику программы на три взаимосвязанных компонента. Удивительно, но по такому же шаблону устроен и сам человек: Писание говорит о нём как о единстве духа, души и тела (1 Фес. 5:23).

                ![Схема: Model — душа, View — тело, Controller — дух человека или Дух Божий](/images/articles/mvc-human.ru.svg)

                Это первая статья из цикла о MVC и человеке.

                ## Model — душа

                В модели хранятся все данные и особенности программы, и они могут постоянно меняться. По тому же принципу работает **душа**: в ней находятся все чувства и эмоции человека, и наше внутреннее состояние тоже всё время меняется.

                ## View — тело

                Вид (View) отвечает за отображение — внешнюю оболочку программы и её анимацию. Так же работает **тело**: оно взаимодействует с внешней средой, и именно его видят все вокруг.

                ## Controller — дух

                Контроллер обрабатывает информацию, которая приходит извне, и решает, что изменить в модели. В человеке эту роль выполняет **дух** — либо дух самого человека, либо Дух Божий. Именно он влияет на внутреннее состояние человека.

                ## Чей дух управляет?

                От того, какой «контроллер» стоит в человеке, зависит всё остальное:

                - **Когда в человеке его собственный дух**, он полностью зависит от внешней среды и от норм морали, которые предлагает мир. Что пришло снаружи — то и определяет состояние души.
                - **Когда в человеке Дух Божий**, он полностью зависит от Бога, а не от обстоятельств, и **способен любить**. «Все, водимые Духом Божиим, суть сыны Божии» (Рим. 8:14).

                ## Природа мира и природа Бога

                Разницу видно по плодам — по тому, что в итоге проявляется в душе и в поступках:

                | Природа мира (Гал. 5:19–21) | Природа Бога (Гал. 5:22–23) |
                |---|---|
                | Прелюбодеяние, блуд, нечистота, непотребство, идолослужение, волшебство, вражда, ссоры, зависть, гнев, распри, разногласия, соблазны, ереси, ненависть, убийство, пьянство, бесчинство | Любовь, радость, мир, долготерпение, благость, милосердие, вера, кротость, воздержание |

                Поэтому сказано: «Не сообразуйтесь с веком сим, но преобразуйтесь обновлением ума вашего» (Рим. 12:2). Важно не только то, что приходит к нам извне, но и то, кто обрабатывает эту информацию внутри.

                Продолжение: [[how-sin-works-model-view-controller|часть 2 — как работает грех]].
                """,
            BodyEn = """
                **Model–View–Controller (MVC)** is a programming pattern that splits a program's logic into three interconnected components. Remarkably, the human being is built on the same pattern: Scripture speaks of a person as a unity of spirit, soul and body (1 Thessalonians 5:23).

                ![Diagram: Model — soul, View — body, Controller — the human spirit or the Spirit of God](/images/articles/mvc-human.en.svg)

                This is the first article in a series on MVC and the human being.

                ## Model — the soul

                The model holds all of a program's data and characteristics, and they can change all the time. The **soul** works on the same principle: it holds all of a person's feelings and emotions, and our inner state keeps changing too.

                ## View — the body

                The view is responsible for what is displayed — the program's outer shell and its animation. The **body** works the same way: it interacts with the outside world, and it is what everyone around us sees.

                ## Controller — the spirit

                The controller processes information coming from outside and decides what to change in the model. In a person this role belongs to the **spirit** — either the person's own spirit or the Spirit of God. It is the spirit that shapes a person's inner state.

                ## Whose spirit is in control?

                Everything else depends on which "controller" is at work in a person:

                - **When a person is led by their own spirit**, they depend entirely on their surroundings and on the moral standards the world offers. Whatever comes from outside determines the state of the soul.
                - **When the Spirit of God is in a person**, they depend entirely on God rather than on circumstances, and they are **able to love**. "For as many as are led by the Spirit of God, these are sons of God" (Romans 8:14).

                ## The nature of the world and the nature of God

                The difference shows in the fruit — in what finally comes out in the soul and in a person's actions:

                | The nature of the world (Galatians 5:19–21) | The nature of God (Galatians 5:22–23) |
                |---|---|
                | Adultery, fornication, uncleanness, lewdness, idolatry, sorcery, enmity, quarrels, envy, outbursts of anger, strife, dissensions, temptations, heresies, hatred, murder, drunkenness, revelries | Love, joy, peace, longsuffering, kindness, goodness, faithfulness, gentleness, self-control |

                That is why it is written: "Do not be conformed to this world, but be transformed by the renewing of your mind" (Romans 12:2). What matters is not only what comes to us from outside, but also who processes that information within.

                Continued in [[how-sin-works-model-view-controller|part 2 — how sin works]].
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16). First of the MVC series.
            VideoUrl = "https://youtube.com/shorts/Gz0n1AY6E6s",
            Videos = [new ArticleVideo { Url = "https://www.youtube.com/watch?v=t-RsxbJMZN8", TitleRu = "Model View Controller и Библия (полная версия)", TitleEn = "Model View Controller and the Bible (full version)" }],
            Tags = ["mvc", "душа", "дух", "тело", "soul", "spirit", "body"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "model-view-controller-and-the-bible",
            TitleRu = "Model View Controller и Библия",
            TitleEn = "Model View Controller and the Bible",
            SummaryRu = "Шаблон MVC на примерах дерева, бронзы, воды и компьютера — а затем со стороны человека (дух, душа, тело) и Бога (Отец, Сын, Святой Дух).",
            SummaryEn = "The MVC pattern through a tree, bronze, water and a computer — and then from the side of the human being (spirit, soul, body) and of God (Father, Son, Holy Spirit).",
            BodyRu = """
                **Model–View–Controller (MVC)** — шаблон, который активно используется в программировании. Его суть — разделить программный код на три взаимосвязанных компонента: отдельно описать **внутреннюю структуру** объекта (Model), отдельно его **отображение** (View) и отдельно **взаимодействие с внешним миром** (Controller), а затем соединить всё это в одно целое.

                На протяжении всей статьи схема одна и та же — меняется только текст в блоках. Сначала посмотрим, как шаблон работает на простых примерах, а потом — со стороны человека и Бога.

                ## Дерево

                Возьмём дерево. Сначала описываем его внутреннюю структуру — это **Model**. Потом внешний вид — **View**. И взаимодействие с внешним миром — **Controller**.

                ![MVC: дерево и топор](/images/articles/mvc-bible-tree.ru.svg)

                Теперь возьмём топор. Сначала он воздействует на контроллер: изменится ли внутренняя структура? Затем меняется внутренняя структура, а уже от неё зависит отображение. После топора дерево может выглядеть как доски, а из досок может получиться стол.

                ## Бронзовые часы

                Бронза — это сплав двух металлов, меди и олова. Значит, внутреннюю структуру описываем через эти два металла, контроллер — как для бронзы, а отображением будут часы.

                ![MVC: бронзовые часы](/images/articles/mvc-bible-bronze.ru.svg)

                ## Вода

                Вода состоит из атомов водорода и кислорода — на их основе и описываем внутреннюю структуру. Контроллер — сама вода. А отображение напрямую зависит от того, что на неё воздействует: при холоде расстояние между молекулами уменьшается и образуется лёд, при нагреве — увеличивается, и образуется пар.

                ![MVC: вода, лёд и пар](/images/articles/mvc-bible-water.ru.svg)

                Это пример того, как у одного объекта может быть несколько отображений.

                ## Компьютер

                Компьютер работает на электричестве — это его контроллер. Внутренняя структура — операционная система, где хранится информация. Отображение — корпус и рабочий стол.

                ![MVC: компьютер](/images/articles/mvc-bible-computer.ru.svg)

                Когда мы передаём компьютеру данные, они приходят через электричество, затем меняется операционная система, а за ней — отображение. Шаблон работает и в обратную сторону: чтобы что-то отправить, мы сначала меняем отображение — нажимаем кнопку «Отправить», — берём информацию из операционной системы и передаём её по электричеству на другой компьютер.

                ## Человек

                Библия говорит, что человек состоит из духа, души и тела (1 Фес. 5:23). Это тоже можно описать через MVC:

                - **Model — душа**: чувства, эмоции, характер;
                - **View — тело**, а вместе с ним одежда и всё, как человек выглядит;
                - **Controller — дух человека**.

                ![MVC: человек](/images/articles/mvc-bible-human.ru.svg)

                Дух человека напрямую зависит от того, с кем он общается. Через общение передаётся дух, затем в душе меняются чувства и эмоции, а потом и отображение: человек может смеяться, плакать — в зависимости от того, какую информацию он впитал и что в нём заложено.

                - Если человек общается с людьми, через них передаётся **дух человека**.
                - Если источник — сатана, через него передаётся **нечистый дух**, в человеке формируется грех, и отображение зависит от того, кто им управляет.
                - Если источник — Бог, передаётся **Дух Божий**, и тогда характер и отображение становятся такими, как задумал Бог.

                ## Бог

                Теперь можно описать и Бога. Бог — Отец, Сын и Святой Дух.

                ![MVC: Бог](/images/articles/mvc-bible-god.ru.svg)

                **Controller — Святой Дух.** Через Него Бог действует в мире и в человеке.

                **Model — Отец**, и в модели — сама сущность Бога и все черты Его характера, которые открываются в Его именах:

                - **Отец** (Втор. 32:6);
                - **Дух** — «Бог есть Дух» (Ин. 4:24);
                - **Святый** (Ис. 57:15);
                - **Яхве** — имя Бога (Исх. 3:15);
                - **Эль-Шаддай** — Бог Всемогущий (Быт. 17:1);
                - **Рафа-эль** — Бог-целитель: «Я Господь, целитель твой» (Исх. 15:26);
                - **Эль-Рои** — Бог видящий (Быт. 16:13).

                **View — Слово**, через которое всё сотворено: «В начале было Слово… Всё через Него начало быть» (Ин. 1:1–3); «имя Ему: Слово Божие» (Откр. 19:13). Это Слово было создано Богом — Писание называет Его «первенцем всякой твари» (Кол. 1:15), — и оно же «стало плотью» (Ин. 1:14). Его назвали Сыном (Лк. 1:35).

                По-гречески «Слово» — *Логос*, и это слово означает не только «слово», но и «смысл», «логику».

                Сюда же относятся и другие Его именования: **Сын Человеческий** (Дан. 7:13; Мф. 16:13), **Адонай** — «сказал Господь Господу моему» (Пс. 109:1), **Учитель** — «Вы называете Меня Учителем… и правильно говорите» (Ин. 13:13), **Агнец** — «вот Агнец Божий» (Ин. 1:29), **Пророк** — «Сей есть Иисус, Пророк из Назарета» (Мф. 21:11), **Мессия** — «мы нашли Мессию» (Ин. 1:41).

                И это не все возможные отображения. Бог являл Себя:

                - как **Некто**, боровшийся с Иаковом (Быт. 32:24–28);
                - как «**подобный сыну Божию**» в огненной печи (Дан. 3:25);
                - в **облаке** над скинией (Исх. 40:38);
                - **голосом с неба** (Мф. 3:17) и **Духом в виде голубя** (Мф. 3:16);
                - через **Мелхиседека**, царя Салима и священника Бога Всевышнего (Евр. 7:1–3).

                Бог может отображаться где угодно и как угодно, и число Его отображений не ограничено — даже в одно и то же время.
                """,
            BodyEn = """
                **Model–View–Controller (MVC)** is a pattern widely used in programming. Its essence is to split program code into three interconnected components: describe an object's **internal structure** (Model) separately, its **display** (View) separately, and its **interaction with the outside world** (Controller) separately — and then join it all into one whole.

                The diagram stays the same throughout the article — only the text in the blocks changes. First let's see how the pattern works on simple examples, and then from the side of the human being and of God.

                ## A tree

                Take a tree. First we describe its internal structure — that is the **Model**. Then its outward appearance — the **View**. And its interaction with the outside world — the **Controller**.

                ![MVC: a tree and an axe](/images/articles/mvc-bible-tree.en.svg)

                Now take an axe. First it acts on the controller: will the internal structure change? Then the internal structure changes, and the display depends on it. After the axe, the tree may look like boards, and the boards may become a table.

                ## A bronze clock

                Bronze is an alloy of two metals, copper and tin. So the internal structure is described in terms of those two metals, the controller as bronze, and the display is the clock.

                ![MVC: a bronze clock](/images/articles/mvc-bible-bronze.en.svg)

                ## Water

                Water is made of hydrogen and oxygen atoms, and the internal structure is described on that basis. The controller is the water itself. The display depends directly on what acts on it: in the cold the distance between molecules shrinks and ice forms; when heated it grows, and steam forms.

                ![MVC: water, ice and steam](/images/articles/mvc-bible-water.en.svg)

                This is an example of one object having several displays.

                ## A computer

                A computer runs on electricity — that is its controller. Its internal structure is the operating system, where information is stored. Its display is the case and the desktop.

                ![MVC: a computer](/images/articles/mvc-bible-computer.en.svg)

                When we send data to a computer, it arrives through electricity, then the operating system changes, and after it the display. The pattern also works the other way: to send something, we first change the display — press the "Send" button — take the information from the operating system and pass it through electricity to another computer.

                ## The human being

                The Bible says that a person consists of spirit, soul and body (1 Thessalonians 5:23). This, too, can be described with MVC:

                - **Model — the soul**: feelings, emotions, character;
                - **View — the body**, together with clothing and everything about how a person looks;
                - **Controller — the human spirit**.

                ![MVC: a human being](/images/articles/mvc-bible-human.en.svg)

                A person's spirit depends directly on whom they communicate with. A spirit is passed on through communication; then feelings and emotions change in the soul, and after that the display: a person may laugh or cry, depending on what information they have absorbed and what has been placed in them.

                - If a person communicates with people, the **human spirit** is passed on through them.
                - If the source is Satan, an **unclean spirit** is passed on, sin takes shape in the person, and the display depends on who is in control.
                - If the source is God, the **Spirit of God** is passed on, and then the character and the display become what God intended.

                ## God

                Now God can be described too. God is the Father, the Son and the Holy Spirit.

                ![MVC: God](/images/articles/mvc-bible-god.en.svg)

                **Controller — the Holy Spirit.** Through Him God acts in the world and in a person.

                **Model — the Father**, and the model holds God's very being and all the traits of His character, revealed in His names:

                - **Father** (Deuteronomy 32:6);
                - **Spirit** — "God is Spirit" (John 4:24);
                - **the Holy One** (Isaiah 57:15);
                - **Yahweh** — the name of God (Exodus 3:15);
                - **El Shaddai** — God Almighty (Genesis 17:1);
                - **Rapha-El** — God who heals: "I am the Lord who heals you" (Exodus 15:26);
                - **El Roi** — the God who sees (Genesis 16:13).

                **View — the Word**, through whom all things were made: "In the beginning was the Word… All things were made through Him" (John 1:1–3); "His name is called The Word of God" (Revelation 19:13). This Word was brought forth by God — Scripture calls Him "the firstborn over all creation" (Colossians 1:15) — and He "became flesh" (John 1:14). He was called the Son (Luke 1:35).

                In Greek, "Word" is *Logos*, which means not only "word" but also "reason", "logic".

                His other titles belong here too: **Son of Man** (Daniel 7:13; Matthew 16:13), **Adonai** — "The Lord said to my Lord" (Psalm 110:1), **Teacher** — "You call me Teacher… and you are right" (John 13:13), **Lamb** — "Behold, the Lamb of God" (John 1:29), **Prophet** — "This is the prophet Jesus, from Nazareth" (Matthew 21:11), **Messiah** — "We have found the Messiah" (John 1:41).

                And these are not all the possible displays. God revealed Himself:

                - as **a man** who wrestled with Jacob (Genesis 32:24–28);
                - as one "**like the Son of God**" in the fiery furnace (Daniel 3:25);
                - in the **cloud** over the tabernacle (Exodus 40:38);
                - as a **voice from heaven** (Matthew 3:17) and the **Spirit descending like a dove** (Matthew 3:16);
                - through **Melchizedek**, king of Salem and priest of God Most High (Hebrews 7:1–3).

                God can be displayed anywhere and in any way, and the number of His displays is unlimited — even at one and the same time.
                """,
            // From the author's YouTube channel (POINTBREAK, 4:39). Diagrams: tools/diagrams/mvc_bible.py.
            VideoUrl = "https://www.youtube.com/watch?v=t-RsxbJMZN8",
            Videos = [new ArticleVideo { Url = "https://youtube.com/shorts/Gz0n1AY6E6s", TitleRu = "Model View Controller и строение человека", TitleEn = "Model View Controller and the structure of a human being" }],
            Tags = ["mvc", "программирование", "троица", "programming", "trinity"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "how-sin-works-model-view-controller",
            TitleRu = "Как работает грех: Model View Controller и человек, часть 2",
            TitleEn = "How sin works: Model View Controller and the human being, part 2",
            SummaryRu = "Вторая часть цикла: в человеке может действовать не один дух, а несколько. Как внешняя среда влияет на контроллер, как в душе формируется грех и как его избежать.",
            SummaryEn = "Part two of the series: more than one spirit can be at work in a person. How the outside world affects the controller, how sin forms in the soul and how to escape it.",
            BodyRu = """
                Это вторая часть цикла о шаблоне Model–View–Controller и человеке. В [[model-view-controller-and-the-human-being|первой части]] мы увидели, что человек устроен по тому же шаблону: **Model** — душа, **View** — тело, **Controller** — дух, либо дух самого человека, либо Дух Божий. Теперь эту картину нужно уточнить: контроллер в человеке может быть не один. В нём одновременно могут действовать несколько духов, и именно это помогает понять, как работает грех.

                ![Схема: внешняя среда (мир и Церковь) влияет на контроллер человека, в котором может быть несколько духов; от этого зависят душа и тело](/images/articles/mvc-sin.ru.svg)

                ## Что такое грех

                Грех — это всё, что выходит за границы Божьего слова: мысли, чувства, разные действия. Апостол Павел учил «не мудрствовать сверх того, что написано» (1 Кор. 4:6), а Иоанн пишет: «грех есть беззаконие» (1 Ин. 3:4). И всё это ведёт к смерти: «возмездие за грех — смерть, а дар Божий — жизнь вечная во Христе Иисусе» (Рим. 6:23).

                ## Внешняя среда: мир и Церковь

                Вокруг человека есть внешняя среда, и она состоит из двух частей:

                - **мир**, за которым следуют [[four-horsemen-of-the-apocalypse|всадники Апокалипсиса]] и другие разные духи;
                - **Церковь**, в которой находится Бог (о том, какой она должна быть, — в статье [[what-should-a-church-be|«Какой должна быть церковь»]]).

                Какой будет внешняя среда конкретного человека, зависит от его собственного выбора: с кем он общается, чем наполняет свою жизнь, к чему тянется.

                ## Controller: не один дух, а несколько

                Первое, на что влияет внешняя среда, — это **контроллер**. В нём может находиться:

                - **дух самого человека**;
                - **Дух Божий**;
                - **другие духи**, которые человек берёт из внешней среды, через общение и взаимодействие с кем-либо.

                Поэтому Писание предупреждает: «не всякому духу верьте, но испытывайте духов, от Бога ли они» (1 Ин. 4:1), и ещё: «худые сообщества развращают добрые нравы» (1 Кор. 15:33).

                ## Model: как в душе формируется грех

                Дальше, в зависимости от того, какой дух действует в человеке, меняется его **душа**. Если в человеке нет Духа Божьего, в душе формируется грех. Иаков описывает этот процесс почти как алгоритм: «каждый искушается, увлекаясь и обольщаясь собственною похотью; похоть же, зачав, рождает грех, а сделанный грех рождает смерть» (Иак. 1:14–15).

                ## View: как грех влияет на тело

                Грех в душе влияет и на работу **тела**: либо разрушает его, либо заставляет работать «по сценарию» тех духов, которые находятся в человеке. Павел говорит об этом так: «в членах моих вижу иной закон, противоборствующий закону ума моего» (Рим. 7:23). И параллельно с телом разрушается и душа человека.

                ## Как избежать греха

                Если грех формируется там, где нет Духа Божьего, то и выход в том, чтобы этот Дух был в человеке. Единственный способ избежать греха — **крещение**: «покайтесь, и да крестится каждый из вас во имя Иисуса Христа для прощения грехов; и получите дар Святаго Духа» (Деян. 2:38). Иисус сказал: «если кто не родится от воды и Духа, не может войти в Царствие Божие» (Ин. 3:5).

                Продолжение: [[how-death-works-model-view-controller|часть 3 — как работает смерть]].
                """,
            BodyEn = """
                This is the second part of a series on the Model–View–Controller pattern and the human being. In [[model-view-controller-and-the-human-being|the first part]] we saw that a person is built on the same pattern: **Model** is the soul, **View** is the body, and **Controller** is the spirit, either the person's own spirit or the Spirit of God. Now this picture needs refining: a person may have more than one controller. Several spirits can be at work in a person at the same time, and this is what helps us understand how sin works.

                ![Diagram: the outside world (the world and the Church) affects a person's controller, which may hold several spirits; the soul and the body depend on it](/images/articles/mvc-sin.en.svg)

                ## What sin is

                Sin is everything that goes beyond the boundaries of God's word: thoughts, feelings, various actions. The apostle Paul taught us "not to think beyond what is written" (1 Corinthians 4:6), and John writes that "sin is lawlessness" (1 John 3:4). All of it leads to death: "the wages of sin is death, but the gift of God is eternal life in Christ Jesus" (Romans 6:23).

                ## The outside world: the world and the Church

                Around every person there is an outside environment, and it has two parts:

                - **the world**, followed by [[four-horsemen-of-the-apocalypse|the horsemen of the Apocalypse]] and various other spirits;
                - **the Church**, where God is (what it should be like is covered in [[what-should-a-church-be|"What should a church be?"]]).

                What a particular person's environment looks like depends on their own choice: whom they spend time with, what they fill their life with, what they are drawn to.

                ## Controller: not one spirit but several

                The first thing the environment affects is the **controller**. It can hold:

                - **the person's own spirit**;
                - **the Spirit of God**;
                - **other spirits** that a person picks up from the environment through contact and interaction with others.

                That is why Scripture warns: "do not believe every spirit, but test the spirits, whether they are of God" (1 John 4:1), and also: "evil company corrupts good habits" (1 Corinthians 15:33).

                ## Model: how sin forms in the soul

                Next, depending on which spirit is at work in a person, their **soul** changes. If the Spirit of God is not in a person, sin forms in the soul. James describes the process almost like an algorithm: "each one is tempted when he is drawn away by his own desires and enticed. Then, when desire has conceived, it gives birth to sin; and sin, when it is full-grown, brings forth death" (James 1:14–15).

                ## View: how sin affects the body

                Sin in the soul also affects how the **body** works: it either destroys it or makes it run to the "script" of the spirits that are in the person. Paul puts it this way: "I see another law in my members, warring against the law of my mind" (Romans 7:23). And alongside the body, the person's soul is destroyed too.

                ## How to escape sin

                If sin forms where the Spirit of God is absent, then the way out is for that Spirit to be in a person. The only way to escape sin is **baptism**: "Repent, and let every one of you be baptized in the name of Jesus Christ for the remission of sins; and you shall receive the gift of the Holy Spirit" (Acts 2:38). Jesus said: "unless one is born of water and the Spirit, he cannot enter the kingdom of God" (John 3:5).

                Continued in [[how-death-works-model-view-controller|part 3 — how death works]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagram: tools/diagrams/mvc_sin.py.
            VideoUrl = "https://youtube.com/shorts/pwlC3vHmLdE",
            Videos = [new ArticleVideo { Url = "https://youtube.com/shorts/Gz0n1AY6E6s", TitleRu = "Model View Controller и строение человека (часть 1)", TitleEn = "Model View Controller and the structure of a human being (part 1)" }],
            Tags = ["mvc", "грех", "дух", "крещение", "programming", "sin", "spirit", "baptism"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "how-death-works-model-view-controller",
            TitleRu = "Как работает смерть: Model View Controller и человек, часть 3",
            TitleEn = "How death works: Model View Controller and the human being, part 3",
            SummaryRu = "Третья часть цикла: всадник по имени «Смерть», первая и вторая смерть — и кто наследует вечную жизнь.",
            SummaryEn = "Part three of the series: the horseman named Death, the first and the second death — and who inherits eternal life.",
            BodyRu = """
                Это третья часть цикла о шаблоне Model–View–Controller и человеке. В [[model-view-controller-and-the-human-being|первой части]] мы разобрали, что **Model** — это душа, **View** — тело, **Controller** — дух. Во [[how-sin-works-model-view-controller|второй части]] увидели, что в контроллере может действовать несколько духов и что без Духа Божьего в душе формируется грех. Теперь — следующий шаг: куда этот процесс ведёт и как работает смерть.

                Смерть — это отсутствие жизни в человеке. Есть два вида смерти — **первая** и **вторая**, а ещё есть всадник Апокалипсиса по имени **Смерть**.

                ![Схема: всадник «Смерть» и ад вселяются в человека, поражают душу, и тело теряет связь с душой и духом](/images/articles/mvc-death.ru.svg)

                ## Всадник по имени «Смерть»

                Библия описывает этого всадника так: «конь бледный, и на нём всадник, которому имя смерть; и ад следовал за ним» (Откр. 6:8). Подробнее о всех четырёх всадниках — в статье [[four-horsemen-of-the-apocalypse|«Четыре всадника Апокалипсиса»]].

                По схеме это работает так:

                - **Controller.** Смерть и ад, которые следуют за ним, вселяются в человека.
                - **Model.** Они поражают душу. После этого приходят болезни, проклятия и адские муки.
                - **View.** Жизнь в человеке разрушается, и это доходит до тела.

                ## Смерть первая

                Первая смерть — это **физическая смерть**, полное поражение тела. Тело полностью теряет связь и с душой, и с духом: «тело без духа мертво» (Иак. 2:26). Остаётся мёртвое тело без жизни, «и возвратится прах в землю, чем он и был; а дух возвратится к Богу, Который дал его» (Еккл. 12:7).

                Воскресить и восстановить тело не способен никто, кроме Бога: «как Отец воскрешает мёртвых и оживляет, так и Сын оживляет, кого хочет» (Ин. 5:21).

                ## Смерть вторая

                Вторая смерть — это **огненное озеро**: «смерть и ад повержены в озеро огненное. Это смерть вторая. И кто не был записан в книге жизни, тот был брошен в озеро огненное» (Откр. 20:14–15).

                Туда попадают нечистые духи (Мф. 25:41) и души людей, не записанные в книге жизни, то есть люди, у которых нет Божьей природы.

                ## Мёртвые при жизни

                Есть и ещё одно упоминание смерти. Павел пишет живым людям: «и вас, мёртвых по преступлениям и грехам вашим» (Еф. 2:1). Он обращается явно не к умершим телам, а к тем, кто ходит, говорит и читает его письмо. Значит, человек может быть мёртв ещё при жизни — когда в нём нет настоящей жизни и его дела не ведут к жизни. Похожие слова есть и в Откровении: «ты носишь имя, будто жив, но ты мёртв» (Откр. 3:1).

                И тут же Павел говорит, что из этого состояния есть выход: Бог «нас, мёртвых по преступлениям, оживотворил со Христом» (Еф. 2:5).

                ## Кто наследует жизнь

                Люди, у которых есть Божья природа, наследуют Царство Небесное (Мф. 25:34), новые совершенные тела и вечную жизнь: «сеется в тлении, восстаёт в нетлении… сеется тело душевное, восстаёт тело духовное» (1 Кор. 15:42–44). Апостол Пётр пишет, что через обетования мы можем стать «причастниками Божеского естества» (2 Пет. 1:4).

                Чтобы получить эту природу, нужно очиститься от нечистых духов и принять Дух Божий — то есть заменить «контроллер», о котором шла речь во [[how-sin-works-model-view-controller|второй части]].

                Продолжение: [[what-church-god-builds-model-view-presenter|часть 4 — какую церковь строит Бог]].
                """,
            BodyEn = """
                This is the third part of a series on the Model–View–Controller pattern and the human being. In [[model-view-controller-and-the-human-being|the first part]] we saw that **Model** is the soul, **View** is the body and **Controller** is the spirit. In [[how-sin-works-model-view-controller|the second part]] we saw that several spirits can be at work in the controller, and that without the Spirit of God sin forms in the soul. Now the next step: where this process leads and how death works.

                Death is the absence of life in a person. There are two kinds of death — **the first** and **the second** — and there is also a horseman of the Apocalypse named **Death**.

                ![Diagram: the horseman Death and Hades enter a person, strike the soul, and the body loses its bond with the soul and spirit](/images/articles/mvc-death.en.svg)

                ## The horseman named Death

                The Bible describes this horseman: "a pale horse. And the name of him who sat on it was Death, and Hades followed with him" (Revelation 6:8). More on all four horsemen in [[four-horsemen-of-the-apocalypse|"The four horsemen of the Apocalypse"]].

                In terms of the diagram it works like this:

                - **Controller.** Death, and Hades following him, enter the person.
                - **Model.** They strike the soul. After that come diseases, curses and torments of hell.
                - **View.** Life in the person is destroyed, and this reaches the body.

                ## The first death

                The first death is **physical death**, the complete defeat of the body. The body completely loses its bond with both the soul and the spirit: "the body without the spirit is dead" (James 2:26). What remains is a dead body without life: "the dust will return to the earth as it was, and the spirit will return to God who gave it" (Ecclesiastes 12:7).

                No one but God can raise and restore the body: "as the Father raises the dead and gives life to them, even so the Son gives life to whom He will" (John 5:21).

                ## The second death

                The second death is **the lake of fire**: "Death and Hades were cast into the lake of fire. This is the second death. And anyone not found written in the Book of Life was cast into the lake of fire" (Revelation 20:14–15).

                Unclean spirits go there (Matthew 25:41), and so do the souls of people not written in the Book of Life — that is, people who do not have God's nature.

                ## Dead while alive

                There is one more mention of death. Paul writes to living people: "And you He made alive, who were dead in trespasses and sins" (Ephesians 2:1). He is clearly not addressing dead bodies but people who walk, talk and read his letter. So a person can be dead while still alive — when there is no real life in them and their deeds do not lead to life. Revelation has similar words: "you have a name that you are alive, but you are dead" (Revelation 3:1).

                And Paul immediately shows the way out of this state: God "made us alive together with Christ, even when we were dead in trespasses" (Ephesians 2:5).

                ## Who inherits life

                People who have God's nature inherit the Kingdom of Heaven (Matthew 25:34), new perfect bodies and eternal life: "it is sown in corruption, it is raised in incorruption… it is sown a natural body, it is raised a spiritual body" (1 Corinthians 15:42–44). The apostle Peter writes that through the promises we may become "partakers of the divine nature" (2 Peter 1:4).

                To receive this nature, a person needs to be cleansed of unclean spirits and receive the Spirit of God — that is, to replace the "controller" discussed in [[how-sin-works-model-view-controller|the second part]].

                Continued in [[what-church-god-builds-model-view-presenter|part 4 — what church God builds]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagram: tools/diagrams/mvc_death.py.
            VideoUrl = "https://youtube.com/shorts/L94HOIw_m0Y",
            Videos =
            [
                new ArticleVideo { Url = "https://youtube.com/shorts/Gz0n1AY6E6s", TitleRu = "Model View Controller и строение человека (часть 1)", TitleEn = "Model View Controller and the structure of a human being (part 1)" },
                new ArticleVideo { Url = "https://youtube.com/shorts/pwlC3vHmLdE", TitleRu = "Как работает грех (часть 2)", TitleEn = "How sin works (part 2)" },
            ],
            Tags = ["mvc", "смерть", "вечная жизнь", "programming", "death", "eternal life"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "what-church-god-builds-model-view-presenter",
            TitleRu = "Какую церковь строит Бог: Model View Presenter, часть 4",
            TitleEn = "What church God builds: Model View Presenter, part 4",
            SummaryRu = "Четвёртая часть цикла: тот же шаблон уровнем выше. Человек с Духом Божьим становится частью Церкви, где Model — люди, View — тело Христа, Presenter — Дух Святой.",
            SummaryEn = "Part four of the series: the same pattern one level up. A person with the Spirit of God becomes part of the Church, where Model is people, View is the body of Christ and Presenter is the Holy Spirit.",
            BodyRu = """
                Это четвёртая часть цикла. В [[model-view-controller-and-the-human-being|первой]], [[how-sin-works-model-view-controller|второй]] и [[how-death-works-model-view-controller|третьей]] частях шаблон Model–View–Controller описывал одного человека. Теперь — уточнение: тот же шаблон работает и на уровне выше, только в другом виде. Человек, в котором действует Дух Божий, сам становится частью модели большего объекта — **Церкви**. А у Церкви вместо контроллера — **Presenter**, то есть это шаблон **Model–View–Presenter (MVP)**.

                Церковь — это основной проект Бога, который предназначен для спасения людей. Она строится из живых камней: «и сами, как живые камни, устрояйте из себя дом духовный» (1 Пет. 2:5) — и не зависит от местоположения: «наступает время, когда и не на горе сей, и не в Иерусалиме будете поклоняться Отцу… истинные поклонники будут поклоняться Отцу в духе и истине» (Ин. 4:21–23). Подробнее о самой церкви — в статье [[what-should-a-church-be|«Какой должна быть церковь»]].

                ![Схема: человек (MVC #1) с Духом Божьим становится частью модели Церкви — «люди»; у Церкви View — тело Иисуса Христа, Presenter — Дух Святой](/images/articles/mvc-church.ru.svg)

                ## Сначала — человек (MVC #1)

                Чтобы человек стал частью Церкви, в нём самом должен работать правильный шаблон:

                - **Controller (дух)** — Дух Божий: «не вы будете говорить, но Дух Отца вашего будет говорить в вас» (Мф. 10:20). Он появляется при рождении свыше, или рождении от Духа: «если кто не родится от воды и Духа, не может войти в Царствие Божие» (Ин. 3:3–5).
                - **Model (душа)** — в ней прописано Слово Божие: «вложу законы Мои в мысли их, и напишу их на сердцах их» (Евр. 8:10). Отсюда единомыслие и единодушие: «будьте единомысленны, имейте ту же любовь, будьте единодушны и единомысленны» (Флп. 2:2).
                - **View** — такой человек отображает Иисуса Христа: «уже не я живу, но живёт во мне Христос» (Гал. 2:20).

                И такие люди являются прочным фундаментом для Церкви.

                ## Model — люди

                Первый компонент Церкви — **модель**. Ею являются люди, в которых есть Дух Божий, единомыслие и единодушие, в которых прописано Божье слово и которые отображают Христа. Так было в первой церкви: «у множества же уверовавших было одно сердце и одна душа» (Деян. 4:32).

                ## View — тело Иисуса Христа

                Второй компонент — **вид**. Им является тело Иисуса Христа: «и вы — тело Христово, а порознь — члены» (1 Кор. 12:27). То есть тем, что делал Иисус, должна заниматься и Церковь: «верующий в Меня, дела, которые творю Я, и он сотворит» (Ин. 14:12). И её действия никак не должны уклоняться от Его учения.

                ## Presenter — Дух Святой

                Третий компонент — **презентер**. Им является Дух Святой, Утешитель (Ин. 14:26). От Него происходит **исполнение** Духом Святым (Деян. 2:3–4), и от Него появляются новые возможности: дары исцеления, иные языки и другие дары, предназначенные для строительства Церкви (1 Кор. 12:3–13). «Но каждому даётся проявление Духа на пользу» (1 Кор. 12:7).

                Чтобы это было, должны быть выполнены все условия, описанные выше: сначала правильно должен работать сам человек (MVC #1).

                ## Итог

                Если Церковь строится на Божьем слове, она отображает Иисуса Христа. А если она строится не на Божьем слове, она становится престолом для сатаны (ср. Откр. 2:13).

                Продолжение: [[how-god-is-model-view-controller|часть 5 — как устроен Бог]].
                """,
            BodyEn = """
                This is the fourth part of the series. In [[model-view-controller-and-the-human-being|the first]], [[how-sin-works-model-view-controller|second]] and [[how-death-works-model-view-controller|third]] parts the Model–View–Controller pattern described a single person. Now a refinement: the same pattern also works one level up, only in a different form. A person in whom the Spirit of God is at work becomes part of the model of a larger object — **the Church**. And instead of a controller, the Church has a **Presenter**, which makes it the **Model–View–Presenter (MVP)** pattern.

                The Church is God's main project, meant for the salvation of people. It is built of living stones: "you also, as living stones, are being built up a spiritual house" (1 Peter 2:5) — and it does not depend on a location: "the hour is coming when you will neither on this mountain, nor in Jerusalem, worship the Father… the true worshipers will worship the Father in spirit and truth" (John 4:21–23). More about the church itself in [[what-should-a-church-be|"What should a church be?"]].

                ![Diagram: a person (MVC #1) with the Spirit of God becomes part of the Church's model — "people"; the Church's View is the body of Jesus Christ, its Presenter is the Holy Spirit](/images/articles/mvc-church.en.svg)

                ## First, the person (MVC #1)

                For a person to become part of the Church, the right pattern has to be working in the person first:

                - **Controller (spirit)** — the Spirit of God: "it is not you who speak, but the Spirit of your Father who speaks in you" (Matthew 10:20). He comes at the new birth, the birth of the Spirit: "unless one is born of water and the Spirit, he cannot enter the kingdom of God" (John 3:3–5).
                - **Model (soul)** — the Word of God is written into it: "I will put My laws in their mind and write them on their hearts" (Hebrews 8:10). Hence one mind and one accord: "being like-minded, having the same love, being of one accord, of one mind" (Philippians 2:2).
                - **View** — such a person displays Jesus Christ: "it is no longer I who live, but Christ lives in me" (Galatians 2:20).

                And such people are a firm foundation for the Church.

                ## Model — people

                The first component of the Church is the **model**. It is made up of people in whom the Spirit of God is, who are of one mind and one accord, in whom God's word is written and who display Christ. That is how the first church was: "the multitude of those who believed were of one heart and one soul" (Acts 4:32).

                ## View — the body of Jesus Christ

                The second component is the **view**. It is the body of Jesus Christ: "now you are the body of Christ, and members individually" (1 Corinthians 12:27). That is, the Church must do what Jesus did: "he who believes in Me, the works that I do he will do also" (John 14:12). And its actions must never stray from His teaching.

                ## Presenter — the Holy Spirit

                The third component is the **presenter**. It is the Holy Spirit, the Helper (John 14:26). From Him comes the **filling** with the Holy Spirit (Acts 2:3–4), and from Him come new abilities: gifts of healing, other tongues and other gifts meant for building up the Church (1 Corinthians 12:3–13). "But the manifestation of the Spirit is given to each one for the profit of all" (1 Corinthians 12:7).

                For this to happen, all the conditions described above must be met: first the person (MVC #1) has to be working rightly.

                ## Summary

                If the Church is built on God's word, it displays Jesus Christ. If it is built not on God's word, it becomes a throne for Satan (compare Revelation 2:13).

                Continued in [[how-god-is-model-view-controller|part 5 — how God is]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagram: tools/diagrams/mvc_church.py.
            VideoUrl = "https://youtube.com/shorts/hpFmwIpyV1I",
            Videos =
            [
                new ArticleVideo { Url = "https://youtube.com/shorts/JcYY4ntbIjY", TitleRu = "Какая церковь правильная", TitleEn = "Which church is right" },
                new ArticleVideo { Url = "https://youtube.com/shorts/Gz0n1AY6E6s", TitleRu = "Model View Controller и строение человека (часть 1)", TitleEn = "Model View Controller and the structure of a human being (part 1)" },
            ],
            Tags = ["mvp", "mvc", "церковь", "Дух Святой", "programming", "church", "holy spirit"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = studies.Id,
            Slug = "fifth-horseman",
            TitleRu = "Пятый всадник: как избежать смерти",
            TitleEn = "The fifth horseman: how to escape death",
            SummaryRu = "Продолжение статьи о четырёх всадниках: всадник на белом коне из Откровения 19 — Верный и Истинный, у Которого ключи ада и смерти.",
            SummaryEn = "A sequel to the four horsemen: the rider on the white horse in Revelation 19 — Faithful and True, who holds the keys of Hades and Death.",
            BodyRu = """
                Это продолжение статьи [[four-horsemen-of-the-apocalypse|«Кто такие всадники апокалипсиса»]]. Там речь шла о четырёх всадниках, которые несут обман, войну, любовь к деньгам и смерть. Но в Откровении есть и пятый всадник — и именно через Него можно избежать смерти.

                ## Всадник на белом коне

                «И увидел я отверстое небо, и вот конь белый, и сидящий на нём называется Верный и Истинный, Который праведно судит и воинствует. Очи у Него как пламень огненный, и на голове Его много диадим… Имя Ему: Слово Божие. И воинства небесные следовали за Ним на конях белых, облечённые в виссон белый и чистый» (Откр. 19:11–14).

                Первый всадник тоже приходит на белом коне (Откр. 6:2), но это подделка. Настоящий Всадник — Верный и Истинный, и имя Ему — Слово Божие.

                ## Кто Он

                Он был подобен человекам: «уничижил Себя Самого, приняв образ раба, сделавшись подобным человекам» (Флп. 2:6–7). И обитал вместе с ними: «Слово стало плотью и обитало с нами» (Ин. 1:14).

                Он исцелял больных (Лк. 4:40) и воскрешал мёртвых людей — как Лазаря, который был во гробе уже четыре дня (Ин. 11:11–44).

                Он учил о Своём Царстве (Мф. 13:31–47), которое находится вне материи: «Царство Моё не от мира сего» (Ин. 18:36). И о том, как избежать смерти: «кто соблюдёт слово Моё, тот не увидит смерти вовек» (Ин. 8:51), — а потом и вечного суда: «слушающий слово Моё и верующий… на суд не приходит, но перешёл от смерти в жизнь» (Ин. 5:24).

                ## Ключи ада и смерти

                Его предали на распятие (Мф. 27:26). Он умер на кресте (Мф. 27:50) и воскрес на третий день: «Его нет здесь — Он воскрес, как сказал» (Мф. 28:6). Он забрал ключи от ада и смерти: «был мёртв, и се, жив во веки веков… и имею ключи ада и смерти» (Откр. 1:18).

                То есть у четвёртого всадника, Смерти, за которым следует ад (Откр. 6:8), есть Тот, Кто сильнее его и держит его ключи. Подробнее о том, как работает смерть, — в статье [[how-death-works-model-view-controller|«Как работает смерть»]].

                ## Он оберегает Свою Церковь

                Он вознёсся на небо (Деян. 1:9) и оберегает Свою Церковь: в Его деснице семь звёзд — ангелы семи церквей, и Он ходит посреди светильников (Откр. 1:16–20). А Церковь, которая следует за Ним, вознесётся в последнее время: «Блаженны те, которые соблюдают заповеди Его, чтобы иметь им право на древо жизни и войти в город воротами» (Откр. 22:14).
                """,
            BodyEn = """
                This continues the article [[four-horsemen-of-the-apocalypse|"Who are the four horsemen of the Apocalypse"]]. That article was about four riders who bring deception, war, the love of money and death. But Revelation has a fifth rider too — and it is through Him that death can be escaped.

                ## The rider on the white horse

                "Now I saw heaven opened, and behold, a white horse. And He who sat on him was called Faithful and True, and in righteousness He judges and makes war. His eyes were like a flame of fire, and on His head were many crowns… His name is called The Word of God. And the armies in heaven, clothed in fine linen, white and clean, followed Him on white horses" (Revelation 19:11–14).

                The first rider also comes on a white horse (Revelation 6:2), but he is a counterfeit. The true Rider is Faithful and True, and His name is the Word of God.

                ## Who He is

                He was made like men: He "made Himself of no reputation, taking the form of a bondservant, and coming in the likeness of men" (Philippians 2:6–7). And He dwelt among them: "the Word became flesh and dwelt among us" (John 1:14).

                He healed the sick (Luke 4:40) and raised the dead — like Lazarus, who had already been in the tomb four days (John 11:11–44).

                He taught about His Kingdom (Matthew 13:31–47), which is beyond matter: "My kingdom is not of this world" (John 18:36). And about how to escape death: "if anyone keeps My word he shall never see death" (John 8:51) — and then eternal judgment too: "he who hears My word and believes… shall not come into judgment, but has passed from death into life" (John 5:24).

                ## The keys of Hades and Death

                He was handed over to be crucified (Matthew 27:26). He died on the cross (Matthew 27:50) and rose on the third day: "He is not here; for He is risen, as He said" (Matthew 28:6). He took the keys of Hades and Death: "I was dead, and behold, I am alive forevermore… And I have the keys of Hades and of Death" (Revelation 1:18).

                So the fourth rider, Death, with Hades following him (Revelation 6:8), has Someone stronger than him who holds his keys. More on how death works in [[how-death-works-model-view-controller|"How death works"]].

                ## He protects His Church

                He ascended to heaven (Acts 1:9) and protects His Church: in His right hand are seven stars — the angels of the seven churches — and He walks among the lampstands (Revelation 1:16–20). And the Church that follows Him will be taken up in the last time: "Blessed are those who do His commandments, that they may have the right to the tree of life, and may enter through the gates into the city" (Revelation 22:14).
                """,
            // From the author's YouTube channel (POINTBREAK, Short).
            VideoUrl = "https://youtube.com/shorts/omV_BhOY0gM",
            Videos = [new ArticleVideo { Url = "https://youtube.com/shorts/mIEesiTy0ek", TitleRu = "Кто такие всадники апокалипсиса", TitleEn = "Who are the horsemen of the Apocalypse" }],
            Tags = ["всадники апокалипсиса", "откровение", "смерть", "воскресение", "apocalypse", "revelation", "death", "resurrection"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "how-god-is-model-view-controller",
            TitleRu = "Как устроен Бог: Model View Controller, часть 5",
            TitleEn = "How God is: Model View Controller, part 5",
            SummaryRu = "Пятая часть цикла: Model — Бог Отец, Святый, View — Слово Божие, ставшее плотью, Controller — Дух Святой. И что это значит для человека.",
            SummaryEn = "Part five of the series: Model is God the Father, the Holy One; View is the Word of God made flesh; Controller is the Holy Spirit. And what it means for a person.",
            BodyRu = """
                Это пятая часть цикла. В [[model-view-controller-and-the-human-being|первой части]] шаблон Model–View–Controller описывал человека, а в [[what-church-god-builds-model-view-presenter|четвёртой]] — Церковь. Теперь — Тот, по Чьему образу создан человек и Кто строит Церковь.

                Бог — это Тот, Кем всё сотворено (Ин. 1:3). Мы созданы по образу и подобию Бога (Быт. 1:26) и тоже состоим из трёх компонентов — духа, души и тела (1 Фес. 5:23). Поэтому и Бога можно описать тем же шаблоном.

                ![Схема: Model — Бог Отец, View — Слово Божие (Иисус, Сын Божий), Controller — Дух Святой](/images/articles/mvc-god.ru.svg)

                ## Model — Бог Отец

                Первый компонент — **модель**. Ею является Бог Отец, Который от начала Сущий (1 Ин. 2:13), Который есть Дух (Ин. 4:24) и Который есть любовь (1 Ин. 4:8).

                И Он **Святый**: «Свят, Свят, Свят Господь Саваоф! вся земля полна славы Его!» (Ис. 6:3). «Так говорит Высокий и Превознесённый, вечно Живущий, — Святый имя Его» (Ис. 57:15). Поэтому и нам сказано: «будьте святы, потому что Я свят» (1 Пет. 1:16).

                Его Дух появляется в человеке, когда тот рождается свыше (Ин. 3:3–6), и меняет его природу: «кто во Христе, тот новая тварь» (2 Кор. 5:17).

                ## View — Слово Божие

                Второй компонент — **вид**. Им является Слово Божие, которое было от начала (Ин. 1:1) и которое стало плотью (Ин. 1:14). Ему нарекли имя Иисус (Мф. 1:21), и Он — Сын Божий (Лк. 1:35).

                Слово проникает глубоко внутрь — «до разделения души и духа» (Евр. 4:12), очищает человека от греха: «вы уже очищены через слово, которое Я проповедал вам» (Ин. 15:3) — и прописывается в его сердце: «вложу законы Мои в мысли их, и напишу их на сердцах их» (Евр. 8:10).

                ## Controller — Дух Святой

                Третий компонент — **контроллер**. Им является Дух Святой. От Него происходит исполнение (Деян. 2:4) и появляются новые возможности — дары (1 Кор. 12:4–11). Начиная с Нового Завета Он является компонентом для строительства Церкви: «на котором и вы устрояетесь в жилище Божие Духом» (Еф. 2:22).

                ## Итог

                Если в нас есть Дух Божий, в сердце прописано Божье слово и мы исполняем Его волю, то у нас есть доступ к Царству Небесному: «не всякий, говорящий Мне: „Господи! Господи!“, войдёт в Царство Небесное, но исполняющий волю Отца Моего Небесного» (Мф. 7:21). А иначе ждёт огненное озеро (Откр. 20:15) — о нём подробнее в статье [[how-death-works-model-view-controller|«Как работает смерть»]].

                Как Бог раскрывается в Своих именах и отображениях — в статье [[model-view-controller-and-the-bible|«Model View Controller и Библия»]].

                Продолжение: [[another-comforter-model-view-controller|часть 6 — другой Утешитель]].
                """,
            BodyEn = """
                This is the fifth part of the series. In [[model-view-controller-and-the-human-being|the first part]] the Model–View–Controller pattern described a person, and in [[what-church-god-builds-model-view-presenter|the fourth]] the Church. Now, the One in whose image a person is made and who builds the Church.

                God is the One by whom all things were made (John 1:3). We are made in the image and likeness of God (Genesis 1:26), and we too consist of three components — spirit, soul and body (1 Thessalonians 5:23). So God can be described with the same pattern.

                ![Diagram: Model — God the Father, View — the Word of God (Jesus, the Son of God), Controller — the Holy Spirit](/images/articles/mvc-god.en.svg)

                ## Model — God the Father

                The first component is the **model**. It is God the Father, who is from the beginning (1 John 2:13), who is Spirit (John 4:24) and who is love (1 John 4:8).

                And He is **Holy**: "Holy, holy, holy is the Lord of hosts; the whole earth is full of His glory!" (Isaiah 6:3). "Thus says the High and Lofty One who inhabits eternity, whose name is Holy" (Isaiah 57:15). That is why we are told: "Be holy, for I am holy" (1 Peter 1:16).

                His Spirit comes into a person when that person is born again (John 3:3–6), and changes their nature: "if anyone is in Christ, he is a new creation" (2 Corinthians 5:17).

                ## View — the Word of God

                The second component is the **view**. It is the Word of God, which was from the beginning (John 1:1) and became flesh (John 1:14). He was given the name Jesus (Matthew 1:21), and He is the Son of God (Luke 1:35).

                The Word goes deep inside — "even to the division of soul and spirit" (Hebrews 4:12), cleanses a person from sin: "you are already clean because of the word which I have spoken to you" (John 15:3) — and is written into the heart: "I will put My laws in their mind and write them on their hearts" (Hebrews 8:10).

                ## Controller — the Holy Spirit

                The third component is the **controller**. It is the Holy Spirit. From Him comes the filling (Acts 2:4) and new abilities appear — gifts (1 Corinthians 12:4–11). Starting with the New Testament He is the component for building the Church: "in whom you also are being built together for a dwelling place of God in the Spirit" (Ephesians 2:22).

                ## Summary

                If the Spirit of God is in us, God's word is written in our heart and we do His will, then we have access to the Kingdom of Heaven: "Not everyone who says to Me, 'Lord, Lord,' shall enter the kingdom of heaven, but he who does the will of My Father in heaven" (Matthew 7:21). Otherwise, the lake of fire awaits (Revelation 20:15) — more on that in [[how-death-works-model-view-controller|"How death works"]].

                How God is revealed in His names and displays is covered in [[model-view-controller-and-the-bible|"Model View Controller and the Bible"]].

                Continued in [[another-comforter-model-view-controller|part 6 — another Comforter]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagram: tools/diagrams/mvc_god.py.
            VideoUrl = "https://youtube.com/shorts/ma8bIbupJ4U",
            Videos = [new ArticleVideo { Url = "https://www.youtube.com/watch?v=t-RsxbJMZN8", TitleRu = "Model View Controller и Библия", TitleEn = "Model View Controller and the Bible" }],
            Tags = ["mvc", "Бог", "троица", "святость", "programming", "god", "trinity", "holiness"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = mvc.Id,
            Slug = "another-comforter-model-view-controller",
            TitleRu = "Другой Утешитель: Model View Controller, часть 6",
            TitleEn = "Another Comforter: Model View Controller, part 6",
            SummaryRu = "Шестая часть цикла: почему в Ин. 14:16 Дух Святой назван другим Утешителем — через шаблон Model–View–Controller у человека и у Бога.",
            SummaryEn = "Part six of the series: why John 14:16 calls the Holy Spirit another Comforter, through the Model–View–Controller pattern in a person and in God.",
            BodyRu = """
                Это шестая часть цикла и продолжение [[how-god-is-model-view-controller|пятой]]. Там шаблон Model–View–Controller описывал, как устроен Бог. Здесь — одно место из Евангелия, которое этим шаблоном хорошо объясняется.

                «И Я умолю Отца, и даст вам другого Утешителя, да пребудет с вами вовек, Духа истины, Которого мир не может принять, потому что не видит Его и не знает Его» (Ин. 14:16–17).

                Почему Дух назван именно **другим** Утешителем? Чтобы это понять, начнём с человека.

                ## Человек-утешитель

                Человек состоит из духа, души и тела (1 Фес. 5:23). В шаблоне:

                - **Model** — душа: в ней хранится то, какой человек внутри;
                - **View** — тело: то, как человек отображается, как его видят другие;
                - **Controller** — дух: он считывает то, что в душе, и меняет отображение человека.

                Если человек по своей сути утешитель, то и виден он будет как утешитель — его слова, поступки, само присутствие утешают. Но для этого и его дух должен работать как утешитель: считывать, что в душе, и выводить это наружу.

                ![Схема: у человека Model — душа, View — тело, Controller — дух, и каждый компонент работает как утешитель](/images/articles/mvc-comforter-human.ru.svg)

                ## Бог-Утешитель

                Человек создан по образу и подобию Бога (Быт. 1:26), поэтому тот же шаблон подходит и к Богу. Как в [[how-god-is-model-view-controller|пятой части]]:

                - **Model** — Бог Отец;
                - **View** — Сын, Слово, ставшее плотью (Ин. 1:14);
                - **Controller** — Дух Святой.

                У пророка Исаии Бог прямо называет Себя Утешителем: «Я, Я Сам — Утешитель ваш» (Ис. 51:12); «Как утешает кого-либо мать его, так утешу Я вас» (Ис. 66:13). Значит, Модель — Утешитель.

                А раз Модель — Утешитель, то и Её отображение — Сын — работает как утешитель. Пока Иисус был с учениками, Он и был их утешителем.

                И раз отображение утешает, значит, и Контроллер — Дух Божий — тоже работает как утешитель. Поэтому Иисус и говорит о **другом** Утешителе: Сын утешал, будучи рядом во плоти, а Дух Святой продолжает то же самое изнутри и пребывает «вовек».

                ![Схема: у Бога Model — Отец, View — Сын, Controller — Дух Святой, и каждый — Утешитель](/images/articles/mvc-comforter-god.ru.svg)

                ## Почему мир не может принять Его

                Мир «не видит Его и не знает Его». Контроллер сам по себе не виден — видно только то, что он выводит. Поэтому Духа узнаёт тот, в ком Он действует: «вы знаете Его, ибо Он с вами пребывает и в вас будет» (Ин. 14:17).

                Продолжение: [[how-human-nature-changes-relationships|как меняется природа человека — отношения]].
                """,
            BodyEn = """
                This is the sixth part of the series and a follow-up to [[how-god-is-model-view-controller|the fifth]]. There the Model–View–Controller pattern described how God is. Here, one passage from the Gospel that this pattern explains well.

                "And I will pray the Father, and He will give you another Helper, that He may abide with you forever — the Spirit of truth, whom the world cannot receive, because it neither sees Him nor knows Him" (John 14:16–17).

                Why is the Spirit called **another** Comforter? To see it, let's start with a person.

                ## A person who comforts

                A person consists of spirit, soul and body (1 Thessalonians 5:23). In the pattern:

                - **Model** — the soul: it holds what a person is like inside;
                - **View** — the body: how a person is displayed, how others see them;
                - **Controller** — the spirit: it reads what is in the soul and changes how the person is displayed.

                If a person is a comforter at heart, they will be seen as a comforter: their words, actions and very presence comfort. But for that their spirit must work as a comforter too, reading what is in the soul and bringing it out.

                ![Diagram: in a person, Model is the soul, View is the body, Controller is the spirit, and each works as a comforter](/images/articles/mvc-comforter-human.en.svg)

                ## God the Comforter

                A person is made in the image and likeness of God (Genesis 1:26), so the same pattern fits God. As in [[how-god-is-model-view-controller|part five]]:

                - **Model** — God the Father;
                - **View** — the Son, the Word made flesh (John 1:14);
                - **Controller** — the Holy Spirit.

                Through the prophet Isaiah God calls Himself the Comforter directly: "I, even I, am He who comforts you" (Isaiah 51:12); "As one whom his mother comforts, so I will comfort you" (Isaiah 66:13). So the Model is a Comforter.

                And since the Model is a Comforter, its display, the Son, works as a comforter too. While Jesus was with the disciples, He was their comforter.

                And since the display comforts, the Controller, the Spirit of God, also works as a comforter. That is why Jesus speaks of **another** Comforter: the Son comforted by being near in the flesh, and the Holy Spirit carries on the same from within and abides "forever".

                ![Diagram: in God, Model is the Father, View is the Son, Controller is the Holy Spirit, and each is the Comforter](/images/articles/mvc-comforter-god.en.svg)

                ## Why the world cannot receive Him

                The world "neither sees Him nor knows Him". A controller is not visible by itself; only what it brings out is seen. So the Spirit is known by the one in whom He works: "you know Him, for He dwells with you and will be in you" (John 14:17).

                Continued in [[how-human-nature-changes-relationships|how human nature changes — relationships]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagrams: tools/diagrams/mvc_comforter.py.
            VideoUrl = "https://youtube.com/shorts/NKHM34Vyb4E",
            Tags = ["mvc", "Утешитель", "Дух Святой", "programming", "comforter", "holy spirit"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = nature.Id,
            Slug = "how-human-nature-changes-relationships",
            TitleRu = "Отношения — как меняется природа человека, часть 1",
            TitleEn = "Relationships — how human nature changes, part 1",
            SummaryRu = "Природа человека меняется через отношения и через адаптацию и формирование. Первая часть: как в отношениях дух одного человека передаётся другому — через шаблон Model–View–Controller.",
            SummaryEn = "Human nature changes through relationships and through adaptation and formation. Part one: how in a relationship the spirit of one person passes to another, through the Model–View–Controller pattern.",
            BodyRu = """
                Это продолжение цикла о шаблоне Model–View–Controller. В [[another-comforter-model-view-controller|предыдущей части]] речь шла о том, как дух выводит наружу то, что в душе. Теперь — о том, как меняется сама природа человека.

                Природа человека меняется двумя путями:

                1. **Отношения.**
                2. **Адаптация и формирование.**

                Эта статья — о первом пути.

                ## Что такое отношения

                Отношения — это когда один человек взаимодействует с другим, и между ними передаётся внутренняя природа. Они становятся как одно целое.

                Библия говорит об этом прямо: «оставит человек отца своего и мать свою и прилепится к жене своей; и будут одна плоть» (Быт. 2:24).

                ## Как это работает

                Человек состоит из духа, души и тела (1 Фес. 5:23). В шаблоне:

                - **Model** — душа: чувства, эмоции, характер;
                - **View** — тело: то, как человек отображается;
                - **Controller** — дух.

                Возьмём двух людей, например Ромео и Джульетту. Когда один человек взаимодействует с другим, у него открывается доступ к внутренней природе другого, и в нём образуется дух другого человека. Теперь в его контроллере не только свой дух, но и дух того, с кем он связан.

                Дальше всё идёт по шаблону. В зависимости от того, какой дух в человеке, меняется его душа — чувства, эмоции, характер. А в зависимости от души меняется и отображение человека: то, как он выглядит, говорит и поступает.

                И это работает в обе стороны. Когда второй человек взаимодействует с первым, в него так же передаётся дух первого.

                ![Схема: Ромео и Джульетта как два проекта с папками Controller (дух), Model (душа) и View (отображение); через общение JulietController попадает в папку Controller у Ромео](/images/articles/mvc-relations.ru.svg)

                На схеме это видно как в коде: у Ромео в папке Controller рядом с его собственным RomeoController появляется JulietController — дух Джульетты. И уже он влияет на то, что происходит в его душе и как он отображается.

                ## Что из этого следует

                Раз дух передаётся, то не всё равно, с кем человек связан. «Общающийся с мудрыми будет мудр, а кто дружит с глупыми, развратится» (Притч. 13:20); «худые сообщества развращают добрые нравы» (1 Кор. 15:33).

                Павел показывает то же самое с двух сторон: «совокупляющийся с блудницею становится одно тело с нею», а «соединяющийся с Господом есть один дух с Господом» (1 Кор. 6:16–17). Отношения с Богом работают по тому же шаблону: Его Дух приходит в человека и меняет его природу — об этом в [[how-god-is-model-view-controller|пятой части]].

                Продолжение: [[how-human-nature-changes-adaptation-formation|часть 2 — адаптация и формирование]].
                """,
            BodyEn = """
                This continues the series on the Model–View–Controller pattern. [[another-comforter-model-view-controller|The previous part]] was about how the spirit brings out what is in the soul. Now, about how a person's very nature changes.

                A person's nature changes in two ways:

                1. **Relationships.**
                2. **Adaptation and formation.**

                This article is about the first one.

                ## What relationships are

                A relationship is when one person interacts with another, and their inner nature passes between them. They become like one whole.

                The Bible says it plainly: "a man shall leave his father and mother and be joined to his wife, and they shall become one flesh" (Genesis 2:24).

                ## How it works

                A person consists of spirit, soul and body (1 Thessalonians 5:23). In the pattern:

                - **Model** — the soul: feelings, emotions, character;
                - **View** — the body: how the person is displayed;
                - **Controller** — the spirit.

                Take two people, for example Romeo and Juliet. When one interacts with the other, they gain access to the other's inner nature, and the other person's spirit forms in them. Now their controller holds not only their own spirit but also the spirit of the one they are joined to.

                From there everything follows the pattern. Depending on what spirit is in a person, their soul changes: feelings, emotions, character. And depending on the soul, the person's display changes too: how they look, speak and act.

                And it works both ways. When the second person interacts with the first, the spirit of the first passes into them in the same way.

                ![Diagram: Romeo and Juliet as two projects with Controller (spirit), Model (soul) and View (display) folders; through contact JulietController ends up in Romeo's Controller folder](/images/articles/mvc-relations.en.svg)

                The diagram shows it as in code: in Romeo's Controller folder, next to his own RomeoController, a JulietController appears: Juliet's spirit. And it now affects what happens in his soul and how he is displayed.

                ## What follows from this

                Since the spirit passes on, it matters whom a person is joined to. "He who walks with wise men will be wise, but the companion of fools will be destroyed" (Proverbs 13:20); "evil company corrupts good habits" (1 Corinthians 15:33).

                Paul shows the same from two sides: "he who is joined to a harlot is one body with her", and "he who is joined to the Lord is one spirit with Him" (1 Corinthians 6:16–17). A relationship with God works by the same pattern: His Spirit comes into a person and changes their nature, as described in [[how-god-is-model-view-controller|part five]].

                Continued in [[how-human-nature-changes-adaptation-formation|part 2 — adaptation and formation]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagram: tools/diagrams/mvc_relations.py.
            VideoUrl = "https://youtube.com/shorts/G-GLzH8wSVE",
            Tags = ["mvc", "отношения", "природа человека", "programming", "relationships", "human nature"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = nature.Id,
            Slug = "how-human-nature-changes-adaptation-formation",
            TitleRu = "Адаптация и формирование — как меняется природа человека, часть 2",
            TitleEn = "Adaptation and formation — how human nature changes, part 2",
            SummaryRu = "Ещё два пути, которыми меняется внутренняя природа человека: адаптация (человек наблюдает, и в нём формируется дух) и формирование (один человек передаёт свой дух другому) — через шаблон Model–View–Controller.",
            SummaryEn = "Two more ways a person's inner nature changes: adaptation (a person observes and a spirit forms in them) and formation (one person passes their spirit to another), through the Model–View–Controller pattern.",
            BodyRu = """
                Это вторая часть. В [[how-human-nature-changes-relationships|первой]] внутренняя природа человека менялась через отношения. Здесь — ещё два пути: **адаптация** и **формирование**. Шаблон тот же: Model — душа (чувства, эмоции, характер), View — тело, Controller — дух.

                ## Адаптация

                Адаптация — это когда человек приспосабливается к чему-либо. Воздействовать на него при этом не нужно. Ему достаточно наблюдать за людьми — вживую или через фильмы, сериалы, соцсети — или за определёнными обстоятельствами, чтобы потом самому что-то делать так же.

                Пока человек наблюдает за другим, в нём определённым образом формируется дух — или создаётся копия духа того, за кем он наблюдает. Дальше по шаблону: формируются чувства, эмоции и характер, а потом меняется и отображение человека.

                ![Схема адаптации: Person1 наблюдает за Person2 (обратного воздействия нет), и в контроллере Person1 появляется копия духа Person2](/images/articles/mvc-adaptation.ru.svg)

                Поэтому Библия говорит и о том, на кого смотреть: «не сообразуйтесь с веком сим, но преобразуйтесь обновлением ума вашего» (Рим. 12:2); «не подражай злу, но добру» (3 Ин. 11); «будьте подражателями мне, как я Христу» (1 Кор. 11:1).

                ## Формирование

                Формирование — это когда один человек формирует другого. Тут внешней среды мало: нужно именно взаимодействие с другим человеком.

                Сначала передаётся дух того, кто формирует. В контроллере второго человека рядом с его собственным духом появляется дух первого. А дальше душа и тело формируются по подобию того человека.

                ![Схема формирования: Person1 и Person2 взаимодействуют, дух Person1 передаётся в контроллер Person2 (обратно — нет), и Person2 формируется по его подобию](/images/articles/mvc-formation.ru.svg)

                Так Павел пишет тем, кого он наставлял: «дети мои, для которых я снова в муках рождения, доколе не изобразится в вас Христос!» (Гал. 4:19). И в конечном счёте Бог формирует человека так же — «быть подобными образу Сына Своего» (Рим. 8:29): «мы все... преображаемся в тот же образ от славы в славу, как от Господня Духа» (2 Кор. 3:18).
                """,
            BodyEn = """
                This is the second part. In [[how-human-nature-changes-relationships|the first]] a person's inner nature changed through relationships. Here are two more ways: **adaptation** and **formation**. The pattern is the same: Model is the soul (feelings, emotions, character), View is the body, Controller is the spirit.

                ## Adaptation

                Adaptation is when a person adjusts to something. No one needs to act on them for that. It is enough for them to observe people — in person or through films, series, social media — or certain circumstances, so as to later do something the same way themselves.

                While a person observes another, a spirit forms in them in a certain way, or a copy of the spirit of the one they are watching is created. Then it follows the pattern: feelings, emotions and character form, and then the person's display changes too.

                ![Adaptation diagram: Person1 observes Person2 (no influence back), and a copy of Person2's spirit appears in Person1's controller](/images/articles/mvc-adaptation.en.svg)

                That is why the Bible also speaks about whom to look at: "do not be conformed to this world, but be transformed by the renewing of your mind" (Romans 12:2); "do not imitate what is evil, but what is good" (3 John 11); "imitate me, just as I also imitate Christ" (1 Corinthians 11:1).

                ## Formation

                Formation is when one person forms another. Here the surroundings are not enough: it takes actual interaction with another person.

                First the spirit of the one who forms passes on. In the second person's controller, next to their own spirit, the spirit of the first appears. Then soul and body are formed in the likeness of that person.

                ![Formation diagram: Person1 and Person2 interact, Person1's spirit passes into Person2's controller (not the other way), and Person2 is formed in its likeness](/images/articles/mvc-formation.en.svg)

                This is how Paul writes to those he guided: "my little children, for whom I labor in birth again until Christ is formed in you" (Galatians 4:19). And ultimately God forms a person the same way, "to be conformed to the image of His Son" (Romans 8:29): "we all... are being transformed into the same image from glory to glory, just as by the Spirit of the Lord" (2 Corinthians 3:18).
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Diagrams: tools/diagrams/mvc_nature.py.
            VideoUrl = "https://youtube.com/shorts/LGzWPzRWEkQ",
            Tags = ["mvc", "адаптация", "формирование", "природа человека", "programming", "adaptation", "formation", "human nature"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = foundations.Id,
            Slug = "repentance",
            TitleRu = "Покаяние",
            TitleEn = "Repentance",
            SummaryRu = "Покаяние — обращение от мёртвых дел и вера в Бога. Четыре вида сердец из притчи о сеятеле и почему покаянием приобретается доброе сердце.",
            SummaryEn = "Repentance is turning from dead works and faith toward God. The four kinds of hearts from the parable of the sower, and why repentance is how a good heart is gained.",
            BodyRu = """
                Покаяние — это обращение от мёртвых дел и вера в Бога. Именно так оно названо среди основ учения: «оставив начатки учения Христова, поспешим к совершенству; и не станем снова полагать основания обращению от мёртвых дел и вере в Бога» (Евр. 6:1).

                Чтобы понять, зачем нужно покаяние, стоит посмотреть, какими бывают сердца.

                ## Четыре вида сердец

                В притче о сеятеле Иисус описывает четыре вида почвы, на которую падает семя (Мф. 13:3–8, 18–23). Это и есть четыре вида сердец: **при дороге**, **каменистое**, **тернистое** и **доброе**.

                ### Сердце при дороге

                Это сердце, в котором есть гордость, безразличие и эгоизм. В нём работает пренебрежение к другим людям. И всё доброе, что в него вкладывается, может быть потеряно — или украдено, как птицы склевали семя при дороге (Мф. 13:4).

                ### Каменистое сердце

                Это сердце, которое зависит от внешнего мира — от людей, обстоятельств и так далее. При одних обстоятельствах человек может быть гиперактивным, на адреналине, при других — скрытным и пассивным. И если что-то идёт не по плану, таких людей рядом нет (Мф. 13:21).

                ### Тернистое сердце

                Это сердце, наполненное алчностью и жадностью: постоянное стремление к чему-либо ради собственной выгоды. Ради своих целей такой человек готов пожертвовать кем угодно и чем угодно.

                Если в такое сердце сеется доброе, оно никак не прорастает (Мф. 13:22). Или это же доброе прорастает в виде терния, то есть во что-то плохое (Мф. 13:7). Или используется в плохих целях.

                ### Доброе сердце

                Это сердце, в котором преобладают любовь и смирение, а также сострадание. Оно не превозносится и не ищет своего (1 Кор. 13:4–7).

                ## Зачем покаяние

                Чтобы приобрести доброе сердце, как раз и работает покаяние: человек оборачивается от мёртвых дел — от гордости, безразличия, зависимости от обстоятельств, жадности — и обращается с верой к Богу.

                Покаяние — первый шаг и в крещении: об этом в статье [[baptism|«Крещение»]].
                """,
            BodyEn = """
                Repentance is turning away from dead works and faith toward God. That is exactly how it is named among the foundations of the teaching: "leaving the discussion of the elementary principles of Christ, let us go on to perfection, not laying again the foundation of repentance from dead works and of faith toward God" (Hebrews 6:1).

                To see why repentance is needed, it helps to look at what kinds of hearts there are.

                ## Four kinds of hearts

                In the parable of the sower Jesus describes four kinds of ground the seed falls on (Matthew 13:3–8, 18–23). These are the four kinds of hearts: **by the wayside**, **rocky**, **thorny** and **good**.

                ### The wayside heart

                This is a heart with pride, indifference and selfishness in it. Disregard for other people works in it. And all the good that is put into it can be lost, or stolen, as the birds devoured the seed by the wayside (Matthew 13:4).

                ### The rocky heart

                This is a heart that depends on the outside world: on people, circumstances and so on. In some circumstances such a person can be hyperactive, running on adrenaline; in others, withdrawn and passive. And if something does not go to plan, they are not there (Matthew 13:21).

                ### The thorny heart

                This is a heart full of greed and covetousness: a constant striving for something for one's own gain. For their goals such a person is ready to sacrifice anyone and anything.

                If good is sown in such a heart, it does not grow at all (Matthew 13:22). Or the same good grows up as thorns, that is, into something bad (Matthew 13:7). Or it is used for bad ends.

                ### The good heart

                This is a heart where love and humility prevail, and compassion too. It does not puff itself up and does not seek its own (1 Corinthians 13:4–7).

                ## Why repentance

                Repentance is exactly what works to gain a good heart: a person turns away from dead works (pride, indifference, dependence on circumstances, greed) and turns with faith to God.

                Repentance is also the first step of baptism: see [[baptism|"Baptism"]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Matthew / 1 Corinthians refs as shown on screen in the video.
            VideoUrl = "https://youtube.com/shorts/ZWb9UwveW2o",
            Tags = ["покаяние", "сердце", "притча о сеятеле", "repentance", "heart", "parable of the sower"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = foundations.Id,
            Slug = "baptism",
            TitleRu = "Крещение",
            TitleEn = "Baptism",
            SummaryRu = "Крещение — погружение, при котором человек становится подобным тому, в кого погружается. Три этапа крещения в Бога: в Отца, в Сына и в Духа.",
            SummaryEn = "Baptism is immersion in which a person becomes like the one they are immersed into. The three stages of baptism into God: into the Father, the Son and the Spirit.",
            BodyRu = """
                Крещение — это погружение во что-либо или в кого-либо. При этом тот, кого погружают, становится подобным тому, в кого он погружается.

                Чтобы быть крещённым в Бога, нужно пройти три этапа, и именно в таком порядке (Мф. 28:19, Деян. 2:38, Деян. 19:3–6).

                ## Первый — крещение в Отца

                Это крещение **в любовь** (Мф. 22:37, Мк. 12:27, 1 Ин. 4:8, 16) и крещение **в покаяние** (Деян. 19:4).

                Покаяние — это обращение от мёртвых дел и вера в Бога (Евр. 6:1). Подробнее о нём — в статье [[repentance|«Покаяние»]].

                При этом свой дух сменяется на Дух Божий, и происходит рождение свыше (Ин. 20:22, Ин. 3:3).

                ## Второй — крещение в Сына

                Это крещение в Иисуса Христа и в Его Слово (Деян. 19:5, Откр. 19:13).

                Оно начинается с водного крещения: старая греховная природа уходит, и душа обновляется (Деян. 2:38). А дальше она продолжает обновляться через причастие (Мф. 26:26–28).

                ## Третий — крещение в Духа

                Это принятие дара Духа Святого и Его силы (Деян. 2:38, Деян. 1:8). При этом появляются новые возможности: дары исцеления, иные языки и другие дары, предназначенные для строительства церкви (1 Кор. 12:4–10). О том, как Бог строит Церковь, — в статье [[what-church-god-builds-model-view-presenter|«Какую церковь строит Бог»]].

                ## Итог

                Получается, чтобы быть крещённым в Бога, нужно, чтобы сначала было покаяние, потом наполнение Божьим словом, и чтобы человек был частью церкви.

                И каждый может спокойно, для себя, задать себе вопрос: а во что или в кого я крещён?

                Что идёт после начал учения — в статье [[spiritual-age|«Духовный возраст»]].
                """,
            BodyEn = """
                Baptism is immersion into something or someone. The one who is immersed becomes like the one into whom they are immersed.

                To be baptized into God, a person goes through three stages, and in exactly this order (Matthew 28:19, Acts 2:38, Acts 19:3–6).

                ## First: baptism into the Father

                This is baptism **into love** (Matthew 22:37, Mark 12:27, 1 John 4:8, 16) and baptism **into repentance** (Acts 19:4).

                Repentance is turning from dead works and faith toward God (Hebrews 6:1). More on it in [[repentance|"Repentance"]].

                Here one's own spirit is exchanged for the Spirit of God, and the new birth from above takes place (John 20:22, John 3:3).

                ## Second: baptism into the Son

                This is baptism into Jesus Christ and into His Word (Acts 19:5, Revelation 19:13).

                It begins with water baptism: the old sinful nature goes away and the soul is renewed (Acts 2:38). And after that it keeps being renewed through communion (Matthew 26:26–28).

                ## Third: baptism into the Spirit

                This is receiving the gift of the Holy Spirit and His power (Acts 2:38, Acts 1:8). New abilities appear: gifts of healing, other tongues and other gifts meant for building the church (1 Corinthians 12:4–10). How God builds the Church is covered in [[what-church-god-builds-model-view-presenter|"What church God builds"]].

                ## Summary

                So, to be baptized into God, there first has to be repentance, then being filled with God's word, and being part of the church.

                And anyone can calmly ask themselves: into what, or into whom, am I baptized?

                What comes after the elementary principles is covered in [[spiritual-age|"Spiritual age"]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Scripture refs exactly as shown on screen in the video.
            VideoUrl = "https://youtube.com/shorts/k8UYqwlvom4",
            Tags = ["крещение", "покаяние", "Дух Святой", "baptism", "repentance", "holy spirit"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        db.Articles.Add(new Article
        {
            Id = Guid.NewGuid(),
            CategoryId = foundations.Id,
            Slug = "spiritual-age",
            TitleRu = "Духовный возраст",
            TitleEn = "Spiritual age",
            SummaryRu = "Как понять, насколько человек духовный: четыре уровня духовного развития — дети, отроки, юноши и отцы (1 Ин. 2:12–14).",
            SummaryEn = "How to tell how spiritual a person is: four levels of spiritual growth — children, young boys, young men and fathers (1 John 2:12–14).",
            BodyRu = """
                Как понять, насколько человек духовный? В мире людей делят по возрасту: дети, отроки, юноши, отцы. Те же категории есть и в Писании, когда речь о духовном росте: «Пишу вам, дети... Пишу вам, отцы... Пишу вам, юноши... Пишу вам, отроки» (1 Ин. 2:12–14).

                Значит, их можно отнести и к духовному развитию человека. Получается четыре уровня.

                ## Первый уровень — дети

                Дети разбираются в началах учения Иисуса Христа. Это покаяние, вера в Бога, крещения, возложение рук, воскресение мёртвых и вечный суд (Евр. 6:1–2). На этом основании стоит всё христианство.

                Это то самое «молоко», с которого начинают: «всякий, питаемый молоком, несведущ в слове правды, потому что он младенец» (Евр. 5:13). Подробнее — в статьях [[repentance|«Покаяние»]] и [[baptism|«Крещение»]].

                ## Второй уровень — отроки

                Отроки исполняют семь принципов благодати из послания к Евреям (Евр. 13:1–7):

                1. братолюбие (Евр. 13:1);
                2. страннолюбие (Евр. 13:2);
                3. память об узниках (Евр. 13:3);
                4. честный брак (Евр. 13:4);
                5. нрав несребролюбивый (Евр. 13:5);
                6. память о наставниках (Евр. 13:7);
                7. подражание их вере (Евр. 13:7).

                ## Третий уровень — юноши

                Юноши приносят пять жертв священства — «священство святое, чтобы приносить духовные жертвы» (1 Пет. 2:5):

                1. хвалу Богу (Евр. 13:15);
                2. благотворение (Евр. 13:16);
                3. общительность (Евр. 13:16);
                4. повиновение наставникам (Евр. 13:17);
                5. пребывание в ведении — то есть исполнение воли Божьей: «чтобы вам познавать, что есть воля Божия, благая, угодная и совершенная» (Рим. 12:2).

                О юношах сказано: «вы сильны, и слово Божие пребывает в вас» (1 Ин. 2:14).

                ## Четвёртый уровень — отцы

                Последний уровень — отцы. Это те, кто духовно формирует людей от начала до конца, то есть от покаяния до совершенства (Евр. 6:1; Кол. 1:28), и так, чтобы те тоже рождались духовно.

                Как пишет Павел: «у вас тысячи наставников во Христе, но не много отцов; я родил вас во Христе Иисусе благовествованием» (1 Кор. 4:15). Как это формирование работает, разобрано в статье [[how-human-nature-changes-adaptation-formation|«Адаптация и формирование»]].
                """,
            BodyEn = """
                How can you tell how spiritual a person is? In the world people are divided by age: children, young boys, young men, fathers. The same categories appear in Scripture when it speaks of spiritual growth: "I write to you, little children... I write to you, fathers... I write to you, young men" (1 John 2:12–14).

                So they can also be applied to a person's spiritual development. That gives four levels.

                ## Level one: children

                Children understand the elementary principles of the teaching of Jesus Christ: repentance, faith toward God, baptisms, the laying on of hands, the resurrection of the dead and eternal judgment (Hebrews 6:1–2). All of Christianity stands on this foundation.

                This is the "milk" one starts with: "everyone who partakes only of milk is unskilled in the word of righteousness, for he is a babe" (Hebrews 5:13). More in [[repentance|"Repentance"]] and [[baptism|"Baptism"]].

                ## Level two: young boys

                Young boys live out the seven principles of grace from the letter to the Hebrews (Hebrews 13:1–7):

                1. brotherly love (Hebrews 13:1);
                2. hospitality to strangers (Hebrews 13:2);
                3. remembering prisoners (Hebrews 13:3);
                4. honorable marriage (Hebrews 13:4);
                5. a life free of the love of money (Hebrews 13:5);
                6. remembering one's leaders (Hebrews 13:7);
                7. imitating their faith (Hebrews 13:7).

                ## Level three: young men

                Young men bring the five sacrifices of the priesthood, "a holy priesthood, to offer up spiritual sacrifices" (1 Peter 2:5):

                1. praise to God (Hebrews 13:15);
                2. doing good (Hebrews 13:16);
                3. sharing (Hebrews 13:16);
                4. obeying one's leaders (Hebrews 13:17);
                5. abiding in knowledge, that is, doing God's will: "that you may prove what is that good and acceptable and perfect will of God" (Romans 12:2).

                Of young men it is said: "you are strong, and the word of God abides in you" (1 John 2:14).

                ## Level four: fathers

                The last level is fathers. These are the ones who spiritually form people from beginning to end, from repentance to perfection (Hebrews 6:1; Colossians 1:28), and in such a way that they too are born spiritually.

                As Paul writes: "though you might have ten thousand instructors in Christ, yet you do not have many fathers; for in Christ Jesus I have begotten you through the gospel" (1 Corinthians 4:15). How this formation works is covered in [[how-human-nature-changes-adaptation-formation|"Adaptation and formation"]].
                """,
            // From the author's YouTube channel (POINTBREAK, Short). Scripture refs chosen editorially (the author asked to pick them).
            VideoUrl = "https://youtube.com/shorts/5rn0up3aINU",
            Tags = ["духовный рост", "начала учения", "благодать", "священство", "spiritual growth", "grace", "priesthood"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        // Distinct timestamps in seeding order, so lists and the sidebar tree keep the series order.
        var step = 0;
        foreach (var article in db.ChangeTracker.Entries<Article>().Select(e => e.Entity).ToList())
        {
            var at = now.AddMinutes(step++);
            article.CreatedAt = at;
            article.UpdatedAt = at;
            article.PublishedAt = at;
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} starter categories and starter articles.", categories.Length);
    }
}
