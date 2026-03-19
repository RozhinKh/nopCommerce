# Task 36: Checkout Process Workflow - Detailed Test Scenarios

**Workflow**: Checkout Process (Addresses, Shipping, Payment, Confirmation)  
**Test Phase**: Smoke Testing - Critical User Workflows  
**Target Component**: CheckoutController, CheckoutModel  
**Priority**: CRITICAL

---

## Workflow Overview

The Checkout Process workflow allows customers to:
1. Initiate checkout from cart
2. Enter/select billing address
3. Enter/select shipping address
4. Select shipping method
5. Select payment method
6. Enter payment details
7. Review order summary
8. Place order and receive confirmation

---

## Test Environment Setup

### Prerequisites
- Shopping Cart tests completed
- Cart contains items ($50+ recommended)
- Payment gateway configured (sandbox mode)
- Address validation (optional, note if not available)
- Email service configured

### Test Data
```
Test Customer:
Email: test.customer.task36@example.com
Password: TestPass123!

Billing Address:
Name: John Test
Email: test.customer.task36@example.com
Phone: 555-0123
Address: 123 Test St
City: Test City
State: CA
ZIP: 90001
Country: United States

Shipping Address (different):
Name: Jane Test
Email: test.customer.task36@example.com
Phone: 555-0124
Address: 456 Sample Ave
City: Sample Town
State: NY
ZIP: 10001
Country: United States

Test Credit Card (Sandbox):
Number: 4111111111111111
Exp: 12/25
CVV: 123
Name: Test User
```

---

## Detailed Test Scenarios

### Scenario 1: Initiate Checkout

**Objective**: Verify checkout can be started from shopping cart.

#### Steps
1. Add items to cart ($50+)
2. Navigate to cart page
3. Verify "Proceed to Checkout" button present
4. Click button
5. Verify checkout process begins
6. Observe page/step that displays

#### Expected Outcomes
- [ ] Checkout button visible and enabled
- [ ] Click navigates to checkout flow
- [ ] First step displays (guest vs login or address entry)
- [ ] No errors

#### Success Criteria
✅ Checkout process initiates successfully

---

### Scenario 2: Guest vs. Registered Checkout

**Objective**: Verify both guest and registered checkout options available.

#### Steps
1. Start checkout as not logged-in user
2. Verify options presented:
   - [ ] Login with existing account
   - [ ] Guest checkout
3. Select guest checkout
4. Proceed through checkout
5. Test again by logging in before checkout
6. Verify authenticated user checkout experience
7. Verify user email/info pre-populated if logged in

#### Expected Outcomes
- [ ] Both checkout paths available
- [ ] Guest checkout allows completion without login
- [ ] Logged-in user info is available for selection
- [ ] Neither path blocks checkout completion

#### Success Criteria
✅ Both checkout paths work correctly

---

### Scenario 3: Billing Address Entry

**Objective**: Verify billing address form collects all required information.

#### Steps
1. In checkout, locate billing address step
2. Verify form contains fields:
   - [ ] First Name
   - [ ] Last Name
   - [ ] Email
   - [ ] Phone (optional/required per config)
   - [ ] Address Line 1
   - [ ] Address Line 2 (optional)
   - [ ] City
   - [ ] State/Province (dropdown or text)
   - [ ] Postal Code / ZIP
   - [ ] Country (dropdown)
3. Fill form with valid test data
4. Click "Continue" / "Next" / "Save Address"
5. Verify submission succeeds
6. Observe progression to next step

#### Expected Outcomes
- [ ] All required fields present
- [ ] Form accepts valid data
- [ ] Address saved or passed to next step
- [ ] Required field validation
- [ ] No errors on submit

#### Success Criteria
✅ Billing address collected successfully

---

### Scenario 4: Address Validation

**Objective**: Verify address form validates correctly.

#### Steps
1. Try submitting blank form
2. Verify error message for each required field
3. Enter invalid email
4. Verify email validation error
5. Enter invalid zip code format
6. Verify zip validation (if implemented)
7. Leave optional fields blank
8. Verify form still submits
9. Enter valid data
10. Verify form accepts and proceeds

#### Expected Outcomes
- [ ] Required fields enforced
- [ ] Email format validated
- [ ] Postal code format validated (if applicable)
- [ ] Error messages are clear
- [ ] Optional fields truly optional
- [ ] Valid data accepted

#### Success Criteria
✅ Address validation works correctly

---

### Scenario 5: Use Same Address for Shipping

**Objective**: Verify "Use same as billing" option for shipping address.

#### Steps
1. Complete billing address entry
2. Look for shipping address step
3. Verify checkbox "Use billing address as shipping"
4. Check the checkbox
5. Verify shipping form disappears or auto-fills
6. Click "Continue" / "Next"
7. Verify both addresses recorded as same
8. Proceed to shipping method

#### Expected Outcomes
- [ ] Checkbox available
- [ ] Checking auto-fills shipping from billing
- [ ] No second address form needed
- [ ] Checkout proceeds successfully
- [ ] Backend records both addresses same

#### Success Criteria
✅ "Use same address" option works

---

### Scenario 6: Separate Shipping Address

**Objective**: Verify different shipping address can be entered.

#### Steps
1. Complete billing address
2. Uncheck "Use same address" (if previously checked)
3. Enter different shipping address:
   - Name: Jane Test
   - Address: 456 Sample Ave
   - City: Sample Town
   - ZIP: 10001
4. Click "Continue"
5. Verify both addresses recorded
6. Proceed through checkout
7. On review page, verify both addresses display correctly

#### Expected Outcomes
- [ ] Separate address form available
- [ ] Different address accepted
- [ ] Both addresses saved correctly
- [ ] Review page shows both addresses
- [ ] Correct address used for shipping (not billing)

#### Success Criteria
✅ Different shipping address accepted and used

---

### Scenario 7: Shipping Method Selection

**Objective**: Verify shipping methods display and can be selected.

#### Steps
1. After address entry, reach shipping method step
2. Verify list of shipping methods:
   - [ ] Standard Shipping (e.g., 5-7 days, $5.99)
   - [ ] Express Shipping (e.g., 2-3 days, $15.99)
   - [ ] Overnight (e.g., 1 day, $29.99)
3. Select "Express Shipping"
4. Verify selection is marked
5. Click "Continue"
6. Verify cost is added to order total
7. Go back and change to "Standard"
8. Verify cost updates

#### Expected Outcomes
- [ ] All shipping methods display
- [ ] Each shows: name, time estimate, cost
- [ ] Selection updates order total
- [ ] Can change selection
- [ ] Total updates accurately
- [ ] Selected method remembered

#### Success Criteria
✅ Shipping method selection works correctly
✅ Costs calculated accurately

---

### Scenario 8: Payment Method Selection

**Objective**: Verify payment method selection options.

#### Steps
1. After shipping, reach payment method step
2. Verify available payment methods:
   - [ ] Credit Card
   - [ ] PayPal (if configured)
   - [ ] Other methods (if configured)
3. Select "Credit Card"
4. Verify payment form displays:
   - [ ] Card Number field
   - [ ] Expiration date fields
   - [ ] CVV field
   - [ ] Cardholder name
5. Verify form does not pre-fill sensitive data
6. Test changing payment method
7. Verify form updates for new method

#### Expected Outcomes
- [ ] Multiple payment methods available
- [ ] Form matches selected method
- [ ] No sensitive data pre-filled
- [ ] Can change payment method
- [ ] Selection persists until changed

#### Success Criteria
✅ Payment method selection works

---

### Scenario 9: Payment Information Entry

**Objective**: Verify payment details can be entered securely.

#### Steps
1. On payment information step
2. Enter test credit card:
   - Number: 4111111111111111
   - Expiration: 12/25
   - CVV: 123
   - Name: Test User
3. Verify form accepts all fields
4. Verify form uses secure input (bullets for card number)
5. Try invalid card number (e.g., 1234567890)
6. Verify error if validation present
7. Re-enter valid test card

#### Expected Outcomes
- [ ] All payment fields accept input
- [ ] Card number field masks input (shows bullets)
- [ ] No sensitive data logged in console
- [ ] Validation present (optional but good)
- [ ] Valid test card accepted

#### Success Criteria
✅ Payment entry secure and functional

---

### Scenario 10: Order Review

**Objective**: Verify complete order review before final confirmation.

#### Steps
1. After all steps, reach order review page
2. Verify displays:
   - [ ] All items with quantities and prices
   - [ ] Subtotal
   - [ ] Shipping method and cost
   - [ ] Tax (if applicable)
   - [ ] Discount (if applied)
   - [ ] Grand Total
   - [ ] Billing address
   - [ ] Shipping address
   - [ ] Payment method (no card details)
3. Verify all data is correct
4. Verify edit links for:
   - [ ] Edit Cart Items
   - [ ] Edit Billing Address
   - [ ] Edit Shipping Address
   - [ ] Edit Shipping Method
   - [ ] Edit Payment Method

#### Expected Outcomes
- [ ] All order information displays
- [ ] All data accurate and complete
- [ ] Edit links present and functional
- [ ] No sensitive payment details shown
- [ ] Layout is clear and professional

#### Success Criteria
✅ Order review page complete and accurate

---

### Scenario 11: Edit Order Details from Review

**Objective**: Verify order details can be edited from review page.

#### Steps
1. From review page, click "Edit Cart Items"
2. Verify cart page opens with items
3. Change quantity of one item
4. Return to review
5. Verify item quantity updated in review
6. Verify totals updated
7. Repeat for address and shipping method edits
8. Verify each change reflects in review totals

#### Expected Outcomes
- [ ] Edit links navigate to correct pages
- [ ] Changes made are saved
- [ ] Return to review shows updated info
- [ ] Totals recalculate correctly
- [ ] Can make multiple edits

#### Success Criteria
✅ Order editing from review works

---

### Scenario 12: Place Order with Test Payment

**Objective**: Verify order can be placed successfully.

#### Steps
1. From order review page, click "Place Order"
2. Observe loading spinner/message
3. Wait for payment processing (may take 2-5 seconds)
4. Verify one of:
   - [ ] Success page displays with confirmation
   - [ ] Payment form reappears with error (for failed test card)
5. If successful:
   - [ ] Order number displays
   - [ ] Confirmation message shows
   - [ ] Order details summary displays
   - [ ] Next step instructions shown (check email, account, etc.)

#### Expected Outcomes
- [ ] Order processes without errors
- [ ] Success page displays with confirmation
- [ ] Order number generated and displayed
- [ ] Confirmation message is clear and helpful
- [ ] No HTTP 500 errors

#### Success Criteria
✅ Order placement successful
✅ Confirmation received

---

### Scenario 13: Order Confirmation Email

**Objective**: Verify confirmation email sent.

#### Steps
1. After order completion, check email inbox
2. Search for email from store address
3. Wait up to 5 minutes if not immediate
4. Open confirmation email
5. Verify email contains:
   - [ ] Order number matches confirmation page
   - [ ] Order date/time
   - [ ] All items with quantities
   - [ ] Prices and total
   - [ ] Shipping address
   - [ ] Payment method (masked)
   - [ ] Delivery estimate
   - [ ] Order tracking link (if available)
   - [ ] Contact info for questions
6. Verify email formatting is professional
7. Verify all links are functional

#### Expected Outcomes
- [ ] Confirmation email received
- [ ] Email contains complete order info
- [ ] Order number matches
- [ ] All prices correct
- [ ] Professional formatting
- [ ] Links functional

#### Success Criteria
✅ Confirmation email sent and complete

---

### Scenario 14: Order in Customer Account

**Objective**: Verify completed order appears in customer account.

#### Steps
1. Log in with customer account used for order
2. Navigate to "My Orders"
3. Verify order appears in list:
   - [ ] Order number
   - [ ] Order date
   - [ ] Order status (likely "Pending" or "Processing")
   - [ ] Order total
4. Click order to view details
5. Verify all order information displays
6. Verify status is trackable

#### Expected Outcomes
- [ ] Order appears immediately in account
- [ ] All order info accurate
- [ ] Can view full order details
- [ ] Order status is appropriate
- [ ] Order number matches confirmation

#### Success Criteria
✅ Order appears in customer account

---

### Scenario 15: Failed Payment Handling

**Objective**: Verify graceful handling of payment failures.

#### Steps
1. Start new checkout with test cart
2. Complete all steps to payment
3. Use invalid/declined test card: 4000000000000002
4. Attempt payment
5. Observe response:
   - [ ] Payment declined message appears
   - [ ] Clear error message displayed
   - [ ] Payment form reappears for retry
   - [ ] Cart items are still in cart
   - [ ] No duplicate order created
6. Enter valid test card: 4111111111111111
7. Complete payment successfully

#### Expected Outcomes
- [ ] Payment failure is gracefully handled
- [ ] Clear error message (not technical)
- [ ] Customer can retry
- [ ] No partial/duplicate orders
- [ ] Cart data not lost
- [ ] Can proceed after retry

#### Success Criteria
✅ Failed payments handled gracefully
✅ No orphaned orders created

---

### Scenario 16: Checkout on Mobile

**Objective**: Verify checkout works on mobile devices.

#### Steps
1. Activate mobile viewport (375x812)
2. Add items to cart
3. Proceed through entire checkout on mobile
4. Verify at each step:
   - [ ] Form fields are accessible
   - [ ] Touch targets are >= 44px
   - [ ] No horizontal scrolling
   - [ ] Text is readable
   - [ ] Images scale appropriately
   - [ ] Navigation is clear
5. Complete order on mobile

#### Expected Outcomes
- [ ] All checkout steps function on mobile
- [ ] Forms easily fillable on mobile
- [ ] Touch targets are appropriately sized
- [ ] No layout issues
- [ ] Order completes successfully

#### Success Criteria
✅ Mobile checkout experience is usable
✅ Order can be completed on mobile

---

## Test Execution Summary

**Tester Name**: _____________________  
**Test Date**: _____________________  

| Scenario | Status | Issues | Notes |
|----------|--------|--------|-------|
| 1. Initiate Checkout | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 2. Guest vs Registered | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 3. Billing Address | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 4. Address Validation | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 5. Same Address | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 6. Different Shipping | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 7. Shipping Method | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 8. Payment Method | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 9. Payment Entry | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 10. Order Review | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 11. Edit Order | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 12. Place Order | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 13. Confirmation Email | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 14. Order in Account | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 15. Failed Payment | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 16. Mobile Checkout | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |

### Overall Assessment
- [ ] **PASS** - All scenarios passed
- [ ] **FAIL** - Issues found
- [ ] **CONDITIONAL PASS** - Minor issues

---

**Workflow Sign-Off**: _______________  
**Date**: _______________  
