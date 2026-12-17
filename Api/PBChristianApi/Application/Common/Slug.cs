using System.Text;
using System.Text.RegularExpressions;

namespace Application.Common;

public static partial class Slug
{
    private static readonly Dictionary<char, string> Cyrillic = new()
    {
        ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['е'] = "e", ['ё'] = "e", ['ж'] = "zh",
        ['з'] = "z", ['и'] = "i", ['й'] = "y", ['к'] = "k", ['л'] = "l", ['м'] = "m", ['н'] = "n", ['о'] = "o",
        ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['у'] = "u", ['ф'] = "f", ['х'] = "h", ['ц'] = "ts",
        ['ч'] = "ch", ['ш'] = "sh", ['щ'] = "sch", ['ъ'] = "", ['ы'] = "y", ['ь'] = "", ['э'] = "e", ['ю'] = "yu",
        ['я'] = "ya",
    };

    /// <summary>
    /// Latin kebab-case URL segment. Cyrillic is transliterated, so a slug can be derived from the
    /// Russian title when the English one is still empty.
    /// </summary>
    public static string From(string text)
    {
        var sb = new StringBuilder();
        foreach (var ch in text.ToLowerInvariant())
            sb.Append(Cyrillic.TryGetValue(ch, out var latin) ? latin : ch.ToString());

        var slug = NonSlugChars().Replace(sb.ToString(), "-").Trim('-');
        return slug.Length == 0 ? "item" : slug[..Math.Min(slug.Length, 80)].Trim('-');
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonSlugChars();
}
