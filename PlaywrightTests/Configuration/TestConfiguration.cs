namespace PlaywrightTests.Configuration;

public static class TestConfiguration
{
    public static class Urls
    {
        public static string BaseUrl => ConfigurationManager.Configuration.Urls.BaseUrl;
    }

    public static class Timeouts
    {
        public static int DefaultTimeout => ConfigurationManager.Configuration.Timeouts.DefaultTimeout;
        public static int NavigationTimeout => ConfigurationManager.Configuration.Timeouts.NavigationTimeout;
        public static int ActionTimeout => ConfigurationManager.Configuration.Timeouts.ActionTimeout;
        public static int ExpectTimeout => ConfigurationManager.Configuration.Timeouts.ExpectTimeout;
    }

    public static class TestData
    {
        public static class Users
        {
            public static string DefaultUser => ConfigurationManager.Configuration.TestData.Users.DefaultUser;
            public static string DefaultPassword => ConfigurationManager.Configuration.TestData.Users.DefaultPassword;
            public static string AdminUser => ConfigurationManager.Configuration.TestData.Users.AdminUser;
            public static string AdminPassword => ConfigurationManager.Configuration.TestData.Users.AdminPassword;
        }
    }

    public static class Screenshots
    {
        public static string ScreenshotPath => ConfigurationManager.Configuration.Screenshots.ScreenshotPath;
        public static bool CaptureOnFailure => ConfigurationManager.Configuration.Screenshots.CaptureOnFailure;
        public static bool CaptureOnSuccess => ConfigurationManager.Configuration.Screenshots.CaptureOnSuccess;
    }

    public static class Videos
    {
        public static bool RecordVideo => ConfigurationManager.Configuration.Videos.RecordVideo;
        public static string VideoPath => ConfigurationManager.Configuration.Videos.VideoPath;
        public static bool RecordOnFailure => ConfigurationManager.Configuration.Videos.RecordOnFailure;
        public static bool RecordOnSuccess => ConfigurationManager.Configuration.Videos.RecordOnSuccess;
        public static int Fps => ConfigurationManager.Configuration.Videos.Fps;
        public static string Quality => ConfigurationManager.Configuration.Videos.Quality;
        public static int? VideoBitrate => ConfigurationManager.Configuration.Videos.VideoBitrate;
    }

    public static class Browser
    {
        public static bool Headless => ConfigurationManager.Configuration.Browser.Headless;
        public static int SlowMo => ConfigurationManager.Configuration.Browser.SlowMo;
        public static (int Width, int Height) Viewport => 
            (ConfigurationManager.Configuration.Browser.Viewport.Width, 
             ConfigurationManager.Configuration.Browser.Viewport.Height);
    }

    public static class Logging
    {
        public static string Level => ConfigurationManager.Configuration.Logging.Level;
        public static bool EnableConsoleOutput => ConfigurationManager.Configuration.Logging.EnableConsoleOutput;
        public static bool EnableFileOutput => ConfigurationManager.Configuration.Logging.EnableFileOutput;
    }
}
