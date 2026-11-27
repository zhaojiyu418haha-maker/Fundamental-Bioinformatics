using System.Text;
using System.Text.RegularExpressions;

namespace BattlegroundsGallery.Server.Http;

internal static partial class MultipartFormParser
{
    public static MultipartFormData Parse(byte[] body, string boundary)
    {
        var form = new MultipartFormData();
        var latin1Body = Encoding.Latin1.GetString(body);
        var delimiter = "--" + boundary;

        foreach (var rawPart in latin1Body.Split(delimiter, StringSplitOptions.None))
        {
            var part = rawPart.TrimStart('\r', '\n');

            if (part.StartsWith("--", StringComparison.Ordinal))
            {
                break;
            }

            if (part.EndsWith("\r\n", StringComparison.Ordinal))
            {
                part = part[..^2];
            }

            var headerEnd = part.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            if (headerEnd < 0)
            {
                continue;
            }

            var headers = part[..headerEnd];
            var contentText = part[(headerEnd + 4)..];
            var disposition = GetHeader(headers, "Content-Disposition");
            var name = GetDispositionValue(disposition, "name");
            var fileName = GetDispositionValue(disposition, "filename");

            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            var content = Encoding.Latin1.GetBytes(contentText);
            var contentType = GetHeader(headers, "Content-Type")
                              ?? "application/octet-stream";

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                form.Files[name] = new UploadedFile(
                    name,
                    Path.GetFileName(DecodeHeaderValue(fileName)),
                    contentType,
                    content);
            }
            else
            {
                if (!form.Fields.TryGetValue(name, out var values))
                {
                    values = new List<string>();
                    form.Fields[name] = values;
                }

                values.Add(Encoding.UTF8.GetString(content));
            }
        }

        return form;
    }

    private static string? GetHeader(string headers, string name)
    {
        foreach (var line in headers.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = line.IndexOf(':');
            if (separator <= 0)
            {
                continue;
            }

            if (line[..separator].Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return line[(separator + 1)..].Trim();
            }
        }

        return null;
    }

    private static string? GetDispositionValue(string? disposition, string key)
    {
        if (string.IsNullOrWhiteSpace(disposition))
        {
            return null;
        }

        var match = DispositionPattern().Match(disposition);
        while (match.Success)
        {
            if (match.Groups["key"].Value.Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                return match.Groups["value"].Value;
            }

            match = match.NextMatch();
        }

        return null;
    }

    private static string DecodeHeaderValue(string value)
    {
        // HTTP header bytes were decoded as Latin-1 to preserve every byte.
        // Browser filenames are commonly UTF-8, so decode those bytes again.
        return Encoding.UTF8.GetString(Encoding.Latin1.GetBytes(value));
    }

    [GeneratedRegex(@"\b(?<key>name|filename)\s*=\s*""(?<value>[^""]*)""", RegexOptions.IgnoreCase)]
    private static partial Regex DispositionPattern();
}
