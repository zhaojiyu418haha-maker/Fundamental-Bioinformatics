using System.Net;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;   // 让中文/俄文在控制台正常显示

var server = new DotAndGame.Server.ChatServer(IPAddress.Any, 8888);
await server.RunAsync();