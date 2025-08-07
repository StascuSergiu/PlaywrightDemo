using Microsoft.Playwright;
using TechTalk.SpecFlow;

namespace PlaywrightTests.Configuration;

[Binding]
public class BddTestBase
{
    protected static IBrowser? Browser;
    protected static IBrowserContext? Context;
    protected static IPage? Page;
    protected static IPlaywright? Playwright;

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(BrowserConfiguration.GetLaunchOptions());
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        Context = await Browser!.NewContextAsync(BrowserConfiguration.GetDefaultContextOptions());
        Page = await Context.NewPageAsync();
        
        // Set timeouts
        Page.SetDefaultTimeout(BrowserConfiguration.BddSettings.StepTimeout);
        Page.SetDefaultNavigationTimeout(TestConfiguration.Timeouts.NavigationTimeout);
    }

    [AfterScenario]
    public async Task AfterScenario(ScenarioContext scenarioContext)
    {
        if (BrowserConfiguration.BddSettings.TakeScreenshotOnFailure && scenarioContext.TestError != null)
        {
            await TakeScreenshot($"failed_{scenarioContext.ScenarioInfo.Title}");
        }

        await Context?.CloseAsync()!;
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        await Browser?.CloseAsync()!;
        Playwright?.Dispose();
    }

    protected async Task TakeScreenshot(string name)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var screenshotPath = Path.Combine(BrowserConfiguration.BddSettings.ScreenshotPath, $"{name}_{timestamp}.png");

        Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);
        await Page!.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
        
    }

    protected async Task NavigateToBaseUrl()
    {
        await Page!.GotoAsync(TestConfiguration.Urls.BaseUrl);
    }
}
