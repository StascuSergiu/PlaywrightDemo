Feature: Advanced Playwright Testing
    As a QA engineer
    I want to perform comprehensive testing
    So that I can ensure the application works correctly

Background:
    Given I am on the Playwright homepage

@smoke
Scenario: Basic smoke test
    Then the page title should contain "Playwright"
    And I should see text "Playwright enables reliable end-to-end testing"

@regression
Scenario: Navigation and interaction test
    When I click on the "Get started" link
    Then I should see the "Installation" heading
    And the current URL should contain "intro"
    When I take a screenshot named "installation_page"
    Then I should see text "npm init playwright"

@datadriven
Scenario Outline: Test different browser information
    When I press "<key>" key
    Then I wait for 1 seconds

    Examples:
    | key    |
    | Escape |
    | Tab    |

@negative
Scenario: Handle non-existent elements gracefully
    When I wait for 2 seconds
    Then I should not see text "This text should not exist on the page"
