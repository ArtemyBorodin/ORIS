using System;
using System.Net;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Handlers;

public class LoggingHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {context.Request.HttpMethod} {context.Request.Url!.AbsolutePath}");

        await HandleNextAsync(context);
    }
}