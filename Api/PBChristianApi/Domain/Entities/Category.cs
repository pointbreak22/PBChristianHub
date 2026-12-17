namespace Domain.Entities;

/// <summary>
/// A wiki section, e.g. "Bible &amp; Science". Categories nest through <see cref="ParentId"/>
/// (category → subcategory → …), which drives both the sidebar tree and the article URLs'
/// breadcrumbs. Names/descriptions are stored per language, like every bilingual entity here.
/// </summary>
public class Category
{
    public Guid Id { get; set; }
    /// <summary>Null for a top-level category.</summary>
    public Guid? ParentId { get; set; }
    /// <summary>URL segment (/category/{slug}) — unique, latin, kebab-case.</summary>
    public string Slug { get; set; } = null!;
    /// <summary>Symbol id from the client's icon sprite (public/svg/icons.svg).</summary>
    public string Icon { get; set; } = "book";
    public string NameEn { get; set; } = null!;
    public string NameRu { get; set; } = null!;
    public string DescriptionEn { get; set; } = "";
    public string DescriptionRu { get; set; } = "";
    public int SortOrder { get; set; }
}
