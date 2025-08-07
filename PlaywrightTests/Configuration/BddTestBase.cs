using Microsoft.Playwright;
using TechTalk.SpecFlow;

namespace PlaywrightTests.Configuration;

public class BddTestBase
{
    protected IBrowserContext? Context => TestContext.Context;
    protected IPage? Page => TestContext.Page;
    private static readonly object _scenarioLock = new();

    protected async Task InitializeScenario(ScenarioContext scenarioContext)
    {
        lock (_scenarioLock)
        {
            Console.WriteLine($"Initializing scenario: {scenarioContext.ScenarioInfo.Title}");
        }

        try
        {
            TestContext.Context = await BrowserManager.Instance.CreateContextAsync();
            TestContext.Page = await TestContext.Context.NewPageAsync();
            
            // Set timeouts
            TestContext.Page.SetDefaultTimeout(BrowserConfiguration.BddSettings.StepTimeout);
            TestContext.Page.SetDefaultNavigationTimeout(TestConfiguration.Timeouts.NavigationTimeout);
            
            Console.WriteLine($"Page created for scenario: {scenarioContext.ScenarioInfo.Title}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating scenario context: {ex.Message}");
            throw;
        }
    }

    protected async Task CleanupScenario(ScenarioContext scenarioContext)
    {
        var scenarioTitle = scenarioContext.ScenarioInfo.Title.Replace(" ", "_");
        
        try
        {
            var config = ConfigurationManager.Configuration;
            
            // Take screenshot based on configuration
            if ((scenarioContext.TestError != null && config.Screenshots.CaptureOnFailure) ||
                (scenarioContext.TestError == null && config.Screenshots.CaptureOnSuccess))
            {
                var screenshotName = scenarioContext.TestError != null ? $"failed_{scenarioTitle}" : $"success_{scenarioTitle}";
                await TakeScreenshot(screenshotName, scenarioContext);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error taking screenshot for scenario '{scenarioTitle}': {ex.Message}");
        }
        
        try
        {
            if (TestContext.Page != null)
            {
                await TestContext.Page.CloseAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error closing page for scenario '{scenarioTitle}': {ex.Message}");
        }

        try
        {
            if (TestContext.Context != null)
            {
                await TestContext.Context.CloseAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error closing context for scenario '{scenarioTitle}': {ex.Message}");
        }
        
        TestContext.Clear();
        Console.WriteLine($"Scenario cleanup completed: {scenarioTitle}");
    }

    protected async Task TakeScreenshot(string name, ScenarioContext? scenarioContext = null)
    {
        if (Page == null)
        {
            Console.WriteLine("Cannot take screenshot: Page is null");
            return;
        }

        try
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var screenshotPath = Path.Combine(BrowserConfiguration.BddSettings.ScreenshotPath, $"{name}_{timestamp}.png");

            Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
            
            // Add screenshot path to test context messages if available
            if (scenarioContext != null)
            {
                var fileUri = new Uri(Path.GetFullPath(screenshotPath)).ToString();
                scenarioContext.Add("Screenshot", fileUri);
                Console.WriteLine($"TestContext Messages - Screenshot: {fileUri}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error taking screenshot: {ex.Message}");
        }
    }
    
    protected async Task SaveVideoAsync(string name, ScenarioContext? scenarioContext = null)
    {
        if (Page?.Video == null)
        {
            Console.WriteLine("Cannot save video: Page or Video is null");
            return;
        }

        try
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var videoPath = Path.Combine(BrowserConfiguration.BddSettings.VideoPath, $"{name}_{timestamp}.webm");

            Directory.CreateDirectory(Path.GetDirectoryName(videoPath)!);
            
            // Save video with timeout
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await Page.Video.SaveAsAsync(videoPath).WaitAsync(cts.Token);
            
            // Add video path to test context messages if available
            if (scenarioContext != null)
            {
                var fileUri = new Uri(Path.GetFullPath(videoPath)).ToString();
                scenarioContext.Add("Video", fileUri);
                Console.WriteLine($"TestContext Messages - Video: {fileUri}");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Video save timed out");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving video: {ex.Message}");
        }
    }

    protected async Task NavigateToBaseUrl()
    {
        if (Page == null)
        {
            throw new InvalidOperationException("Page is not initialized. Make sure BeforeScenario executed properly.");
        }

        await Page.GotoAsync(TestConfiguration.Urls.BaseUrl);
    }
}