using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EfArticleRepository(ApplicationDbContext db) : IArticleRepository
{
    public async Task<(List<Article> Items, int Total)> ListAsync(
        bool publishedOnly, IReadOnlyCollection<Guid>? categoryIds, string? search, int skip, int take,
        CancellationToken cancellationToken)
    {
        var query = db.Articles.AsNoTracking();
        if (publishedOnly) query = query.Where(x => x.IsPublished);
        if (categoryIds is not null) query = query.Where(x => categoryIds.Contains(x.CategoryId));
        query = query.OrderByDescending(x => x.PublishedAt ?? x.UpdatedAt);

        if (string.IsNullOrWhiteSpace(search))
        {
            var total = await query.CountAsync(cancellationToken);
            return (await query.Skip(skip).Take(take).ToListAsync(cancellationToken), total);
        }

        // SQLite's LIKE/lower() only fold ASCII case, so Russian search would be case-sensitive in
        // SQL. A personal wiki stays small enough to filter in memory; swap for SQLite FTS5 or
        // PostgreSQL full-text search if it ever grows to thousands of articles.
        var matches = (await query.ToListAsync(cancellationToken)).Where(x => Matches(x, search)).ToList();
        return (matches.Skip(skip).Take(take).ToList(), matches.Count);
    }

    private static bool Matches(Article a, string search) =>
        new[] { a.TitleEn, a.TitleRu, a.SummaryEn, a.SummaryRu, a.BodyEn, a.BodyRu }
            .Concat(a.Tags)
            .Any(text => text.Contains(search, StringComparison.CurrentCultureIgnoreCase));

    public Task<Article?> GetBySlugAsync(string slug, CancellationToken cancellationToken) =>
        db.Articles.AsNoTracking().FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);

    public Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Articles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> SlugTakenAsync(string slug, Guid? exceptId, CancellationToken cancellationToken) =>
        db.Articles.AnyAsync(x => x.Slug == slug && x.Id != exceptId, cancellationToken);

    public Task<bool> AnyInCategoryAsync(Guid categoryId, CancellationToken cancellationToken) =>
        db.Articles.AnyAsync(x => x.CategoryId == categoryId, cancellationToken);

    public Task<Dictionary<Guid, int>> CountPublishedByCategoryAsync(CancellationToken cancellationToken) =>
        db.Articles.Where(x => x.IsPublished).GroupBy(x => x.CategoryId)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

    public Task<List<Article>> ListPublishedTitlesAsync(CancellationToken cancellationToken) =>
        db.Articles.AsNoTracking().Where(x => x.IsPublished)
            .Select(x => new Article
            {
                Id = x.Id,
                CategoryId = x.CategoryId,
                Slug = x.Slug,
                TitleEn = x.TitleEn,
                TitleRu = x.TitleRu,
                CreatedAt = x.CreatedAt,
                PublishedAt = x.PublishedAt,
            })
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Article article, CancellationToken cancellationToken)
    {
        db.Articles.Add(article);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Article article, ArticleRevision previousState, CancellationToken cancellationToken)
    {
        db.ArticleRevisions.Add(previousState);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Article article, CancellationToken cancellationToken)
    {
        db.Articles.Remove(article);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<List<ArticleRevision>> GetRevisionsAsync(Guid articleId, CancellationToken cancellationToken) =>
        db.ArticleRevisions.AsNoTracking().Where(x => x.ArticleId == articleId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public Task<ArticleRevision?> GetRevisionAsync(Guid revisionId, CancellationToken cancellationToken) =>
        db.ArticleRevisions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == revisionId, cancellationToken);
}
