using System;
using AmazonSpecFlowBDD.Models;
using AmazonSpecFlowBDD.Pages;
using AmazonSpecFlowBDD.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class LoginSteps
{
    private LoginData? _loginData;
    private LoginPage? _loginPage;
    private bool _loginAttemptFinished;
    private bool _loginSucceeded;
    private string _actualMessage = string.Empty;

    [When(@"user logs in using Excel login test case ""(.*)""")]
    public void WhenUserLogsInUsingExcelLoginTestCase(
        string testCaseId)
    {
        _loginData =
            ExcelReader.ReadLoginData(testCaseId);

        Assert.That(
            _loginData,
            Is.Not.Null,
            $"Login test case '{testCaseId}' was not found in Excel.");

        _loginPage =
            new LoginPage(DriverContext.Current);

        _loginPage.OpenSignIn();

        bool expectsInvalid =
            string.Equals(
                _loginData!.ExpectedResult,
                "INVALID",
                StringComparison.OrdinalIgnoreCase);

        try
        {
            _loginPage.SignIn(
                _loginData.Email,
                _loginData.Password);
        }
        catch (WebDriverTimeoutException)
        {
            /*
             * Amazon may reject an invalid email before displaying
             * the password field and may redirect to an intent or
             * account-claim page. For a negative test, that is an
             * acceptable rejection outcome.
             *
             * For a positive test, the timeout is still a real failure.
             */
            if (!expectsInvalid)
            {
                throw;
            }
        }

        if (_loginPage.HasCaptcha())
        {
            Assert.Fail(
                $"Test case '{_loginData.TestCaseId}' could not be " +
                "validated because Amazon displayed CAPTCHA or " +
                "robot verification.");
        }

        _loginSucceeded =
            _loginPage.IsSignedIn();

        _actualMessage =
            _loginPage.GetErrorMessage();

        _loginAttemptFinished = true;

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

        Assert.That(
            _loginPage,
            Is.Not.Null,
            "Login page was not initialized.");

        Assert.That(
            _loginAttemptFinished,
            Is.True,
            "Login attempt was not completed.");

        string expectedResult =
            _loginData!.ExpectedResult
                .Trim()
                .ToUpperInvariant();

        switch (expectedResult)
        {
            case "VALID":
                Assert.That(
                    _loginSucceeded,
                    Is.True,
                    $"Test case '{_loginData.TestCaseId}' expected " +
                    "a successful login, but Amazon did not sign in. " +
                    $"Displayed message: '{_actualMessage}'. " +
                    $"Current URL: {DriverContext.Current.Url}");

                TestContext.Progress.WriteLine(
                    $"Positive login test passed: " +
                    $"{_loginData.TestCaseId}");

                break;

            case "INVALID":
                Assert.That(
                    _loginSucceeded,
                    Is.False,
                    $"Test case '{_loginData.TestCaseId}' expected " +
                    "Amazon to reject the credentials, but login " +
                    "was successful.");

                TestContext.Progress.WriteLine(
                    $"Negative login test passed: Amazon rejected " +
                    $"the credentials for {_loginData.TestCaseId}. " +
                    $"Displayed message: '{_actualMessage}'");

                break;

            default:
                Assert.Fail(
                    $"Unsupported ExpectedResult " +
                    $"'{_loginData.ExpectedResult}' in Excel. " +
                    "Use VALID or INVALID.");

                break;
        }
    }
}