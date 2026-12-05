namespace MiniHttpServer.Framework.Configuration;

public class SmtpSettings
{
    public string Host { get; set; } = "";          // smtp.qq.com
    public int Port { get; set; } = 587;            // 587 = STARTTLS，最常见
    public string User { get; set; } = "";          // 发件邮箱
    public string Password { get; set; } = "";      // 留空，走环境变量
    public string FromName { get; set; } = "MiniHttpServer Demo";
    public string To { get; set; } = "";            // 收件人，留空则发给自己
}