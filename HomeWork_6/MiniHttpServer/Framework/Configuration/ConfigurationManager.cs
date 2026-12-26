using System;
using System.IO;
using System.Text.Json;

namespace MiniHttpServer.Framework.Configuration;

public sealed class ConfigurationManager
{
    private static readonly Lazy<ConfigurationManager> _instance =
        new(() => new ConfigurationManager());

    public static ConfigurationManager Instance => _instance.Value;

    public ServerSettings Settings { get; private set; }

    private ConfigurationManager()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        if (!File.Exists("settings.json"))
            throw new FileNotFoundException("Файл settings.json не найден.");

        string json = File.ReadAllText("settings.json");
        Settings = JsonSerializer.Deserialize<ServerSettings>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("Не удалось прочитать настройки.");
    }
}