using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Routing;

/// <summary>
/// Поиск контроллера и метода действия по сегментам URL
/// без зависимости от HttpListenerContext.
/// </summary>
public static class ControllerRouteResolver
{
    private const string ControllerSuffix = "Controller";

    /// <summary>
    /// Возвращает контроллеры, имя которых совпадает с сегментом URL.
    /// Суффикс "Controller" в имени класса отбрасывается.
    /// </summary>
    public static IEnumerable<Type> FindControllers(
        IEnumerable<Type> candidates,
        string controllerName)
    {
        foreach (Type type in candidates)
        {
            if (!type.IsClass || type.IsAbstract) continue;
            if (type.GetCustomAttribute<ControllerAttribute>() is null) continue;

            string name = type.Name.EndsWith(ControllerSuffix, StringComparison.OrdinalIgnoreCase)
                ? type.Name[..^ControllerSuffix.Length]
                : type.Name;

            if (name.Equals(controllerName, StringComparison.OrdinalIgnoreCase))
                yield return type;
        }
    }

    /// <summary>
    /// Возвращает методы контроллера с указанным именем,
    /// разрешённые для данного HTTP-метода.
    /// </summary>
    public static IEnumerable<MethodInfo> FindActions(
        Type controller,
        string actionName,
        string httpMethod)
    {
        foreach (MethodInfo method in controller.GetMethods())
        {
            if (!method.Name.Equals(actionName, StringComparison.OrdinalIgnoreCase)) continue;
            if (!IsHttpMethodAllowed(method, httpMethod)) continue;

            yield return method;
        }
    }

    /// <summary>
    /// Определяет, помечен ли метод атрибутом, соответствующим HTTP-методу запроса.
    /// </summary>
    public static bool IsHttpMethodAllowed(MethodInfo method, string httpMethod) =>
        httpMethod == "GET"
            ? method.GetCustomAttribute<GetAttribute>() is not null
            : method.GetCustomAttribute<PostAttribute>() is not null;
}