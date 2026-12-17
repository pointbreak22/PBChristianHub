using Application.Common;
using Application.CQRS.Articles.DTOs;
using Application.CQRS.Categories;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Articles.Queries;

/// <summary>Public article page. Unpublished articles are reported as not found.</summary>
public record GetArticleBySlugQuery(string Slug) : IRequest<ArticleDetailsDto>;

public class GetArticleBySlugQueryHandler(ICategoryRepository categories, IArticleRepository articles)
    : IRequestHandler<GetArticleBySlugQuery, ArticleDetailsDto>
{
    private const int RelatedCount = 5;

    public async Task<ArticleDetailsDto> Handle(GetArticleBySlugQuery request, CancellationToken cancellationToken)
    {
        var article = await articles.GetBySlugAsync(request.Slug, cancellationToken);
        if (article is null || !article.IsPublished) throw new NotFoundException("Article not found.");

        var allCategories = await categories.GetAllAsync(cancellationToken);
        var byId = allCategories.ToDictionary(c => c.Id);
        var breadcrumbs = CategoryTree.PathTo(allCategories, article.CategoryId)
            .Select(c => ArticleMapping.Ref(c)!).ToList();

        var (sameCategory, _) = await articles.ListAsync(true, [article.CategoryId], null, 0, RelatedCount + 1, cancellationToken);
        var related = sameCategory.Where(a => a.Id != article.Id).Take(RelatedCount)
            .Select(a => ArticleMapping.ToSummary(a, byId)).ToList();

        return new ArticleDetailsDto(
            article.Id, article.Slug, article.TitleEn, article.TitleRu, article.SummaryEn, article.SummaryRu,
            article.BodyEn, article.BodyRu, article.SeoTitleEn, article.SeoTitleRu, article.SeoDescriptionEn,
            article.SeoDescriptionRu, article.VideoUrl, article.VideoUrlEn, article.CoverImageUrl, article.Tags, ArticleMapping.Links(article), ArticleMapping.Videos(article), article.PublishedAt,
            article.UpdatedAt, breadcrumbs, related);
    }
}
