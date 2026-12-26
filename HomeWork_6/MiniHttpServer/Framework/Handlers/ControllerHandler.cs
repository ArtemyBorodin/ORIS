using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Handlers;

public class ControllersHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        try
        {
            string basePath = ConfigurationManager.Instance.Settings.Path.Trim('/');
            string urlPath = context.Request.Url!.AbsolutePath.TrimStart('/');

            if (urlPath.StartsWith(basePath + "/"))
                urlPath = urlPath.Substring(basePath.Length + 1);
            else if (urlPath == basePath)
                urlPath = string.Empty;

            if (string.IsNullOrEmpty(urlPath))
            {
                await HandleNextAsync(context);
                return;
            }

            string[] parts = urlPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                await HandleNextAsync(context);
                return;
            }

            string controllerName = parts[0];
            string methodName = parts.Length > 1 ? parts[1] : "Index";
            string httpMethod = context.Request.HttpMethod;

            Type? controllerType = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t =>
                    t.IsClass &&
                    !t.IsAbstract &&
                    t.GetCustomAttribute<ControllerAttribute>() != null &&
                    GetControllerName(t).Equals(controllerName, StringComparison.OrdinalIgnoreCase));

            if (controllerType == null)
            {
                await HandleNextAsync(context);
                return;
            }

            MethodInfo? targetMethod = controllerType.GetMethods()
                .FirstOrDefault(m =>
                {
                    if (!m.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase))
                        return false;

                    if (httpMethod == "GET") return m.GetCustomAttribute<GetAttribute>() != null;
                    if (httpMethod == "POST") return m.GetCustomAttribute<PostAttribute>() != null;
                    return false;
                });

            if (targetMethod == null)
            {
                await HandleNextAsync(context);
                return;
            }

            // Читаем тело POST один раз
            string body = "";
            if (httpMethod == "POST")
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                body = await reader.ReadToEndAsync();
            }

            var formData = httpMethod == "POST" ? ParseFormData(body) : new Dictionary<string, string>();

            // Подготовка аргументов
            var parameters = targetMethod.GetParameters();
            object?[] args = new object?[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                var p = parameters[i];
                string? value = null;

                if (httpMethod == "GET")
                    value = context.Request.QueryString[p.Name];
                else if (httpMethod == "POST" && formData.ContainsKey(p.Name))
                    value = formData[p.Name];

                if (value == null)
                {
                    if (p.ParameterType == typeof(string))
                    {
                        args[i] = null;
                    }
                    else
                    {
                        await SendBadRequest(context, $"Отсутствует параметр {p.Name}");
                        return;
                    }
                }
                else
                {
                    if (p.ParameterType == typeof(int))
                    {
                        if (!int.TryParse(value, out int intValue))
                        {
                            await SendBadRequest(context, $"Некорректное значение параметра {p.Name}");
                            return;
                        }
                        args[i] = intValue;
                    }
                    else
                    {
                        args[i] = value;
                    }
                }
            }

            // Создаем контроллер и передаем ему контекст
            var controllerInstance = Activator.CreateInstance(controllerType);

            if (controllerInstance is BaseController baseController)
            {
                baseController.SetContext(context);
            }

            // Вызываем метод через рефлексию
            object? actionResult = targetMethod.Invoke(controllerInstance, args);

            if (actionResult is not IHttpResult result)
            {
                await SendServerError(context, "Метод контроллера должен возвращать IHttpResult.");
                return;
            }

            // Выполняем результат
            await result.ExecuteAsync(context.Response);

            // Завершаем ответ
            context.Response.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка в ControllersHandler: {ex.Message}");
            await SendServerError(context, "Внутренняя ошибка сервера.");
        }
    }

    private static string GetControllerName(Type type)
    {
        string name = type.Name;
        if (name.EndsWith("Controller", StringComparison.OrdinalIgnoreCase))
            name = name.Substring(0, name.Length - "Controller".Length);
        return name;
    }

    private static Dictionary<string, string> ParseFormData(string body)
    {
        var dict = new Dictionary<string, string>();
        if (string.IsNullOrEmpty(body)) return dict;

        var pairs = body.Split('&');
        foreach (var pair in pairs)
        {
            var kv = pair.Split('=');
            if (kv.Length == 2)
            {
                string key = Uri.UnescapeDataString(kv[0].Replace("+", " "));
                string val = Uri.UnescapeDataString(kv[1].Replace("+", " "));
                dict[key] = val;
            }
        }
        return dict;
    }

    private async Task SendBadRequest(HttpListenerContext context, string message)
    {
        context.Response.StatusCode = 400;
        context.Response.ContentType = "text/plain; charset=utf-8";
        byte[] buffer = Encoding.UTF8.GetBytes(message);
        context.Response.ContentLength64 = buffer.Length;
        using Stream output = context.Response.OutputStream;
        await output.WriteAsync(buffer);
        context.Response.Close();
    }

    private async Task SendServerError(HttpListenerContext context, string message)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "text/plain; charset=utf-8";
        byte[] buffer = Encoding.UTF8.GetBytes(message);
        context.Response.ContentLength64 = buffer.Length;
        using Stream output = context.Response.OutputStream;
        await output.WriteAsync(buffer);
        context.Response.Close();
    }
}