using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

class HttpServer
{
    private readonly HttpListener server = new();
    private readonly string[] prefixes;

    private readonly Handler _firstHandler;

    public HttpServer(string[] prefixes)
    {
        this.prefixes = prefixes;

        var logHandler = new LoggingHandler();
        var controllerHandler = new ControllerHandler();
        var staticHandler = new StaticFileHandler("static");
        var notFoundHandler = new NotFoundHandler();

        logHandler.SetNext(controllerHandler);
        controllerHandler.SetNext(staticHandler);
        staticHandler.SetNext(notFoundHandler);

        _firstHandler = logHandler;
    }

    public async Task StartServer()
    {
        foreach (var prefix in prefixes)
            server.Prefixes.Add(prefix);

        
        server.Start();

        Console.WriteLine("Сервер запущен. Ожидание запросов...");
        
        while (true)
        {
            HttpListenerContext context;

            try
            {
                context = await server.GetContextAsync();
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    await _firstHandler.HandleAsync(context);
                }
                catch(Exception ex)
                {   
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Error]: {ex.Message}");
                    Console.ResetColor();

                }
            });
        }
    }

    public void StopServer()
    {
        server.Stop();
    }
}