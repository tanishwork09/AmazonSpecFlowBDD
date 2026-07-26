using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;

namespace AmazonSpecFlowBDD.Pages;

public sealed class PaymentPage : BasePage
{
    /*
     * Do not use Amazon's dynamic id such as:
     * pp-TIyGwv-214
     *
     * The id changes on every checkout.
     *
     * These attributes are the stable part of the element:
     * name  = ppw-instrumentRowSelection
     * value = SelectableAddCreditCard
     */
    private readonly By _creditOrDebitCardRadio = By.CssSelector(
        "input[type='radio']" +
        "[name='ppw-instrumentRowSelection']" +
        "[value='SelectableAddCreditCard']");

    private readonly By _paymentHeading = By.XPath(
        "//*[self::h1 or self::h2 or self::h3 or self::span]" +
        "[contains(" +
        "translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
        "'abcdefghijklmnopqrstuvwxyz')," +
        "'payment method')]");

    private readonly By _usePaymentMethodButton = By.CssSelector(
        "input[name='ppw-widgetEvent:SetPaymentPlanSelectContinueEvent'], " +
        "input[name*='SetPaymentPlanSelectContinueEvent'], " +
        "button[name*='SetPaymentPlanSelectContinueEvent']");

    private readonly By _usePaymentMethodButtonByText = By.XPath(
        "//input[contains(" +
        "translate(@value," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
        "'abcdefghijklmnopqrstuvwxyz')," +
        "'use this payment method')]" +
        " | " +
        "//button[contains(" +
        "translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
        "'abcdefghijklmnopqrstuvwxyz')," +
        "'use this payment method')]" +
        " | " +
        "//*[@role='button' and contains(" +
        "translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
        "'abcdefghijklmnopqrstuvwxyz')," +
        "'use this payment method')]");

    public PaymentPage(IWebDriver driver)
        : base(driver)
    {
    }

    // =========================================================
    // VERIFY PAYMENT PAGE
    // =========================================================

    public bool IsPaymentPageDisplayed()
    {
        WaitForDocumentReady();

        bool paymentUrl =
            Driver.Url.Contains(
                "/checkout/",
                StringComparison.OrdinalIgnoreCase) &&
            Driver.Url.Contains(
                "/pay",
                StringComparison.OrdinalIgnoreCase);

        bool paymentControlExists =
            Driver.FindElements(
                    _creditOrDebitCardRadio)
                .Count > 0;

        bool paymentHeadingExists =
            Driver.FindElements(
                    _paymentHeading)
                .Any(element =>
                {
                    try
                    {
                        return element.Displayed;
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        return false;
                    }
                });

        bool paymentTextExists =
            Driver.PageSource.Contains(
                "Credit or debit card",
                StringComparison.OrdinalIgnoreCase) ||
            Driver.PageSource.Contains(
                "Use this payment method",
                StringComparison.OrdinalIgnoreCase);

        return paymentUrl &&
               (
                   paymentControlExists ||
                   paymentHeadingExists ||
                   paymentTextExists
               );
    }

    // =========================================================
    // SELECT PAYMENT METHOD
    // =========================================================

    public void SelectPaymentMethod(
        string paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(
                paymentMethod))
        {
            throw new ArgumentException(
                "Payment method cannot be empty.",
                nameof(paymentMethod));
        }

        string normalizedMethod =
            paymentMethod
                .Trim()
                .ToUpperInvariant();

        if (normalizedMethod != "CARD")
        {
            throw new ArgumentException(
                $"Payment method '{paymentMethod}' is not configured " +
                "for this scenario. Keep PaymentMethod=CARD in Excel.",
                nameof(paymentMethod));
        }

        WaitForDocumentReady();

        IWebElement cardRadio =
            Wait.Until(driver =>
            {
                foreach (
                    IWebElement element in
                    driver.FindElements(
                        _creditOrDebitCardRadio))
                {
                    try
                    {
                        if (element.Enabled)
                        {
                            return element;
                        }
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        // Continue looking.
                    }
                }

                return null;
            })!;

        ScrollIntoView(cardRadio);

        if (!cardRadio.Selected)
        {
            ClickRadioButton(cardRadio);
        }

        bool selected =
            Wait.Until(_ =>
            {
                try
                {
                    return cardRadio.Selected ||
                           string.Equals(
                               cardRadio.GetAttribute(
                                   "checked"),
                               "true",
                               StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(
                               cardRadio.GetAttribute(
                                   "aria-checked"),
                               "true",
                               StringComparison.OrdinalIgnoreCase);
                }
                catch (
                    StaleElementReferenceException)
                {
                    IWebElement refreshedRadio =
                        Driver.FindElement(
                            _creditOrDebitCardRadio);

                    return refreshedRadio.Selected;
                }
            });

        if (!selected)
        {
            throw new AssertionException(
                "Credit or debit card radio button was found " +
                "but was not selected.");
        }

        TestContext.Progress.WriteLine(
            "Selected payment method: Credit or debit card.");
    }

    // =========================================================
    // VERIFY PAYMENT METHOD
    // =========================================================

    public bool IsPaymentMethodSelected(
        string paymentMethod)
    {
        if (!string.Equals(
                paymentMethod?.Trim(),
                "CARD",
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        foreach (
            IWebElement radio in
            Driver.FindElements(
                _creditOrDebitCardRadio))
        {
            try
            {
                if (radio.Selected ||
                    string.Equals(
                        radio.GetAttribute("checked"),
                        "true",
                        StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(
                        radio.GetAttribute("aria-checked"),
                        "true",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            catch (
                StaleElementReferenceException)
            {
                // Continue checking.
            }
        }

        return false;
    }

    // =========================================================
    // VERIFY CONTINUE BUTTON
    // =========================================================

    public bool IsUsePaymentMethodButtonDisplayed()
    {
        bool cssButtonVisible =
            Driver.FindElements(
                    _usePaymentMethodButton)
                .Any(element =>
                {
                    try
                    {
                        return element.Displayed;
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        return false;
                    }
                });

        if (cssButtonVisible)
        {
            return true;
        }

        return Driver.FindElements(
                _usePaymentMethodButtonByText)
            .Any(element =>
            {
                try
                {
                    return element.Displayed;
                }
                catch (
                    StaleElementReferenceException)
                {
                    return false;
                }
            });
    }

    // =========================================================
    // SAFE CANCELLATION
    // =========================================================

    public void CancelCheckoutBeforeAuthorization()
    {
        /*
         * Do not click:
         * - Use this payment method
         * - Pay Now
         * - Place Order
         *
         * Return to cart before payment authorization.
         */
        Driver.Navigate().GoToUrl(
            "https://www.amazon.in/gp/cart/view.html");

        WaitForDocumentReady();

        TestContext.Progress.WriteLine(
            "Checkout cancelled before payment authorization.");
    }

    // =========================================================
    // VERIFY CART OR CHECKOUT
    // =========================================================

    public bool IsCartOrCheckoutDisplayed()
    {
        string currentUrl =
            Driver.Url.ToLowerInvariant();

        bool expectedUrl =
            currentUrl.Contains("/cart") ||
            currentUrl.Contains("/checkout") ||
            currentUrl.Contains("/pay");

        bool expectedText =
            Driver.PageSource.Contains(
                "Shopping Cart",
                StringComparison.OrdinalIgnoreCase) ||
            Driver.PageSource.Contains(
                "Secure checkout",
                StringComparison.OrdinalIgnoreCase) ||
            Driver.PageSource.Contains(
                "Payment method",
                StringComparison.OrdinalIgnoreCase);

        return expectedUrl || expectedText;
    }

    // =========================================================
    // VERIFY NO ORDER
    // =========================================================

    public bool NoOrderWasPlaced()
    {
        string currentUrl =
            Driver.Url.ToLowerInvariant();

        string source =
            Driver.PageSource;

        bool confirmationUrl =
            currentUrl.Contains(
                "order-confirmation") ||
            currentUrl.Contains(
                "orderconfirmation") ||
            currentUrl.Contains(
                "thankyou");

        bool confirmationText =
            source.Contains(
                "Your order has been placed",
                StringComparison.OrdinalIgnoreCase) ||
            source.Contains(
                "Thank you for your order",
                StringComparison.OrdinalIgnoreCase);

        return !confirmationUrl &&
               !confirmationText;
    }

    // =========================================================
    // CLICK RADIO BUTTON
    // =========================================================

    private void ClickRadioButton(
        IWebElement radioButton)
    {
        try
        {
            radioButton.Click();
            return;
        }
        catch (
            WebDriverException)
        {
            // Use JavaScript fallback.
        }

        bool clicked =
            Convert.ToBoolean(
                ((IJavaScriptExecutor)Driver)
                .ExecuteScript(
                    """
                    const radio = arguments[0];

                    if (!radio) {
                        return false;
                    }

                    radio.scrollIntoView({
                        block: "center"
                    });

                    if (radio.id) {
                        const label =
                            document.querySelector(
                                `label[for="${radio.id}"]`
                            );

                        if (label) {
                            label.click();
                            return true;
                        }
                    }

                    const parentLabel =
                        radio.closest("label");

                    if (parentLabel) {
                        parentLabel.click();
                        return true;
                    }

                    radio.click();

                    radio.dispatchEvent(
                        new Event("change", {
                            bubbles: true
                        })
                    );

                    return true;
                    """,
                    radioButton));

        if (!clicked)
        {
            throw new ElementClickInterceptedException(
                "Credit or debit card radio button " +
                "could not be clicked.");
        }
    }
}