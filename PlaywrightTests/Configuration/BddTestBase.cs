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
            
            var fullPath = Path.GetFullPath(screenshotPath);
            
            // Add screenshot path to test context messages if available
            if (scenarioContext != null)
            {
                var fileUri = new Uri(fullPath).ToString();
                
                // Check if a screenshot entry already exists to avoid duplicates
                var existingScreenshot = scenarioContext.Keys.FirstOrDefault(k => k.StartsWith("Screenshot"));
                if (existingScreenshot != null)
                {
                    // Replace existing entry
                    scenarioContext.Remove(existingScreenshot);
                }
                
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
        if (Context == null)
        {
            Console.WriteLine("Cannot save video: Context is null");
            return;
        }

        try
        {
            // Save videos in a non-blocking way with timeout
            var videoTasks = new List<Task>();
            var videoPaths = new List<string>();
            
            foreach (var page in Context.Pages)
            {
                var video = page.Video;
                if (video != null)
                {
                    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    var originalVideoPath = Path.Combine(BrowserConfiguration.BddSettings.VideoPath, $"{name}_{timestamp}_original.webm");
                    var finalVideoPath = Path.Combine(BrowserConfiguration.BddSettings.VideoPath, $"{name}_{timestamp}.webm");

                    Directory.CreateDirectory(Path.GetDirectoryName(originalVideoPath)!);
                    
                    // Save video with timeout in a background task
                    var videoTask = Task.Run(async () =>
                    {
                        try
                        {
                            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5)); // 5 second timeout
                            await video.SaveAsAsync(originalVideoPath).WaitAsync(cts.Token);
                            
                            // Process video based on configuration
                            var config = ConfigurationManager.Configuration;
                            if (config.Videos.Quality == "low")
                            {
                                await ProcessVideoForSize(originalVideoPath, finalVideoPath, config.Videos.Quality);
                                
                                // Delete original if processing succeeded
                                if (File.Exists(finalVideoPath))
                                {
                                    File.Delete(originalVideoPath);
                                    var fullPath = Path.GetFullPath(finalVideoPath);
                                    videoPaths.Add(new Uri(fullPath).ToString());
                                }
                                else
                                {
                                    // If processing failed, rename original to final
                                    File.Move(originalVideoPath, finalVideoPath);
                                    var fullPath = Path.GetFullPath(finalVideoPath);
                                    videoPaths.Add(new Uri(fullPath).ToString());
                                }
                            }
                            else
                            {
                                // Just rename original to final
                                File.Move(originalVideoPath, finalVideoPath);
                                var fullPath = Path.GetFullPath(finalVideoPath);
                                videoPaths.Add(new Uri(fullPath).ToString());
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            var fullPath = Path.GetFullPath(originalVideoPath);
                            var fileUri = new Uri(fullPath).ToString();
                            Console.WriteLine($"Video save timed out for: {fileUri}");
                        }
                        catch (Exception videoEx)
                        {
                            var fullPath = Path.GetFullPath(originalVideoPath);
                            var fileUri = new Uri(fullPath).ToString();
                            Console.WriteLine($"Error saving individual video to {fileUri}: {videoEx.Message}");
                        }
                    });
                    
                    videoTasks.Add(videoTask);
                }
            }

            // Wait for all video saves to complete with overall timeout
            if (videoTasks.Any())
            {
                try
                {
                    await Task.WhenAll(videoTasks).WaitAsync(TimeSpan.FromSeconds(10));
                    
                    // Add video paths to test context messages if available
                    if (scenarioContext != null && videoPaths.Any())
                    {
                        for (int i = 0; i < videoPaths.Count; i++)
                        {
                            var key = videoPaths.Count == 1 ? "Video" : $"Video_{i + 1}";
                            scenarioContext.Add(key, videoPaths[i]);
                            Console.WriteLine($"TestContext Messages - {key}: {videoPaths[i]}");
                        }
                    }
                }
                catch (TimeoutException)
                {
                    Console.WriteLine("Overall video save operation timed out");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving video: {ex.Message}");
        }
    }

    private async Task ProcessVideoForSize(string inputPath, string outputPath, string quality)
    {
        try
        {
            Console.WriteLine($"Processing video for {quality} quality");
            
            await Task.Run(() =>
            {
                File.Copy(inputPath, outputPath, true);
                Console.WriteLine($"Video processing complete (placeholder implementation)");
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing video: {ex.Message}");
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