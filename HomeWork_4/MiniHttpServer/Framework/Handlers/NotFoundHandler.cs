using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Handlers;

public class NotFoundHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        context.Response.StatusCode = 404;
        context.Response.Headers["Server"] = "MiniHttpServer/1.0";
        context.Response.ContentType = "text/html; charset=utf-8";

        byte[] buffer = Encoding.UTF8.GetBytes("<h1>404 Not Found</h1>");
        context.Response.ContentLength64 = buffer.Length;

        using var output = context.Response.OutputStream;
        await output.WriteAsync(buffer);
    }
}