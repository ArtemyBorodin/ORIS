using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        if (!File.Exists("settings.json"))
        {
            Console.WriteLine("Файл settings.json не найден. Сервер не запущен.");
            return;
        }

        ServerSettings settings;
        try
        {
            string json = File.ReadAllText("settings.json");
            settings = JsonSerializer.Deserialize<ServerSettings>(json);
        }
        catch
        {
            Console.WriteLine("Ошибка при чтении настроек. Сервер не запущен.");
            return;
        }

        if (!File.Exists("index.html"))
        {
            Console.WriteLine("Файл index.html не найден в корне проекта. Сервер не запущен.");
            return;
        }

        var server = new HttpServer(settings);
        Task serverTask = server.StartAsync();

        while (true)
        {
            string input = Console.ReadLine();
            if (input == "stop")
            {
                server.Stop();
                await serverTask;
                break;
            }
        }
    }
}