using Application.CQRS.Categories.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Categories.Queries;

public record GetCategoryTreeQuery : IRequest<List<CategoryNodeDto>>;

public class GetCategoryTreeQueryHandler(ICategoryRepository categories, IArticleRepository articles)
    : IRequestHandler<GetCategoryTreeQuery, List<CategoryNodeDto>>
{
    public async Task<List<CategoryNodeDto>> Handle(GetCategoryTreeQuery request, CancellationToken cancellationToken)
    {
        var all = await categories.GetAllAsync(cancellationToken);
        var counts = await articles.CountPublishedByCategoryAsync(cancellationToken);
        var leaves = await articles.ListPublishedTitlesAsync(cancellationToken);
        return CategoryTree.Build(all, counts, leaves);
    }
}
