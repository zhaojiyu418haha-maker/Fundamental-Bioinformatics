using System.Net;
using System.Text;

public class HttpServer
{
    private readonly HttpListener _listener = new HttpListener();
    private readonly string _prefix;
    
    public HttpServer(ServerSettings settings)
    {
        _prefix = $"http://127.0.0.1:{settings.Port}/{settings.Path.Trim('/')}/";

        _listener.Prefixes.Add(_prefix);
        //Console.WriteLine($"Сервер запущен:{_prefix}");
    }
    private async Task Listen()
    {
        //异常捕获
        try
        {
            while (true)
            {
                //异步挂起等待浏览器发来申请
                HttpListenerContext context = await _listener.GetContextAsync();
                //打印
                Console.WriteLine("Получен запрос");
                //拼HTML文件路径
                string path = Path.Combine(AppContext.BaseDirectory, "search-engine.html");
                //异步获取文件文本内容为字符串
                string html = await File.ReadAllTextAsync(path);
                //字符串转字节
                byte[] buffer = Encoding.UTF8.GetBytes(html);
                //取出响应对象
                HttpListenerResponse response = context.Response;
                //设置 Content-Type写好标签，告诉浏览器：这是 HTML，用 UTF-8 解码
                response.ContentType = "text/html; charset=utf-8";
                //写好标签，告诉浏览器：这是 HTML，用 UTF-8 解码
                response.ContentLength64 = buffer.Length;
                //异步把字节数组发送给浏览器，同时使用流传输
                await response.OutputStream.WriteAsync(buffer);
                //结束响应
                response.Close();
                //打印日志
                Console.WriteLine("Ответ отправлен");
                //while循环重复
            }
        }
        catch (HttpListenerException)
        {
            // Stop() 时会中断 GetContextAsync，正常
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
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
    public void Start()
    {
        try
        {
            //调用监听类的方法，HttpServer类中内容前两行意思为创建一个新的http监听方法，
            //第二行意思为声明浏览器地址为变量
            //此处简单解释为前面已经声明了新的监听类方法，此处调用监听类原生已有方法，开始监听
            _listener.Start();
            //打印，浏览器已运行，浏览器地址，浏览器地址复制为字符串在第11行
            Console.WriteLine($"Сервер запущен: {_prefix}");
            //启动异步监听循环，但不等其结束，丢弃返回值，进入上面的监听逻辑
            _ = Listen();
        }
        catch (HttpListenerException ex)
        {
            Console.WriteLine($"Не удалось запустить сервер: {ex.Message}");
            throw;
        }



        // 后台循环，不阻塞 Program
    }


}

