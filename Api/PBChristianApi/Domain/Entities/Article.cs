namespace Domain.Entities;

/// <summary>
/// One wiki article / blog post, written in both languages. The body is Markdown and may link
/// to other articles wiki-style with [[slug]] or [[slug|text]] (resolved by the client).
/// Every save through the admin panel stores the previous state as an <see cref="ArticleRevision"/>.
/// </summary>
public class Article
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    /// <summary>URL segment (/articles/{slug}) — unique, latin, kebab-case, shared by both languages.</summary>
    public string Slug { get; set; } = null!;

    public string TitleEn { get; set; } = "";
    public string TitleRu { get; set; } = "";
    /// <summary>One or two sentences for cards, lists and the default meta description.</summary>
    public string SummaryEn { get; set; } = "";
    public string SummaryRu { get; set; } = "";
    /// <summary>Markdown.</summary>
    public string BodyEn { get; set; } = "";
    public string BodyRu { get; set; } = "";

    /// <summary>Optional SEO overrides; when empty the title/summary are used.</summary>
    public string SeoTitleEn { get; set; } = "";
    public string SeoTitleRu { get; set; } = "";
    public string SeoDescriptionEn { get; set; } = "";
    public string SeoDescriptionRu { get; set; } = "";

    /// <summary>Attached video (YouTube, Vimeo, Rutube…), embedded on the article page.</summary>
    public string? VideoUrl { get; set; }
    /// <summary>Optional English-language version of the main video (e.g. from an English channel);
    /// the /en page shows it instead of <see cref="VideoUrl"/>.</summary>
    public string? VideoUrlEn { get; set; }
    /// <summary>Optional cover picture (absolute URL or a path under the client's public/).</summary>
    public string? CoverImageUrl { get; set; }
    public List<string> Tags { get; set; } = [];
    /// <summary>Links to additional material, shown under the article.</summary>
    public List<ArticleLink> Links { get; set; } = [];

    /// <summary>More videos on the same topic, shown under the article as "Видео по теме".</summary>
    public List<ArticleVideo> Videos { get; set; } = [];

    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
}
