using Microsoft.Extensions.Configuration;

namespace PlaywrightTests.Configuration;

public static class ConfigurationManager
{
    private static TestConfigurationModel? _configuration;
    private static readonly object _lock = new();

    public static TestConfigurationModel Configuration
    {
        get
        {
            if (_configuration == null)
            {
                lock (_lock)
                {
                    _configuration ??= LoadConfiguration();
                }
            }
            return _configuration;
        }
    }

    private static TestConfigurationModel LoadConfiguration()
    {
        // Get environment from environment variable or default to "default"
        var environment = Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? "default";
        
        Console.WriteLine($"Loading configuration for environment: {environment}");

        var configurationBuilder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables("PLAYWRIGHT_");

        var config = configurationBuilder.Build();
        
        var testConfig = new TestConfigurationModel();
        config.Bind(testConfig);

        Console.WriteLine($"Configuration loaded: Environment={testConfig.Environment}, BaseUrl={testConfig.Urls.BaseUrl}");
        
        return testConfig;
    }
}
