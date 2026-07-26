using OpenQA.Selenium;

namespace AmazonSpecFlowBDD.Utilities;

public static class ScreenshotHelper
{
    public static string Capture(IWebDriver driver, string scenarioTitle)
    {
        string safeTitle = string.Concat(
            scenarioTitle.Select(character =>
                Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));

        string folder = ConfigReader.GetOutputPath(ConfigReader.Settings.ScreenshotFolder);
        Directory.CreateDirectory(folder);

        string path = Path.Combine(
            folder,
            $"{safeTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        screenshot.SaveAsFile(path);
        return path;
    }
}
