namespace MiniHttpServer.Framework.Configuration;

public class ServerSettings
{
    public int Port { get; set; }
    public string Path { get; set; } = string.Empty;
    public string PublicDirectoryPath { get; set; } = string.Empty;
}