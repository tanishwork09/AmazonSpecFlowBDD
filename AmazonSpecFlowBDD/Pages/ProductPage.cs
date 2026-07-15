using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AmazonSpecFlowBDD.Pages;

public sealed class ProductPage : BasePage
{
    // ---------------------------------------------------------
    // PRODUCT PAGE LOCATORS
    // ---------------------------------------------------------

    private readonly By _productTitle = By.CssSelector(
        "#productTitle, " +
        "h1#title, " +
        "#titleSection #productTitle");

    // Direct Add to Cart button shown in the main Buy Box.
    private readonly By _directAddToCartButton = By.CssSelector(
        "input#add-to-cart-button, " +
        "input#add-to-cart-button-ubb, " +
        "input[name='submit.add-to-cart'], " +
        "input[aria-labelledby='add-to-cart-button-announce'], " +
        "#submit\\.add-to-cart input[type='submit'], " +
        "span#submit\\.add-to-cart input, " +
        "button#add-to-cart-button");

    // Amazon sometimes removes the main Buy Box and displays
    // "See All Buying Options" instead.
    private readonly By _seeAllBuyingOptions = By.XPath(
        "//a[@id='buybox-see-all-buying-choices']" +
        " | " +
        "//*[@id='buybox-see-all-buying-choices-announce']" +
        " | " +
        "//a[contains(@href,'offer-listing')]" +
        " | " +
        "//a[contains(@href,'all-offers')]" +
        " | " +
        "//*[self::a or self::button or self::span]" +
        "[contains(translate(normalize-space(.)," +
        "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
        "'abcdefghijklmnopqrstuvwxyz')," +
        "'see all buying options')]");

    // Add to Cart buttons displayed inside the seller-offers
    // modal/page after opening See All Buying Options.
    private readonly By _offerAddToCartButtons = By.CssSelector(
        "#aod-offer-list input[name='submit.addToCart'], " +
        "#aod-offer input[name='submit.addToCart'], " +
        "#all-offers-display input[name='submit.addToCart'], " +
        "input[name='submit.addToCart'], " +
        "input[name='submit.add-to-cart'], " +
        "input[type='submit'][value*='Add to Cart'], " +
        "input[type='submit'][aria-labelledby*='add-to-cart']");

    private readonly By _quantityDropdown = By.CssSelector(
        "select#quantity, " +
        "select[name='quantity']");

    private readonly By _cartConfirmation = By.CssSelector(
        "#NATC_SMART_WAGON_CONF_MSG_SUCCESS, " +
        "#huc-v2-order-row-confirm-text, " +
        "#sw-atc-confirmation, " +
        "#attachDisplayAddBaseAlert, " +
        "#attach-added-to-cart-message, " +
        "#sw-atc-details-single-container, " +
        "#aod-offer-added-to-cart, " +
        ".a-alert-success");

    private readonly By _cartCount =
        By.Id("nav-cart-count");

    private readonly By _availability = By.CssSelector(
        "#availability span, " +
        "#outOfStock, " +
        "#availability");

    public ProductPage(IWebDriver driver) : base(driver)
    {
    }

    // ---------------------------------------------------------
    // VERIFY PRODUCT PAGE
    // ---------------------------------------------------------

    public bool IsProductPageDisplayed()
    {
        SwitchToLatestWindow();
        WaitForDocumentReady();

        bool productTitleDisplayed =
            IsDisplayed(_productTitle, 10);

        bool productUrl =
            Driver.Url.Contains(
                "/dp/",
                StringComparison.OrdinalIgnoreCase) ||
            Driver.Url.Contains(
                "/gp/product/",
                StringComparison.OrdinalIgnoreCase);

        return productTitleDisplayed || productUrl;
    }

    // ---------------------------------------------------------
    // CHECK WHETHER THE PRODUCT CAN BE ADDED
    // ---------------------------------------------------------

    public bool CanAddToCart()
    {
        SwitchToLatestWindow();
        WaitForDocumentReady();

        IWebElement? directButton =
            TryFindVisible(_directAddToCartButton, 5);

        if (directButton is not null &&
            directButton.Enabled)
        {
            return true;
        }

        IWebElement? buyingOptions =
            TryFindVisible(_seeAllBuyingOptions, 4);

        return buyingOptions is not null &&
               buyingOptions.Enabled;
    }

    // ---------------------------------------------------------
    // ADD PRODUCT TO CART
    // ---------------------------------------------------------

    public void AddToCart(int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be at least 1.");
        }

        SwitchToLatestWindow();
        WaitForDocumentReady();

        if (!IsProductPageDisplayed())
        {
            throw new InvalidOperationException(
                "Amazon product-details page was not displayed.");
        }

        SelectQuantityWhenAvailable(quantity);

        int cartCountBefore =
            GetCurrentCartCount();

        // First try the normal Add to Cart button.
        IWebElement? directAddButton =
            TryFindVisible(_directAddToCartButton, 6);

        if (directAddButton is not null &&
            directAddButton.Enabled)
        {
            ClickElement(directAddButton);

            WaitForCartUpdate(cartCountBefore);

            return;
        }

        // When the main Buy Box is unavailable, Amazon may show:
        // "See All Buying Options".
        IWebElement? buyingOptionsButton =
            TryFindVisible(_seeAllBuyingOptions, 6);

        if (buyingOptionsButton is not null &&
            buyingOptionsButton.Enabled)
        {
            AddFromBuyingOptions(
                buyingOptionsButton,
                cartCountBefore);

            return;
        }

        string availabilityMessage =
            GetAvailabilityMessage();

        throw new NoSuchElementException(
            "Neither a direct Add to Cart button nor " +
            "See All Buying Options was available for the " +
            "selected product. " +
            $"Availability message: '{availabilityMessage}'. " +
            $"Current URL: {Driver.Url}");
    }

    // ---------------------------------------------------------
    // ADD FROM "SEE ALL BUYING OPTIONS"
    // ---------------------------------------------------------

    private void AddFromBuyingOptions(
        IWebElement buyingOptionsButton,
        int cartCountBefore)
    {
        TestContext.Progress.WriteLine(
            "Direct Add to Cart button was not displayed. " +
            "Opening See All Buying Options.");

        string originalWindow =
            Driver.CurrentWindowHandle;

        ClickElement(buyingOptionsButton);

        // Amazon can display buying options in:
        // 1. A modal on the same page
        // 2. A new tab/window
        // 3. A separate offers page
        WaitForPossibleNewWindow(originalWindow);

        SwitchToLatestWindow();
        WaitForDocumentReady();

        IWebElement? offerAddButton =
            WaitForFirstVisibleEnabledElement(
                _offerAddToCartButtons,
                15);

        if (offerAddButton is null)
        {
            throw new NoSuchElementException(
                "See All Buying Options opened, but no seller offer " +
                "with an Add to Cart button was available. " +
                $"Current URL: {Driver.Url}");
        }

        TestContext.Progress.WriteLine(
            "Adding the selected product from the first " +
            "available seller offer.");

        ClickElement(offerAddButton);

        WaitForCartUpdate(cartCountBefore);
    }

    // ---------------------------------------------------------
    // QUANTITY
    // ---------------------------------------------------------

    private void SelectQuantityWhenAvailable(int quantity)
    {
        if (quantity == 1)
        {
            return;
        }

        IWebElement? dropdown =
            TryFindVisible(_quantityDropdown, 4);

        if (dropdown is null)
        {
            throw new NoSuchElementException(
                $"Quantity {quantity} was requested, but the " +
                "Amazon quantity dropdown was not displayed.");
        }

        SelectElement select =
            new SelectElement(dropdown);

        string quantityText =
            quantity.ToString(
                CultureInfo.InvariantCulture);

        bool optionAvailable =
            select.Options.Any(option =>
                option.Text.Trim().Equals(
                    quantityText,
                    StringComparison.OrdinalIgnoreCase) ||
                option.GetAttribute("value") == quantityText);

        if (!optionAvailable)
        {
            throw new InvalidOperationException(
                $"Quantity {quantity} is not available for " +
                "the selected product.");
        }

        try
        {
            select.SelectByValue(quantityText);
        }
        catch (NoSuchElementException)
        {
            select.SelectByText(quantityText);
        }
    }

    // ---------------------------------------------------------
    // WAIT FOR CART UPDATE
    // ---------------------------------------------------------

    private void WaitForCartUpdate(
        int cartCountBefore)
    {
        try
        {
            Wait.Until(_ =>
            {
                bool confirmationDisplayed =
                    IsVisibleImmediately(
                        _cartConfirmation);

                int cartCountAfter =
                    GetCurrentCartCount();

                bool cartCountIncreased =
                    cartCountAfter > cartCountBefore;

                bool cartPageOpened =
                    Driver.Url.Contains(
                        "/cart",
                        StringComparison.OrdinalIgnoreCase);

                bool addedTextDisplayed =
                    Driver.PageSource.Contains(
                        "Added to Cart",
                        StringComparison.OrdinalIgnoreCase) ||
                    Driver.PageSource.Contains(
                        "Added to cart",
                        StringComparison.OrdinalIgnoreCase);

                return confirmationDisplayed ||
                       cartCountIncreased ||
                       cartPageOpened ||
                       addedTextDisplayed;
            });

            TestContext.Progress.WriteLine(
                "Amazon confirmed that the product was added to cart.");
        }
        catch (WebDriverTimeoutException exception)
        {
            throw new WebDriverTimeoutException(
                "The Add to Cart action was performed, but Amazon " +
                "did not display a cart confirmation and the cart " +
                "count did not increase.",
                exception);
        }
    }

    // ---------------------------------------------------------
    // WAIT FOR FIRST VISIBLE AND ENABLED ELEMENT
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
                        // Continue checking remaining elements.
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

    // ---------------------------------------------------------
    // CLICK HELPER
    // ---------------------------------------------------------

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
    // CART COUNT
    // ---------------------------------------------------------

    private int GetCurrentCartCount()
    {
        IWebElement? cartCountElement =
            TryFindVisible(_cartCount, 2);

        if (cartCountElement is null)
        {
            return 0;
        }

        string text =
            cartCountElement.Text.Trim();

        return int.TryParse(
            text,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out int count)
                ? count
                : 0;
    }

    // ---------------------------------------------------------
    // AVAILABILITY MESSAGE
    // ---------------------------------------------------------

    private string GetAvailabilityMessage()
    {
        IWebElement? availability =
            TryFindVisible(_availability, 3);

        return availability?.Text.Trim() ??
               "No availability message displayed";
    }

    // ---------------------------------------------------------
    // IMMEDIATE VISIBILITY CHECK
    // ---------------------------------------------------------

    private bool IsVisibleImmediately(By locator)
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

    // ---------------------------------------------------------
    // WINDOW HANDLING
    // ---------------------------------------------------------

    private void WaitForPossibleNewWindow(
        string originalWindow)
    {
        try
        {
            WebDriverWait shortWait =
                new WebDriverWait(
                    Driver,
                    TimeSpan.FromSeconds(4));

            shortWait.Until(driver =>
                driver.WindowHandles.Count > 1 ||
                driver.CurrentWindowHandle != originalWindow ||
                Driver.FindElements(_offerAddToCartButtons).Count > 0);
        }
        catch (WebDriverTimeoutException)
        {
            // Buying options may still have opened as an AJAX modal.
        }
    }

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