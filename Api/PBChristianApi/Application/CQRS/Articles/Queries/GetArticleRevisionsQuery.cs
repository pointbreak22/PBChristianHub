using Application.Common;
using Application.CQRS.Articles.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Articles.Queries;

public record GetArticleRevisionsQuery(Guid ArticleId) : IRequest<List<ArticleRevisionDto>>;

public class GetArticleRevisionsQueryHandler(IArticleRepository articles)
    : IRequestHandler<GetArticleRevisionsQuery, List<ArticleRevisionDto>>
{
    public async Task<List<ArticleRevisionDto>> Handle(GetArticleRevisionsQuery request, CancellationToken cancellationToken)
    {
        var revisions = await articles.GetRevisionsAsync(request.ArticleId, cancellationToken);
        return revisions.Select(r =>
        {
            var snapshot = ArticleMapping.FromSnapshot(r.SnapshotJson);
            return new ArticleRevisionDto(r.Id, r.CreatedAt, r.Note, snapshot.TitleEn, snapshot.TitleRu);
        }).ToList();
    }
}

public record GetArticleRevisionQuery(Guid ArticleId, Guid RevisionId) : IRequest<ArticleRevisionDetailsDto>;

public class GetArticleRevisionQueryHandler(IArticleRepository articles)
    : IRequestHandler<GetArticleRevisionQuery, ArticleRevisionDetailsDto>
{
    public async Task<ArticleRevisionDetailsDto> Handle(GetArticleRevisionQuery request, CancellationToken cancellationToken)
    {
        var revision = await articles.GetRevisionAsync(request.RevisionId, cancellationToken);
        if (revision is null || revision.ArticleId != request.ArticleId) throw new NotFoundException("Revision not found.");
        return new(revision.Id, revision.CreatedAt, revision.Note, ArticleMapping.ToEdit(ArticleMapping.FromSnapshot(revision.SnapshotJson)));
    }
}
