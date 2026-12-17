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
    List<CategoryNodeDto> Children,
    /// <summary>Published articles directly in this category, oldest first — the tree's leaves.</summary>
    List<ArticleLeafDto> Articles);

/// <summary>An article as a leaf of the sidebar tree.</summary>
public record ArticleLeafDto(string Slug, string TitleEn, string TitleRu);

public record SaveCategoryDto(
    Guid? ParentId,
    string? Slug,
    string Icon,
    string NameEn,
    string NameRu,
    string? DescriptionEn,
    string? DescriptionRu,
    int SortOrder);
