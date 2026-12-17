using System.Text.Json;
using Application.CQRS.Articles.DTOs;
using Domain.Entities;

namespace Application.CQRS.Articles;

internal static class ArticleMapping
{
    public static CategoryRefDto? Ref(Category? c) => c is null ? null : new(c.Slug, c.NameEn, c.NameRu);

    public static ArticleSummaryDto ToSummary(Article a, IReadOnlyDictionary<Guid, Category> categories) => new(
        a.Id, a.Slug, Ref(categories.GetValueOrDefault(a.CategoryId)), a.TitleEn, a.TitleRu, a.SummaryEn, a.SummaryRu,
        a.CoverImageUrl, !string.IsNullOrWhiteSpace(a.VideoUrl) || !string.IsNullOrWhiteSpace(a.VideoUrlEn) || a.Videos.Count > 0, a.Tags, a.IsPublished, a.PublishedAt, a.UpdatedAt);

    public static List<ArticleLinkDto> Links(Article a) => a.Links.OrderBy(l => l.SortOrder)
        .Select(l => new ArticleLinkDto(l.Url, l.TitleEn, l.TitleRu, l.NoteEn, l.NoteRu)).ToList();

    public static List<ArticleVideoDto> Videos(Article a) => a.Videos.OrderBy(v => v.SortOrder)
        .Select(v => new ArticleVideoDto(v.Url, v.TitleEn, v.TitleRu, v.Language)).ToList();

    public static ArticleEditDto ToEdit(Article a) => new(
        a.Id, a.CategoryId, a.Slug, a.TitleEn, a.TitleRu, a.SummaryEn, a.SummaryRu, a.BodyEn, a.BodyRu,
        a.SeoTitleEn, a.SeoTitleRu, a.SeoDescriptionEn, a.SeoDescriptionRu, a.VideoUrl, a.VideoUrlEn, a.CoverImageUrl, a.Tags,
        Links(a), Videos(a), a.IsPublished, null, a.CreatedAt, a.UpdatedAt, a.PublishedAt);

    public static string Snapshot(Article a) => JsonSerializer.Serialize(a);

    public static Article FromSnapshot(string json) =>
        JsonSerializer.Deserialize<Article>(json) ?? throw new InvalidOperationException("Broken revision snapshot.");
}
