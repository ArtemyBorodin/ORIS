using System;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Results;

public sealed class HtmlResult : IHttpResult
{
    private readonly string _html;
    private readonly int _statusCode;
    private bool _isExecuted;

    public HtmlResult(string html, int statusCode = 200)
    {
        _html = html ?? throw new ArgumentNullException(nameof(html));
        _statusCode = statusCode;
    }

    public async Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default)
    {
        if (response == null) throw new ArgumentNullException(nameof(response));

        if (_isExecuted)
            throw new InvalidOperationException("Результат уже был выполнен.");

        _isExecuted = true;

        byte[] buffer = Encoding.UTF8.GetBytes(_html);

        response.StatusCode = _statusCode;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = buffer.Length;

        await response.OutputStream.WriteAsync(buffer, cancellationToken);
    }
}