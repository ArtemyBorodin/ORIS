using System;
using System.Threading.Tasks;

namespace MiniHttpServer
{
    class Program
    {
        static async Task Main()
        {
            try
            {
                var settings = ConfigurationManager.Instance.Settings;
                Console.WriteLine($"Настройки: порт {settings.Port}, путь {settings.Path}, статика {settings.PublicDirectoryPath}");

                var server = new HttpServer();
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
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка запуска: {ex.Message}");
            }
        }
    }
}
