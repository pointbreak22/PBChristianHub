namespace Domain.Entities;

/// <summary>
/// Wiki-style edit history: a full JSON snapshot of an <see cref="Article"/> as it was before an
/// admin save, so any earlier version can be viewed or restored.
/// </summary>
public class ArticleRevision
{
    public Guid Id { get; set; }
    public Guid ArticleId { get; set; }
    public DateTime CreatedAt { get; set; }
    /// <summary>Optional "edit summary" typed by the admin.</summary>
    public string Note { get; set; } = "";
    public string SnapshotJson { get; set; } = null!;
}
