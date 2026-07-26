using NUnit.Framework;
using OpenQA.Selenium;
using AmazonSpecFlowBDD.Utilities;

namespace AmazonSpecFlowBDD.Pages;

public sealed class HomePage : BasePage
{
    private readonly By _searchBox = By.Id("twotabsearchtextbox");
    private readonly By _suggestions = By.CssSelector(
        "div.autocomplete-results-container div.s-suggestion-container, " +
        "div#nav-flyout-searchAjax div.s-suggestion-container, " +
        "div.s-suggestion-container");
    private readonly By _resultCards = By.CssSelector(
        "div[data-component-type='s-search-result'][data-asin]:not([data-asin=''])");

    public HomePage(IWebDriver driver) : base(driver) { }

    public void Open()
    {
        Driver.Navigate().GoToUrl(ConfigReader.Settings.BaseUrl);
        WaitForDocumentReady();

        if (IsCaptchaDisplayed())
        {
            throw new InvalidOperationException(
                "Amazon displayed a robot/CAPTCHA verification page. " +
                "Complete it manually in a permitted test environment, then rerun.");
        }
    }

    public void SearchAndSelectMatchingSuggestion(string keyword, int suggestionNumber)
    {
        Assert.That(suggestionNumber, Is.GreaterThan(0),
            "Suggestion number must be one-based and greater than zero.");

        Type(_searchBox, keyword);

        IReadOnlyList<IWebElement> matchingSuggestions;
        try
        {
            matchingSuggestions = Wait.Until(_ => GetMatchingSuggestions(keyword, suggestionNumber))!;
        }
        catch (WebDriverTimeoutException exception)
        {
            int visibleCount = GetVisibleSuggestions().Count;
            TestContext.Progress.WriteLine($"Suggestion wait error: {exception.Message}");
            throw new AssertionException(
                $"Amazon did not display {suggestionNumber} matching search suggestions for '{keyword}'. " +
                $"Visible suggestion count: {visibleCount}.");
        }

        IWebElement target = matchingSuggestions[suggestionNumber - 1];
        string selectedText = target.Text.Trim();
        ScrollIntoView(target);

        try
        {
            target.Click();
        }
        catch (WebDriverException)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", target);
        }

        Wait.Until(driver =>
            driver.FindElements(_resultCards).Any(element => element.Displayed) ||
            driver.Url.Contains("/s?", StringComparison.OrdinalIgnoreCase));

        TestContext.Progress.WriteLine(
            $"Selected search suggestion #{suggestionNumber}: {selectedText}");
    }

    public bool IsCaptchaDisplayed() =>
        IsDisplayed(By.Id("captchacharacters"), 1) ||
        Driver.PageSource.Contains("verify that you're not a robot", StringComparison.OrdinalIgnoreCase);

    private IReadOnlyList<IWebElement>? GetMatchingSuggestions(string keyword, int requiredCount)
    {
        IReadOnlyList<IWebElement> matches = GetVisibleSuggestions()
            .Where(element =>
                element.Text.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matches.Count >= requiredCount ? matches : null;
    }

    private IReadOnlyList<IWebElement> GetVisibleSuggestions()
    {
        var suggestions = new List<IWebElement>();

        foreach (IWebElement element in Driver.FindElements(_suggestions))
        {
            try
            {
                if (element.Displayed && !string.IsNullOrWhiteSpace(element.Text))
                {
                    suggestions.Add(element);
                }
            }
            catch (StaleElementReferenceException)
            {
                // Amazon can redraw the suggestion list while the user types.
            }
        }

        return suggestions;
    }
}
