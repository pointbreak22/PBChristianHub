using Application.CQRS.Articles.DTOs;
using Application.CQRS.Categories;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Articles.Queries;

/// <summary>
/// Article list for the home page, a category page (including all its subcategories), search
/// results and the admin table. <paramref name="PublishedOnly"/> is false only for the admin.
/// </summary>
public record GetArticlesQuery(bool PublishedOnly, string? CategorySlug, string? Search, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<ArticleSummaryDto>>;

public class GetArticlesQueryHandler(ICategoryRepository categories, IArticleRepository articles)
    : IRequestHandler<GetArticlesQuery, PagedResult<ArticleSummaryDto>>
{
    public async Task<PagedResult<ArticleSummaryDto>> Handle(GetArticlesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var allCategories = await categories.GetAllAsync(cancellationToken);

        HashSet<Guid>? categoryIds = null;
        if (!string.IsNullOrWhiteSpace(request.CategorySlug))
        {
            var category = allCategories.FirstOrDefault(c => c.Slug == request.CategorySlug);
            if (category is null) return new([], 0, page, pageSize);
            categoryIds = CategoryTree.SelfAndDescendants(allCategories, category.Id);
        }

        var (items, total) = await articles.ListAsync(
            request.PublishedOnly, categoryIds, request.Search?.Trim(), (page - 1) * pageSize, pageSize, cancellationToken);

        var byId = allCategories.ToDictionary(c => c.Id);
        return new(items.Select(a => ArticleMapping.ToSummary(a, byId)).ToList(), total, page, pageSize);
    }
}
