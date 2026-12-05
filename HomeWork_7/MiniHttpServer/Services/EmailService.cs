using System.Net;
using System.Net.Mail;
using System.Text;
using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Services;

public sealed class EmailService : IEmailService
{
    private readonly SmtpSettings _smtp;

    public EmailService()
        : this(ConfigurationManager.Instance.Settings.Smtp)
    {
    }

    public EmailService(SmtpSettings smtp)
    {
        _smtp = smtp;
    }

    public void Send(string demoUser, string message)
    {
        // 密码优先取环境变量，配置文件里留空
        string password = Environment.GetEnvironmentVariable("MINIHTTP_SMTP_PASSWORD")
                          ?? _smtp.Password;

        // 没配置 SMTP → 写到 outbox/*.eml，方便演示和验收
        if (string.IsNullOrWhiteSpace(_smtp.Host) || string.IsNullOrWhiteSpace(_smtp.User))
        {
            SaveToOutbox(demoUser, message);
            return;
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(_smtp.User, _smtp.FromName),
            Subject = "【MiniHttpServer】教学表单测试",
            SubjectEncoding = Encoding.UTF8,
            Body = BuildBody(demoUser, message),
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true,
        };

        mail.To.Add(string.IsNullOrWhiteSpace(_smtp.To) ? _smtp.User : _smtp.To);

        using var client = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_smtp.User, password),
            Timeout = 15000,
        };

        client.Send(mail);   // 失败会抛 SmtpException，交给控制器
    }

    private static string BuildBody(string demoUser, string message)
    {
        return $"""
            <div style="font-family:Arial,sans-serif;line-height:1.7">
              <h2>教学表单测试</h2>
              <p>演示用户名：<b>{WebUtility.HtmlEncode(demoUser)}</b></p>
              <p>消息内容：<b>{WebUtility.HtmlEncode(message)}</b></p>
              <p style="color:#888;font-size:12px">本邮件由 MiniHttpServer 教学示例发送，不含真实凭据。</p>
            </div>
            """;
    }

    private static void SaveToOutbox(string demoUser, string message)
    {
        string dir = Path.Combine(AppContext.BaseDirectory, "outbox");
        Directory.CreateDirectory(dir);

        string file = Path.Combine(dir, $"{DateTime.Now:yyyyMMdd-HHmmss-fff}.eml");

        string content = $"""
            From: MiniHttpServer Demo <demo@localhost>
            To: demo@localhost
            Subject: 【MiniHttpServer】教学表单测试
            Content-Type: text/html; charset=utf-8

            {BuildBody(demoUser, message)}
            """;

        File.WriteAllText(file, content, Encoding.UTF8);
        Console.WriteLine($"[EmailService] SMTP 未配置，邮件已写入 {file}");
    }
}