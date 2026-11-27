using System.Net;
using System.Text.RegularExpressions;

namespace BattlegroundsGallery.Web.Infrastructure;

public static class HtmlSanitizer
{
    private static readonly Regex DangerousBlocks = new(
        @"<\s*(script|style|iframe|object|embed|form|input|button|textarea|select|option|link|meta)\b[^>]*>.*?<\s*/\s*\1\s*>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex DangerousTags = new(
        @"<\s*/?\s*(script|style|iframe|object|embed|form|input|button|textarea|select|option|link|meta)\b[^>]*>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex Comments = new(
        @"<!--.*?-->",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex Attributes = new(
        @"<([a-zA-Z0-9]+)(?:\s[^>]*)?>",
        RegexOptions.Compiled);

    private static readonly Regex UnknownTags = new(
        @"<\s*/?\s*(?!(p|br|strong|b|em|i|u|s|ul|ol|li|h1|h2|h3|blockquote|pre|code)\b)[^>]*>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string Sanitize(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var result = DangerousBlocks.Replace(html, string.Empty);
        result = DangerousTags.Replace(result, string.Empty);
        result = Comments.Replace(result, string.Empty);

        // 删除所有属性，避免 onclick、style、javascript: 等注入。
        result = Attributes.Replace(result, "<$1>");
        result = UnknownTags.Replace(result, string.Empty);

        return result.Trim();
    }

    public static string ToPlainText(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var text = Regex.Replace(html, "<[^>]+>", " ");
        text = WebUtility.HtmlDecode(text);
        text = text.Replace('\u00A0', ' ');
        text = Regex.Replace(text, @"\s+", " ");

        return text.Trim();
    }
}