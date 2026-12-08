using System.Collections.Specialized;

namespace MiniHttpServer.Framework.Routing;

/// <summary>
/// Разбор входных параметров запроса (Query-строки и тела формы)
/// без зависимости от HttpListenerContext — пригоден для модульного тестирования.
/// </summary>
public static class RequestInputParser
{
    /// <summary>
    /// Переносит Query-параметры, уже разобранные HttpListener, в словарь.
    /// </summary>
    public static Dictionary<string, string> FromQuery(NameValueCollection query)
    {
        var inputs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (string? key in query.AllKeys)
        {
            if (key is not null)
            {
                inputs[key] = query[key] ?? "";
            }
        }

        return inputs;
    }

    /// <summary>
    /// Разбирает тело POST-запроса вида "name=Alex&amp;age=20".
    /// </summary>
    public static Dictionary<string, string> ParseFormBody(string body)
    {
        var inputs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (string pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int eq = pair.IndexOf('=');

            if (eq < 0)
            {
                inputs[Decode(pair)] = "";
            }
            else
            {
                string key = Decode(pair[..eq]);
                string value = Decode(pair[(eq + 1)..]);

                if (inputs.TryGetValue(key, out string? existing) &&
                    !string.IsNullOrEmpty(existing))
                {
                    inputs[key] = $"{existing},{value}";
                }
                else
                {
                    inputs[key] = value;
                }
            }
        }

        return inputs;
    }

    /// <summary>
    /// Декодирует percent-encoding и знак "+" как пробел.
    /// </summary>
    public static string Decode(string value) =>
        Uri.UnescapeDataString(value.Replace('+', ' '));
}