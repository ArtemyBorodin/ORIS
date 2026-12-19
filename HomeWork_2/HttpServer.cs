using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly string _prefix;

    public HttpServer(ServerSettings settings)
    {
        _prefix = $"http://127.0.0.1:{settings.Port}/{settings.Path.Trim('/')}/";
        _listener.Prefixes.Add(_prefix);
    }

    public async Task StartAsync()
    {
        _listener.Start();
        Console.WriteLine($"Сервер запущен по адресу: {_prefix}");

        while (true)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException) { break; }
            catch (ObjectDisposedException) { break; }

            Console.WriteLine($"Получен запрос: {context.Request.HttpMethod} {context.Request.Url.AbsolutePath}");

            string htmlPath = "index.html";
            byte[] buffer;
            if (File.Exists(htmlPath))
            {
                buffer = await File.ReadAllBytesAsync(htmlPath);
            }
            else
            {
                buffer = Encoding.UTF8.GetBytes("<h1>index.html not found</h1>");
                context.Response.StatusCode = 404;
            }

            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.ContentLength64 = buffer.Length;

            using (Stream output = context.Response.OutputStream)
            {
                await output.WriteAsync(buffer);
            }
        }
    }

    public void Stop()
    {
        _listener.Stop();
        Console.WriteLine("Сервер остановлен.");
    }
}   