using BattlegroundsGallery.Server.Http;

namespace BattlegroundsGallery.Web.Infrastructure;

public static class AdminFormReader
{
    public static async Task<(
        Dictionary<string, IReadOnlyList<string>> Fields,
        UploadedFile? Image)> ReadAsync(
        RequestContext context,
        CancellationToken cancellationToken = default)
    {
        var contentType = context.Request.ContentType ?? string.Empty;

        if (contentType.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase))
        {
            var multipart = await context.ReadMultipartFormAsync(cancellationToken);
            var fields = multipart.Fields.ToDictionary(
                pair => pair.Key,
                pair => (IReadOnlyList<string>)pair.Value,
                StringComparer.OrdinalIgnoreCase);

            return (fields, multipart.Files.Values.FirstOrDefault());
        }

        var values = await context.ReadFormValuesAsync(cancellationToken);
        var regularFields = values.ToDictionary(
            pair => pair.Key,
            pair => pair.Value,
            StringComparer.OrdinalIgnoreCase);

        return (regularFields, null);
    }
}
