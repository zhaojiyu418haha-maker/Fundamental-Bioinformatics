namespace MiniHttpServer.HtmlTemplating;

/// <summary>
/// Ошибка обработки HTML-шаблона: неизвестное свойство,
/// незакрытая или некорректная конструкция.
/// </summary>
public sealed class TemplateException : Exception
{
    public TemplateException(string message) : base(message) { }
}