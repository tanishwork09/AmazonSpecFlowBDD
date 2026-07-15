@Login
Feature: Amazon login using Excel data
  As an automation trainee
  I want Amazon login scenarios to obtain data from Excel
  So that valid, negative and intentional-failure cases are separated clearly

  @ValidLogin
  Scenario: Login with valid credentials from Excel
    Given user opens Amazon India
    When user logs in using Excel login test case "VALID_01"
    Then login result should match the Excel expectation

  @NegativeLogin
  Scenario: Reject invalid credentials from Excel
    Given user opens Amazon India
    When user logs in using Excel login test case "INVALID_01"
    Then login result should match the Excel expectation

  @IntentionalFail @ignore
  Scenario: Demonstrate a failed NUnit login test
    Given user opens Amazon India
    When user logs in using Excel login test case "DEMO_FAIL_01"
    Then login result should match the Excel expectation
