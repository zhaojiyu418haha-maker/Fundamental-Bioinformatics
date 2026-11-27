namespace BattlegroundsGallery.Server.Http;

public sealed record UploadedFile(
    string Name,
    string FileName,
    string ContentType,
    byte[] Content);

public sealed class MultipartFormData
{
    public Dictionary<string, List<string>> Fields { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, UploadedFile> Files { get; } =
        new(StringComparer.OrdinalIgnoreCase);
}
