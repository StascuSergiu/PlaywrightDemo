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
            TimezoneId = "Romania", // Adjusted for Romania timezone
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

    public static class Browsers
    {
        public const string Chromium = "chromium";
        public const string Firefox = "firefox";
        public const string Webkit = "webkit";
    }

    public static class Environments
    {
        public const string Development = "dev";
        public const string Staging = "staging";
        public const string Production = "prod";
    }

    public static class BddSettings
    {
        public static bool TakeScreenshotOnFailure => ConfigurationManager.Configuration.Screenshots.CaptureOnFailure;
        public static bool TakeScreenshotOnStepFailure => ConfigurationManager.Configuration.Screenshots.CaptureOnFailure;
        public static int StepTimeout => ConfigurationManager.Configuration.Timeouts.DefaultTimeout;
        public const bool RecordVideo = false;
        public const string VideoPath = "test-results/videos";
        public static string ScreenshotPath => ConfigurationManager.Configuration.Screenshots.ScreenshotPath;
    }
}
