using System;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers;

[Controller]
public class AuthController : BaseController
{
    private readonly IEmailService _emailService = new EmailService();

    [Post]
    public IHttpResult SendEmail(string demoUser, string message)
    {
        if (string.IsNullOrWhiteSpace(demoUser) || string.IsNullOrWhiteSpace(message))
        {
            return Json(new
            {
                success = false,
                message = "Не все обязательные параметры переданы."
            }, 400);
        }

        try
        {
            string to = ConfigurationManager.Instance.Settings.Email;
            string subject = "Учебное сообщение";
            string body = $"Пользователь: {demoUser}\nСообщение: {message}";

            bool sent = _emailService.SendEmailAsync(to, subject, body).GetAwaiter().GetResult();

            if (sent)
            {
                return Json(new
                {
                    success = true,
                    message = "Сообщение отправлено"
                });
            }

            return Json(new
            {
                success = false,
                message = "Не удалось отправить сообщение"
            }, 500);
        }
        catch (Exception)
        {
            // Не раскрываем клиенту детали исключения
            return Json(new
            {
                success = false,
                message = "Не удалось отправить сообщение"
            }, 500);
        }
    }
}