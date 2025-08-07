Feature: Browser Instance Management
    As a test engineer
    I want to ensure only one browser instance is used
    So that tests are efficient and don't consume excessive resources

@smoke
Scenario: First test scenario
    Given I am on the Playwright homepage
    When I print the current configuration
    Then the page title should contain "Playwright"

@smoke
Scenario: Second test scenario
    Given I am on the Playwright homepage
    When I wait for 1 seconds
    Then the page title should contain "Playwright"

@smoke
Scenario: Third test scenario
    Given I am on the Playwright homepage
    When I take a screenshot named "third_test"
    Then the page title should contain "Playwright"

@smoke
Scenario: Fourth test scenario
    Given I am on the Playwright homepage
    When I wait for 2 seconds
    Then the page title should contain "Playwright"
