using Microsoft.Playwright;

namespace PlaywrightTests.Configuration;

public static class BrowserConfiguration
{
    public static BrowserNewContextOptions GetDefaultContextOptions()
    {
        var config = ConfigurationManager.Configuration;
        var options = new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize 
            { 
                Width = config.Browser.Viewport.Width, 
                Height = config.Browser.Viewport.Height 
            },
            IgnoreHTTPSErrors = true,
            AcceptDownloads = true,
            Locale = "en-US",
            TimezoneId = "Europe/Bucharest", // Adjusted for Romania timezone
        };

        // Add video recording if enabled
        if (config.Videos.RecordVideo)
        {
            options.RecordVideoDir = config.Videos.VideoPath;
            
            // Set video size based on quality setting
            var (width, height) = GetVideoSizeForQuality(config.Videos.Quality);
            options.RecordVideoSize = new RecordVideoSize()
            {
                Width = width,
                Height = height
            };
        }

        return options;
    }

    private static (int width, int height) GetVideoSizeForQuality(string quality)
    {
        return quality.ToLower() switch
        {
            "low" => (640, 360),    // Low quality, smaller file
            "medium" => (1280, 720), // Medium quality (720p)
            "high" => (1920, 1080),  // High quality (1080p)
            _ => (1280, 720)         // Default to medium
        };
    }

    public static BrowserTypeLaunchOptions GetLaunchOptions(bool? headless = null)
    {
        var config = ConfigurationManager.Configuration;
        return new BrowserTypeLaunchOptions
        {
            Headless = headless ?? config.Browser.Headless,
            SlowMo = config.Browser.SlowMo,
            Args = new[]
            {
                "--disable-web-security",
                "--disable-features=VizDisplayCompositor",
                "--no-sandbox",
                "--disable-dev-shm-usage"
            }
        };
    }

    public static BrowserTypeLaunchOptions GetDebugLaunchOptions()
    {
        var config = ConfigurationManager.Configuration;
        return new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = Math.Max(config.Browser.SlowMo, 500) // Ensure debug mode has some slowmo
        };
    }

    public static class BddSettings
    {
        public static bool TakeScreenshotOnFailure => ConfigurationManager.Configuration.Screenshots.CaptureOnFailure;
        public static bool TakeScreenshotOnStepFailure => ConfigurationManager.Configuration.Screenshots.CaptureOnFailure;
        public static int StepTimeout => ConfigurationManager.Configuration.Timeouts.DefaultTimeout;
        public static bool RecordVideo => ConfigurationManager.Configuration.Videos.RecordVideo;
        public static string VideoPath => ConfigurationManager.Configuration.Videos.VideoPath;
        public static string ScreenshotPath => ConfigurationManager.Configuration.Screenshots.ScreenshotPath;
    }
}
