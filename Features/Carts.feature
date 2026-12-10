Feature: Cart
  Adding products to a cart and deleting a cart.

  Scenario: Add 5 products to a cart and validate the total discount percentage
    When I add the following products to a new cart for user 1
      | productId | quantity |
      | 1         | 1        |
      | 2         | 2        |
      | 3         | 1        |
      | 4         | 3        |
      | 5         | 1        |
    Then the response status code should be 201
    And the cart should contain 5 products
    # 10.48 + 18.19 + 9.84 + 12.16 + 11.44 - the sum of each product's
    # discountPercentage, not the cart's discountedTotal (which is a price).
    And the total discount percentage across the cart products should be 62.11

  Scenario: Delete a cart
    When I delete cart 1
    Then the response status code should be 200
    And the cart in the response should have the id 1
    And the cart should be marked as deleted
