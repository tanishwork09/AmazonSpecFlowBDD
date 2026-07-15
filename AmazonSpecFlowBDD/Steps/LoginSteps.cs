using NUnit.Framework;
using TechTalk.SpecFlow;
using AmazonSpecFlowBDD.Models;
using AmazonSpecFlowBDD.Pages;
using AmazonSpecFlowBDD.Utilities;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class LoginSteps
{
    // Stores the login row loaded from Excel.
    private LoginData? _loginData;

    private LoginPage LoginPage =>
        new LoginPage(DriverContext.Current);

    [When(@"user logs in using Excel login test case ""(.*)""")]
    public void WhenUserLogsInUsingExcelLoginTestCase(
        string testCaseId)
    {
        // Read login data from Excel.
        _loginData =
            ExcelReader.ReadLoginData(testCaseId);

        Assert.That(
            _loginData,
            Is.Not.Null,
            $"Login test case '{testCaseId}' was not found in Excel.");

        // Open Amazon login page.
        LoginPage.OpenSignIn();

        // Enter email/mobile and password.
        LoginPage.SignIn(
            _loginData.Email,
            _loginData.Password);

        TestContext.Progress.WriteLine(
            $"Executed login test case: {_loginData.TestCaseId}");
    }

    [Then(@"login result should match the Excel expectation")]
    public void ThenLoginResultShouldMatchTheExcelExpectation()
    {
        Assert.That(
            _loginData,
            Is.Not.Null,
            "Login data was not loaded from Excel.");

        if (LoginPage.HasCaptcha())
        {
            Assert.Fail(
                $"Test case '{_loginData!.TestCaseId}' failed because " +
                "Amazon displayed CAPTCHA or robot verification.");
        }

        string actualError =
            LoginPage.GetErrorMessage();

        bool loginSuccessful =
            LoginPage.IsSignedIn();

        // Your requirement:
        // Any login failure must fail the test.
        Assert.That(
            loginSuccessful,
            Is.True,
            $"Test case '{_loginData!.TestCaseId}' failed because " +
            "Amazon login was not successful. " +
            $"Displayed message: '{actualError}'");

        TestContext.Progress.WriteLine(
            $"Amazon login successful for test case: " +
            $"{_loginData.TestCaseId}");
    }
}