Feature: Users
  Filtering and adding users.

  Scenario: Verify how many users have red hair
    When I filter users by "hair.color" with the value "Red"
    Then the response status code should be 200
    And the number of users returned should be 25
    And every user returned should have the hair colour "Red"

  Scenario: Add a new user
    When I add a new user with the following details
      | field           | value            |
      | firstName       | Amelia           |
      | lastName        | Hartley          |
      | age             | 34               |
      | gender          | female           |
      | hairColour      | Auburn           |
      | hairType        | Wavy             |
      | addressLine     | 221B Baker Street |
      | city            | London           |
      | state           | Greater London   |
      | stateCode       | LND              |
      | postalCode      | NW1 6XE          |
      | country         | United Kingdom   |
      | latitude        | 51.523767        |
      | longitude       | -0.158555        |
    Then the response status code should be 201
    And the response should contain a generated user id
    And the user in the response should match the details I submitted
