using System.IO;
using System.Text.Json;
namespace MiniHttpServer.Framework.Configuration;
public sealed class ConfigurationManager
{
    // 唯一实例。Lazy 保证：第一次访问才调用 Load()，且多线程下只创建一次
    private static readonly Lazy<ConfigurationManager> _instance = new(Load);

    // 全局唯一入口
    public static ConfigurationManager Instance => _instance.Value;

    // 加载好的设置，只读
    public ServerSettings Settings { get; }

    // 私有构造：外部 new 不出来
    private ConfigurationManager(ServerSettings settings)
    {
        Settings = settings;
    }

    // 真正的“读文件 + 反序列化”，由 Lazy 在第一次访问时调用
    private static ConfigurationManager Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "settings.json");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Файл настроек не найден: {path}", path);
        }

        string json = File.ReadAllText(path);

        ServerSettings settings = JsonSerializer.Deserialize<ServerSettings>(json)
            ?? throw new InvalidOperationException(
                "Не удалось загрузить настройки сервера.");

        return new ConfigurationManager(settings);
    }
}