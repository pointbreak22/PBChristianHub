namespace Domain.Entities;

/// <summary>
/// "Related video" attached to an article: the same topic is often covered in several of the
/// author's videos. Stored in its own table, owned by the article like <see cref="ArticleLink"/>.
/// </summary>
public class ArticleVideo
{
    public string Url { get; set; } = null!;
    /// <summary>Optional caption shown under the player.</summary>
    public string TitleEn { get; set; } = "";
    public string TitleRu { get; set; } = "";
    /// <summary>"ru" / "en": shown only on that language version of the site; "" = on both.</summary>
    public string Language { get; set; } = "";
    public int SortOrder { get; set; }
}
