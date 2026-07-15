# Trainer Explanation — End-to-End Amazon BDD Journey

## Connection

`ProductCheckout.feature` → `ProductCheckoutSteps.cs` → Excel reader/models → Page Objects → `BasePage` → Selenium WebDriver → Amazon.

## Data-driven values

The `PRODUCT_JOURNEY_01` Excel row configures the keyword, third suggestion, four-star rating, price above ₹1,000, second result, quantity, saved-address mode and payment-method UI option.

## Page Objects

- `HomePage`: enters the keyword and selects the configured matching suggestion.
- `SearchResultsPage`: applies rating and price filters and opens the configured result.
- `ProductPage`: validates the product page and adds to cart.
- `CartPage`: opens cart and starts checkout.
- `CheckoutPage`: selects an existing address and advances to payment.
- `PaymentPage`: verifies/selects a payment-method option, abandons checkout before authorization, and confirms no order was placed.
- `BasePage`: explicit waits, visible-element lookup, clicking, typing and scrolling.

## Safety

On a production retail website, do not submit invented payment identifiers, card numbers or OTPs. This framework verifies the payment-method UI and cancels before authorization. Full payment and OTP automation belongs in a controlled merchant sandbox or mock gateway.
