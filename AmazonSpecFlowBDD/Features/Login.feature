@UI
@Login
Feature: Amazon login using Excel data

  Validate positive, negative and intentional
  failure login cases using Excel test data.

  @Positive
  Scenario: Login with valid credentials from Excel
    Given user opens Amazon India
    When user logs in using Excel login test case "VALID_01"
    Then login result should match the Excel expectation

  @Negative
  Scenario: Reject invalid credentials from Excel
    Given user opens Amazon India
    When user logs in using Excel login test case "INVALID_01"
    Then login result should match the Excel expectation

  @IntentionalFail
  @ignore
  Scenario: Demonstrate a failed login test
    Given user opens Amazon India
    When user logs in using Excel login test case "DEMO_FAIL_01"
    Then login result should match the Excel expectation