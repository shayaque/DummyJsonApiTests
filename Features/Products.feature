Feature: Products
  Searching, paginating and updating products.

  Scenario: Verify the price of iPhone 13 Pro
    When I search for products matching "iPhone 13 Pro"
    Then the response status code should be 200
    And the product titled "iPhone 13 Pro" should have a price of 1099.99

  Scenario: Retrieve only the 15th product using pagination
    When I request product number 15 in the product list using pagination
    Then the response status code should be 200
    And the response should contain exactly 1 product
    And the only product returned should have the following details
      | id | title                            | price  |
      | 15 | Wooden Bathroom Sink With Mirror | 799.99 |

  Scenario: Update the title of a product
    When I update the title of product 121 to "iPhone 5s (Refurbished)"
    Then the response status code should be 200
    And the product in the response should have the id 121
    And the product in the response should have the title "iPhone 5s (Refurbished)"
