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
            //条件 1：必须是 class
            if (!type.IsClass || type.IsAbstract) continue;
            //条件 2：必须有 [Controller]
            if (type.GetCustomAttribute<ControllerAttribute>() is null) continue;
            //条件 3：类名去掉 Controller 后缀后匹配
            string name = type.Name.EndsWith(ControllerSuffix, StringComparison.OrdinalIgnoreCase)
                ? type.Name[..^ControllerSuffix.Length]
                : type.Name;
            //忽略大小写匹配 路由名字 = 对应控制器名字  忽略大小写
            if (name.Equals(controllerName, StringComparison.OrdinalIgnoreCase))
                yield return type;
        }
    }

    /// <summary>
    /// Возвращает методы контроллера с указанным именем,
    /// разрешённые для данного HTTP-метода.
    /// </summary>
    
    //此处
    public static IEnumerable<MethodInfo> FindActions(
        Type controller,
        string actionName,
        string httpMethod)
    {    //GetMethods() 是反射方法。
        //它返回这个类型的所有 public 方法。
        //这里的controller就是cardcontroller
        foreach (MethodInfo method in controller.GetMethods())
        {
            //第一个判断：方法名是否匹配
            if (!method.Name.Equals(actionName, StringComparison.OrdinalIgnoreCase)) continue;
            //第二个判断：HTTP 方法是否允许
            
            if (!IsHttpMethodAllowed(method, httpMethod)) continue;

            yield return method;
        }
    }

    /// <summary>
    /// Определяет, помечен ли метод атрибутом, соответствующим HTTP-методу запроса.
    /// </summary>
    //如果请求是 GET
    //方法必须有[Get]

    //如果请求不是 GET
    //方法必须有[Post]
    public static bool IsHttpMethodAllowed(MethodInfo method, string httpMethod) =>
    
        httpMethod == "GET"
            ? method.GetCustomAttribute<GetAttribute>() is not null
            : method.GetCustomAttribute<PostAttribute>() is not null;
}