using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using AmazonSpecFlowBDD.Models;
using NUnit.Framework;
using OpenQA.Selenium;

namespace AmazonSpecFlowBDD.Pages;

public sealed class SearchResultsPage : BasePage
{
    private readonly By _resultCards = By.CssSelector(
        "div[data-component-type='s-search-result']" +
        "[data-asin]:not([data-asin=''])");

    private readonly By _minimumPriceInput = By.CssSelector(
        "#priceRefinements input#low-price, " +
        "#priceRefinements input[name='low-price'], " +
        "input#low-price, " +
        "input[name='low-price']");

    public SearchResultsPage(IWebDriver driver)
        : base(driver)
    {
    }

    // =========================================================
    // CUSTOMER RATING FILTER
    // =========================================================

    public void ApplyCustomerRatingFilter(
        int minimumStars)
    {
        Assert.That(
            minimumStars,
            Is.InRange(1, 5),
            "Minimum rating must be between 1 and 5.");

        TestContext.Progress.WriteLine(
            $"Trying to apply {minimumStars} " +
            "Stars & Above filter.");

        IWebElement? ratingLink =
            FindRatingFilter(minimumStars);

        if (ratingLink is null)
        {
            throw new AssertionException(
                $"{minimumStars} Stars & Above filter " +
                "was not found. " +
                $"Current URL: {Driver.Url}. " +
                $"Page title: {Driver.Title}.");
        }

        string previousUrl =
            Driver.Url;

        IWebElement? previousFirstCard =
            GetFirstVisibleResultCard();

        ClickElement(ratingLink);

        WaitForResultsRefresh(
            previousUrl,
            previousFirstCard);

        TestContext.Progress.WriteLine(
            $"Applied customer-rating filter: " +
            $"{minimumStars} Stars & Above.");
    }

    // =========================================================
    // PRICE FILTER
    // =========================================================

    public void ApplyPriceAbove(
        int exclusiveMinimumPrice)
    {
        Assert.That(
            exclusiveMinimumPrice,
            Is.GreaterThanOrEqualTo(0),
            "Minimum price cannot be negative.");

        int actualMinimumPrice =
            exclusiveMinimumPrice + 1;

        TestContext.Progress.WriteLine(
            $"Trying to apply price above " +
            $"₹{exclusiveMinimumPrice}.");

        // -----------------------------------------------------
        // Option 1:
        // Use the custom minimum-price field.
        // -----------------------------------------------------

        IWebElement? minimumPriceInput =
            TryFindVisible(
                _minimumPriceInput,
                4);

        if (minimumPriceInput is not null)
        {
            ApplyCustomMinimumPrice(
                minimumPriceInput,
                exclusiveMinimumPrice);

            TestContext.Progress.WriteLine(
                $"Applied minimum price through UI: " +
                $"₹{actualMinimumPrice}.");

            return;
        }

        // -----------------------------------------------------
        // Option 2:
        // Use Amazon's predefined price link.
        // -----------------------------------------------------

        IWebElement? predefinedPriceLink =
            FindPredefinedPriceLink(
                exclusiveMinimumPrice);

        if (predefinedPriceLink is not null)
        {
            string selectedText =
                predefinedPriceLink.Text.Trim();

            string previousUrl =
                Driver.Url;

            IWebElement? previousFirstCard =
                GetFirstVisibleResultCard();

            ClickElement(predefinedPriceLink);

            WaitForResultsRefresh(
                previousUrl,
                previousFirstCard);

            TestContext.Progress.WriteLine(
                $"Applied predefined price filter: " +
                $"{selectedText}");

            return;
        }

        // -----------------------------------------------------
        // Option 3:
        // Apply low-price through the Amazon URL.
        // -----------------------------------------------------

        string filteredUrl =
            AddOrUpdateQueryParameter(
                Driver.Url,
                "low-price",
                actualMinimumPrice.ToString(
                    CultureInfo.InvariantCulture));

        Driver.Navigate().GoToUrl(filteredUrl);

        WaitForDocumentReady();

        WaitForVisibleResults();

        TestContext.Progress.WriteLine(
            "Amazon did not display a usable " +
            "price-control element. " +
            $"Applied minimum price through URL: " +
            $"₹{actualMinimumPrice}.");

        TestContext.Progress.WriteLine(
            $"Filtered URL: {Driver.Url}");
    }

    // =========================================================
    // OPEN LITERAL NTH RESULT
    // =========================================================

    public SearchResultItem OpenResultByNumber(
        int resultNumber)
    {
        Assert.That(
            resultNumber,
            Is.GreaterThan(0),
            "Result number must be greater than zero.");

        List<SearchResultItem> candidates =
            GetResultCandidates(resultNumber);

        if (candidates.Count < resultNumber)
        {
            throw new AssertionException(
                $"Only {candidates.Count} usable products " +
                "were displayed after filtering. " +
                $"Cannot open product number {resultNumber}.");
        }

        SearchResultItem selectedProduct =
            candidates[resultNumber - 1];

        Driver.Navigate().GoToUrl(
            selectedProduct.Url);

        WaitForDocumentReady();

        TestContext.Progress.WriteLine(
            $"Opened filtered result #{resultNumber}: " +
            $"{selectedProduct.Title}");

        return selectedProduct;
    }

    // =========================================================
    // OPEN NTH PURCHASABLE RESULT
    // =========================================================

    public SearchResultItem OpenPurchasableResultByNumber(
        int purchasableResultNumber,
        int maxCandidatesToCheck = 10)
    {
        Assert.That(
            purchasableResultNumber,
            Is.GreaterThan(0),
            "Purchasable result number must be " +
            "greater than zero.");

        Assert.That(
            maxCandidatesToCheck,
            Is.GreaterThanOrEqualTo(
                purchasableResultNumber),
            "Maximum candidates must be at least " +
            "the requested result number.");

        string filteredResultsUrl =
            Driver.Url;

        List<SearchResultItem> candidates =
            GetResultCandidates(
                maxCandidatesToCheck);

        if (candidates.Count == 0)
        {
            throw new AssertionException(
                "No usable products were displayed " +
                "after filtering.");
        }

        int purchasableCount = 0;

        foreach (SearchResultItem candidate in candidates)
        {
            Driver.Navigate().GoToUrl(
                candidate.Url);

            WaitForDocumentReady();

            ProductPage productPage =
                new ProductPage(Driver);

            bool productPageDisplayed =
                productPage.IsProductPageDisplayed();

            bool canAddToCart =
                productPageDisplayed &&
                productPage.CanAddToCart();

            if (canAddToCart)
            {
                purchasableCount++;

                TestContext.Progress.WriteLine(
                    $"Purchasable filtered product " +
                    $"#{purchasableCount}: " +
                    $"{candidate.Title}");

                if (purchasableCount ==
                    purchasableResultNumber)
                {
                    TestContext.Progress.WriteLine(
                        $"Opened purchasable filtered result " +
                        $"#{purchasableResultNumber}: " +
                        $"{candidate.Title}");

                    return candidate;
                }
            }
            else
            {
                TestContext.Progress.WriteLine(
                    $"Skipped unavailable filtered product: " +
                    $"{candidate.Title}");
            }

            // Return to filtered results before checking
            // the next candidate.
            Driver.Navigate().GoToUrl(
                filteredResultsUrl);

            WaitForDocumentReady();

            WaitForVisibleResults();
        }

        throw new AssertionException(
            $"Only {purchasableCount} purchasable products " +
            $"were found among the first " +
            $"{candidates.Count} filtered results. " +
            $"Could not open purchasable product number " +
            $"{purchasableResultNumber}.");
    }

    // =========================================================
    // CREATE PRODUCT CANDIDATE LIST
    // =========================================================

    private List<SearchResultItem> GetResultCandidates(
        int maximumCount)
    {
        Assert.That(
            maximumCount,
            Is.GreaterThan(0),
            "Maximum candidate count must be " +
            "greater than zero.");

        WaitForVisibleResults();

        var candidates =
            new List<SearchResultItem>();

        IReadOnlyCollection<IWebElement> cards =
            Driver.FindElements(_resultCards);

        foreach (IWebElement card in cards)
        {
            if (candidates.Count >= maximumCount)
            {
                break;
            }

            try
            {
                if (!card.Displayed)
                {
                    continue;
                }

                IWebElement? productLink = card
                    .FindElements(
                        By.CssSelector(
                            "h2 a.a-link-normal, " +
                            "h2 a, " +
                            "a.a-link-normal.s-line-clamp-2"))
                    .FirstOrDefault(element =>
                    {
                        try
                        {
                            return element.Displayed &&
                                   !string.IsNullOrWhiteSpace(
                                       element.Text);
                        }
                        catch (
                            StaleElementReferenceException)
                        {
                            return false;
                        }
                    });

                if (productLink is null)
                {
                    continue;
                }

                string productTitle =
                    productLink.Text.Trim();

                string productUrl =
                    productLink.GetAttribute("href") ??
                    string.Empty;

                if (string.IsNullOrWhiteSpace(
                        productUrl))
                {
                    continue;
                }

                candidates.Add(
                    new SearchResultItem
                    {
                        Title = productTitle,
                        Url = productUrl,
                        ReviewCount = 0
                    });
            }
            catch (
                StaleElementReferenceException)
            {
                // Amazon redrew this result card.
                // Continue with the next result.
            }
        }

        return candidates;
    }

    // =========================================================
    // FIND RATING FILTER
    // =========================================================

    private IWebElement? FindRatingFilter(
        int minimumStars)
    {
        string stars =
            minimumStars.ToString(
                CultureInfo.InvariantCulture);

        By[] possibleLocators =
        {
            By.XPath(
                "//*[@id='reviewsRefinements']//a[" +
                $"contains(translate(@aria-label," +
                "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
                "'abcdefghijklmnopqrstuvwxyz')," +
                $"'{stars} stars & up')]"),

            By.XPath(
                "//*[@id='reviewsRefinements']//a[" +
                $".//*[contains(translate(" +
                "normalize-space(.)," +
                "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
                "'abcdefghijklmnopqrstuvwxyz')," +
                $"'{stars} stars & up')]]"),

            By.XPath(
                "//*[@id='reviewsRefinements']//a[" +
                $"contains(normalize-space(.)," +
                $"'{stars} Stars') or " +
                $"contains(normalize-space(.)," +
                $"'{stars} stars') or " +
                $"contains(normalize-space(.)," +
                $"'{stars}★')]"),

            By.XPath(
                "//*[@id='s-refinements']//a[" +
                $"contains(translate(@aria-label," +
                "'ABCDEFGHIJKLMNOPQRSTUVWXYZ'," +
                "'abcdefghijklmnopqrstuvwxyz')," +
                $"'{stars} stars')]"),

            By.XPath(
                "//*[@id='s-refinements']//a[" +
                $".//*[contains(normalize-space(.)," +
                $"'{stars} Stars') or " +
                $"contains(normalize-space(.)," +
                $"'{stars}★')]]")
        };

        foreach (By locator in possibleLocators)
        {
            IWebElement? element =
                TryFindVisible(
                    locator,
                    3);

            if (element is not null)
            {
                return element;
            }
        }

        return null;
    }

    // =========================================================
    // CUSTOM MINIMUM PRICE
    // =========================================================

    private void ApplyCustomMinimumPrice(
        IWebElement minimumPriceInput,
        int exclusiveMinimumPrice)
    {
        string previousUrl =
            Driver.Url;

        IWebElement? previousFirstCard =
            GetFirstVisibleResultCard();

        ScrollIntoView(minimumPriceInput);

        minimumPriceInput.Clear();

        minimumPriceInput.SendKeys(
            (exclusiveMinimumPrice + 1)
            .ToString(
                CultureInfo.InvariantCulture));

        IWebElement? priceForm =
            FindNearestForm(
                minimumPriceInput);

        IWebElement? goButton = null;

        if (priceForm is not null)
        {
            goButton = priceForm
                .FindElements(
                    By.CssSelector(
                        "input[type='submit'], " +
                        "button[type='submit'], " +
                        "span.a-button input"))
                .FirstOrDefault(element =>
                {
                    try
                    {
                        return element.Displayed &&
                               element.Enabled;
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        return false;
                    }
                });
        }

        if (goButton is not null)
        {
            ClickElement(goButton);
        }
        else
        {
            minimumPriceInput.SendKeys(
                Keys.Enter);
        }

        WaitForResultsRefresh(
            previousUrl,
            previousFirstCard);
    }

    // =========================================================
    // PREDEFINED PRICE FILTER
    // =========================================================
    private IWebElement? FindPredefinedPriceLink(
    int exclusiveMinimumPrice)
    {
        IReadOnlyCollection<IWebElement> links =
            Driver.FindElements(
                By.CssSelector(
                    "#priceRefinements a, " +
                    "#s-refinements a[href*='p_36']"));

        var candidates =
            new List<(IWebElement Link, int LowerBound)>();

        foreach (IWebElement link in links)
        {
            try
            {
                if (!link.Displayed ||
                    !link.Enabled)
                {
                    continue;
                }

                string text =
                    link.Text.Trim();

                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                string normalizedText =
                    text.ToLowerInvariant();

                // Do not select maximum-price filters.
                if (normalizedText.Contains("up to") ||
                    normalizedText.Contains("under") ||
                    normalizedText.Contains("below") ||
                    normalizedText.Contains("less than"))
                {
                    continue;
                }

                // Only accept minimum-price filters.
                bool representsMinimumPrice =
                    normalizedText.Contains("over") ||
                    normalizedText.Contains("above") ||
                    normalizedText.Contains("more than") ||
                    normalizedText.Contains("& above");

                if (!representsMinimumPrice)
                {
                    continue;
                }

                int? lowerBound =
                    ExtractFirstRupeeAmount(text);

                if (lowerBound.HasValue &&
                    lowerBound.Value >= exclusiveMinimumPrice)
                {
                    candidates.Add(
                        (link, lowerBound.Value));
                }
            }
            catch (StaleElementReferenceException)
            {
                // Continue checking the remaining price links.
            }
        }

        return candidates
            .OrderBy(candidate =>
                candidate.LowerBound)
            .Select(candidate =>
                candidate.Link)
            .FirstOrDefault();
    }

    // =========================================================
    // EXTRACT PRICE FROM TEXT
    // =========================================================

    private static int? ExtractFirstRupeeAmount(
        string text)
    {
        Match match =
            Regex.Match(
                text,
                @"(?:₹|Rs\.?|INR)\s*([\d,]+)",
                RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            return null;
        }

        string digits =
            match.Groups[1]
                .Value
                .Replace(",", "");

        bool converted =
            int.TryParse(
                digits,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int amount);

        return converted
            ? amount
            : null;
    }

    // =========================================================
    // GET FIRST RESULT
    // =========================================================

    private IWebElement? GetFirstVisibleResultCard()
    {
        IReadOnlyCollection<IWebElement> cards =
            Driver.FindElements(_resultCards);

        foreach (IWebElement card in cards)
        {
            try
            {
                if (card.Displayed)
                {
                    return card;
                }
            }
            catch (
                StaleElementReferenceException)
            {
                // Ignore stale cards.
            }
        }

        return null;
    }

    // =========================================================
    // WAIT FOR RESULT REFRESH
    // =========================================================

    private void WaitForResultsRefresh(
        string previousUrl,
        IWebElement? previousFirstCard)
    {
        try
        {
            Wait.Until(driver =>
            {
                bool urlChanged =
                    !driver.Url.Equals(
                        previousUrl,
                        StringComparison.OrdinalIgnoreCase);

                if (urlChanged)
                {
                    return true;
                }

                if (previousFirstCard is not null)
                {
                    try
                    {
                        _ = previousFirstCard.Displayed;
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        return true;
                    }
                }

                return false;
            });
        }
        catch (
            WebDriverTimeoutException)
        {
            // Some Amazon layouts update without changing
            // the URL or making the first card stale.
        }

        WaitForDocumentReady();

        WaitForVisibleResults();
    }

    // =========================================================
    // WAIT FOR VISIBLE SEARCH RESULTS
    // =========================================================

    private void WaitForVisibleResults()
    {
        Wait.Until(driver =>
        {
            IReadOnlyCollection<IWebElement> cards =
                driver.FindElements(_resultCards);

            return cards.Any(element =>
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
        });
    }

    // =========================================================
    // ADD OR UPDATE QUERY PARAMETER
    // =========================================================

    private static string AddOrUpdateQueryParameter(
        string url,
        string parameterName,
        string parameterValue)
    {
        Uri originalUri =
            new Uri(url);

        UriBuilder uriBuilder =
            new UriBuilder(originalUri);

        List<string> queryParts =
            originalUri.Query
                .TrimStart('?')
                .Split(
                    '&',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Where(part =>
                    !part.StartsWith(
                        parameterName + "=",
                        StringComparison
                            .OrdinalIgnoreCase))
                .ToList();

        queryParts.Add(
            $"{Uri.EscapeDataString(parameterName)}=" +
            $"{Uri.EscapeDataString(parameterValue)}");

        uriBuilder.Query =
            string.Join(
                "&",
                queryParts);

        return uriBuilder.Uri.ToString();
    }

    // =========================================================
    // CLICK HELPER
    // =========================================================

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

    // =========================================================
    // FIND NEAREST FORM
    // =========================================================

    private IWebElement? FindNearestForm(
        IWebElement element)
    {
        try
        {
            return element.FindElement(
                By.XPath(
                    "./ancestor::form[1]"));
        }
        catch (NoSuchElementException)
        {
            return null;
        }
    }
}