using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AmazonSpecFlowBDD.Pages;

public sealed class CartPage : BasePage
{
    // ---------------------------------------------------------
    // CART LOCATORS
    // ---------------------------------------------------------

    private readonly By _cartLink = By.CssSelector(
        "a#nav-cart, " +
        "a[href*='/gp/cart/view.html'], " +
        "a[href*='/cart']");

    private readonly By _cartPageMarker = By.CssSelector(
        "#sc-active-cart, " +
        "#sc-active-cart-container, " +
        "form#activeCartViewForm, " +
        "[data-name='Active Items'], " +
        "[data-csa-c-type='widget'][data-csa-c-content-id*='cart']");

    /*
     * Amazon uses different Proceed button attributes depending
     * on the cart layout and experiment enabled for the account.
     */
    private readonly By _proceedToCheckout = By.CssSelector(
        "input[name='proceedToRetailCheckout'], " +
        "button[name='proceedToRetailCheckout'], " +
        "input[data-feature-id='proceed-to-checkout-action'], " +
        "button[data-feature-id='proceed-to-checkout-action'], " +
        "input#sc-buy-box-ptc-button, " +
        "button#sc-buy-box-ptc-button, " +
        "#sc-buy-box-ptc-button input, " +
        "#sc-buy-box-ptc-button button, " +
        "input[aria-labelledby='sc-buy-box-ptc-button-announce'], " +
        "button[aria-labelledby='sc-buy-box-ptc-button-announce']");

    private readonly By _proceedToCheckoutByText = By.XPath(
        "//input[@type='submit' and (" +
        "contains(translate(@value," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')," +
        "'proceed to checkout') or " +
        "contains(translate(@value," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')," +
        "'proceed to buy'))]" +
        " | " +
        "//button[" +
        "contains(translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')," +
        "'proceed to checkout') or " +
        "contains(translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')," +
        "'proceed to buy')]" +
        " | " +
        "//*[@role='button' and (" +
        "contains(translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')," +
        "'proceed to checkout') or " +
        "contains(translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')," +
        "'proceed to buy'))]");

    private readonly By _signInField = By.CssSelector(
        "input#ap_email, " +
        "input#ap_email_login");

    public CartPage(IWebDriver driver) : base(driver)
    {
    }

    // ---------------------------------------------------------
    // OPEN CART
    // ---------------------------------------------------------

    public void OpenCart()
    {
        SwitchToLatestWindow();

        IWebElement? cartLink =
            TryFindVisible(_cartLink, 5);

        if (cartLink is not null)
        {
            ClickElement(cartLink);
        }
        else
        {
            /*
             * Fallback when Amazon hides the navigation cart link
             * behind a side-sheet or another temporary layout.
             */
            Driver.Navigate().GoToUrl(
                "https://www.amazon.in/gp/cart/view.html");
        }

        WaitForDocumentReady();
        WaitForCartPage();

        TestContext.Progress.WriteLine(
            "Amazon cart page displayed.");
    }

    // ---------------------------------------------------------
    // PROCEED TO CHECKOUT
    // ---------------------------------------------------------

    public void ProceedToCheckout()
    {
        SwitchToLatestWindow();

        if (!IsCartPageDisplayed())
        {
            Driver.Navigate().GoToUrl(
                "https://www.amazon.in/gp/cart/view.html");

            WaitForDocumentReady();
            WaitForCartPage();
        }

        if (IsCartEmpty())
        {
            throw new AssertionException(
                "Amazon cart is empty, so checkout cannot continue.");
        }

        IWebElement? proceedButton =
            FindProceedToCheckoutButton();

        if (proceedButton is null)
        {
            throw new NoSuchElementException(
                "The Amazon Proceed to Checkout/Proceed to Buy " +
                "button was not found or was not enabled. " +
                $"Current URL: {Driver.Url}. " +
                $"Page title: {Driver.Title}.");
        }

        string previousUrl =
            Driver.Url;

        ClickElement(proceedButton);

        WaitForCheckoutNavigation(previousUrl);

        TestContext.Progress.WriteLine(
            $"Checkout navigation started. Current URL: {Driver.Url}");
    }

    // ---------------------------------------------------------
    // FIND PROCEED BUTTON
    // ---------------------------------------------------------

    private IWebElement? FindProceedToCheckoutButton()
    {
        IWebElement? button =
            WaitForFirstVisibleEnabledElement(
                _proceedToCheckout,
                8);

        if (button is not null)
        {
            return button;
        }

        return WaitForFirstVisibleEnabledElement(
            _proceedToCheckoutByText,
            8);
    }

    // ---------------------------------------------------------
    // VERIFY CART PAGE
    // ---------------------------------------------------------

    private void WaitForCartPage()
    {
        try
        {
            Wait.Until(_ =>
                IsCartPageDisplayed() ||
                IsCartEmpty());
        }
        catch (WebDriverTimeoutException exception)
        {
            throw new WebDriverTimeoutException(
                "Amazon cart page did not load. " +
                $"Current URL: {Driver.Url}. " +
                $"Page title: {Driver.Title}.",
                exception);
        }
    }

    private bool IsCartPageDisplayed()
    {
        bool cartUrl =
            Driver.Url.Contains(
                "/cart",
                StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains(
                "gp/cart",
                StringComparison.OrdinalIgnoreCase);

        bool markerDisplayed =
            IsVisibleImmediately(_cartPageMarker);

        bool cartText =
            Driver.PageSource.Contains(
                "Shopping Cart",
                StringComparison.OrdinalIgnoreCase) ||
            Driver.PageSource.Contains(
                "Subtotal",
                StringComparison.OrdinalIgnoreCase);

        return cartUrl && (markerDisplayed || cartText);
    }

    private bool IsCartEmpty()
    {
        string source =
            Driver.PageSource;

        return source.Contains(
                   "Your Amazon Cart is empty",
                   StringComparison.OrdinalIgnoreCase) ||
               source.Contains(
                   "Your cart is empty",
                   StringComparison.OrdinalIgnoreCase) ||
               source.Contains(
                   "Your Shopping Cart is empty",
                   StringComparison.OrdinalIgnoreCase);
    }

    // ---------------------------------------------------------
    // WAIT FOR CHECKOUT NAVIGATION
    // ---------------------------------------------------------

    private void WaitForCheckoutNavigation(
        string previousUrl)
    {
        try
        {
            Wait.Until(driver =>
            {
                SwitchToLatestWindow();

                string currentUrl =
                    driver.Url;

                bool urlChanged =
                    !currentUrl.Equals(
                        previousUrl,
                        StringComparison.OrdinalIgnoreCase);

                bool checkoutUrl =
                    currentUrl.Contains(
                        "/checkout",
                        StringComparison.OrdinalIgnoreCase) ||
                    currentUrl.Contains(
                        "/buy/",
                        StringComparison.OrdinalIgnoreCase) ||
                    currentUrl.Contains(
                        "addressselect",
                        StringComparison.OrdinalIgnoreCase) ||
                    currentUrl.Contains(
                        "shipoptionselect",
                        StringComparison.OrdinalIgnoreCase) ||
                    currentUrl.Contains(
                        "payselect",
                        StringComparison.OrdinalIgnoreCase) ||
                    currentUrl.Contains(
                        "spc",
                        StringComparison.OrdinalIgnoreCase);

                string source =
                    driver.PageSource;

                bool checkoutText =
                    source.Contains(
                        "Select a delivery address",
                        StringComparison.OrdinalIgnoreCase) ||
                    source.Contains(
                        "Choose a delivery address",
                        StringComparison.OrdinalIgnoreCase) ||
                    source.Contains(
                        "Use this address",
                        StringComparison.OrdinalIgnoreCase) ||
                    source.Contains(
                        "Payment method",
                        StringComparison.OrdinalIgnoreCase) ||
                    source.Contains(
                        "Review your order",
                        StringComparison.OrdinalIgnoreCase);

                bool signInDisplayed =
                    IsVisibleImmediately(_signInField);

                return checkoutUrl ||
                       checkoutText ||
                       signInDisplayed ||
                       urlChanged;
            });
        }
        catch (WebDriverTimeoutException exception)
        {
            throw new WebDriverTimeoutException(
                "Proceed to Checkout was clicked, but Amazon did " +
                "not navigate to an address, delivery, sign-in, " +
                "review, or payment page. " +
                $"Current URL: {Driver.Url}. " +
                $"Page title: {Driver.Title}.",
                exception);
        }

        WaitForDocumentReady();

        if (IsVisibleImmediately(_signInField))
        {
            throw new AssertionException(
                "Amazon redirected to sign-in during checkout. " +
                "The valid login session was not retained.");
        }
    }

    // ---------------------------------------------------------
    // ELEMENT HELPERS
    // ---------------------------------------------------------

    private IWebElement? WaitForFirstVisibleEnabledElement(
        By locator,
        int seconds)
    {
        try
        {
            WebDriverWait localWait =
                new WebDriverWait(
                    Driver,
                    TimeSpan.FromSeconds(seconds));

            localWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));

            return localWait.Until(driver =>
            {
                IReadOnlyCollection<IWebElement> elements =
                    driver.FindElements(locator);

                foreach (IWebElement element in elements)
                {
                    try
                    {
                        if (element.Displayed &&
                            element.Enabled)
                        {
                            return element;
                        }
                    }
                    catch (StaleElementReferenceException)
                    {
                        // Continue with a fresh element.
                    }
                }

                return null;
            });
        }
        catch (WebDriverTimeoutException)
        {
            return null;
        }
    }

    private bool IsVisibleImmediately(
        By locator)
    {
        foreach (
            IWebElement element in
            Driver.FindElements(locator))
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
                // Ignore stale elements.
            }
        }

        return false;
    }

    private void ClickElement(
        IWebElement element)
    {
        ScrollIntoView(element);

        try
        {
            Wait.Until(_ =>
                element.Displayed &&
                element.Enabled);

            element.Click();
        }
        catch (WebDriverException)
        {
            ((IJavaScriptExecutor)Driver)
                .ExecuteScript(
                    "arguments[0].click();",
                    element);
        }
    }

    // ---------------------------------------------------------
    // WINDOW HANDLING
    // ---------------------------------------------------------

    private void SwitchToLatestWindow()
    {
        IReadOnlyCollection<string> windows =
            Driver.WindowHandles;

        if (windows.Count <= 1)
        {
            return;
        }

        string latestWindow =
            windows.Last();

        if (Driver.CurrentWindowHandle != latestWindow)
        {
            Driver.SwitchTo()
                .Window(latestWindow);
        }
    }
}