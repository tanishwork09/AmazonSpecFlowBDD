using OpenQA.Selenium;

namespace AmazonSpecFlowBDD.Pages;

public sealed class LoginPage : BasePage
{
    // Account and Lists link on Amazon home page.
    private readonly By _accountLink =
        By.Id("nav-link-accountList");

    // Your Amazon page currently uses ap_email_login.
    // Other selectors are retained as fallbacks.
    private readonly By _email = By.CssSelector(
        "input#ap_email_login, " +
        "input#ap_email, " +
        "input[name='email']");

    // Continue button after entering email/mobile number.
    private readonly By _continue = By.CssSelector(
        "input[type='submit'][aria-labelledby='continue-announce'], " +
        "input#continue");

    // Password field.
    private readonly By _password = By.CssSelector(
        "input#ap_password, " +
        "input[name='password'][type='password']");

    // Final sign-in button.
    private readonly By _signIn = By.CssSelector(
        "input#signInSubmit, " +
        "input[type='submit'][aria-labelledby='auth-signin-button-announce']");

    // Amazon error-message containers.
    private readonly By _error = By.CssSelector(
        "#auth-error-message-box .a-alert-content, " +
        "#auth-warning-message-box .a-alert-content, " +
        ".a-alert-error .a-alert-content, " +
        "div.a-alert-content");

    // OTP field when multi-factor authentication appears.
    private readonly By _otp = By.CssSelector(
        "input#auth-mfa-otpcode, " +
        "input[name='otpCode']");

    private readonly By _otpSubmit = By.CssSelector(
        "input#auth-signin-button, " +
        "input[type='submit']");

    // Greeting visible after successful login.
    private readonly By _accountGreeting =
        By.Id("nav-link-accountList-nav-line-1");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void OpenSignIn()
    {
        Click(_accountLink);
        WaitForDocumentReady();
    }

    public void SignIn(string email, string password)
    {
        // Step 1: Enter mobile number or email.
        Type(_email, email);

        // Step 2: Click Continue.
        Click(_continue);

        // Wait for either password, error, CAPTCHA, or OTP.
        WaitForStateAfterContinue();

        // Invalid email/mobile number may stop at this page.
        if (HasError())
        {
            return;
        }

        if (HasCaptcha())
        {
            return;
        }

        // Step 3: Enter password.
        Type(_password, password);

        // Step 4: Click Sign In.
        Click(_signIn);

        // Wait for login success, error, CAPTCHA, or OTP.
        WaitForStateAfterPassword();

        if (HasCaptcha())
        {
            return;
        }

        HandleOtpWhenConfigured();
    }

    public bool IsSignedIn()
    {
        try
        {
            return Wait.Until(_ =>
            {
                IWebElement? greeting =
                    TryFindVisible(_accountGreeting, 2);

                if (greeting is null)
                {
                    return false;
                }

                string greetingText = greeting.Text.Trim();

                return !string.IsNullOrWhiteSpace(greetingText) &&
                       !greetingText.Contains(
                           "sign in",
                           StringComparison.OrdinalIgnoreCase);
            });
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool HasError()
    {
        return IsDisplayed(_error, 3);
    }

    public string GetErrorMessage()
    {
        IWebElement? error = TryFindVisible(_error, 5);

        return error?.Text.Trim() ?? string.Empty;
    }

    public bool HasCaptcha()
    {
        return IsDisplayed(By.Id("captchacharacters"), 1) ||
               Driver.PageSource.Contains(
                   "Enter the characters you see below",
                   StringComparison.OrdinalIgnoreCase) ||
               Driver.PageSource.Contains(
                   "verify that you're not a robot",
                   StringComparison.OrdinalIgnoreCase);
    }

    private void WaitForStateAfterContinue()
    {
        try
        {
            Wait.Until(_ =>
                IsVisibleImmediately(_password) ||
                IsVisibleImmediately(_error) ||
                IsVisibleImmediately(_otp) ||
                HasCaptcha());
        }
        catch (WebDriverTimeoutException exception)
        {
            throw new WebDriverTimeoutException(
                "After clicking Continue, Amazon did not display the " +
                "password field, error message, CAPTCHA, or OTP field. " +
                $"Current URL: {Driver.Url}. " +
                $"Page title: {Driver.Title}.",
                exception);
        }
    }

    private void WaitForStateAfterPassword()
    {
        try
        {
            Wait.Until(_ =>
                IsVisibleImmediately(_error) ||
                IsVisibleImmediately(_otp) ||
                IsVisibleImmediately(_accountGreeting) ||
                HasCaptcha());
        }
        catch (WebDriverTimeoutException)
        {
            // The Then step will verify whether login succeeded or failed.
        }
    }

    private bool IsVisibleImmediately(By locator)
    {
        IReadOnlyCollection<IWebElement> elements =
            Driver.FindElements(locator);

        foreach (IWebElement element in elements)
        {
            try
            {
                if (element.Displayed)
                {
                    return true;
                }
            }
            catch (StaleElementReferenceException)
            {
                // Page is changing; explicit wait will try again.
            }
        }

        return false;
    }

    private void HandleOtpWhenConfigured()
    {
        IWebElement? otpInput = TryFindVisible(_otp, 3);

        if (otpInput is null)
        {
            return;
        }

        string? otp =
            Environment.GetEnvironmentVariable("AMAZON_OTP");

        if (string.IsNullOrWhiteSpace(otp))
        {
            throw new InvalidOperationException(
                "Amazon requested an OTP. Set the temporary AMAZON_OTP " +
                "environment variable and run the test again.");
        }

        otpInput.Clear();
        otpInput.SendKeys(otp);

        Click(_otpSubmit);
        WaitForDocumentReady();
    }
}