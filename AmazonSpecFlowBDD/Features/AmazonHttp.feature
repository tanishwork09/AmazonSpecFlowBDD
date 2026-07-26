@Api
@RestSharp
@AmazonHttp
Feature: Amazon public HTTP testing with RestSharp

  Validate basic public Amazon pages using HTTP requests.
  These tests do not open a browser and do not perform login,
  cart, checkout, address or payment operations.

  @Positive
  Scenario: Verify Amazon home page responds
    When I send a RestSharp GET request to the Amazon home page
    Then the Amazon HTTP request should complete
    And the Amazon HTTP response content should not be empty
    And the Amazon HTTP response should contain HTML

  @Positive
  Scenario: Verify Amazon search page responds
    When I send an Amazon HTTP search request for "mechanical keyboard"
    Then the Amazon HTTP request should complete
    And the Amazon HTTP response content should not be empty
    And the Amazon HTTP response should contain HTML

  @Negative
  Scenario: Verify an invalid Amazon page responds
    When I send a RestSharp request to an invalid Amazon page
    Then the Amazon HTTP request should complete
    And the Amazon HTTP response content should not be empty