using System.Net;                              // WebUtility.HtmlEncode
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services;
namespace MiniHttpServer.Controllers;

[Controller]
public class AuthController : BaseController
{
    private readonly IEmailService _email = new EmailService();

    public AuthController(HttpListenerContext context) : base(context) { }
    [Post]
    public IHttpResult SendEmail(string demoUser, string message)
    {
        // ① 校验：去空格、检查长度
        demoUser = (demoUser ?? "").Trim();
        message = (message ?? "").Trim();

        if (demoUser.Length == 0)
        {
            return Json(new { success = false, message = "请填写演示用户名" }, 400);
        }

        if (demoUser.Length > 50)
        {
            return Json(new { success = false, message = "演示用户名太长（最多 50 个字符）" }, 400);
        }

        if (message.Length == 0)
        {
            return Json(new { success = false, message = "请填写消息内容" }, 400);
        }

        if (message.Length > 500)
        {
            return Json(new { success = false, message = "消息太长（最多 500 个字符）" }, 400);
        }

        // ② 发信：现在先用控制台假装，任务 5 换成真正的服务
        try
        {
            _email.Send(demoUser, message);
        }
        catch (Exception ex)
        {
            // 发送失败不能把服务器带崩，返回错误页
            Console.WriteLine($"[AuthController] 邮件发送失败: {ex}");
            return Json(new { success = false, message = "Не удалось отправить сообщение" }, 500);
        }

        // ③ 返回结果页
        return Json(new { success = true, message = "Сообщение отправлено" }, 200);
    }

    //private static string SuccessPage(string demoUser, string message)
    //{
    //    return $"""
    //        <!DOCTYPE html>
    //        <html lang="zh-CN">
    //        <head><meta charset="utf-8"><title>发送成功</title></head>
    //        <body style="font-family:system-ui,sans-serif;max-width:640px;margin:60px auto;line-height:1.7">
    //          <h1>测试邮件已提交</h1>
    //          <p>演示用户名：<b>{WebUtility.HtmlEncode(demoUser)}</b></p>
    //          <p>消息内容：<b>{WebUtility.HtmlEncode(message)}</b></p>
    //          <p><a href="/steam/index.html">返回表单</a></p>
    //        </body>
    //        </html>
    //        """;
    //}

    //private static string ErrorPage(string error)
    //{
    //    return $"""
    //        <!DOCTYPE html>
    //        <html lang="zh-CN">
    //        <head><meta charset="utf-8"><title>参数错误</title></head>
    //        <body style="font-family:system-ui,sans-serif;max-width:640px;margin:60px auto;line-height:1.7">
    //          <h1>参数错误</h1>
    //          <p>{WebUtility.HtmlEncode(error)}</p>
    //          <p><a href="/steam/index.html">返回表单</a></p>
    //        </body>
    //        </html>
    //        """;
    //}
}
