using Domain.Entities;

namespace Domain.Repositories;

public interface IArticleRepository
{
    /// <summary>
    /// Articles for lists: optionally only published ones, only those in <paramref name="categoryIds"/>,
    /// and only those whose title/summary/body/tags contain <paramref name="search"/> (either language).
    /// Newest first. Returns the page plus the total count.
    /// </summary>
    Task<(List<Article> Items, int Total)> ListAsync(
        bool publishedOnly, IReadOnlyCollection<Guid>? categoryIds, string? search, int skip, int take,
        CancellationToken cancellationToken);

    Task<Article?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
    Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> SlugTakenAsync(string slug, Guid? exceptId, CancellationToken cancellationToken);
    Task<bool> AnyInCategoryAsync(Guid categoryId, CancellationToken cancellationToken);
    /// <summary>Published-article counts per category id (direct children only, not descendants).</summary>
    Task<Dictionary<Guid, int>> CountPublishedByCategoryAsync(CancellationToken cancellationToken);
    /// <summary>Lightweight published articles for the sidebar tree: only Id, CategoryId, Slug, titles and dates are filled.</summary>
    Task<List<Article>> ListPublishedTitlesAsync(CancellationToken cancellationToken);

    Task AddAsync(Article article, CancellationToken cancellationToken);
    /// <summary>Saves the article and, in the same transaction, the revision describing its previous state.</summary>
    Task UpdateAsync(Article article, ArticleRevision previousState, CancellationToken cancellationToken);
    Task DeleteAsync(Article article, CancellationToken cancellationToken);

    Task<List<ArticleRevision>> GetRevisionsAsync(Guid articleId, CancellationToken cancellationToken);
    Task<ArticleRevision?> GetRevisionAsync(Guid revisionId, CancellationToken cancellationToken);
}
