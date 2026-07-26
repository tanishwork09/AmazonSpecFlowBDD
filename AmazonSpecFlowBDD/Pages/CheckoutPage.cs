using NUnit.Framework;
using OpenQA.Selenium;

namespace AmazonSpecFlowBDD.Pages;

public sealed class CheckoutPage : BasePage
{
    private readonly By _paymentHeading = By.XPath(
        "//*[self::h1 or self::h2 or self::span]" +
        "[contains(translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'payment method')]");

    private readonly By _useThisAddress = By.CssSelector(
        "input[name='shipToThisAddress'], button[name='shipToThisAddress'], " +
        "input[data-testid='Address_selectShipToThisAddress'], " +
        "button[data-testid='Address_selectShipToThisAddress']");

    private readonly By _deliveryContinue = By.CssSelector(
        "input[name='continue-bottom'], input[data-testid='ShippingOption_selectContinue'], " +
        "button[data-testid='ShippingOption_selectContinue']");

    public CheckoutPage(IWebDriver driver) : base(driver) { }

    public void UseExistingAddressAndAdvanceToPayment()
    {
        for (int attempt = 1; attempt <= 7; attempt++)
        {
            if (IsPaymentPageDisplayed())
            {
                return;
            }

            if (Driver.FindElements(By.CssSelector("input#ap_email, input#ap_email_login"))
                .Any(element => element.Displayed))
            {
                throw new AssertionException(
                    "Amazon redirected to sign-in during checkout. The valid-login session was not retained.");
            }

            IWebElement? useAddress = TryFindVisible(_useThisAddress, 2);
            if (useAddress is not null)
            {
                SafeClick(useAddress);
                WaitForDocumentReady();
                continue;
            }

            IWebElement? continueButton = TryFindVisible(_deliveryContinue, 2);
            if (continueButton is not null)
            {
                SafeClick(continueButton);
                WaitForDocumentReady();
                continue;
            }

            string source = Driver.PageSource;
            if (source.Contains("Add a new address", StringComparison.OrdinalIgnoreCase) ||
                source.Contains("Enter a new delivery address", StringComparison.OrdinalIgnoreCase))
            {
                throw new AssertionException(
                    "The Amazon account has no selectable saved delivery address. " +
                    "Add a permitted test address manually and rerun. " +
                    "The framework does not store personal address data in Excel.");
            }

            Thread.Sleep(1000);
        }

        throw new AssertionException(
            "The payment page was not reached. Amazon may have changed its checkout flow " +
            "or requested additional verification.");
    }

    public bool IsPaymentPageDisplayed()
    {
        if (IsDisplayed(_paymentHeading, 2))
        {
            return true;
        }

        string source = Driver.PageSource;
        bool hasPaymentText =
            source.Contains("Select a payment method", StringComparison.OrdinalIgnoreCase) ||
            source.Contains("Payment method", StringComparison.OrdinalIgnoreCase) ||
            source.Contains("Choose a payment method", StringComparison.OrdinalIgnoreCase);

        return Driver.Url.Contains("checkout", StringComparison.OrdinalIgnoreCase) && hasPaymentText;
    }

    private void SafeClick(IWebElement element)
    {
        ScrollIntoView(element);
        try
        {
            element.Click();
        }
        catch (WebDriverException)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", element);
        }
    }
}
