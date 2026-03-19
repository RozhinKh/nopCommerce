# Task 36: Shopping Cart Workflow - Detailed Test Scenarios

**Workflow**: Shopping Cart (Add, Remove, Update, View)  
**Test Phase**: Smoke Testing - Critical User Workflows  
**Target Component**: ShoppingCartController, CartModel  
**Priority**: CRITICAL

---

## Workflow Overview

The Shopping Cart workflow allows customers to:
1. Add products to cart from product detail pages
2. Modify item quantities in cart
3. Remove items from cart
4. View cart summary with totals
5. Apply discount codes
6. Proceed to checkout
7. Maintain cart persistence across sessions

---

## Test Environment Setup

### Prerequisites
- Product Catalog tests completed successfully
- Products are available and browsable
- Cart database table is accessible and empty
- Session/cookie management is enabled
- Discount codes (if testing discounts) are configured in admin

### Test Data
```
Products for Shopping Cart Testing:
- Test Product 1: $29.99, In Stock, qty 10
- Test Product 2: $49.99, In Stock, qty 5
- Test Product 3: $99.99, In Stock, qty 20
- Test Product 4: $9.99, In Stock, qty 50

Discount Codes (if available):
- SAVE10: 10% discount
- WELCOME20: 20% off over $50
```

---

## Detailed Test Scenarios

### Scenario 1: Add Single Item to Cart

**Objective**: Verify a single product can be successfully added to cart.

#### Steps
1. Navigate to product detail page for "Test Product 1" ($29.99)
2. Verify quantity field defaults to "1"
3. Click "Add to Cart" button
4. Observe page response (success message)
5. Check cart count in header (should increment to 1)
6. Click cart icon to view cart
7. Verify product appears in cart with correct price and quantity

#### Expected Outcomes
- [ ] "Add to Cart" button is clearly visible
- [ ] Success message appears (e.g., "Product successfully added to shopping cart")
- [ ] Success message displays for 2-3 seconds then fades
- [ ] Cart counter in header updates to "1"
- [ ] Page does not refresh (AJAX add)
- [ ] Redirect to cart is optional (good UX if allows continue shopping)
- [ ] Product appears in cart with correct:
  - [ ] Product name
  - [ ] Unit price: $29.99
  - [ ] Quantity: 1
  - [ ] Line total: $29.99
- [ ] Cart subtotal shows $29.99
- [ ] No HTTP errors in console

#### Success Criteria
✅ Product successfully added to cart  
✅ Cart UI updates immediately  
✅ Product details are correct  

#### Data Validation
- Verify product name matches clicked product
- Verify price matches database value
- Verify quantity matches selected value (default 1)

---

### Scenario 2: Add Product with Custom Quantity

**Objective**: Verify products can be added with quantities > 1.

#### Steps
1. Navigate to product detail page for "Test Product 2" ($49.99)
2. Locate quantity input field
3. Clear default value and enter "3"
4. Verify "3" is displayed in quantity field
5. Click "Add to Cart"
6. Verify success message
7. Verify cart count updates (previous count + 3)
8. View cart
9. Verify product shows quantity: 3
10. Verify line total is $149.97 (3 x $49.99)

#### Expected Outcomes
- [ ] Quantity field accepts numeric input
- [ ] Negative or zero quantities are prevented/warned
- [ ] Maximum quantity is enforced (e.g., cannot add more than in stock)
- [ ] Decimal quantities are handled (round or prevent)
- [ ] Success message confirms quantity added
- [ ] Cart count reflects total items (not unique products)
- [ ] Cart displays correct line total calculation

#### Success Criteria
✅ Custom quantities are accepted  
✅ Calculations are accurate  
✅ Stock limits are enforced  

#### Validation
- Manual calculation: 3 x $49.99 = $149.97 ✓
- Cart count: 1 (previous) + 3 = 4 ✓

---

### Scenario 3: Add Multiple Different Products

**Objective**: Verify cart can contain multiple different products.

#### Steps
1. Add "Test Product 1" (qty: 1) - already in cart
2. Add "Test Product 2" (qty: 3) - already in cart
3. Add "Test Product 3" (qty: 2, price: $99.99)
4. Verify cart count in header shows 6 items (1+3+2)
5. View cart page
6. Verify 3 different products display:
   - Product 1: qty 1, subtotal $29.99
   - Product 2: qty 3, subtotal $149.97
   - Product 3: qty 2, subtotal $199.98
7. Verify cart subtotal: $379.94 (29.99+149.97+199.98)

#### Expected Outcomes
- [ ] Multiple products coexist in cart without issues
- [ ] Each product shows correct quantity and price
- [ ] Cart total calculation is accurate
- [ ] No duplicate entries for same product
- [ ] Each product has separate line items

#### Success Criteria
✅ Multiple products in cart work correctly  
✅ Calculations are accurate for all items  

#### Calculation Verification
| Product | Qty | Unit Price | Line Total |
|---------|-----|------------|-----------|
| 1 | 1 | $29.99 | $29.99 |
| 2 | 3 | $49.99 | $149.97 |
| 3 | 2 | $99.99 | $199.98 |
| **TOTAL** | **6** | | **$379.94** |

---

### Scenario 4: Add Same Product Twice

**Objective**: Verify behavior when adding same product multiple times.

#### Steps
1. Add "Test Product 4" (qty: 1) to cart
2. Navigate away from product (back to catalog)
3. Navigate back to same "Test Product 4"
4. Add again (qty: 1)
5. View cart
6. Verify system behavior:
   - Option A: Product shows qty: 2 (quantities combined)
   - Option B: Two separate line items for same product
7. Verify total is correct either way

#### Expected Outcomes
- [ ] System combines quantities (preferred behavior) OR
- [ ] System allows separate line items (less preferred)
- [ ] Final total is correct regardless
- [ ] No errors or duplicate issues
- [ ] Cart count reflects total items

#### Success Criteria
✅ System handles duplicate additions gracefully  
✅ Cart total remains accurate  

---

### Scenario 5: View Shopping Cart Page

**Objective**: Verify shopping cart page displays all information correctly.

#### Steps
1. With items in cart, navigate to cart page
2. Wait for page to load
3. Inspect cart layout and content
4. Verify all elements present:
   - Product image
   - Product name (as link to product detail)
   - Product SKU (if shown)
   - Unit price
   - Quantity field/control
   - Update button
   - Remove button
   - Line total
5. Scroll to bottom
6. Verify cart summary section shows:
   - Subtotal
   - Discount (if applicable)
   - Shipping (typically not calculated until checkout)
   - Tax (typically not calculated until checkout)
   - Order Total
7. Verify action buttons:
   - "Continue Shopping" button
   - "Proceed to Checkout" button

#### Expected Outcomes
- [ ] Cart page loads in < 2 seconds
- [ ] All products display with images
- [ ] All prices are correct and match product detail pages
- [ ] All quantities are correct
- [ ] Cart total is prominently displayed
- [ ] Layout is clean and easy to understand
- [ ] Mobile layout adapts appropriately
- [ ] No HTTP errors

#### Success Criteria
✅ Cart page displays all required information  
✅ Layout is clear and professional  
✅ Calculations are visible and correct  

---

### Scenario 6: Update Item Quantity from Cart

**Objective**: Verify quantities can be modified in cart.

#### Steps
1. From cart page, locate an item (e.g., Product 1 with qty: 1)
2. Locate quantity input field for this item
3. Change quantity from 1 to 5
4. Verify new quantity displays
5. Click "Update" button (or equivalent)
6. Observe page update (should show spinning/loading briefly)
7. Verify:
   - Quantity reflects new value (5)
   - Line total updates (5 x $29.99 = $149.95)
   - Cart subtotal updates
   - Cart count in header updates
8. Repeat with different product and different quantity (e.g., 2, 10)

#### Expected Outcomes
- [ ] Quantity field is editable
- [ ] Input accepts numeric values only
- [ ] Invalid values (negative, too high, decimal) are prevented or warned
- [ ] Update occurs immediately after clicking Update (AJAX or form submit)
- [ ] Page refreshes minimally (no full page reload visible)
- [ ] All cart totals recalculate accurately
- [ ] Product remains in cart at new quantity
- [ ] No duplicate line items created

#### Success Criteria
✅ Quantity updates work correctly  
✅ Calculations update immediately  
✅ Cart state is consistent  

#### Calculation Verification
- Before: qty 1, subtotal $29.99
- After: qty 5, subtotal $149.95
- Math check: 5 x $29.99 = $149.95 ✓

---

### Scenario 7: Remove Item from Cart

**Objective**: Verify items can be removed from cart.

#### Steps
1. From cart page, locate item to remove (e.g., Product 2 with qty 3)
2. Note current cart total and item count
3. Click "Remove" button for that item
4. Observe page update
5. Verify:
   - Product row disappears from cart
   - Quantity removed from cart count (3 items removed)
   - Cart subtotal updates correctly
   - No orphaned HTML or layout breaks
6. If all products removed, verify "Your cart is empty" message
7. Verify "Continue Shopping" link appears

#### Expected Outcomes
- [ ] Remove button is clearly labeled and accessible
- [ ] Item removal is immediate (AJAX response)
- [ ] Removed item completely disappears
- [ ] Cart totals recalculate accurately
- [ ] Cart count decreases by item quantity
- [ ] No errors or console warnings
- [ ] Empty cart shows appropriate message and link
- [ ] Remove action is not undoable (confirmation optional)

#### Success Criteria
✅ Item removal works correctly  
✅ Cart totals update accurately  
✅ Empty cart is handled gracefully  

#### Before/After Verification
- Before removal: 3 items of Product 2, subtotal includes $149.97
- After removal: Product 2 not present, subtotal reduced by $149.97

---

### Scenario 8: Clear Cart (Remove All Items)

**Objective**: Verify user can empty the entire cart.

#### Steps
1. Ensure cart has multiple items
2. Remove items one by one until cart is empty
3. Or locate "Clear Cart" button if available
4. Verify empty cart message appears
5. Verify helpful text (e.g., "Your cart is empty")
6. Verify "Continue Shopping" button is visible
7. Click "Continue Shopping"
8. Verify navigated to catalog/home page
9. Verify cart count shows 0 or is hidden

#### Expected Outcomes
- [ ] Cart can be completely emptied
- [ ] Empty cart message displays
- [ ] Empty cart message is helpful (not just blank)
- [ ] "Continue Shopping" button available
- [ ] Button navigates to logical place (catalog, home, or last category)
- [ ] Cart count resets to 0
- [ ] No errors or broken layouts

#### Success Criteria
✅ Empty cart is handled gracefully  
✅ User can easily resume shopping  

---

### Scenario 9: Cart Persistence on Page Refresh

**Objective**: Verify cart contents survive page refresh.

#### Steps
1. Add items to cart (multiple products)
2. Note cart contents and totals
3. Perform page refresh (F5 or Ctrl+R)
4. Wait for page to reload
5. Verify cart still visible with same items
6. Verify quantities and totals match
7. Verify cart count matches
8. Repeat with different pages (home, category, etc.)

#### Expected Outcomes
- [ ] Cart survives page refresh
- [ ] All items and quantities preserved
- [ ] Prices and totals match original
- [ ] Cart count matches total items
- [ ] No data corruption or duplication
- [ ] Works across multiple page refreshes

#### Success Criteria
✅ Cart data persists correctly  
✅ No data corruption during refresh  

#### Data Validation
- Before refresh: Cart shows 6 items, subtotal $379.94
- After refresh: Exact same cart contents and totals

---

### Scenario 10: Cart Persistence During Navigation

**Objective**: Verify cart persists when navigating site.

#### Steps
1. Add items to cart
2. Note cart contents and count
3. Navigate to category page
4. Verify cart still accessible (count visible in header)
5. Click on product detail page
6. Verify cart still present
7. Return to cart page
8. Verify items still there with same values
9. Continue browsing while keeping cart
10. Navigate between multiple pages
11. Verify cart never lost

#### Expected Outcomes
- [ ] Cart persists across all page navigations
- [ ] Cart never lost when clicking links
- [ ] Cart count always visible in header
- [ ] Can add more items without losing existing items
- [ ] Cart remains consistent

#### Success Criteria
✅ Cart persists during site navigation  
✅ No loss of cart data  

---

### Scenario 11: Cart Persistence on Browser Closure (Session/Cookies)

**Objective**: Verify cart behavior when browser closes/reopens.

#### Steps
1. Add items to cart
2. Note cart contents
3. Close browser tab/window completely
4. Reopen application in new tab/window
5. Check if cart is still populated
6. Note: Behavior depends on implementation:
   - Guest users: Cart may reset (expected)
   - Logged-in users: Cart should persist (database-backed)

#### Expected Outcomes
- [ ] For guest users: Cart resets (acceptable per design)
- [ ] For logged-in users: Cart persists
- [ ] If persisted, items match exactly
- [ ] No data corruption

#### Success Criteria
✅ Cart behavior is consistent with design  
✅ No unexpected data loss  

---

### Scenario 12: Cart Item Quantity Limits

**Objective**: Verify system enforces stock/quantity limits.

#### Steps
1. Add product to cart
2. Try adding quantity exceeding stock (e.g., stock is 10, try adding 15)
3. Observe response:
   - Warning message appears
   - Quantity adjusted to stock limit
   - Or error preventing addition
4. Try negative or zero quantity
5. Verify prevented with message
6. Try non-numeric input
7. Verify prevented or converted to number

#### Expected Outcomes
- [ ] Cannot add more than stock quantity
- [ ] Cannot add zero quantity
- [ ] Cannot add negative quantity
- [ ] Cannot add non-numeric values
- [ ] Clear error messages for each case
- [ ] Input validation prevents invalid data

#### Success Criteria
✅ Quantity limits enforced  
✅ Validation messages are clear  

---

### Scenario 13: Cart Summary Calculations

**Objective**: Verify all cart calculations are accurate.

#### Steps
1. Add known products with known prices:
   - Product A: $10.00 x 2 = $20.00
   - Product B: $25.00 x 1 = $25.00
   - Product C: $15.00 x 3 = $45.00
2. Manually calculate expected totals
3. Verify cart shows:
   - Subtotal: $90.00
   - Discount: $0.00 (if none applied)
   - Shipping: Not shown at this stage (correct)
   - Tax: Not shown at this stage (correct)
   - Total: $90.00
4. Apply discount code if available (e.g., "SAVE10")
5. Verify discount calculated correctly
6. Verify new total reflects discount

#### Expected Outcomes
- [ ] Subtotal is accurate sum of all line totals
- [ ] Each line total is quantity × price
- [ ] All calculations use correct precision (2 decimal places)
- [ ] Rounding is consistent (round half up)
- [ ] Discount calculated correctly if applied
- [ ] Final total is subtotal - discount

#### Success Criteria
✅ All calculations accurate  
✅ No rounding errors  
✅ Discount application correct  

#### Calculation Breakdown
| Item | Price | Qty | Subtotal |
|------|-------|-----|----------|
| A | $10.00 | 2 | $20.00 |
| B | $25.00 | 1 | $25.00 |
| C | $15.00 | 3 | $45.00 |
| **SUBTOTAL** | | | **$90.00** |
| Discount (10%) | | | **-$9.00** |
| **TOTAL** | | | **$81.00** |

---

### Scenario 14: Discount Code Application

**Objective**: Verify discount codes can be applied to cart.

#### Prerequisites
- Discount code configured in admin (e.g., "SAVE10" for 10% off)
- Code is valid and active

#### Steps
1. Add items to cart with subtotal > $50
2. Locate discount code input field (typically bottom of cart)
3. Enter discount code: "SAVE10"
4. Click "Apply Coupon" or "Apply Discount"
5. Verify:
   - Code is accepted
   - Discount amount calculated and displayed
   - Total updates to reflect discount
   - Confirmation message appears
6. Verify discount persists when:
   - Updating quantities
   - Adding more items
   - Navigating away and back to cart
7. Test invalid code: "INVALID123"
8. Verify error message appears
9. Try using expired/inactive code
10. Verify appropriate error

#### Expected Outcomes
- [ ] Valid discount code is accepted
- [ ] Discount amount calculated correctly
- [ ] Discount displays as line item in cart
- [ ] Cart total reflects discount
- [ ] Discount persists until removed
- [ ] Invalid codes show error message
- [ ] Error messages are clear and helpful
- [ ] Invalid code doesn't affect cart total

#### Success Criteria
✅ Valid discounts applied correctly  
✅ Invalid discounts rejected  
✅ Calculations are accurate  

---

### Scenario 15: Mobile Cart Experience

**Objective**: Verify shopping cart is fully functional on mobile.

#### Steps
1. Activate mobile viewport (375x812)
2. Add items to cart from mobile
3. Navigate to cart page on mobile
4. Verify layout adapts:
   - Products display in mobile-friendly format
   - Quantity input is accessible
   - Buttons are easily tappable (44px+)
   - No horizontal scrolling required
5. Test quantity update on mobile
6. Test item removal on mobile
7. Test discount code entry on mobile
8. Verify Continue Shopping and Checkout buttons work

#### Expected Outcomes
- [ ] Cart layout responsive on mobile
- [ ] All functions accessible on mobile
- [ ] Touch targets are >= 44px
- [ ] No horizontal scrolling
- [ ] Readable without zooming
- [ ] Images scale appropriately
- [ ] Forms easily fillable

#### Success Criteria
✅ Mobile cart experience is usable  
✅ All functions work on mobile  

---

## Common Issues and Troubleshooting

### Issue: Cart Count Not Updating
- **Cause**: JavaScript disabled or AJAX request failing
- **Check**: Enable JavaScript, clear cache, check console errors
- **Expected**: Cart count should update immediately after add

### Issue: Prices Not Matching
- **Cause**: Product price changed in admin after initial cart session
- **Check**: Verify product current price in admin
- **Expected**: Cart should show price at time of addition

### Issue: Quantity Change Not Persisting
- **Cause**: Database update failing silently
- **Check**: Check database logs, verify update query
- **Expected**: Changes should persist on page refresh

---

## Test Execution Summary

**Tester Name**: _____________________  
**Test Date**: _____________________  
**Browser**: _____________________ Version: _____  

### Test Results

| Scenario | Status | Issues | Notes |
|----------|--------|--------|-------|
| 1. Add Single Item | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 2. Custom Quantity | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 3. Multiple Products | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 4. Duplicate Addition | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 5. View Cart Page | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 6. Update Quantity | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 7. Remove Item | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 8. Clear Cart | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 9. Persistence Refresh | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 10. Persistence Navigation | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 11. Persistence Closure | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 12. Quantity Limits | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 13. Calculations | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 14. Discount Code | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 15. Mobile | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |

### Overall Assessment
- [ ] **PASS** - All scenarios completed successfully
- [ ] **FAIL** - Issues found (see issue log)
- [ ] **CONDITIONAL PASS** - Minor issues, not blocking

---

**Workflow Sign-Off**: _______________  
**Date**: _______________  
