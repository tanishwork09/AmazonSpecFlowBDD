# Amazon SpecFlow BDD Framework — Safe Purchase Journey

Stack: C#, .NET 10, Selenium WebDriver, SpecFlow/Gherkin, NUnit, Page Object Model and Excel-driven test data.

## Automated journey

1. Open Amazon India.
2. Sign in using `VALID_01` from Excel and environment variables.
3. Enter the Excel product keyword.
4. Select the configured matching suggestion (`SuggestionIndex=3`).
5. Apply customer rating (`MinimumRating=4`).
6. Apply price above the configured amount (`MinimumPrice=1000`, code submits 1001).
7. Open the configured filtered result (`ResultIndex=2`).
8. Add the item to the cart.
9. Proceed to checkout.
10. Select an existing saved address.
11. Reach the payment-method page.
12. Select the configured payment method as a UI check.
13. Do not enter or submit payment credentials.
14. Abandon checkout and return to the cart.
15. Verify no order-confirmation page or order-placed message exists.
16. The hook closes the browser.

## Important payment-safety boundary

This production-site framework does not generate or submit fake UPI IDs, card numbers, net-banking credentials, wallet credentials or OTPs. Use a merchant sandbox or a local mock payment gateway for payment-data and OTP testing. On Amazon production, the scenario stops before authorization and safely abandons checkout.

## ProductData columns

- `TestCaseId`
- `RunMode`
- `SearchText`
- `SuggestionIndex`
- `MinimumRating`
- `MinimumPrice`
- `ResultIndex`
- `Quantity`
- `AddressMode` (`EXISTING`)
- `PaymentMethod` (`UPI`, `CARD`, `NETBANKING`, `WALLET`)
- `ExpectedPage`
- `Notes`

## Credentials

The `VALID_01` Excel row contains `${AMAZON_EMAIL}` and `${AMAZON_PASSWORD}`. Set them in the same PowerShell session before running.

```powershell
$env:AMAZON_EMAIL = "your-mobile-or-email"
$securePassword = Read-Host "Enter Amazon password" -AsSecureString
$env:AMAZON_PASSWORD = [System.Net.NetworkCredential]::new("", $securePassword).Password
```

## Run

```powershell
dotnet clean
dotnet build
dotnet test --filter "TestCategory=SafePaymentCancellation"
```

Amazon is a live website and can change its DOM, available filters, product availability and checkout flow. Page Object locators are intentionally centralized so fixes remain local to one page class.
