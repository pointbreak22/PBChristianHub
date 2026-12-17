namespace Domain.Entities;

/// <summary>
/// "Further reading" link attached to an article (a source, a paper, a related video…). Stored in
/// its own table, owned by the article: saved, versioned and deleted together with it.
/// </summary>
public class ArticleLink
{
    public string Url { get; set; } = null!;
    public string TitleEn { get; set; } = "";
    public string TitleRu { get; set; } = "";
    /// <summary>Optional one-line note shown under the link.</summary>
    public string NoteEn { get; set; } = "";
    public string NoteRu { get; set; } = "";
    public int SortOrder { get; set; }
}
