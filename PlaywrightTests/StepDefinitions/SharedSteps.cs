using Microsoft.Playwright;
using PlaywrightTests.Configuration;
using TechTalk.SpecFlow;
using System.Text.RegularExpressions;

namespace PlaywrightTests.StepDefinitions;

[Binding]
public class SharedSteps : BddTestBase
{
    private readonly ScenarioContext _scenarioContext;

    public SharedSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }
    [Given(@"I wait for (.*) seconds")]
    [When(@"I wait for (.*) seconds")]
    [Then(@"I wait for (.*) seconds")]
    public async Task WhenIWaitForSeconds(int seconds)
    {
        await Page!.WaitForTimeoutAsync(seconds * 1000);
    }

    [When(@"I click on element with text ""(.*)""")]
    public async Task WhenIClickOnElementWithText(string text)
    {
        await Page!.GetByText(text).ClickAsync();
    }

    [When(@"I fill ""(.*)"" with ""(.*)""")]
    public async Task WhenIFillWith(string fieldName, string value)
    {
        var field = Page!.GetByLabel(fieldName).Or(Page.GetByPlaceholder(fieldName));
        await field.FillAsync(value);
    }

    [Then(@"I should see text ""(.*)""")]
    public async Task ThenIShouldSeeText(string expectedText)
    {
        await Expect(Page!.GetByText(expectedText)).ToBeVisibleAsync();
    }

    [Then(@"I should not see text ""(.*)""")]
    public async Task ThenIShouldNotSeeText(string text)
    {
        await Expect(Page!.GetByText(text)).Not.ToBeVisibleAsync();
    }

    [When(@"I press ""(.*)"" key")]
    public async Task WhenIPressKey(string key)
    {
        await Page!.PressAsync("body", key);
    }

    [Then(@"the current URL should be ""(.*)""")]
    public async Task ThenTheCurrentUrlShouldBe(string expectedUrl)
    {
        await Expect(Page!).ToHaveURLAsync(expectedUrl);
    }

    [Then(@"the current URL should contain ""(.*)""")]
    public async Task ThenTheCurrentUrlShouldContain(string urlPart)
    {
        await Expect(Page!).ToHaveURLAsync(new Regex($".*{Regex.Escape(urlPart)}.*"));
    }

    [When(@"I take a screenshot named ""(.*)""")]
    public async Task WhenITakeAScreenshotNamed(string name)
    {
        await TakeScreenshot(name, _scenarioContext);
    }

    private static ILocatorAssertions Expect(ILocator locator) => Assertions.Expect(locator);
    private static IPageAssertions Expect(IPage page) => Assertions.Expect(page);
}
