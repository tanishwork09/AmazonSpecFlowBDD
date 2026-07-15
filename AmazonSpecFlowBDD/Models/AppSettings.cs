namespace AmazonSpecFlowBDD.Models;

public sealed class AppSettings
{
    public string BaseUrl { get; set; } = "https://www.amazon.in/";
    public string Browser { get; set; } = "Edge";
    public int TimeoutSeconds { get; set; } = 20;
    public int PageLoadTimeoutSeconds { get; set; } = 60;
    public bool Headless { get; set; }
    public string ExcelPath { get; set; } = "TestData/AmazonTestData.xlsx";
    public string ScreenshotFolder { get; set; } = "Screenshots";
}
