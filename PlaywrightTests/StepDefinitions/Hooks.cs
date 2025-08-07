using PlaywrightTests.Configuration;
using TechTalk.SpecFlow;

namespace PlaywrightTests.StepDefinitions;

[Binding]
public class Hooks : BddTestBase
{
    private static bool _testRunInitialized = false;

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        if (!_testRunInitialized)
        {
            // Initialize browser manager (singleton)
            await BrowserManager.Instance.GetBrowserAsync();
            _testRunInitialized = true;
            Console.WriteLine("Global test run initialization completed");
        }
    }

    [BeforeScenario]
    public async Task BeforeScenario(ScenarioContext scenarioContext)
    {
        await InitializeScenario(scenarioContext);
    }

    [AfterScenario]
    public async Task AfterScenario(ScenarioContext scenarioContext)
    {
        // Save video if recording is enabled
        var config = ConfigurationManager.Configuration;
        if (config.Videos.RecordVideo && 
            ((scenarioContext.TestError != null && config.Videos.RecordOnFailure) ||
             (scenarioContext.TestError == null && config.Videos.RecordOnSuccess)))
        {
            await SaveVideoAsync($"scenario_{scenarioContext.ScenarioInfo.Title.Replace(" ", "_")}", scenarioContext);
        }

        await CleanupScenario(scenarioContext);
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        try
        {
            await BrowserManager.Instance.CleanupAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during test run cleanup: {ex.Message}");
        }
    }

    [BeforeStep]
    public void BeforeStep(ScenarioContext scenarioContext)
    {
        var stepInfo = scenarioContext.StepContext.StepInfo;
        Console.WriteLine($"Executing step: {stepInfo.StepDefinitionType} {stepInfo.Text}");
    }

    [AfterStep]
    public async Task AfterStep(ScenarioContext scenarioContext)
    {
        if (scenarioContext.TestError != null && BrowserConfiguration.BddSettings.TakeScreenshotOnStepFailure)
        {
            var stepInfo = scenarioContext.StepContext.StepInfo;
            await TakeScreenshot($"step_failure_{stepInfo.Text.Replace(" ", "_")}");
        }
    }
}
