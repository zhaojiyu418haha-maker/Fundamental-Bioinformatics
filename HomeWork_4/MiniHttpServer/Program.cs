using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

ServerSettings settings = ConfigurationManager.Instance.Settings;

//拼写静态文件路径，赋值给staticRoot
//这里staticRoot等于Z:\C#\HomeWork_4\MiniHttpServer\bin\Debug\net9.0\static
string staticRoot = Path.Combine(AppContext.BaseDirectory, settings.PublicDirectoryPath);

//创建三个处理器，得知道 static 在哪 → 传 staticRoot
var staticFilesHandler = new StaticFilesHandler(staticRoot);
var notFoundHandler = new NotFoundHandler();
var loggingHandler = new LoggingHandler();
//SetNext，前面的处理不了，传递给后面

staticFilesHandler.SetNext(notFoundHandler);
loggingHandler.SetNext(staticFilesHandler);

var server = new HttpServer(settings, staticFilesHandler);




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