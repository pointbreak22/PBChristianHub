using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.SeedData;

/// <summary>
/// Starter categories and one welcome article, inserted only into an empty database so the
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

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} starter categories and a welcome article.", categories.Length);
    }
}
