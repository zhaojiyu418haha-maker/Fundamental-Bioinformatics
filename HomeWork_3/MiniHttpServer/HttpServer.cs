using System;
using System.Diagnostics;
using System.Net;
using System.Text;

public class HttpServer
{
    private readonly HttpListener _listener = new HttpListener();
    private readonly string _prefix;
    private readonly string _root;
    public HttpServer(ServerSettings settings)
    {

        _prefix= $"http://127.0.0.1:{settings.Port}/";
        //将_root赋值为Z:\C#\HomeWork_3\MiniHttpServer\bin\Debug\net9.0\static
        _root = Path.Combine(AppContext.BaseDirectory, settings.PublicDirectoryPath);
        _listener.Prefixes.Add(_prefix);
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
            try
            {
                Console.WriteLine("Получен запрос");

                //假如输入http://127.0.0.1:9999/Satisfactory/，context.Request.Url!引用这个完整url，
                //!感叹号加不加都行，用来告诉编译器这里不会出现空引用
                //AbsolutePath1取相对路径/Satisfactory/
                //TrimStart('/')用于去掉/，只剩下Satisfactory/
                
                string relative = context.Request.Url!.AbsolutePath.TrimStart('/');
                
                //判断相对路径长度是否为零或路径尾部是否以/结尾
                if (relative.Length == 0 || relative.EndsWith('/'))
                {
                    relative += "index.html";
                }
                //_root   = Z:\...\bin\Debug\net9.0\static
                //relative = Satisfactory/index.html
                //结果path = Z:\...\bin\Debug\net9.0\static\Satisfactory\index.html
                //GetFullPath用于整理路径，将被折叠的路径展开或
                string path = Path.GetFullPath(Path.Combine(_root, relative));
                //response向这个被声明的响应实例里面填东西
                HttpListenerResponse response = context.Response;

                //Path.DirectorySeparatorChar是\     Path.AltDirectorySeparatorChar是/
                //TrimEnd意思是把_root末尾的斜杠和反斜杠都删掉
                //+ Path.DirectorySeparatorChar;再加一个\
                string rootWithSeparator =
                _root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
                //判断请求的文件在不在，合不合法，
                //path代表文件地址 string path = Path.GetFullPath(Path.Combine(_root, relative));
                //Z:\...\bin\Debug\net9.0\static\Satisfactory\index.html指向这个地址
                //StartsWith判断文件开头是否是xxx，返回bool值
                //rootWithSeparator传入
                //StringComparison.OrdinalIgnoreCase用于控制怎么比较
                //StringComparison是一个枚举，能点出来的常用方法有
                //Ordinal按字符编码逐个字母比较 区分大小写
                //OrdinalIgnoreCase同上，忽略大小写
                //CurrentCulture按语言文化比较，如俄语，英语等
                if (!path.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
                {
                    //如果有坏人想申请查找其他文件，如机主的私密文件，那么
                    //上面的判断语句会击中，
                    //path.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase
                    //返回false,判断为true，逻辑执行
                    response.StatusCode = 403;//设置状态码为403，服务器拒绝执行请求
                    response.ContentType = "text/plain; charset=utf-8";
                    response.ContentLength64 = 0;
                    response.Close();
                    continue;
                }
                //Directory.Exists(path),检查目录上有没有这个文件
                if (relative.Length > 0 && !relative.EndsWith('/') && Directory.Exists(path))
                {
                    response.StatusCode = 301;
                    response.Headers["Location"] = "/" + relative + "/";
                    response.ContentLength64 = 0;
                    response.Close();
                    continue;
                }
                
                //检查存在性
                //Exists检查文件的方法，有返回true，没有相反
                if (!File.Exists(path))
                {
                    byte[] notFound = Encoding.UTF8.GetBytes("<h1>404 Not Found</h1>");

                    response.StatusCode = 404;
                    response.ContentType = "text/html; charset=utf-8";
                    response.ContentLength64 = notFound.Length;

                    await response.OutputStream.WriteAsync(notFound);
                    response.Close();
                    continue;
                }
                //读文件大小，字节数
                var info = new FileInfo(path);

                //按顺序填四个响应头,200资源正确
                response.StatusCode = 200;
                //在mimetypes文件里，有每种文件类型对应的解码规则
                response.ContentType = MimeTypes.Get(path);
                response.ContentLength64 = info.Length;
                response.Headers["Server"] = "MiniHttpServer/1.0";
                //用流传输
                await using FileStream stream =
                    new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                
                await stream.CopyToAsync(response.OutputStream);
                response.Close();

                Console.WriteLine("Ответ отправлен");
            }
            

            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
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

