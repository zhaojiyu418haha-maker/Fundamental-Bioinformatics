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

        _prefix= $"http://127.0.0.1:{settings.Port}/";
        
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
                //得到http请求之后，赋值给context，这时候取消挂起状态
                //并且逻辑转到await _firstHandler.HandleAsync(context);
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
                //context有值之后,取消挂起状态_firstHandler调用HandleAsync方法
                //_firstHandler为RequestHandler类，因此在这里调用HandleAsync方法，并传入参数
                //之后逻辑走到StaticFilesHandler文件，后续逻辑详见StaticFilesHandler文件第21行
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

