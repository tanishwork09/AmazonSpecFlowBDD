using System;
using AmazonSpecFlowBDD.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace AmazonSpecFlowBDD.Hooks;

[Binding]
public sealed class TestHooks
{
    private readonly ScenarioContext _scenarioContext;

    public TestHooks(
        ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    // =========================================================
    // RUNS BEFORE EVERY SCENARIO
    // =========================================================

    [BeforeScenario(Order = 0)]
    public void LogScenarioStart()
    {
        TestContext.Progress.WriteLine(
            $"Started scenario: " +
            $"{_scenarioContext.ScenarioInfo.Title}");
    }

    // =========================================================
    // START BROWSER ONLY FOR UI SCENARIOS
    // =========================================================

    [BeforeScenario("UI", Order = 10)]
    public void StartBrowserForUiScenario()
    {
        DriverContext.Current =
            DriverFactory.CreateDriver();

        TestContext.Progress.WriteLine(
            "Browser started for UI scenario.");
    }

    // =========================================================
    // SCREENSHOT AND BROWSER CLEANUP
    // RUNS ONLY FOR UI SCENARIOS
    // =========================================================

    [AfterScenario("UI", Order = 100)]
    public void CloseBrowserForUiScenario()
    {
        if (!DriverContext.HasDriver)
        {
            return;
        }

        var driver =
            DriverContext.Current;

        try
        {
            if (_scenarioContext.TestError is not null)
            {
                string screenshotPath =
                    ScreenshotHelper.Capture(
                        driver,
                        _scenarioContext
                            .ScenarioInfo
                            .Title);

                TestContext.Progress.WriteLine(
                    $"Failure screenshot: " +
                    $"{screenshotPath}");
            }
        }
        catch (Exception exception)
        {
            TestContext.Progress.WriteLine(
                $"Screenshot could not be captured: " +
                $"{exception.Message}");
        }
        finally
        {
            try
            {
                driver.Quit();
            }
            catch (Exception exception)
            {
                TestContext.Progress.WriteLine(
                    $"Browser could not close normally: " +
                    $"{exception.Message}");
            }

            driver.Dispose();

            DriverContext.Clear();

            TestContext.Progress.WriteLine(
                "Browser closed.");
        }
    }

    // =========================================================
    // RUNS AFTER EVERY SCENARIO
    // =========================================================

    [AfterScenario(Order = 200)]
    public void LogScenarioResult()
    {
        if (_scenarioContext.TestError is null)
        {
            TestContext.Progress.WriteLine(
                $"Scenario passed: " +
                $"{_scenarioContext.ScenarioInfo.Title}");
        }
        else
        {
            TestContext.Progress.WriteLine(
                $"Scenario failed: " +
                $"{_scenarioContext.ScenarioInfo.Title}");

            TestContext.Progress.WriteLine(
                $"Failure reason: " +
                $"{_scenarioContext.TestError.Message}");
        }
    }
}