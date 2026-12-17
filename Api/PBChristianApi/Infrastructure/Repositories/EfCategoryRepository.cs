using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EfCategoryRepository(ApplicationDbContext db) : ICategoryRepository
{
    // No tracking: the whole (small) table is read for trees/breadcrumbs, never edited through this list.
    public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken) =>
        db.Categories.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Categories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> SlugTakenAsync(string slug, Guid? exceptId, CancellationToken cancellationToken) =>
        db.Categories.AnyAsync(x => x.Slug == slug && x.Id != exceptId, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Category category, CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync(Category category, CancellationToken cancellationToken)
    {
        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
    }
}
