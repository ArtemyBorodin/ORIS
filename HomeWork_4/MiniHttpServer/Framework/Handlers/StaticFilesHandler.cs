using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.Handlers;

public class StaticFilesHandler : RequestHandler
{
    private readonly string _staticFolder;
    private readonly string _basePath;

    public StaticFilesHandler()
    {
        var settings = ConfigurationManager.Instance.Settings;
        _staticFolder = settings.PublicDirectoryPath;
        _basePath = settings.Path.Trim('/');
    }

    public override async Task HandleAsync(HttpListenerContext context)
    {
        string urlPath = context.Request.Url!.AbsolutePath.TrimStart('/');

        if (urlPath.StartsWith(_basePath + "/"))
            urlPath = urlPath.Substring(_basePath.Length + 1);
        else if (urlPath == _basePath)
            urlPath = string.Empty;

        if (string.IsNullOrEmpty(urlPath) || urlPath.EndsWith('/'))
            urlPath += "index.html";

        string filePath = Path.Combine(_staticFolder, urlPath);

        // Защита от выхода за пределы static
        string fullRoot = Path.GetFullPath(_staticFolder);
        string fullFile = Path.GetFullPath(filePath);
        if (!fullFile.StartsWith(fullRoot))
        {
            await HandleNextAsync(context);
            return;
        }

        if (!File.Exists(filePath))
        {
            await HandleNextAsync(context);
            return;
        }

        byte[] buffer = await File.ReadAllBytesAsync(filePath);

        context.Response.StatusCode = 200;
        context.Response.Headers["Server"] = "MiniHttpServer/1.0";
        context.Response.ContentType = MimeTypeProvider.GetContentType(filePath);
        context.Response.ContentLength64 = buffer.Length;

        using Stream output = context.Response.OutputStream;
        await output.WriteAsync(buffer);
    }
}