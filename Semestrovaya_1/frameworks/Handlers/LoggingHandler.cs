using System;
using System.Net;
using System.Threading.Tasks;

public class LoggingHandler : Handler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {context.Request.HttpMethod} {context.Request.Url.AbsolutePath}");

        if (Next != null)
        {
            await Next.HandleAsync(context);
        }
    }
}