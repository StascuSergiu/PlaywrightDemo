using Microsoft.Playwright;

namespace PlaywrightTests.Configuration;

public static class BrowserConfiguration
{
    public static BrowserNewContextOptions GetDefaultContextOptions()
    {
        return new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            IgnoreHTTPSErrors = true,
            AcceptDownloads = true,
            Locale = "en-US",
            TimezoneId = "Romania", // Adjusted for Romania timezone
        };
    }

    public static BrowserTypeLaunchOptions GetLaunchOptions(bool headless = false)
    {
        return new BrowserTypeLaunchOptions
        {
            Headless = headless,
            SlowMo = 0,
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
        return new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = 500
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
        public const bool TakeScreenshotOnFailure = true;
        public const bool TakeScreenshotOnStepFailure = true;
        public const int StepTimeout = 30000; // 30 seconds
        public const bool RecordVideo = false;
        public const string VideoPath = "test-results/videos";
        public const string ScreenshotPath = "test-results/screenshots";
    }
}
