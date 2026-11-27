using System.Text.RegularExpressions;
using BattlegroundsGallery.Server.Http;

namespace BattlegroundsGallery.Web.Infrastructure;

public sealed record PreparedImageUpload(
    string? RelativePath,
    string? Error,
    UploadedFile? File);

public sealed partial class ImageUploadService
{
    private const int MaxImageBytes = 5 * 1024 * 1024;
    private readonly string _webRoot;
    private readonly string _cardsRoot;
    private readonly string? _sourceCardsRoot;

    public ImageUploadService(string webRoot)
    {
        _webRoot = Path.GetFullPath(webRoot);
        _cardsRoot = Path.Combine(_webRoot, "assets", "cards");
        _sourceCardsRoot = TryResolveSourceCardsRoot(_webRoot);
    }

    private static string? TryResolveSourceCardsRoot(string webRoot)
    {
        var candidate = Path.GetFullPath(Path.Combine(
            webRoot,
            "..",
            "..",
            "..",
            "..",
            "wwwroot",
            "assets",
            "cards"));

        return Directory.Exists(candidate) ? candidate : null;
    }

    public PreparedImageUpload Prepare(UploadedFile? file)
    {
        if (file is null)
        {
            return new PreparedImageUpload(null, null, null);
        }

        if (file.Content.Length == 0)
        {
            return new PreparedImageUpload(null, "上传的图片为空。", null);
        }

        if (file.Content.Length > MaxImageBytes)
        {
            return new PreparedImageUpload(null, "图片不能超过 5 MB。", null);
        }

        if (!file.FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
            || !file.ContentType.StartsWith("image/png", StringComparison.OrdinalIgnoreCase))
        {
            return new PreparedImageUpload(null, "只支持 PNG 图片。", null);
        }

        if (!HasPngSignature(file.Content))
        {
            return new PreparedImageUpload(null, "上传的文件不是有效的 PNG 图片。", null);
        }

        var baseName = Path.GetFileNameWithoutExtension(file.FileName).ToLowerInvariant();
        baseName = InvalidFileNameChars().Replace(baseName, "-").Trim('-');

        if (baseName.Length == 0)
        {
            baseName = "uploaded-card";
        }

        if (baseName.Length > 60)
        {
            baseName = baseName[..60];
        }

        var fileName = $"{baseName}-{Guid.NewGuid():N}"[..Math.Min(baseName.Length + 9, 69)] + ".png";
        var relativePath = $"assets/cards/{fileName}";

        return new PreparedImageUpload(relativePath, null, file);
    }

    public async Task SaveAsync(
        PreparedImageUpload prepared,
        CancellationToken cancellationToken = default)
    {
        if (prepared.File is null || string.IsNullOrWhiteSpace(prepared.RelativePath))
        {
            return;
        }

        var fullPath = Path.GetFullPath(
            Path.Combine(_webRoot, prepared.RelativePath.Replace('/', Path.DirectorySeparatorChar)));

        if (!fullPath.StartsWith(
                Path.GetFullPath(_cardsRoot) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Image path is outside the cards directory.");
        }

        Directory.CreateDirectory(_cardsRoot);
        await File.WriteAllBytesAsync(fullPath, prepared.File.Content, cancellationToken);

        if (_sourceCardsRoot is not null
            && !_sourceCardsRoot.Equals(_cardsRoot, StringComparison.OrdinalIgnoreCase))
        {
            Directory.CreateDirectory(_sourceCardsRoot);
            var sourcePath = Path.Combine(
                _sourceCardsRoot,
                Path.GetFileName(fullPath));

            await File.WriteAllBytesAsync(sourcePath, prepared.File.Content, cancellationToken);
        }
    }

    private static bool HasPngSignature(byte[] content)
    {
        ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        return content.Length >= signature.Length
               && content.AsSpan(0, signature.Length).SequenceEqual(signature);
    }

    [GeneratedRegex("[^a-z0-9-]+", RegexOptions.Compiled)]
    private static partial Regex InvalidFileNameChars();
}
