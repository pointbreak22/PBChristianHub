using Application.Common;
using Application.CQRS.Articles.DTOs;
using MediatR;
using Domain.Repositories;

namespace Application.CQRS.Articles.Commands;

/// <summary>
/// Rolls an article back to a stored revision. Goes through <see cref="SaveArticleCommand"/>, so the
/// state being replaced becomes a revision too — a restore can itself be undone.
/// </summary>
public record RestoreArticleRevisionCommand(Guid ArticleId, Guid RevisionId) : IRequest<ArticleEditDto>;

public class RestoreArticleRevisionCommandHandler(IArticleRepository articles, ISender sender)
    : IRequestHandler<RestoreArticleRevisionCommand, ArticleEditDto>
{
    public async Task<ArticleEditDto> Handle(RestoreArticleRevisionCommand request, CancellationToken cancellationToken)
    {
        var revision = await articles.GetRevisionAsync(request.RevisionId, cancellationToken);
        if (revision is null || revision.ArticleId != request.ArticleId) throw new NotFoundException("Revision not found.");

        var snapshot = ArticleMapping.ToEdit(ArticleMapping.FromSnapshot(revision.SnapshotJson)) with
        {
            RevisionNote = $"Restored revision from {revision.CreatedAt:yyyy-MM-dd HH:mm} UTC",
        };
        return await sender.Send(new SaveArticleCommand(request.ArticleId, snapshot), cancellationToken);
    }
}
