using System.Net;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.Results;

public sealed class PageResult : IHttpResult
{
    private const string TemplatesDirectory = "Views";

    private readonly string _templatePath;
    private readonly object _dataModel;
    private readonly IHtmlTemplateRenderer _renderer;

    public PageResult(string templatePath, object dataModel, IHtmlTemplateRenderer renderer)
    {
        //保存刚传进来的文件地址Cards/Index.html
        _templatePath = templatePath ?? throw new ArgumentNullException(nameof(templatePath));
        //保存传入的匿名对象
        _dataModel = dataModel ?? throw new ArgumentNullException(nameof(dataModel));
        //保存模板引擎 后面暂时用不到逻辑回到CardsController第七十行
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    /// <summary>
    /// Формирует HTML без записи в ответ — пригодно для модульного тестирования.
    /// </summary>
    public string Render()
    {
        //判断模板路径
        string fullPath = Path.IsPathRooted(_templatePath)
            ? _templatePath
            //不是绝对路径就走Path.Combine(AppContext.BaseDirectory, TemplatesDirectory, _templatePath);
            : Path.Combine(AppContext.BaseDirectory, TemplatesDirectory, _templatePath);
        //检查模板是否存在
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Шаблон не найден: {fullPath}", fullPath);
        //调用模板引擎 HtmlTemplateRenderer文件60行
        return _renderer.RenderFromFile(fullPath, _dataModel);//拿到结果 返回结果到46行
    }

    public async Task ExecuteAsync(
        HttpListenerResponse response,
        CancellationToken cancellationToken = default)
    {
        //调用Render生成HTML 上面27行
        string html = Render();//得到HTML，现在html就是一整页HTML 逻辑走到49行

        //然后创建HtmlResult逻辑走到HtmlResult(html).ExecuteAsync HtmlResult文件26行
        await new HtmlResult(html).ExecuteAsync(response, cancellationToken);
    }
}