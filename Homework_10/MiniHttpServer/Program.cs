using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Services.Authentication;

ServerSettings settings = ConfigurationManager.Instance.Settings;

string staticRoot = Path.Combine(AppContext.BaseDirectory, settings.PublicDirectoryPath);

IUserSessionService sessionService = new UserSessionService();
var loggingHandler = new LoggingHandler();
var staticFilesHandler = new StaticFilesHandler(staticRoot);
var controllersHandler = new ControllersHandler(sessionService);
var notFoundHandler = new NotFoundHandler();

loggingHandler.SetNext(staticFilesHandler);
staticFilesHandler.SetNext(controllersHandler);
controllersHandler.SetNext(notFoundHandler);

var server = new HttpServer(settings, loggingHandler);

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
