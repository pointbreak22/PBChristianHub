using Application.Common;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Categories.Commands;

public record DeleteCategoryCommand(Guid Id) : IRequest;

public class DeleteCategoryCommandHandler(ICategoryRepository categories, IArticleRepository articles)
    : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Category not found.");

        // Refuse rather than cascade: deleting a section must never silently delete articles.
        var all = await categories.GetAllAsync(cancellationToken);
        if (all.Any(c => c.ParentId == category.Id))
            throw new ConflictException("Move or delete the subcategories first.");
        if (await articles.AnyInCategoryAsync(category.Id, cancellationToken))
            throw new ConflictException("Move or delete the articles in this category first.");

        await categories.DeleteAsync(category, cancellationToken);
    }
}
