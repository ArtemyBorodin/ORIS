using System.Threading.Tasks;

namespace MiniHttpServer.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string to, string subject, string body);
}