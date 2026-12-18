using System.Net;
using System.Text;

public class NotFoundHandler : Handler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        context.Response.StatusCode = 404;
        context.Response.ContentType = "text/html; charset=utf-8";

        byte[] bytes = Encoding.UTF8.GetBytes("<h1>404 Not Found</h1>");
        context.Response.ContentLength64 = bytes.Length;

        using Stream output = context.Response.OutputStream;
        await output.WriteAsync(bytes);
    }
}