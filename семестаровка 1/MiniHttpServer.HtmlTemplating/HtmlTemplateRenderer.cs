using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using System.Text.Unicode;


namespace MiniHttpServer.HtmlTemplating;

/// <summary>
/// HTML-шаблонизатор: подстановка ${Property}, ${Object.Property},
/// условия $if/$if(!Условие)/$else/$endif и циклы $foreach/$endfor.
/// </summary>
public sealed class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    private static readonly HtmlEncoder Encoder = HtmlEncoder.Create(UnicodeRanges.All);
    private static readonly Regex TokenRegex = new(
    """
    \{\{\{\s*(?<raw>[A-Za-z_][\w.]*)\s*\}\}\}
    |\{\{\s*(?<var>[A-Za-z_][\w.]*)\s*\}\}
    |@if\s*\((?<if>[^()]*)\)
    |(?<else>@else)\b
    |(?<endif>@endif)\b
    |@foreach\s*\(\s*var\s+(?<item>[A-Za-z_]\w*)\s+in\s+(?<coll>[^()]*)\)
    |(?<endfor>@endforeach)\b
    """,
    RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);

    private static readonly Regex StrayKeywordRegex = new(
        @"@(?:if|else|endif|foreach|endforeach)\b",
        RegexOptions.Compiled);

    //1. Tokenize 拆成 Token
    //2. ParseNodes 生成语法树
    //3. RenderNodes 渲染成 HTML
    //生成完毕之后生成最终html传给58行
    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);

        List<TemplateToken> tokens = Tokenize(htmlTemplate);
        int position = 0;
        List<TemplateNode> nodes = ParseNodes(tokens, ref position);

        if (position < tokens.Count)
            throw new TemplateException(
                $"Лишний '{tokens[position].Text}' ({tokens[position].Position}) — " +
                "нет открывающей конструкции.");

        var builder = new StringBuilder(htmlTemplate.Length);

        RenderNodes(nodes, builder, dataModel,
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase));

        return builder.ToString();//得到最终html return返回给 RenderFromFile 61行
    } 

    public string RenderFromFile(string filePath, object dataModel)
        //得到结果后返回PageResult文件38行
    {
        //读取模板把Views/Cards/Index.html转换为字符串
        string template = File.ReadAllText(filePath);

        //调用RenderFromString 上面39行
        return RenderFromString(template, dataModel);
    }

    public string RenderToFile(
        string inputFilePath,
        string outputFilePath,
        object dataModel)
    {
        string result = RenderFromFile(inputFilePath, dataModel);

        File.WriteAllText(outputFilePath, result);

        return result;
    }

    private static List<TemplateToken> Tokenize(string source)
    {
        var tokens = new List<TemplateToken>();
        int processed = 0;

        foreach (Match match in TokenRegex.Matches(source))
        {
            if (match.Index > processed)
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.Text,
                    source[processed..match.Index],
                    null,
                    Describe(source, processed)));

            string position = Describe(source, match.Index);



            if (match.Groups["raw"].Success)
            {
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.RawVariable,
                    match.Groups["raw"].Value.Trim(),
                    null,
                    position));
            }
            else if (match.Groups["var"].Success)
            {
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.Variable,
                    match.Groups["var"].Value.Trim(),
                    null,
                    position));
            }
            
            else if (match.Groups["if"].Success)
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.If, match.Groups["if"].Value.Trim(), null, position));

            else if (match.Groups["item"].Success)
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.ForEach, match.Groups["item"].Value,
                    match.Groups["coll"].Value.Trim(), position));
            else if (match.Groups["else"].Success)
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.Else, match.Value, null, position));
            else if (match.Groups["endif"].Success)
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.EndIf, match.Value, null, position));
            else
                tokens.Add(new TemplateToken(
                    TemplateTokenKind.EndFor, match.Value, null, position));

            processed = match.Index + match.Length;
        }

        if (processed < source.Length)
            tokens.Add(new TemplateToken(
                TemplateTokenKind.Text, source[processed..], null, Describe(source, processed)));

        foreach (TemplateToken token in tokens)
        {
            if (token.Kind != TemplateTokenKind.Text) continue;

            Match stray = StrayKeywordRegex.Match(token.Text);

            if (stray.Success)
                throw new TemplateException(
                    $"Некорректно задана конструкция '{stray.Value}' ({token.Position}). " +
                    "Ожидалось $if(условие), $foreach(var item in Коллекция) и т.п.");
        }

        return tokens;
    }

    private static string Describe(string source, int index)
    {
        int line = 1;
        int column = 1;

        for (int i = 0; i < index && i < source.Length; i++)
        {
            if (source[i] == '\n')
            {
                line++;
                column = 1;
            }
            else
            {
                column++;
            }
        }

        return $"строка {line}, позиция {column}";
    }

    private static List<TemplateNode> ParseNodes(List<TemplateToken> tokens, ref int position)
    {
        var nodes = new List<TemplateNode>();

        while (position < tokens.Count)
        {
            TemplateToken token = tokens[position];

            switch (token.Kind)
            {
                case TemplateTokenKind.Text:
                    nodes.Add(new TextNode(token.Text));
                    position++;
                    break;

                case TemplateTokenKind.Variable:
                    nodes.Add(new VariableNode(token.Text, token.Position));
                    position++;
                    break;

                case TemplateTokenKind.If:
                    {
                        position++;

                        List<TemplateNode> thenNodes = ParseNodes(tokens, ref position);
                        List<TemplateNode> elseNodes = new();

                        if (position < tokens.Count && tokens[position].Kind == TemplateTokenKind.Else)
                        {
                            position++;
                            elseNodes = ParseNodes(tokens, ref position);
                        }

                        if (position >= tokens.Count || tokens[position].Kind != TemplateTokenKind.EndIf)
                            throw new TemplateException(
                                $"Не найден $endif для $if({token.Text}) ({token.Position}).");

                        position++;
                        nodes.Add(new IfNode(token.Text, token.Position, thenNodes, elseNodes));
                        break;
                    }

                case TemplateTokenKind.ForEach:
                    {
                        position++;

                        List<TemplateNode> body = ParseNodes(tokens, ref position);

                        if (position >= tokens.Count || tokens[position].Kind != TemplateTokenKind.EndFor)
                            throw new TemplateException(
                                $"Не найден $endfor для $foreach(var {token.Text} in {token.Extra}) " +
                                $"({token.Position}).");

                        position++;
                        nodes.Add(new ForEachNode(token.Text, token.Extra!, token.Position, body));
                        break;
                    }
                case TemplateTokenKind.RawVariable:
                    nodes.Add(new RawVariableNode(token.Text, token.Position));
                    position++;
                    break;
                case TemplateTokenKind.Else:
                case TemplateTokenKind.EndIf:
                case TemplateTokenKind.EndFor:
                    return nodes;
            }
        }

        return nodes;
    }

    private static void RenderNodes(
        IEnumerable<TemplateNode> nodes,
        StringBuilder builder,
        object rootModel,
        Dictionary<string, object?> scope)
    {
        foreach (TemplateNode node in nodes)
        {
            switch (node)
            {
                case TextNode text:
                    builder.Append(text.Text);
                    break;

                case VariableNode variable:
                    builder.Append(Encoder.Encode(
    FormatValue(ResolveValue(variable.Path, rootModel, scope, variable.Position))));
                    break;

                case RawVariableNode raw:
                    builder.Append(
                        FormatValue(
                            ResolveValue(raw.Path, rootModel, scope, raw.Position)));
                    break;
                case IfNode condition:
                    {
                        bool isTrue = EvaluateCondition(
                            condition.Condition, rootModel, scope, condition.Position);

                        RenderNodes(
                            isTrue ? condition.Then : condition.Else,
                            builder, rootModel, scope);
                        break;
                    }

                case ForEachNode loop:
                    {
                        object? collection = ResolveValue(loop.CollectionPath, rootModel, scope, loop.Position);

                        if (collection is null)
                            throw new TemplateException(
                                $"Коллекция '{loop.CollectionPath}' не найдена ({loop.Position}).");

                        if (collection is string || collection is not IEnumerable items)
                            throw new TemplateException(
                                $"'{loop.CollectionPath}' не является коллекцией ({loop.Position}).");

                        foreach (object? item in items)
                        {
                            var innerScope = new Dictionary<string, object?>(scope, StringComparer.OrdinalIgnoreCase)
                            {
                                [loop.ItemName] = item
                            };

                            RenderNodes(loop.Body, builder, rootModel, innerScope);
                        }

                        break;
                    }
            }
        }
    }

    private static object? ResolveValue(
        string path,
        object rootModel,
        Dictionary<string, object?> scope,
        string position)
    {
        string[] segments = path.Split(
            '.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (segments.Length == 0)
            throw new TemplateException($"Пустое выражение переменной ({position}).");

        object? current;
        int index;

        if (scope.TryGetValue(segments[0], out object? scoped))
        {
            current = scoped;
            index = 1;
        }
        else if (segments[0].Equals("model", StringComparison.OrdinalIgnoreCase))

        {
            // 模板里写的是 model.Title / model.Cards
            // 这里的 model 表示根对象本身，不需要再从根对象上找 model 属性
            current = rootModel;
            index = 1;
        }
        else
        {
            current = rootModel;
            index = 0;
        }

        for (; index < segments.Length; index++)
        {
            if (current is null)
                return null;

            PropertyInfo? property = current.GetType().GetProperty(
                segments[index],
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property is null)
                throw new TemplateException(
                    $"Свойство '{segments[index]}' не найдено в типе '{current.GetType().Name}' " +
                    $"(выражение {{{{{path}}}}}, {position}).");

            current = property.GetValue(current);
        }

        return current;
    }

    private static bool IsTruthy(object? value, string expression, string position) => value switch
    {
        null => false,
        bool flag => flag,
        string text when bool.TryParse(text, out bool parsed) => parsed,
        string text => !string.IsNullOrWhiteSpace(text) && text != "0",
        IConvertible convertible => Convert.ToDouble(convertible, CultureInfo.InvariantCulture) != 0,
        _ => throw new TemplateException(
            $"Условие '{expression}' должно быть логическим, а получено {value.GetType().Name} ({position}).")
    };

    private static string FormatValue(object? value) => value switch
    {
        null => string.Empty,
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty
    };

    //第一部分让模板引擎的 @if 从“只能判断真假”升级为“支持 ==、!=、>、<、>=、<= 和 null”，
    //同时把旧语法的单元测试改成当前 {{ }} / @if / @foreach 语法。
    private static bool EvaluateCondition(
    string expression,
    object rootModel,
    Dictionary<string, object?> scope,
    string position)
    {
        expression = expression.Trim();

        bool negate = false;

        while (expression.StartsWith('!') &&
               !expression.StartsWith("!="))
        {
            negate = !negate;
            expression = expression[1..].Trim();
        }

        if (expression.Length == 0)
            throw new TemplateException($"Пустое условие ({position}).");

        bool result;

        if (TrySplitComparison(
                expression,
                out string left,
                out string operation,
                out string right))
        {
            object? leftValue = ResolveOperand(
                left, rootModel, scope, position);

            object? rightValue = ResolveOperand(
                right, rootModel, scope, position);

            result = CompareValues(
                leftValue, rightValue, operation, expression, position);
        }
        else
        {
            result = IsTruthy(
                ResolveValue(expression, rootModel, scope, position),
                expression,
                position);
        }

        return negate ? !result : result;
    }

    private static bool TrySplitComparison(
        string expression,
        out string left,
        out string operation,
        out string right)
    {
        string[] operators = ["==", "!=", ">=", "<=", ">", "<"];

        bool inSingleQuote = false;
        bool inDoubleQuote = false;

        for (int i = 0; i < expression.Length; i++)
        {
            char current = expression[i];

            if (current == '\'' && !inDoubleQuote)
            {
                inSingleQuote = !inSingleQuote;
                continue;
            }

            if (current == '"' && !inSingleQuote)
            {
                inDoubleQuote = !inDoubleQuote;
                continue;
            }

            if (inSingleQuote || inDoubleQuote)
                continue;

            foreach (string candidate in operators)
            {
                if (!expression.AsSpan(i).StartsWith(candidate))
                    continue;

                left = expression[..i].Trim();
                operation = candidate;
                right = expression[(i + candidate.Length)..].Trim();

                if (left.Length == 0 || right.Length == 0)
                {
                    throw new TemplateException(
                        $"Некорректное условие: {expression}");
                }

                return true;
            }
        }

        left = "";
        operation = "";
        right = "";
        return false;
    }

    private static object? ResolveOperand(
        string text,
        object rootModel,
        Dictionary<string, object?> scope,
        string position)
    {
        text = text.Trim();

        if (text == "null")
            return null;

        if (text == "true")
            return true;

        if (text == "false")
            return false;

        if (text.Length >= 2 &&
            ((text[0] == '"' && text[^1] == '"') ||
             (text[0] == '\'' && text[^1] == '\'')))
        {
            return text[1..^1];
        }

        if (decimal.TryParse(
                text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal number))
        {
            return number;
        }

        return ResolveValue(text, rootModel, scope, position);
    }

    private static bool CompareValues(
        object? left,
        object? right,
        string operation,
        string expression,
        string position)
    {
        if (operation is "==" or "!=")
        {
            bool equal = AreEqual(left, right);
            return operation == "==" ? equal : !equal;
        }

        if (left is null || right is null)
        {
            throw new TemplateException(
                $"Нельзя сравнивать null оператором '{operation}': {expression} ({position}).");
        }

        if (TryGetDecimal(left, out decimal leftNumber) &&
            TryGetDecimal(right, out decimal rightNumber))
        {
            return operation switch
            {
                ">" => leftNumber > rightNumber,
                "<" => leftNumber < rightNumber,
                ">=" => leftNumber >= rightNumber,
                "<=" => leftNumber <= rightNumber,
                _ => throw new TemplateException(
                    $"Неизвестный оператор '{operation}' ({position}).")
            };
        }

        if (left is string leftText && right is string rightText)
        {
            int comparison = string.Compare(
                leftText, rightText, StringComparison.Ordinal);

            return operation switch
            {
                ">" => comparison > 0,
                "<" => comparison < 0,
                ">=" => comparison >= 0,
                "<=" => comparison <= 0,
                _ => throw new TemplateException(
                    $"Неизвестный оператор '{operation}' ({position}).")
            };
        }

        throw new TemplateException(
            $"Нельзя сравнить {left.GetType().Name} и {right.GetType().Name} " +
            $"оператором '{operation}' ({position}).");
    }

    private static bool AreEqual(object? left, object? right)
    {
        if (left is null || right is null)
            return left is null && right is null;

        if (TryGetDecimal(left, out decimal leftNumber) &&
            TryGetDecimal(right, out decimal rightNumber))
        {
            return leftNumber == rightNumber;
        }

        if (left is string leftText && right is string rightText)
            return string.Equals(leftText, rightText, StringComparison.Ordinal);

        return left.Equals(right);
    }

    private static bool TryGetDecimal(object value, out decimal number)
    {
        try
        {
            number = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            return true;
        }
        catch
        {
            number = 0;
            return false;
        }
    }
}