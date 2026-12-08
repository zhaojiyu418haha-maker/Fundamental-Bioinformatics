namespace MiniHttpServer.HtmlTemplating;

/// <summary>Узел синтаксического дерева шаблона.</summary>
internal abstract record TemplateNode;

internal sealed record TextNode(string Text) : TemplateNode;

internal sealed record VariableNode(string Path, string Position) : TemplateNode;

internal sealed record IfNode(
    string Condition,
    string Position,
    IReadOnlyList<TemplateNode> Then,
    IReadOnlyList<TemplateNode> Else) : TemplateNode;

internal sealed record ForEachNode(
    string ItemName,
    string CollectionPath,
    string Position,
    IReadOnlyList<TemplateNode> Body) : TemplateNode;

internal sealed record RawVariableNode(
    string Path,
    string Position) : TemplateNode;