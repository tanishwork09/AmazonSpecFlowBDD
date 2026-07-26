using OpenQA.Selenium;

namespace AmazonSpecFlowBDD.Utilities;

public static class DriverContext
{
    [ThreadStatic]
    private static IWebDriver? _current;

    public static IWebDriver Current
    {
        get => _current ?? throw new InvalidOperationException(
            "WebDriver has not been created. The BeforeScenario hook may not have run.");
        set => _current = value;
    }

    public static bool HasDriver => _current is not null;

    public static void Clear() => _current = null;
}
