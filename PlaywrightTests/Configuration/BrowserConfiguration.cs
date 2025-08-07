using Microsoft.Playwright;

namespace PlaywrightTests.Configuration;

public static class BrowserConfiguration
{
    public static BrowserNewContextOptions GetDefaultContextOptions()
    {
        var config = ConfigurationManager.Configuration;
        return new BrowserNewContextOptions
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
