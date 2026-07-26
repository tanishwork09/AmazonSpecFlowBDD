using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;

namespace AmazonSpecFlowBDD.Utilities;

public static class DriverFactory
{
    public static IWebDriver CreateDriver()
    {
        string browser = ConfigReader.Settings.Browser.Trim().ToLowerInvariant();
        IWebDriver driver = browser switch
        {
            "chrome" => CreateChromeDriver(),
            "edge" => CreateEdgeDriver(),
            _ => throw new NotSupportedException(
                $"Browser '{ConfigReader.Settings.Browser}' is not supported. Use Edge or Chrome.")
        };

        driver.Manage().Timeouts().PageLoad =
            TimeSpan.FromSeconds(ConfigReader.Settings.PageLoadTimeoutSeconds);
        driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(30);
        driver.Manage().Window.Maximize();

        return driver;
    }

    private static IWebDriver CreateEdgeDriver()
    {
        var options = new EdgeOptions
        {
            PageLoadStrategy = PageLoadStrategy.Normal
        };
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-popup-blocking");
        options.AddArgument("--start-maximized");

        if (ConfigReader.Settings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }

        // Selenium Manager automatically obtains the matching driver when needed.
        return new EdgeDriver(options);
    }

    private static IWebDriver CreateChromeDriver()
    {
        var options = new ChromeOptions
        {
            PageLoadStrategy = PageLoadStrategy.Normal
        };
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-popup-blocking");
        options.AddArgument("--start-maximized");

        if (ConfigReader.Settings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }

        return new ChromeDriver(options);
    }
}
