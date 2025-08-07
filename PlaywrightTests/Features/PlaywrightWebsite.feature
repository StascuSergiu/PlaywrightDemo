Feature: Playwright Website Navigation
    As a user
    I want to navigate the Playwright website
    So that I can learn about Playwright features

Background:
    Given I am on the Playwright homepage

Scenario: Verify website title
    Then the page title should contain "Playwright"

Scenario: Navigate to Get Started page
    When I click on the "Get started" link
    Then I should see the "Installation" heading
    And the page URL should contain "intro"

Scenario Outline: Search for documentation
    When I search for "<searchTerm>"
    Then I should see search results
    And the results should contain "<expectedResult>"

    Examples:
    | searchTerm | expectedResult |
    | API        | API reference  |
    | testing    | Testing        |
