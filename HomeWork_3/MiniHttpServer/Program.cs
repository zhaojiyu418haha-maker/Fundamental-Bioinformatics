using System.Net;
using System.Text;
using System.Text.Json;

//实行单例化设置，进入ConfigurationManager文件
ServerSettings settings = ConfigurationManager.Instance.Settings;

HttpServer server = new HttpServer(settings);




try
{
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