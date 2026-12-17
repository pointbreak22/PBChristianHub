using Application.Common;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Articles.Commands;

public record DeleteArticleCommand(Guid Id) : IRequest;

public class DeleteArticleCommandHandler(IArticleRepository articles) : IRequestHandler<DeleteArticleCommand>
{
    public async Task Handle(DeleteArticleCommand request, CancellationToken cancellationToken)
    {
        var article = await articles.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Article not found.");
        await articles.DeleteAsync(article, cancellationToken);
    }
}
