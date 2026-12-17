using Application.Common;
using Application.CQRS.Articles.DTOs;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Articles.Commands;

/// <summary>Create (Id null) or update an article. An update first records the previous state as a revision.</summary>
public record SaveArticleCommand(Guid? Id, ArticleEditDto Data) : IRequest<ArticleEditDto>;

public class SaveArticleCommandHandler(IArticleRepository articles, ICategoryRepository categories, TimeProvider clock)
    : IRequestHandler<SaveArticleCommand, ArticleEditDto>
{
    public async Task<ArticleEditDto> Handle(SaveArticleCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Data;
        // One language may still be a draft, but the article needs a title in at least one.
        if (string.IsNullOrWhiteSpace(dto.TitleEn) && string.IsNullOrWhiteSpace(dto.TitleRu))
            throw new ValidationException("A title in at least one language is required.");
        if (await categories.GetByIdAsync(dto.CategoryId, cancellationToken) is null)
            throw new ValidationException("Category not found.");
        if (!string.IsNullOrWhiteSpace(dto.VideoUrl) && !Uri.TryCreate(dto.VideoUrl.Trim(), UriKind.Absolute, out _))
            throw new ValidationException("Video link must be an absolute URL.");
        if (!string.IsNullOrWhiteSpace(dto.VideoUrlEn) && !Uri.TryCreate(dto.VideoUrlEn.Trim(), UriKind.Absolute, out _))
            throw new ValidationException("English video link must be an absolute URL.");
        if ((dto.Links ?? []).Any(l => !Uri.TryCreate(l.Url?.Trim(), UriKind.Absolute, out _)))
            throw new ValidationException("Every additional link needs an absolute URL.");
        if ((dto.Videos ?? []).Any(v => !Uri.TryCreate(v.Url?.Trim(), UriKind.Absolute, out _)))
            throw new ValidationException("Every related video needs an absolute URL.");

        var slug = Slug.From(!string.IsNullOrWhiteSpace(dto.Slug) ? dto.Slug
            : !string.IsNullOrWhiteSpace(dto.TitleEn) ? dto.TitleEn : dto.TitleRu);
        if (await articles.SlugTakenAsync(slug, request.Id, cancellationToken))
            throw new ConflictException($"Slug \"{slug}\" is already used by another article.");

        var now = clock.GetUtcNow().UtcDateTime;
        Article article;
        ArticleRevision? previous = null;
        if (request.Id is { } id)
        {
            article = await articles.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Article not found.");
            previous = new ArticleRevision
            {
                Id = Guid.NewGuid(),
                ArticleId = article.Id,
                CreatedAt = now,
                Note = dto.RevisionNote?.Trim() ?? "",
                SnapshotJson = ArticleMapping.Snapshot(article),
            };
        }
        else
        {
            article = new Article { Id = Guid.NewGuid(), CreatedAt = now };
        }

        Apply(article, dto, slug, now);

        if (previous is null) await articles.AddAsync(article, cancellationToken);
        else await articles.UpdateAsync(article, previous, cancellationToken);
        return ArticleMapping.ToEdit(article);
    }

    internal static void Apply(Article article, ArticleEditDto dto, string slug, DateTime now)
    {
        article.CategoryId = dto.CategoryId;
        article.Slug = slug;
        article.TitleEn = dto.TitleEn?.Trim() ?? "";
        article.TitleRu = dto.TitleRu?.Trim() ?? "";
        article.SummaryEn = dto.SummaryEn?.Trim() ?? "";
        article.SummaryRu = dto.SummaryRu?.Trim() ?? "";
        article.BodyEn = dto.BodyEn ?? "";
        article.BodyRu = dto.BodyRu ?? "";
        article.SeoTitleEn = dto.SeoTitleEn?.Trim() ?? "";
        article.SeoTitleRu = dto.SeoTitleRu?.Trim() ?? "";
        article.SeoDescriptionEn = dto.SeoDescriptionEn?.Trim() ?? "";
        article.SeoDescriptionRu = dto.SeoDescriptionRu?.Trim() ?? "";
        article.VideoUrl = string.IsNullOrWhiteSpace(dto.VideoUrl) ? null : dto.VideoUrl.Trim();
        article.VideoUrlEn = string.IsNullOrWhiteSpace(dto.VideoUrlEn) ? null : dto.VideoUrlEn.Trim();
        article.CoverImageUrl = string.IsNullOrWhiteSpace(dto.CoverImageUrl) ? null : dto.CoverImageUrl.Trim();
        article.Tags = (dto.Tags ?? []).Select(t => t.Trim()).Where(t => t.Length > 0).Distinct().ToList();
        // Replaced wholesale: the editor always sends the full list in display order.
        article.Links.Clear();
        article.Links.AddRange((dto.Links ?? []).Select((l, i) => new ArticleLink
        {
            Url = l.Url.Trim(),
            TitleEn = l.TitleEn?.Trim() ?? "",
            TitleRu = l.TitleRu?.Trim() ?? "",
            NoteEn = l.NoteEn?.Trim() ?? "",
            NoteRu = l.NoteRu?.Trim() ?? "",
            SortOrder = i,
        }));
        article.Videos.Clear();
        article.Videos.AddRange((dto.Videos ?? []).Select((v, i) => new ArticleVideo
        {
            Url = v.Url.Trim(),
            TitleEn = v.TitleEn?.Trim() ?? "",
            TitleRu = v.TitleRu?.Trim() ?? "",
            Language = v.Language is "ru" or "en" ? v.Language : "",
            SortOrder = i,
        }));
        if (dto.IsPublished && !article.IsPublished) article.PublishedAt ??= now;
        article.IsPublished = dto.IsPublished;
        article.UpdatedAt = now;
    }
}
