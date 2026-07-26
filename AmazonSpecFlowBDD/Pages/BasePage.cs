using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AmazonSpecFlowBDD.Utilities;

namespace AmazonSpecFlowBDD.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(
            new SystemClock(),
            driver,
            TimeSpan.FromSeconds(ConfigReader.Settings.TimeoutSeconds),
            TimeSpan.FromMilliseconds(300));

        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException));
    }

    protected IWebElement FindVisible(By locator, int? seconds = null)
    {
        WebDriverWait wait = seconds.HasValue
            ? new WebDriverWait(Driver, TimeSpan.FromSeconds(seconds.Value))
            : Wait;

        return wait.Until(driver =>
        {
            foreach (IWebElement element in driver.FindElements(locator))
            {
                try
                {
                    if (element.Displayed)
                    {
                        return element;
                    }
                }
                catch (StaleElementReferenceException)
                {
                    // The wait will retry with a fresh element.
                }
            }

            return null;
        })!;
    }

    protected IWebElement? TryFindVisible(By locator, int seconds = 3)
    {
        try
        {
            return FindVisible(locator, seconds);
        }
        catch (WebDriverTimeoutException)
        {
            return null;
        }
    }

    protected IReadOnlyCollection<IWebElement> FindAll(By locator)
    {
        Wait.Until(driver => driver.FindElements(locator).Count > 0);
        return Driver.FindElements(locator);
    }

    protected void Click(By locator)
    {
        IWebElement element = FindVisible(locator);
        ScrollIntoView(element);

        try
        {
            Wait.Until(_ => element.Enabled);
            element.Click();
        }
        catch (ElementClickInterceptedException)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", element);
        }
        catch (StaleElementReferenceException)
        {
            IWebElement freshElement = FindVisible(locator);
            ScrollIntoView(freshElement);
            freshElement.Click();
        }
    }

    protected void Type(By locator, string value, bool clearFirst = true)
    {
        IWebElement element = FindVisible(locator);
        ScrollIntoView(element);

        if (clearFirst)
        {
            element.Clear();
        }

        element.SendKeys(value);
    }

    protected string GetText(By locator) => FindVisible(locator).Text.Trim();

    protected bool IsDisplayed(By locator, int seconds = 3) =>
        TryFindVisible(locator, seconds) is not null;

    protected void ScrollIntoView(IWebElement element)
    {
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].scrollIntoView({block:'center', inline:'nearest'});",
            element);
    }

    protected void WaitForDocumentReady()
    {
        Wait.Until(driver =>
            ((IJavaScriptExecutor)driver)
            .ExecuteScript("return document.readyState")?.ToString() == "complete");
    }
}
