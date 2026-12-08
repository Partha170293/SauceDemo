Feature: SauceDemo Purchase Flow
  As a customer on SauceDemo
  I want to purchase products and receive clear validation feedback
  So that I can complete orders efficiently

  @Positive 
  Scenario: Complete a purchase successfully with valid details
    Given a standard customer is logged into SauceDemo
    When the customer adds products to the cart and completes checkout with valid shipping details
    Then the order should be confirmed with an accurate order summary
    And the shopping cart should be empty

  @Negative @Authentication
  Scenario: Deny access to a locked-out user
    Given a locked-out user is on the login page
    When the user attempts to sign in
    Then access should be denied with a locked-out error message

  @Negative @Validation
  Scenario: Block checkout when required customer details are missing
    Given a standard customer is at checkout with an item in the cart
    When the customer submits checkout details with missing required fields
    Then checkout should be blocked with a required field validation error

  @EdgeCase 
  Scenario: Remove the cart badge when the last item is deleted from the cart
    Given a standard customer has a single item in the shopping cart
    When the customer removes that item from the cart
    Then the cart should be empty and the cart badge should no longer be displayed