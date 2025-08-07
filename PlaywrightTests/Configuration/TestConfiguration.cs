namespace PlaywrightTests.Configuration;

public static class TestConfiguration
{
    public static class Urls
    {
        public const string BaseUrl = "https://playwright.dev";
        public const string ApiUrl = "https://api.playwright.dev";
        
        // Add more URLs as needed for different environments
        public static class Development
        {
            public const string BaseUrl = "https://dev.playwright.dev";
            public const string ApiUrl = "https://api-dev.playwright.dev";
        }
        
        public static class Staging
        {
            public const string BaseUrl = "https://staging.playwright.dev";
            public const string ApiUrl = "https://api-staging.playwright.dev";
        }
    }

    public static class Timeouts
    {
        public const int DefaultTimeout = 30000; // 30 seconds
        public const int NavigationTimeout = 60000; // 60 seconds
        public const int ActionTimeout = 10000; // 10 seconds
        public const int ExpectTimeout = 5000; // 5 seconds
    }

    public static class TestData
    {
        public static class Users
        {
            public const string DefaultUser = "test@example.com";
            public const string DefaultPassword = "TestPassword123!";
        }
    }

    public static class Screenshots
    {
        public const string ScreenshotPath = "screenshots";
        public const bool CaptureOnFailure = true;
        public const bool CaptureOnSuccess = false;
    }
}
