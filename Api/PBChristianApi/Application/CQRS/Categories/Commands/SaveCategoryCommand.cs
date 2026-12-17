using Application.Common;
using Application.CQRS.Categories.DTOs;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.CQRS.Categories.Commands;

/// <summary>Create (Id null) or update a category.</summary>
public record SaveCategoryCommand(Guid? Id, SaveCategoryDto Data) : IRequest<Guid>;

public class SaveCategoryCommandHandler(ICategoryRepository categories) : IRequestHandler<SaveCategoryCommand, Guid>
{
    public async Task<Guid> Handle(SaveCategoryCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Data;
        if (string.IsNullOrWhiteSpace(dto.NameEn) || string.IsNullOrWhiteSpace(dto.NameRu))
            throw new ValidationException("Name (en/ru) is required.");

        var slug = Slug.From(string.IsNullOrWhiteSpace(dto.Slug) ? dto.NameEn : dto.Slug);
        if (await categories.SlugTakenAsync(slug, request.Id, cancellationToken))
            throw new ConflictException($"Slug \"{slug}\" is already used by another category.");

        if (dto.ParentId is { } parentId)
        {
            var all = await categories.GetAllAsync(cancellationToken);
            if (all.All(c => c.Id != parentId)) throw new ValidationException("Parent category not found.");
            // A category can't be moved under itself or one of its own subcategories (that would make a cycle).
            if (request.Id is { } selfId && CategoryTree.SelfAndDescendants(all, selfId).Contains(parentId))
                throw new ValidationException("A category can't be placed inside itself or its subcategory.");
        }

        var category = request.Id is { } id
            ? await categories.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Category not found.")
            : new Category { Id = Guid.NewGuid() };

        category.ParentId = dto.ParentId;
        category.Slug = slug;
        category.Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "book" : dto.Icon.Trim();
        category.NameEn = dto.NameEn.Trim();
        category.NameRu = dto.NameRu.Trim();
        category.DescriptionEn = dto.DescriptionEn?.Trim() ?? "";
        category.DescriptionRu = dto.DescriptionRu?.Trim() ?? "";
        category.SortOrder = dto.SortOrder;

        if (request.Id is null) await categories.AddAsync(category, cancellationToken);
        else await categories.UpdateAsync(category, cancellationToken);
        return category.Id;
    }
}
