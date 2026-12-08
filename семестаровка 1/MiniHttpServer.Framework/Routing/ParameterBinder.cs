using System.Reflection;
using System.Globalization;

namespace MiniHttpServer.Framework.Routing;

/// <summary>
/// Связывание входных строковых параметров с параметрами метода контроллера.
/// </summary>
public static class ParameterBinder
{

    //记录有可能出现的错误情况
    //返回bool值给ControllersHandler文件第52行
    public static bool TryBind(
        IReadOnlyDictionary<string, string> inputs, ParameterInfo[] parameters, out object?[] args, out string error)



    {
        args = new object?[parameters.Length];
        error = "";

        for (int i = 0; i < parameters.Length; i++)
        {
            //假设有这么个方法 public async Task<IHttpResult> Tier(int id)只有一个元素int id
            //i =0

            ParameterInfo p = parameters[i];
            //i等于0 ParameterInfo p = parameters[0]
            //p 代表 id 这个参数。p.name = id
            
            //参数名
            //?? 左边不是 null，就用左边
            //   左边是 null，就用右边
            //$"arg{i}"这是字符串插值
            string name = p.Name ?? $"arg{i}";

            //从 inputs 里找同名参数
            //inputs["id"] = "1"
            //name = "id" 得到
            //TryGetValue字典方法 根据key找value找到了返回true，没找到返回false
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