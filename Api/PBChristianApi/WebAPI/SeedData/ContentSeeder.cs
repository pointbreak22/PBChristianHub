using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.SeedData;

/// <summary>
/// Starter categories and articles (a welcome article and the real ones, based on the
/// author's videos), inserted only into an empty database so the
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
            Slug = "what-a-church-should-be",
            TitleRu = "Какой должна быть церковь",
            TitleEn = "What a church should be",
            SummaryRu = "Четыре библейских ориентира для церкви: верность Божьему слову, служители от Бога, начатки учения и исполнение Божьей воли.",
            SummaryEn = "Four biblical landmarks for a church: faithfulness to God's word, ministers given by God, the foundations of the teaching and doing God's will.",
            BodyRu = """
                Вопрос «какая церковь правильная?» задают многие. Эта статья не сравнивает конфессии и никого не судит. Она предлагает посмотреть, какой церковь описана в Библии, и каждому самому сверить с этим свою жизнь и своё собрание.

                ## Что такое церковь

                В Ветхом Завете люди строили храм как место поклонения Богу. В Новом Завете Бог живёт в самих людях (1 Коринфянам 3:16), и церковью называется уже не здание, а собрание людей во имя Бога (Матфея 18:20).

                ## 1. Опора на Божье слово

                Основание церкви — неискажённое Божье слово (подробнее о нём — в статье [[what-is-the-bible|«Что такое Библия»]]). Когда его место занимают другие учения, собрание теряет связь с Богом, а это опасно для самих людей. Поэтому услышанное стоит сверять с Писанием, как делали жители Верии (Деяния 17:11).

                ## 2. Служители, поставленные Богом

                Духовную власть в церкви даёт Бог. Писание называет апостолов, пророков, евангелистов, пастырей и учителей (Ефесянам 4:11). Другого источника у духовной власти, по Библии, нет.

                ## 3. Начатки учения

                В церкви должны знать основы, перечисленные в Послании к Евреям (6:1–2):

                - покаяние и вера в Бога;
                - учение о крещениях;
                - возложение рук;
                - воскресение мёртвых;
                - вечный суд.

                Без этих основ трудно по-настоящему узнать Бога.

                ## 4. Исполнение Божьей воли

                Иисус поручил ученикам нести неискажённое Евангелие по всему миру (Матфея 28:19–20, Марка 16:15). Живые отношения с Богом видны в том, что человек исполняет Его волю.

                ## Вместо вывода

                Эти ориентиры даны не для того, чтобы осуждать других, а чтобы проверить себя: на чём стоит моя вера и чему учат там, куда я прихожу? Ответ лучше всего искать в самой Библии и в молитве.
                """,
            BodyEn = """
                Many people ask, "Which church is the right one?" This article does not compare denominations or judge anyone. It looks at how the Bible describes the church and invites each reader to compare their own life and congregation with it.

                ## What the church is

                In the Old Testament people built a temple as a place to worship God. In the New Testament God lives in people themselves (1 Corinthians 3:16), and the church is no longer a building but people gathered in God's name (Matthew 18:20).

                ## 1. Standing on God's word

                The foundation of the church is the undistorted word of God (more about it in [[what-is-the-bible|"What is the Bible"]]). When other teachings take its place, a congregation loses its connection with God, and that is dangerous for the people in it. So it is worth checking what we hear against Scripture, as the Bereans did (Acts 17:11).

                ## 2. Ministers given by God

                Spiritual authority in the church comes from God. Scripture names apostles, prophets, evangelists, pastors and teachers (Ephesians 4:11). According to the Bible, spiritual authority has no other source.

                ## 3. The foundations of the teaching

                A church should know the basics listed in the Letter to the Hebrews (6:1–2):

                - repentance and faith in God;
                - teaching about baptisms;
                - the laying on of hands;
                - the resurrection of the dead;
                - eternal judgment.

                Without these foundations it is hard to truly know God.

                ## 4. Doing God's will

                Jesus told His disciples to carry the undistorted Gospel to the whole world (Matthew 28:19–20, Mark 16:15). A living relationship with God shows in doing His will.

                ## In place of a conclusion

                These landmarks are not given for condemning others but for examining ourselves: what does my faith stand on, and what is taught where I go? The best place to look for the answer is the Bible itself, and prayer.
                """,
            // From the author's YouTube channel (POINTBREAK, Shorts, 2024-11-16), worded more gently
            // than the video at the author's request; the Bible references were added for the article.
            VideoUrl = "https://youtube.com/shorts/JcYY4ntbIjY",
            Tags = ["церковь", "church", "библия", "bible"],
            IsPublished = true,
            CreatedAt = now,
            UpdatedAt = now,
            PublishedAt = now,
        });

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} starter categories and starter articles.", categories.Length);
    }
}
