using System.Net;

using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework;

public sealed class HttpServer
{
    private readonly HttpListener _listener = new HttpListener();
    private readonly string _prefix;
    private readonly RequestHandler _firstHandler;
    public HttpServer(ServerSettings settings, RequestHandler firstHandler)
    {

        string bindHost =
    Environment.GetEnvironmentVariable("MINIHTTP_BIND") ?? "localhost";

        _prefix = $"http://{bindHost}:{settings.Port}/";

        _listener.Prefixes.Add(_prefix);

        _firstHandler = firstHandler;
        //Console.WriteLine($"Сервер запущен:{_prefix}");
    }

    public void Start()
    {
        try
        {
            _listener.Start();
            Console.WriteLine($"Сервер запущен: {_prefix}");
            
            _ = Listen();
        }
        catch (HttpListenerException ex) 
        {
            Console.WriteLine($"Не удалось запустить сервер: {ex.Message}");
            throw;
        }
        
        // 后台循环，不阻塞 Program
    }

    private async Task Listen()
    {


        while (true)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException)
            {
                // Stop() 时会中断 GetContextAsync，正常
                return;
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            try
            {
                await _firstHandler.HandleAsync(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки запроса: {ex.Message}");
                try { context.Response.Abort(); } catch { }
            }
            
        }



    }

    public void Stop()
    {
        if (!_listener.IsListening)
            return;

        _listener.Stop();
        _listener.Close();
        Console.WriteLine("Сервер остановлен");
    }
}

