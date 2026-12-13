using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;    // 输入俄文名字时用

using var client = new TcpClient();
try
{
    await client.ConnectAsync("127.0.0.1", 8888);
}
catch (Exception ex)
{
    Console.WriteLine($"Не удалось подключиться: {ex.Message}");
    return;
}

NetworkStream stream = client.GetStream();
using var reader = new StreamReader(stream, Encoding.UTF8);
using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

Console.Write("Введите имя: ");
string name = Console.ReadLine() ?? "Player";
await writer.WriteLineAsync(name);

// 接收循环：独立任务，不阻塞输入
_ = Task.Run(async () =>
{
    try
    {
        while (true)
        {
            string? line = await reader.ReadLineAsync();
            if (line is null)
            {
                Console.WriteLine("\n[Сервер закрыл соединение]");
                break;
            }
            Console.WriteLine(line);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[Соединение потеряно: {ex.Message}]");
    }
});

// 发送循环
Console.WriteLine("Введите сообщение и нажмите Enter...");
while (true)
{
    string? input = Console.ReadLine();
    if (input is null) break;             // Ctrl+Z / EOF
    await writer.WriteLineAsync(input);
}