using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Services;

public class EmailService : IEmailService
{
    private readonly string _fromEmail;
    private readonly string _password;

    public EmailService()
    {
        var settings = ConfigurationManager.Instance.Settings;
        _fromEmail = settings.Email;
        _password = settings.EmailPassword;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(_fromEmail, _password),
                EnableSsl = true
            };

            using var mail = new MailMessage(_fromEmail, to, subject, body);

            await smtp.SendMailAsync(mail);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка отправки письма: {ex.Message}");
            return false;
        }
    }
}