namespace PlaywrightTests.Configuration;

public class TestConfigurationModel
{
    public string Environment { get; set; } = string.Empty;
    public UrlsConfig Urls { get; set; } = new();
    public TimeoutsConfig Timeouts { get; set; } = new();
    public TestDataConfig TestData { get; set; } = new();
    public BrowserConfig Browser { get; set; } = new();
    public ScreenshotsConfig Screenshots { get; set; } = new();
    public VideosConfig Videos { get; set; } = new();
    public LoggingConfig Logging { get; set; } = new();
}

public class UrlsConfig
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public string AdminUrl { get; set; } = string.Empty;
}

public class TimeoutsConfig
{
    public int DefaultTimeout { get; set; }
    public int NavigationTimeout { get; set; }
    public int ActionTimeout { get; set; }
    public int ExpectTimeout { get; set; }
}

public class TestDataConfig
{
    public UsersConfig Users { get; set; } = new();
}

public class UsersConfig
{
    public string DefaultUser { get; set; } = string.Empty;
    public string DefaultPassword { get; set; } = string.Empty;
    public string AdminUser { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
}

public class BrowserConfig
{
    public bool Headless { get; set; }
    public int SlowMo { get; set; }
    public ViewportConfig Viewport { get; set; } = new();
}

public class ViewportConfig
{
    public int Width { get; set; }
    public int Height { get; set; }
}

public class ScreenshotsConfig
{
    public string ScreenshotPath { get; set; } = string.Empty;
    public bool CaptureOnFailure { get; set; }
    public bool CaptureOnSuccess { get; set; }
}

public class VideosConfig
{
    public bool RecordVideo { get; set; }
    public string VideoPath { get; set; } = string.Empty;
    public bool RecordOnFailure { get; set; }
    public bool RecordOnSuccess { get; set; }
    public int Fps { get; set; } = 30; // Default 30 FPS (for display/reference)
    public string Quality { get; set; } = "medium"; // low, medium, high
    public int? VideoBitrate { get; set; } // Optional bitrate in kbps
}

public class LoggingConfig
{
    public string Level { get; set; } = string.Empty;
    public bool EnableConsoleOutput { get; set; }
    public bool EnableFileOutput { get; set; }
}
