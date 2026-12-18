public sealed class ConfigurationManager
{
    private static readonly Lazy<ConfigurationManager> _instance = new(
        () => new ConfigurationManager());

    public static ConfigurationManager Instance => _instance.Value;

    private ConfigurationManager()
    {
            
    }

    public Settings Settings { get; set; }
}