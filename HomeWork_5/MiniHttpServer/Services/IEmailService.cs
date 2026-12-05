namespace MiniHttpServer.Services;

public interface IEmailService
{
    /// <summary>发送教学演示邮件；失败时抛异常，由控制器决定怎么提示用户。</summary>
    void Send(string demoUser, string message);
}