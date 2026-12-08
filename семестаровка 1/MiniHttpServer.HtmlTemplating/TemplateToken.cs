namespace MiniHttpServer.HtmlTemplating;

/// <summary>Тип токена шаблона.</summary>
internal enum TemplateTokenKind
{
    Text,
    Variable,
    RawVariable,
    If,
    Else,
    EndIf,
    ForEach,
    EndFor
}

/// <summary>
/// Токен шаблона.
/// </summary>
/// <param name="Kind">Тип токена.</param>
/// <param name="Text">
/// Text — фрагмент разметки; Variable — путь к свойству;
/// If — условие; ForEach — имя переменной цикла.
/// </param>
/// <param name="Extra">ForEach — путь к коллекции, иначе null.</param>
/// <param name="Position">Позиция в шаблоне для сообщений об ошибках.</param>
internal sealed record TemplateToken(
    TemplateTokenKind Kind,
    string Text,
    string? Extra,
    string Position);