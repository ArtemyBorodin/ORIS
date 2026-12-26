using System;
using System.Net;
using System.Threading.Tasks;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly string _prefix;
    private readonly RequestHandler _firstHandler;

    public HttpServer(RequestHandler firstHandler)
    {
        _firstHandler = firstHandler;

        var settings = ConfigurationManager.Instance.Settings;
        string basePath = settings.Path.Trim('/');
        _prefix = $"http://127.0.0.1:{settings.Port}/{basePath}/";
        _listener.Prefixes.Add(_prefix);
    }

    public async Task StartAsync()
    {
        _listener.Start();
        Console.WriteLine($"Сервер запущен: {_prefix}");

        while (true)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException) { break; }
            catch (ObjectDisposedException) { break; }

            _ = Task.Run(() => HandleRequestAsync(context));
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        try
        {
            await _firstHandler.HandleAsync(context);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void Stop()
    {
        _listener.Stop();
        Console.WriteLine("Сервер остановлен.");
    }
}