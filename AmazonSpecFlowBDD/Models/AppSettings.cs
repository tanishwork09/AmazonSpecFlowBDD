using AmazonSpecFlowBDD.Api.Configuration;

namespace AmazonSpecFlowBDD.Models;

public sealed class AppSettings
{
    // Amazon website URL used by Selenium.
    public string BaseUrl { get; set; } =
        "https://www.amazon.in/";

    // Browser used for UI testing.
    public string Browser { get; set; } = "Edge";

    // Selenium element wait time.
    public int TimeoutSeconds { get; set; } = 20;

    // Maximum browser page-load time.
    public int PageLoadTimeoutSeconds { get; set; } = 60;

    // true  = browser runs invisibly
    // false = browser is visible
    public bool Headless { get; set; } = false;

    // Excel test-data file location.
    public string ExcelPath { get; set; } =
        "TestData/AmazonTestData.xlsx";

    // Failed-test screenshot folder.
    public string ScreenshotFolder { get; set; } =
        "Screenshots";

    // JSONPlaceholder RestSharp settings.
    public ApiSettings Api { get; set; } = new();

    // Amazon public HTTP RestSharp settings.
    public ApiSettings AmazonHttp { get; set; } = new();
}