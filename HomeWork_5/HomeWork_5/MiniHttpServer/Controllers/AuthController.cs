using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers;

[Controller]
public class AuthController
{
    private readonly IEmailService _emailService = new EmailService();

    [Post]
    public string SendEmail(string demoUser, string message)
    {
        if (string.IsNullOrWhiteSpace(demoUser) || string.IsNullOrWhiteSpace(message))
        {
            return "Ошибка: параметры demoUser и message обязательны.";
        }

        string to = ConfigurationManager.Instance.Settings.Email; string subject = "Учебное сообщение";
        string body = $"Пользователь: {demoUser}\nСообщение: {message}";

        bool sent = _emailService.SendEmailAsync(to, subject, body).GetAwaiter().GetResult();

        return sent
            ? $"Письмо отправлено (demoUser={demoUser}, message={message})"
            : "Не удалось отправить письмо.";
    }
}