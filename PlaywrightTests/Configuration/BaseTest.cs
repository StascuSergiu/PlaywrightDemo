using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using PlaywrightTests.Configuration;

namespace PlaywrightTests.Configuration;

[TestClass]
public class BaseTest : PageTest
{
    protected new IBrowser? Browser;
    protected new IBrowserContext? Context;

    [TestInitialize]
    public void Setup()
    {
        Page.SetDefaultTimeout(TestConfiguration.Timeouts.DefaultTimeout);
        Page.SetDefaultNavigationTimeout(TestConfiguration.Timeouts.NavigationTimeout);
    }

    protected async Task<IBrowserContext> CreateCustomContext(BrowserNewContextOptions? options = null)
    {
        var contextOptions = options ?? BrowserConfiguration.GetDefaultContextOptions();
        return await Browser!.NewContextAsync(contextOptions);
    }

    protected async Task<IPage> CreateNewPage(BrowserNewContextOptions? contextOptions = null)
    {
        var context = await CreateCustomContext(contextOptions);
        return await context.NewPageAsync();
    }



    protected async Task TakeScreenshot(string name)
    {
        var screenshotPath = Path.Combine(TestConfiguration.Screenshots.ScreenshotPath, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);
        await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        if (TestConfiguration.Screenshots.CaptureOnFailure && TestContext.CurrentTestOutcome == UnitTestOutcome.Failed)
        {
            await TakeScreenshot($"failed_{TestContext.TestName}");
        }
    }
}
