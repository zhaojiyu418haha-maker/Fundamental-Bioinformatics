using System.Net;
using System.Text;
using System.Text.Json;
//获取settings.json这个文件的地址
string settingsPath = Path.Combine(AppContext.BaseDirectory, "settings.json");
//异步获取这个文件的内容并转换为字符串
string json = await File.ReadAllTextAsync("settings.json");
//把 json 这段 JSON 文本，翻译成 ServerSettings 对象。
ServerSettings settings =
    JsonSerializer.Deserialize<ServerSettings>(json)!;


//创建一个新服务器，一切的开始
HttpServer server = new HttpServer(settings);
try
{
    //调用start方法，逻辑链转到HttpServer文件
    server.Start();
    Console.WriteLine("Введите stop для остановки.");

    while (Console.ReadLine() != "stop")
    {
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

finally
{
    server.Stop();
}