using PlaywrightTests.Configuration;
using TechTalk.SpecFlow;

namespace PlaywrightTests.StepDefinitions;

[Binding]
public class Hooks : BddTestBase
{
    [BeforeScenario("@smoke")]
    public void BeforeSmokeTest()
    {
        Console.WriteLine("Running smoke test - quick validation");
    }

    [BeforeScenario("@regression")]
    public void BeforeRegressionTest()
    {
        Console.WriteLine("Running regression test - comprehensive validation");
    }

    [AfterScenario("@datadriven")]
    public async Task AfterDataDrivenTest(ScenarioContext scenarioContext)
    {
        Console.WriteLine($"Data-driven test completed: {scenarioContext.ScenarioInfo.Title}");
        if (BrowserConfiguration.BddSettings.TakeScreenshotOnStepFailure)
        {
            await TakeScreenshot($"datadriven_{scenarioContext.ScenarioInfo.Title}");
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
