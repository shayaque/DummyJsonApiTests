Feature: Auth
  Authenticating against DummyJSON and reading the current user.

  Scenario: Authenticate a user and store the access token
    When I log in with the configured credentials
    Then the response status code should be 200
    And the response should contain an access token
    And the access token should be stored for later requests

  Scenario: Validate the details of the current authenticated user
    Given I am authenticated with the configured credentials
    When I request the current authenticated user
    Then the response status code should be 200
    And the authenticated user should have the following details
      | id | firstName | lastName |
      | 1  | Emily     | Johnson  |
