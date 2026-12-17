using Application.Common;
using Application.CQRS.Articles.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Articles.Queries;

public record GetArticleForEditQuery(Guid Id) : IRequest<ArticleEditDto>;

public class GetArticleForEditQueryHandler(IArticleRepository articles) : IRequestHandler<GetArticleForEditQuery, ArticleEditDto>
{
    public async Task<ArticleEditDto> Handle(GetArticleForEditQuery request, CancellationToken cancellationToken)
    {
        var article = await articles.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Article not found.");
        return ArticleMapping.ToEdit(article);
    }
}
