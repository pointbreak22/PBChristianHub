namespace Application.CQRS.Articles.DTOs;

// Every DTO carries both languages; the client shows the one matching the URL ('/' = ru, '/en' = en).

public record CategoryRefDto(string Slug, string NameEn, string NameRu);

public record ArticleLinkDto(string Url, string? TitleEn, string? TitleRu, string? NoteEn, string? NoteRu);

/// <summary>Language: "ru" / "en" = only on that version of the site, "" or null = both.</summary>
public record ArticleVideoDto(string Url, string? TitleEn, string? TitleRu, string? Language);

public record ArticleSummaryDto(
    Guid Id,
    string Slug,
    CategoryRefDto? Category,
    string TitleEn,
    string TitleRu,
    string SummaryEn,
    string SummaryRu,
    string? CoverImageUrl,
    bool HasVideo,
    List<string> Tags,
    bool IsPublished,
    DateTime? PublishedAt,
    DateTime UpdatedAt);

public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize);

public record ArticleDetailsDto(
    Guid Id,
    string Slug,
    string TitleEn,
    string TitleRu,
    string SummaryEn,
    string SummaryRu,
    string BodyEn,
    string BodyRu,
    string SeoTitleEn,
    string SeoTitleRu,
    string SeoDescriptionEn,
    string SeoDescriptionRu,
    string? VideoUrl,
    string? VideoUrlEn,
    string? CoverImageUrl,
    List<string> Tags,
    List<ArticleLinkDto> Links,
    List<ArticleVideoDto> Videos,
    DateTime? PublishedAt,
    DateTime UpdatedAt,
    /// <summary>Root category → … → the article's own category.</summary>
    List<CategoryRefDto> Breadcrumbs,
    List<ArticleSummaryDto> Related);

/// <summary>Everything the admin editor shows and sends back.</summary>
public record ArticleEditDto(
    Guid? Id,
    Guid CategoryId,
    string? Slug,
    string TitleEn,
    string TitleRu,
    string? SummaryEn,
    string? SummaryRu,
    string? BodyEn,
    string? BodyRu,
    string? SeoTitleEn,
    string? SeoTitleRu,
    string? SeoDescriptionEn,
    string? SeoDescriptionRu,
    string? VideoUrl,
    string? VideoUrlEn,
    string? CoverImageUrl,
    List<string>? Tags,
    List<ArticleLinkDto>? Links,
    List<ArticleVideoDto>? Videos,
    bool IsPublished,
    /// <summary>Edit summary stored with the revision (input only).</summary>
    string? RevisionNote,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    DateTime? PublishedAt);

public record ArticleRevisionDto(Guid Id, DateTime CreatedAt, string Note, string TitleEn, string TitleRu);

public record ArticleRevisionDetailsDto(Guid Id, DateTime CreatedAt, string Note, ArticleEditDto Article);
