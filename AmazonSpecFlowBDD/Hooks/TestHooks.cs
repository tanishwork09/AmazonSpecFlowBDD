using NUnit.Framework;
using TechTalk.SpecFlow;
using AmazonSpecFlowBDD.Utilities;

namespace AmazonSpecFlowBDD.Hooks;

[Binding]
public sealed class TestHooks
{
    private readonly ScenarioContext _scenarioContext;

    public TestHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario(Order = 0)]
    public void BeforeScenario()
    {
        DriverContext.Current = DriverFactory.CreateDriver();
        TestContext.Progress.WriteLine(
            $"Started scenario: {_scenarioContext.ScenarioInfo.Title}");
    }

    [AfterScenario(Order = 100)]
    public void AfterScenario()
    {
        if (!DriverContext.HasDriver)
        {
            return;
        }

        try
        {
            if (_scenarioContext.TestError is not null)
            {
                string path = ScreenshotHelper.Capture(
                    DriverContext.Current,
                    _scenarioContext.ScenarioInfo.Title);
                TestContext.Progress.WriteLine($"Failure screenshot: {path}");
            }
        }
        finally
        {
            DriverContext.Current.Quit();
            DriverContext.Current.Dispose();
            DriverContext.Clear();
        }
    }
}
