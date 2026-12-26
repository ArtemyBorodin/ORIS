using System;
using System.Threading.Tasks;
using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer;

class Program
{
    static async Task Main()
    {
        try
        {
            // Собираем цепочку: Логирование -> Статика -> 404
            var loggingHandler = new LoggingHandler();
            var staticFilesHandler = new StaticFilesHandler();
            var notFoundHandler = new NotFoundHandler();

            loggingHandler.SetNext(staticFilesHandler);
            staticFilesHandler.SetNext(notFoundHandler);

            // Передаём первый обработчик серверу
            var server = new HttpServer(loggingHandler);
            Task serverTask = server.StartAsync();

            while (true)
            {
                string? input = Console.ReadLine();
                if (input == "stop")
                {
                    server.Stop();
                    await serverTask;
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка запуска: {ex.Message}");
        }
    }
}