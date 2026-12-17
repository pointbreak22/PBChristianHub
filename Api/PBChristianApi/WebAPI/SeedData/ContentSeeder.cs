using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.SeedData;

/// <summary>
/// Starter categories and articles (a welcome article and the first real ones, based on the
/// author's videos "Что такое Библия" and "Какая церковь правильная"), inserted only into an empty database so the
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

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} starter categories and starter articles.", categories.Length);
    }
}
