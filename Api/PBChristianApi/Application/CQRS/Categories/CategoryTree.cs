using Application.CQRS.Categories.DTOs;
using Domain.Entities;

namespace Application.CQRS.Categories;

/// <summary>Flat category rows → nested tree; shared by the tree query and the article queries (descendants, breadcrumbs).</summary>
public static class CategoryTree
{
    public static List<CategoryNodeDto> Build(List<Category> all, IReadOnlyDictionary<Guid, int> directCounts,
        IReadOnlyList<Article>? leaves = null)
    {
        var byParent = all.ToLookup(c => c.ParentId);
        var articlesByCategory = (leaves ?? [])
            .OrderBy(a => a.PublishedAt ?? a.CreatedAt).ThenBy(a => a.Slug)
            .ToLookup(a => a.CategoryId, a => new ArticleLeafDto(a.Slug, a.TitleEn, a.TitleRu));

        List<CategoryNodeDto> BuildLevel(Guid? parentId) => byParent[parentId]
            .OrderBy(c => c.SortOrder).ThenBy(c => c.NameEn)
            .Select(c =>
            {
                var children = BuildLevel(c.Id);
                var count = directCounts.GetValueOrDefault(c.Id) + children.Sum(x => x.ArticleCount);
                return new CategoryNodeDto(c.Id, c.ParentId, c.Slug, c.Icon, c.NameEn, c.NameRu,
                    c.DescriptionEn, c.DescriptionRu, c.SortOrder, count, children, articlesByCategory[c.Id].ToList());
            })
            .ToList();

        return BuildLevel(null);
    }

    /// <summary>The category itself and every category below it.</summary>
    public static HashSet<Guid> SelfAndDescendants(List<Category> all, Guid rootId)
    {
        var result = new HashSet<Guid> { rootId };
        var queue = new Queue<Guid>([rootId]);
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            foreach (var child in all.Where(c => c.ParentId == id && result.Add(c.Id)))
                queue.Enqueue(child.Id);
        }
        return result;
    }

    /// <summary>Root → … → the category, for breadcrumbs.</summary>
    public static List<Category> PathTo(List<Category> all, Guid categoryId)
    {
        var byId = all.ToDictionary(c => c.Id);
        var path = new List<Category>();
        for (Guid? id = categoryId; id is { } current && byId.TryGetValue(current, out var category) && path.Count < 20; id = category.ParentId)
            path.Insert(0, category);
        return path;
    }
}
