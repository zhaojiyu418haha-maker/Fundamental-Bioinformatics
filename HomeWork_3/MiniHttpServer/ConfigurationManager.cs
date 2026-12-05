using System.IO;
using System.Text.Json;

public sealed class ConfigurationManager
{
    // 唯一实例。Lazy 保证：第一次访问才调用 Load()，且多线程下只创建一次
    //使用泛型将ConfigurationManager作为参数传入，
    //相当于造一个类型盒子指定盒子类型为ConfigurationManager，起名为_instance
    private static readonly Lazy<ConfigurationManager> _instance = new(Load);
    //调用load之后返回一个ConfigurationManager
    // 全局唯一入口
    public static ConfigurationManager Instance
    {
        get { return _instance.Value; }
    }

    // 加载好的设置，只读
    public ServerSettings Settings { get; }

    // 私有构造：外部 new 不出来，将服务器设置私有化
    private ConfigurationManager(ServerSettings settings)
    {
        Settings = settings;
    }

    // 真正的“读文件 + 反序列化”，由 Lazy 在第一次访问时调用
    private static ConfigurationManager Load()
    {
        //找服务器配置文件
        string path = Path.Combine(AppContext.BaseDirectory, "settings.json");
        //判断文件是否存在
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Файл настроек не найден: {path}", path);
        }
        //将文件地址读成字符串
        string json = File.ReadAllText(path);

        //把json文本写成c#类型，JsonSerializer：已有的json工具类
        //Deserialize<ServerSettings>指定转换类型，这里转换为已经写好的ServerSettings类
        //??空合并运算符，左边为null就运行右边，但这里json文件存在
        //不为null，因此??左边代码正常工作
        ServerSettings settings = JsonSerializer.Deserialize<ServerSettings>(json)
            ?? throw new InvalidOperationException(
                "Не удалось загрузить настройки сервера.");


        return new ConfigurationManager(settings);
    }
}