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
        var scenarioTitle = scenarioContext.ScenarioInfo.Title;
        
        try
        {
            if (BrowserConfiguration.BddSettings.TakeScreenshotOnFailure && scenarioContext.TestError != null)
            {
                await TakeScreenshot($"failed_{scenarioTitle}");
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

    protected async Task TakeScreenshot(string name)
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
            
            Console.WriteLine($"Screenshot saved to: {Path.GetFullPath(screenshotPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error taking screenshot: {ex.Message}");
        }
    }
    
    protected async Task SaveVideoAsync(string name)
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
                            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30)); // 30 second timeout
                            await video.SaveAsAsync(originalVideoPath).WaitAsync(cts.Token);
                            
                            // Process video based on configuration
                            var config = ConfigurationManager.Configuration;
                            if (config.Videos.Fps < 30 || config.Videos.Quality == "low")
                            {
                                await ProcessVideoForSize(originalVideoPath, finalVideoPath, config.Videos.Fps, config.Videos.Quality);
                                
                                // Delete original if processing succeeded
                                if (File.Exists(finalVideoPath))
                                {
                                    File.Delete(originalVideoPath);
                                    Console.WriteLine($"Processed video saved to: {Path.GetFullPath(finalVideoPath)}");
                                }
                                else
                                {
                                    // If processing failed, rename original to final
                                    File.Move(originalVideoPath, finalVideoPath);
                                    Console.WriteLine($"Original video saved to: {Path.GetFullPath(finalVideoPath)}");
                                }
                            }
                            else
                            {
                                // Just rename original to final
                                File.Move(originalVideoPath, finalVideoPath);
                                Console.WriteLine($"Video saved to: {Path.GetFullPath(finalVideoPath)}");
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            Console.WriteLine($"Video save timed out for: {originalVideoPath}");
                        }
                        catch (Exception videoEx)
                        {
                            Console.WriteLine($"Error saving individual video to {originalVideoPath}: {videoEx.Message}");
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
                    await Task.WhenAll(videoTasks).WaitAsync(TimeSpan.FromSeconds(45));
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

    private async Task ProcessVideoForSize(string inputPath, string outputPath, int targetFps, string quality)
    {
        try
        {
            // Simple frame reduction approach - copy every nth frame to reduce FPS
            // This is a basic implementation. For production, you'd use FFmpeg or similar
            var skipFactor = Math.Max(1, 30 / targetFps); // How many frames to skip
            
            Console.WriteLine($"Processing video: reducing to {targetFps} FPS (skip factor: {skipFactor}) and {quality} quality");
            
            // For now, just copy the file (actual FPS reduction would need FFmpeg)
            // In a real implementation, you would:
            // 1. Use FFmpeg to reduce FPS: ffmpeg -i input.webm -r {targetFps} output.webm
            // 2. Apply quality settings: ffmpeg -i input.webm -crf 35 (higher = lower quality)
            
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