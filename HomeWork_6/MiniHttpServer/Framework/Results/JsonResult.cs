using System;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Results;

public sealed class JsonResult : IHttpResult
{
    private readonly object _data;
    private readonly int _statusCode;
    private bool _isExecuted;

    public JsonResult(object data, int statusCode = 200)
    {
        _data = data ?? throw new ArgumentNullException(nameof(data));
        _statusCode = statusCode;
    }

    public async Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default)
    {
        if (response == null) throw new ArgumentNullException(nameof(response));

        if (_isExecuted)
            throw new InvalidOperationException("Результат уже был выполнен.");

        _isExecuted = true;

        byte[] buffer = JsonSerializer.SerializeToUtf8Bytes(_data);

        response.StatusCode = _statusCode;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = buffer.Length;

        await response.OutputStream.WriteAsync(buffer, cancellationToken);
    }
}