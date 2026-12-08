Bug Title: Reset App State does not reset product buttons on Inventory page

- Bug ID: BUG-001
- Severity: Medium
- Priority: Medium

Bug Summary
When a user clicks "Reset App State" from the side menu, the cart count clears, but the product buttons on the Inventory page stay stuck on "Remove" instead of changing back to "Add to cart".

Preconditions
- User is logged in as standard_user.
- User is on the Products page with an empty cart.

Steps to Reproduce
1. Click "Add to cart" on any product
2. Verify the button changes to "Remove" and the cart badge shows 1.
3. Open the top-left menu and click "Reset App State".
4. Close the menu and check the Sauce Labs Backpack button.
5. Click the "Remove" button to try adding the item again.

Expected Result
The cart should be emptied, the cart badge should disappear, and all product buttons on the page should reset back to "Add to cart".

Actual Result
The cart badge disappears (meaning the cart was cleared), but the product button still displays "Remove". Clicking it once only changes the label back to "Add to cart", so the user has to click twice to add the product again.

Severity and Priority Rationale
- Severity (Medium):It is not a blocker as the core checkout works good and refreshing the page solves the label, However UI is not in sync with the cart state
- Priority (Medium): "Reset App State" is not a widely used action compared to primary purchase flow, so it does not need an emergency hotfix, but it causes confusing behavior for users