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
            .SetBasePath(GetConfigurationPath())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables("PLAYWRIGHT_");

        var config = configurationBuilder.Build();
        
        var testConfig = new TestConfigurationModel();
        config.Bind(testConfig);

        Console.WriteLine($"Configuration loaded: Environment={testConfig.Environment}, BaseUrl={testConfig.Urls.BaseUrl}");
        
        return testConfig;
    }

    private static string GetConfigurationPath()
    {
        // Try different possible paths for configuration files
        var possiblePaths = new[]
        {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuration"),
            Path.Combine(Directory.GetCurrentDirectory(), "Configuration"),
            AppDomain.CurrentDomain.BaseDirectory,
            Directory.GetCurrentDirectory()
        };

        foreach (var path in possiblePaths)
        {
            var configFile = Path.Combine(path, "appsettings.json");
            if (File.Exists(configFile))
            {
                Console.WriteLine($"Using configuration path: {path}");
                return path;
            }
        }

        throw new FileNotFoundException("Configuration files not found. Checked paths: " + string.Join(", ", possiblePaths));
    }

    public static void SetEnvironment(string environment)
    {
        Environment.SetEnvironmentVariable("TEST_ENVIRONMENT", environment);
        _configuration = null; // Force reload
    }

    public static void ReloadConfiguration()
    {
        lock (_lock)
        {
            _configuration = null;
        }
    }

    // Helper methods for easy access to common configuration values
    public static string GetBaseUrl() => Configuration.Urls.BaseUrl;
    public static string GetApiUrl() => Configuration.Urls.ApiUrl;
    public static string GetAdminUrl() => Configuration.Urls.AdminUrl;
    public static int GetDefaultTimeout() => Configuration.Timeouts.DefaultTimeout;
    public static int GetNavigationTimeout() => Configuration.Timeouts.NavigationTimeout;
    public static bool IsHeadless() => Configuration.Browser.Headless;
    public static string GetScreenshotPath() => Configuration.Screenshots.ScreenshotPath;
    public static bool ShouldCaptureOnFailure() => Configuration.Screenshots.CaptureOnFailure;
}
