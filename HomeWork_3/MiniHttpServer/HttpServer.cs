using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly string _prefix;
    private readonly string _staticFolder;
    private readonly string _basePath;

    public HttpServer()
    {
        var settings = ConfigurationManager.Instance.Settings;
        _basePath = settings.Path.Trim('/');
        _prefix = $"http://127.0.0.1:{settings.Port}/{_basePath}/";
        _staticFolder = settings.PublicDirectoryPath;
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
            context.Response.Headers["Server"] = "MiniHttpServer/1.0";

            string urlPath = context.Request.Url.AbsolutePath.TrimStart('/');

            // Отрезаем базовый путь (connection/)
            if (urlPath.StartsWith(_basePath + "/"))
                urlPath = urlPath.Substring(_basePath.Length + 1);
            else if (urlPath == _basePath)
                urlPath = "";

            // Если запрос к каталогу — ищем index.html
            if (string.IsNullOrEmpty(urlPath) || urlPath.EndsWith("/"))
                urlPath += "index.html";

            string filePath = Path.Combine(_staticFolder, urlPath);

            // Защита от выхода за пределы static
            string fullRoot = Path.GetFullPath(_staticFolder);
            string fullFile = Path.GetFullPath(filePath);
            if (!fullFile.StartsWith(fullRoot))
            {
                await Send404(context);
                return;
            }

            if (!File.Exists(filePath))
            {
                await Send404(context);
                return;
            }

            byte[] buffer = await File.ReadAllBytesAsync(filePath);

            context.Response.StatusCode = 200;
            context.Response.ContentType = GetContentType(filePath);
            context.Response.ContentLength64 = buffer.Length;

            using Stream output = context.Response.OutputStream;
            await output.WriteAsync(buffer);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private async Task Send404(HttpListenerContext context)
    {
        context.Response.StatusCode = 404;
        byte[] bytes = Encoding.UTF8.GetBytes("<h1>404 Not Found</h1>");
        context.Response.ContentType = "text/html; charset=utf-8";
        context.Response.ContentLength64 = bytes.Length;
        using Stream output = context.Response.OutputStream;
        await output.WriteAsync(bytes);
    }

    private string GetContentType(string filePath)
    {
        string ext = Path.GetExtension(filePath).ToLower();
        return ext switch
        {
            ".html" or ".htm" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "text/javascript; charset=utf-8",
            ".json" => "application/json; charset=utf-8",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            ".ico" => "image/x-icon",
            ".woff" => "font/woff",
            ".woff2" => "font/woff2",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };
    }

    public void Stop()
    {
        _listener.Stop();
        Console.WriteLine("Сервер остановлен.");
    }
}