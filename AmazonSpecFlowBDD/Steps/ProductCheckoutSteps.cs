using AmazonSpecFlowBDD.Models;
using AmazonSpecFlowBDD.Pages;
using AmazonSpecFlowBDD.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class ProductCheckoutSteps
{
    private ProductData? _productData;
    private SearchResultItem? _selectedProduct;

    // =========================================================
    // LOGIN
    // =========================================================

    [Given(@"user signs in using Excel login test case ""(.*)""")]
    public void GivenUserSignsInUsingExcelLoginTestCase(
        string testCaseId)
    {
        LoginData loginData =
            ExcelReader.ReadLoginData(testCaseId);

        LoginPage loginPage =
            new LoginPage(DriverContext.Current);

        loginPage.OpenSignIn();

        loginPage.SignIn(
            loginData.Email,
            loginData.Password);

        if (loginPage.HasCaptcha())
        {
            Assert.Fail(
                "Amazon displayed CAPTCHA or robot verification " +
                "during checkout login.");
        }

        Assert.That(
            loginPage.IsSignedIn(),
            Is.True,
            "Amazon login was not successful before starting " +
            "the product checkout journey. " +
            $"Displayed message: '{loginPage.GetErrorMessage()}'");

        TestContext.Progress.WriteLine(
            $"Login successful using test case: {testCaseId}");
    }

    // =========================================================
    // LOAD PRODUCT DATA FROM EXCEL
    // =========================================================

    [When(@"user loads Excel product journey test case ""(.*)""")]
    public void WhenUserLoadsExcelProductJourneyTestCase(
        string testCaseId)
    {
        _productData =
            ExcelReader.ReadProductData(testCaseId);

        Assert.That(
            _productData,
            Is.Not.Null,
            $"Product test case '{testCaseId}' " +
            "was not found in Excel.");

        TestContext.Progress.WriteLine(
            $"Loaded product test case: " +
            $"{_productData!.TestCaseId}");

        TestContext.Progress.WriteLine(
            $"Search text: {_productData.SearchText}");

        TestContext.Progress.WriteLine(
            $"Suggestion index: " +
            $"{_productData.SuggestionIndex}");

        TestContext.Progress.WriteLine(
            $"Minimum rating: " +
            $"{_productData.MinimumRating}");

        TestContext.Progress.WriteLine(
            $"Minimum price: " +
            $"{_productData.MinimumPrice}");

        TestContext.Progress.WriteLine(
            $"Result index: " +
            $"{_productData.ResultIndex}");

        TestContext.Progress.WriteLine(
            $"Payment method: " +
            $"{_productData.PaymentMethod}");
    }

    // =========================================================
    // SEARCH AND SELECT THIRD MATCHING SUGGESTION
    // =========================================================

    [When(@"user selects the configured matching search suggestion")]
    public void WhenUserSelectsTheConfiguredMatchingSearchSuggestion()
    {
        Assert.That(
            _productData,
            Is.Not.Null,
            "Product test data was not loaded.");

        HomePage homePage =
            new HomePage(DriverContext.Current);

        homePage.SearchAndSelectMatchingSuggestion(
            _productData!.SearchText,
            _productData.SuggestionIndex);

        TestContext.Progress.WriteLine(
            $"Selected suggestion number " +
            $"{_productData.SuggestionIndex} for " +
            $"'{_productData.SearchText}'.");
    }

    // =========================================================
    // APPLY RATING AND PRICE FILTERS
    // =========================================================

    [When(@"user applies the configured rating and price filters")]
    public void WhenUserAppliesTheConfiguredRatingAndPriceFilters()
    {
        Assert.That(
            _productData,
            Is.Not.Null,
            "Product test data was not loaded.");

        SearchResultsPage searchResultsPage =
            new SearchResultsPage(
                DriverContext.Current);

        searchResultsPage.ApplyCustomerRatingFilter(
            _productData!.MinimumRating);

        searchResultsPage.ApplyPriceAbove(
            _productData.MinimumPrice);

        TestContext.Progress.WriteLine(
            $"Applied {_productData.MinimumRating} star " +
            "and above filter.");

        TestContext.Progress.WriteLine(
            $"Applied price above " +
            $"₹{_productData.MinimumPrice}.");
    }

    // =========================================================
    // OPEN THE LITERAL SECOND FILTERED PRODUCT
    // =========================================================

    [When(@"user opens the configured filtered product result")]
    public void WhenUserOpensTheConfiguredFilteredProductResult()
    {
        Assert.That(
            _productData,
            Is.Not.Null,
            "Product test data was not loaded.");

        SearchResultsPage searchResultsPage =
            new SearchResultsPage(
                DriverContext.Current);

        /*
         * Trainer requirement:
         * From the filtered results, open the configured product number.
         *
         * With ResultIndex = 2 in Excel, this opens the literal
         * second product displayed after filtering.
         */
        _selectedProduct =
            searchResultsPage.OpenResultByNumber(
                _productData!.ResultIndex);

        Assert.That(
            _selectedProduct,
            Is.Not.Null,
            $"Filtered product number " +
            $"{_productData.ResultIndex} " +
            "was not selected.");

        ProductPage productPage =
            new ProductPage(
                DriverContext.Current);

        Assert.That(
            productPage.IsProductPageDisplayed(),
            Is.True,
            "Product-details page was not displayed.");

        TestContext.Progress.WriteLine(
            $"Opened filtered product number: " +
            $"{_productData.ResultIndex}");

        TestContext.Progress.WriteLine(
            $"Selected product title: " +
            $"{_selectedProduct.Title}");
    }

    // =========================================================
    // ADD PRODUCT TO CART
    // =========================================================

    [When(@"user adds the selected product to cart")]
    public void WhenUserAddsTheSelectedProductToCart()
    {
        Assert.That(
            _productData,
            Is.Not.Null,
            "Product test data was not loaded.");

        Assert.That(
            _selectedProduct,
            Is.Not.Null,
            "No product was selected.");

        ProductPage productPage =
            new ProductPage(
                DriverContext.Current);

        productPage.AddToCart(
            _productData!.Quantity);

        TestContext.Progress.WriteLine(
            $"Product added to cart. " +
            $"Quantity: {_productData.Quantity}");
    }

    // =========================================================
    // OPEN CART AND PROCEED TO CHECKOUT
    // =========================================================

    [When(@"user proceeds to checkout using the configured delivery address mode")]
    public void WhenUserProceedsToCheckoutUsingTheConfiguredDeliveryAddressMode()
    {
        Assert.That(
            _productData,
            Is.Not.Null,
            "Product test data was not loaded.");

        Assert.That(
            _productData!.AddressMode,
            Is.EqualTo("EXISTING").IgnoreCase,
            "Only AddressMode=EXISTING is supported.");

        CartPage cartPage =
            new CartPage(
                DriverContext.Current);

        cartPage.OpenCart();

        cartPage.ProceedToCheckout();

        CheckoutPage checkoutPage =
            new CheckoutPage(
                DriverContext.Current);

        checkoutPage
            .UseExistingAddressAndAdvanceToPayment();

        TestContext.Progress.WriteLine(
            "Checkout continued using the saved address.");
    }

    // =========================================================
    // VERIFY PAYMENT PAGE
    // =========================================================

    [Then(@"Amazon payment checkout page should be displayed")]
    public void ThenAmazonPaymentCheckoutPageShouldBeDisplayed()
    {
        PaymentPage paymentPage =
            new PaymentPage(
                DriverContext.Current);

        Assert.That(
            paymentPage.IsPaymentPageDisplayed(),
            Is.True,
            "Amazon payment page was not displayed.");

        TestContext.Progress.WriteLine(
            "Amazon payment page displayed.");
    }

    // =========================================================
    // SELECT PAYMENT METHOD WITHOUT SUBMITTING DETAILS
    // =========================================================

    [When(@"user selects the configured payment method without submitting payment details")]
    public void WhenUserSelectsTheConfiguredPaymentMethodWithoutSubmittingPaymentDetails()
    {
        Assert.That(
            _productData,
            Is.Not.Null,
            "Product test data was not loaded.");

        PaymentPage paymentPage =
            new PaymentPage(
                DriverContext.Current);

        paymentPage.SelectPaymentMethod(
            _productData!.PaymentMethod);

        Assert.That(
            paymentPage.IsPaymentMethodSelected(
                _productData.PaymentMethod),
            Is.True,
            $"Payment method " +
            $"'{_productData.PaymentMethod}' " +
            "was not selected.");

        TestContext.Progress.WriteLine(
            $"Payment method selected: " +
            $"{_productData.PaymentMethod}");

        /*
         * The payment method has been selected successfully.
         *
         * Do not submit fake card, UPI, banking, wallet,
         * or OTP details on the live Amazon website.
         *
         * The next step safely cancels the checkout
         * before payment authorization.
         */
    }

    // =========================================================
    // CANCEL CHECKOUT BEFORE PAYMENT AUTHORIZATION
    // =========================================================

    [When(@"user cancels checkout before payment authorization")]
    public void WhenUserCancelsCheckoutBeforePaymentAuthorization()
    {
        PaymentPage paymentPage =
            new PaymentPage(
                DriverContext.Current);

        Assert.That(
            paymentPage.NoOrderWasPlaced(),
            Is.True,
            "An order-confirmation page was detected " +
            "before checkout cancellation.");

        paymentPage.CancelCheckoutBeforeAuthorization();

        TestContext.Progress.WriteLine(
            "Checkout cancelled before payment authorization.");
    }

    // =========================================================
    // VERIFY RETURN TO CART/CHECKOUT AND NO ORDER
    // =========================================================

    [Then(@"user should return to cart or checkout and no order should be placed")]
    public void ThenUserShouldReturnToCartOrCheckoutAndNoOrderShouldBePlaced()
    {
        PaymentPage paymentPage =
            new PaymentPage(
                DriverContext.Current);

        Assert.That(
            paymentPage.IsCartOrCheckoutDisplayed(),
            Is.True,
            "Amazon did not return to Cart or Checkout " +
            "after cancellation.");

        Assert.That(
            paymentPage.NoOrderWasPlaced(),
            Is.True,
            "An order-confirmation message or page " +
            "was detected.");

        TestContext.Progress.WriteLine(
            "Cancellation verified. No order was placed.");
    }
}