@UI
@Product
@Checkout
@SafePaymentCancellation
Feature: Amazon product checkout and safe payment cancellation

  As an Amazon customer
  I want to search for a product using Excel test data
  So that I can add the product to the cart,
  reach the payment page
  and cancel before placing the order

  Scenario Outline: Search product, apply filters and cancel checkout before payment
    Given user opens Amazon India
    And user signs in using Excel login test case "VALID_01"

    When user loads Excel product journey test case "<ProductTestCaseId>"
    And user selects the configured matching search suggestion
    And user applies the configured rating and price filters
    And user opens the configured filtered product result
    And user adds the selected product to cart
    And user proceeds to checkout using the configured delivery address mode

    Then Amazon payment checkout page should be displayed

    When user selects the configured payment method without submitting payment details
    And user cancels checkout before payment authorization

    Then user should return to cart or checkout and no order should be placed

    Examples:
      | ProductTestCaseId  |
      | PRODUCT_JOURNEY_01 |