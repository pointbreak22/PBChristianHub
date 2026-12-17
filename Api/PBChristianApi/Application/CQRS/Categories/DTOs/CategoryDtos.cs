namespace Application.CQRS.Categories.DTOs;

/// <summary>One node of the sidebar tree. Both languages are sent; the client picks one by URL locale.</summary>
public record CategoryNodeDto(
    Guid Id,
    Guid? ParentId,
    string Slug,
    string Icon,
    string NameEn,
    string NameRu,
    string DescriptionEn,
    string DescriptionRu,
    int SortOrder,
    /// <summary>Published articles directly in this category plus all of its descendants.</summary>
    int ArticleCount,
    List<CategoryNodeDto> Children);

public record SaveCategoryDto(
    Guid? ParentId,
    string? Slug,
    string Icon,
    string NameEn,
    string NameRu,
    string? DescriptionEn,
    string? DescriptionRu,
    int SortOrder);
