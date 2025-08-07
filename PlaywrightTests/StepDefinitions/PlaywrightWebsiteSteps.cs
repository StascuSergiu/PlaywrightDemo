using Microsoft.Playwright;
using PlaywrightTests.Configuration;
using TechTalk.SpecFlow;

namespace PlaywrightTests.StepDefinitions;

[Binding]
public class PlaywrightWebsiteSteps : BddTestBase
{
    [Given(@"I am on the Playwright homepage")]
    public async Task GivenIAmOnThePlaywrightHomepage()
    {
        await NavigateToBaseUrl();
    }

    [Then(@"the page title should contain ""(.*)""")]
    public async Task ThenThePageTitleShouldContain(string expectedTitle)
    {
        var title = await Page!.TitleAsync();
        Assert.IsTrue(title.Contains(expectedTitle), $"Expected title to contain '{expectedTitle}', but was '{title}'");
    }

    [When(@"I click on the ""(.*)"" link")]
    public async Task WhenIClickOnTheLink(string linkText)
    {
        await Page!.GetByRole(AriaRole.Link, new() { Name = linkText }).ClickAsync();
    }

    [Then(@"I should see the ""(.*)"" heading")]
    public async Task ThenIShouldSeeTheHeading(string headingText)
    {
        var heading = Page!.GetByRole(AriaRole.Heading, new() { Name = headingText });
        await Expect(heading).ToBeVisibleAsync();
    }

    [Then(@"the page URL should contain ""(.*)""")]
    public void ThenThePageUrlShouldContain(string urlPart)
    {
        var currentUrl = Page!.Url;
        Assert.IsTrue(currentUrl.Contains(urlPart), $"Expected URL to contain '{urlPart}', but was '{currentUrl}'");
    }

    [When(@"I search for ""(.*)""")]
    public async Task WhenISearchFor(string searchTerm)
    {
        // This is a placeholder - you'll need to implement based on actual search functionality
        var searchBox = Page!.GetByPlaceholder("Search");
        if (await searchBox.IsVisibleAsync())
        {
            await searchBox.FillAsync(searchTerm);
            await searchBox.PressAsync("Enter");
        }
        else
        {
            // Alternative search method if no search box is immediately visible
            await Page.PressAsync("body", "Control+K"); // Common shortcut for search
            await Page.FillAsync("input[type='search']", searchTerm);
            await Page.PressAsync("input[type='search']", "Enter");
        }
    }

    [Then(@"I should see search results")]
    public async Task ThenIShouldSeeSearchResults()
    {
        // Wait for search results to appear
        await Page!.WaitForSelectorAsync("[data-testid='search-results'], .search-results, #search-results", 
            new PageWaitForSelectorOptions { Timeout = 10000 });
    }

    [Then(@"the results should contain ""(.*)""")]
    public async Task ThenTheResultsShouldContain(string expectedResult)
    {
        var pageContent = await Page!.TextContentAsync("body");
        Assert.IsTrue(pageContent!.Contains(expectedResult), 
            $"Expected search results to contain '{expectedResult}'");
    }

    private static ILocatorAssertions Expect(ILocator locator) => Assertions.Expect(locator);
}
