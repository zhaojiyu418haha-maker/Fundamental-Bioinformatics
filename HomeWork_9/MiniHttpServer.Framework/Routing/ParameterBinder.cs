using System.Reflection;
using System.Globalization;

namespace MiniHttpServer.Framework.Routing;

/// <summary>
/// Связывание входных строковых параметров с параметрами метода контроллера.
/// </summary>
public static class ParameterBinder
{
    public static bool TryBind(
        IReadOnlyDictionary<string, string> inputs,
        ParameterInfo[] parameters,
        out object?[] args,
        out string error)
    {
        args = new object?[parameters.Length];
        error = "";

        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo p = parameters[i];
            string name = p.Name ?? $"arg{i}";

            inputs.TryGetValue(name, out string? raw);

            if (raw is null)
            {
                error = $"缺少参数: {name}";
                return false;
            }

            if (p.ParameterType == typeof(string))
            {
                args[i] = raw;
                continue;
            }

            try
            {
                args[i] = Convert.ChangeType(raw, p.ParameterType, CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                error = $"参数 {name} 的值 '{raw}' 不是合法的 {p.ParameterType.Name}";
                return false;
            }
        }

        return true;
    }
}