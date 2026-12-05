using System.Net;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.Results;

public sealed class PageResult : IHttpResult
{
    private const string TemplatesDirectory = "Templates";

    private readonly string _templatePath;
    private readonly object _dataModel;
    private readonly IHtmlTemplateRenderer _renderer;

    public PageResult(string templatePath, object dataModel, IHtmlTemplateRenderer renderer)
    {
        _templatePath = templatePath ?? throw new ArgumentNullException(nameof(templatePath));
        _dataModel = dataModel ?? throw new ArgumentNullException(nameof(dataModel));
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    /// <summary>
    /// Формирует HTML без записи в ответ — пригодно для модульного тестирования.
    /// </summary>
    public string Render()
    {
        string fullPath = Path.IsPathRooted(_templatePath)
            ? _templatePath
            : Path.Combine(AppContext.BaseDirectory, TemplatesDirectory, _templatePath);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Шаблон не найден: {fullPath}", fullPath);

        return _renderer.RenderFromFile(fullPath, _dataModel);
    }

    public async Task ExecuteAsync(
        HttpListenerResponse response,
        CancellationToken cancellationToken = default)
    {
        string html = Render();

        await new HtmlResult(html).ExecuteAsync(response, cancellationToken);
    }
}