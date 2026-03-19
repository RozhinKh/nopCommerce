# Task 36: Customer Account Workflow - Detailed Test Scenarios

**Workflow**: Customer Account (Registration, Login, Profile, Orders)  
**Test Phase**: Smoke Testing - Critical User Workflows  
**Target Component**: CustomerController, AccountController  
**Priority**: HIGH

---

## Workflow Overview

The Customer Account workflow allows users to:
1. Register new customer accounts
2. Login with credentials
3. View account dashboard
4. Manage profile information
5. Manage saved addresses
6. View order history
7. Change password
8. Logout

---

## Test Environment Setup

### Prerequisites
- Email service configured for confirmations
- Database ready for new user accounts
- No restrictions on registrations

### Test Data
```
New Account Registration:
Email: test.account.36@example.com (unique)
Password: TestPassword123!
First Name: Test
Last Name: Customer
Phone: 555-0100

Existing Account (if available):
Email: existing@example.com
Password: ExistingPass123!
```

---

## Detailed Test Scenarios

### Scenario 1: Access Registration Page

**Objective**: Verify registration page is accessible and displays correctly.

#### Steps
1. Navigate to application home page
2. Locate "Register" or "Create Account" link in header/footer
3. Click to navigate to registration page
4. Verify page loads and displays registration form

#### Expected Outcomes
- [ ] Registration link visible and clickable
- [ ] Registration page loads without errors
- [ ] Form displays with input fields
- [ ] Page title indicates registration

#### Success Criteria
✅ Registration page accessible

---

### Scenario 2: Register New Account with Valid Data

**Objective**: Verify new customer accounts can be created.

#### Steps
1. From registration page, fill form:
   - First Name: "Test"
   - Last Name: "Customer"
   - Email: "test.account.36@example.com"
   - Password: "TestPassword123!"
   - Confirm Password: "TestPassword123!"
   - Accept terms: Check if required
2. Click "Register" button
3. Observe response:
   - [ ] Success message appears
   - [ ] Logged in automatically OR
   - [ ] Email confirmation required message
4. If confirmation required, verify email inbox
5. Click confirmation link in email
6. Verify account activated

#### Expected Outcomes
- [ ] Account created successfully
- [ ] Confirmation message or email
- [ ] Account usable after registration
- [ ] Customer logged in or can login

#### Success Criteria
✅ New account created successfully

---

### Scenario 3: Registration Form Validation

**Objective**: Verify form validation prevents invalid data.

#### Steps
1. Try registering without filling form
2. Verify error message for each empty required field
3. Enter mismatched passwords
4. Verify error: "Passwords don't match"
5. Try registering with existing email
6. Verify error: "Email already registered"
7. Enter invalid email format
8. Verify email validation error
9. Try short password
10. Verify password complexity validation (if applicable)
11. Fill form correctly and submit

#### Expected Outcomes
- [ ] Required fields validated
- [ ] Password match validation
- [ ] Email uniqueness validated
- [ ] Email format validated
- [ ] Password strength validated (if applicable)
- [ ] Error messages are clear
- [ ] Valid data accepted

#### Success Criteria
✅ Form validation works correctly

---

### Scenario 4: Registration Email Confirmation

**Objective**: Verify confirmation email process works.

#### Steps
1. Register new account
2. Verify account status is "pending" or "inactive"
3. Check email inbox for confirmation email
4. Open confirmation email
5. Click confirmation link
6. Verify account activated
7. Try logging in with account
8. Verify login successful

#### Expected Outcomes
- [ ] Confirmation email received
- [ ] Email contains unique confirmation link
- [ ] Clicking link activates account
- [ ] Account can be used after confirmation
- [ ] Expired confirmation handled gracefully

#### Success Criteria
✅ Email confirmation works correctly

---

### Scenario 5: Customer Login with Valid Credentials

**Objective**: Verify login with correct credentials.

#### Steps
1. Navigate to login page
2. Enter email: "test.account.36@example.com"
3. Enter password: "TestPassword123!"
4. Click "Login" button
5. Observe response:
   - [ ] Success message appears
   - [ ] Redirected to dashboard or home page
   - [ ] Customer name visible in header
   - [ ] Login link replaced with customer menu

#### Expected Outcomes
- [ ] Login successful
- [ ] Logged-in state confirmed in UI
- [ ] Session established
- [ ] Can access account features

#### Success Criteria
✅ Login works with valid credentials

---

### Scenario 6: Login with Invalid Credentials

**Objective**: Verify rejection of invalid login attempts.

#### Steps
1. Enter valid email, wrong password
2. Click login
3. Verify error message (generic, not revealing which field wrong)
4. Verify still on login page
5. Try non-existent email, any password
6. Verify error message
7. Verify account not accessible

#### Expected Outcomes
- [ ] Invalid login rejected
- [ ] Error message displays (generic for security)
- [ ] Not logged in
- [ ] Cannot proceed without valid credentials
- [ ] Error doesn't reveal valid/invalid email

#### Success Criteria
✅ Invalid logins rejected securely

---

### Scenario 7: Account Lockout on Failed Attempts

**Objective**: Verify account lockout after multiple failed attempts (if configured).

#### Steps
1. Try logging in with wrong password 3+ times
2. Observe response:
   - [ ] Account locked message appears (if configured)
   - [ ] OR login continues to allow attempts (less secure)
3. If locked, verify unlock method (email link, time-based, etc.)
4. Unlock account
5. Login with correct password
6. Verify successful

#### Expected Outcomes
- [ ] Account lockout mechanism (if configured)
- [ ] Clear lockout message
- [ ] Unlock method available
- [ ] Account can be unlocked and reused

#### Success Criteria
✅ Account lockout handled appropriately

---

### Scenario 8: Customer Dashboard

**Objective**: Verify dashboard displays after login.

#### Steps
1. Login with valid credentials
2. Verify redirected to dashboard or home
3. Navigate to "My Account" or "Dashboard"
4. Verify displays:
   - [ ] Customer name
   - [ ] Email address
   - [ ] Recent orders (if any)
   - [ ] Quick action buttons (profile, addresses, orders, wishlist, etc.)
   - [ ] Account menu navigation
5. Click on different account sections

#### Expected Outcomes
- [ ] Dashboard loads correctly
- [ ] All customer info displayed
- [ ] Navigation links functional
- [ ] No errors or missing data

#### Success Criteria
✅ Dashboard displays correctly

---

### Scenario 9: View/Edit Profile

**Objective**: Verify customer can view and edit profile information.

#### Steps
1. From dashboard, click "Edit Profile" or "Account Information"
2. Verify form displays with:
   - [ ] First Name (current value shown)
   - [ ] Last Name (current value shown)
   - [ ] Email (current value shown)
   - [ ] Phone (if applicable)
   - [ ] Date of Birth (if applicable)
   - [ ] Company (if applicable)
   - [ ] Gender (if applicable)
3. Modify one field (e.g., phone: "555-0100" → "555-0200")
4. Click "Save" or "Update"
5. Verify success message
6. Reload page
7. Verify changes persisted
8. Go back and change another field
9. Verify multiple edits persist

#### Expected Outcomes
- [ ] Profile form displays current values
- [ ] Form accepts input changes
- [ ] Changes save successfully
- [ ] Changes persist on reload
- [ ] No data loss
- [ ] Success message appears

#### Success Criteria
✅ Profile editing works correctly

---

### Scenario 10: Change Password

**Objective**: Verify password can be changed securely.

#### Steps
1. From account settings, click "Change Password"
2. Verify form displays:
   - [ ] Current Password field
   - [ ] New Password field
   - [ ] Confirm New Password field
3. Enter:
   - Current Password: "TestPassword123!"
   - New Password: "NewPassword456!"
   - Confirm New Password: "NewPassword456!"
4. Click "Save" or "Update"
5. Verify success message
6. Logout
7. Attempt login with old password
8. Verify login fails
9. Login with new password
10. Verify login successful

#### Expected Outcomes
- [ ] Password change form available
- [ ] Current password verified
- [ ] New password stored
- [ ] Old password no longer works
- [ ] New password works
- [ ] Success message displayed

#### Success Criteria
✅ Password change works correctly

---

### Scenario 11: Manage Saved Addresses

**Objective**: Verify customers can save and manage multiple addresses.

#### Steps
1. From dashboard, go to "Addresses" section
2. Verify list (empty if first time)
3. Click "Add New Address"
4. Fill address form with test data
5. Click "Save"
6. Verify address appears in list
7. Click "Edit" on address
8. Change city name
9. Save
10. Verify change persisted
11. Click "Delete" on address
12. Confirm deletion
13. Verify address removed from list

#### Expected Outcomes
- [ ] Can add new addresses
- [ ] Can view all saved addresses
- [ ] Can edit address information
- [ ] Can delete addresses
- [ ] Changes persist correctly
- [ ] No errors

#### Success Criteria
✅ Address management works correctly

---

### Scenario 12: Set Default Address

**Objective**: Verify customer can set default billing/shipping addresses.

#### Steps
1. From addresses section, add 2+ addresses
2. Locate option to set as "Default Billing" or "Default Shipping"
3. Click to set one as default
4. Verify selection marked/highlighted
5. During checkout, verify default address pre-selected
6. Change default address
7. Verify new default pre-selected in checkout

#### Expected Outcomes
- [ ] Can mark address as default
- [ ] Default address shown in checkout
- [ ] Can change default
- [ ] System respects default preference

#### Success Criteria
✅ Default address setting works

---

### Scenario 13: View Order History

**Objective**: Verify customer can view past orders.

#### Steps
1. After completing purchase (from checkout workflow)
2. Login to customer account
3. Navigate to "My Orders" or "Order History"
4. Verify order appears in list:
   - [ ] Order number
   - [ ] Order date
   - [ ] Order status
   - [ ] Order total
   - [ ] View Details link
5. Click "View Details"
6. Verify order detail page shows:
   - [ ] All items ordered
   - [ ] Quantities and prices
   - [ ] Shipping address
   - [ ] Order total
   - [ ] Order status
   - [ ] Payment status

#### Expected Outcomes
- [ ] All orders displayed
- [ ] Order info accurate
- [ ] Detail page complete
- [ ] No missing information

#### Success Criteria
✅ Order history accessible and accurate

---

### Scenario 14: Reorder from Order History

**Objective**: Verify customers can quickly reorder previous purchases.

#### Steps
1. From order history, locate an order
2. Click "Reorder" button (if available)
3. Verify items from order added to new cart
4. Go to cart to confirm
5. Verify all items from previous order present
6. Proceed through checkout

#### Expected Outcomes
- [ ] Reorder button available
- [ ] Previous order items added to cart
- [ ] Quantities match original
- [ ] Prices may be current (not original)
- [ ] Can proceed through checkout

#### Success Criteria
✅ Reorder functionality works

---

### Scenario 15: Logout

**Objective**: Verify customer can logout securely.

#### Steps
1. While logged in, locate "Logout" or "Sign Out" link
2. Click logout
3. Verify redirected to home or login page
4. Verify customer name no longer visible in header
5. Try accessing account page directly
6. Verify redirected to login
7. Verify session cleared (no session cookies in console)

#### Expected Outcomes
- [ ] Logout button available
- [ ] Click logout completes successfully
- [ ] Logged-out state confirmed in UI
- [ ] Cannot access account without logging in again
- [ ] Session properly cleared

#### Success Criteria
✅ Logout works securely

---

### Scenario 16: Password Reset (Forgot Password)

**Objective**: Verify password reset for lost passwords.

#### Steps
1. From login page, click "Forgot Password"
2. Enter email: "test.account.36@example.com"
3. Click "Send Reset Link"
4. Verify message: "Check your email for reset instructions"
5. Check email inbox
6. Click password reset link in email
7. Verify reset form appears
8. Enter new password: "ResetPassword789!"
9. Confirm password
10. Click "Reset Password"
11. Verify success message
12. Login with new password
13. Verify login successful

#### Expected Outcomes
- [ ] Forgot password link available
- [ ] Reset email sent
- [ ] Reset link valid and functional
- [ ] Password can be reset
- [ ] New password works for login
- [ ] Old password no longer works

#### Success Criteria
✅ Password reset works correctly

---

### Scenario 17: Account on Mobile

**Objective**: Verify account functionality on mobile.

#### Steps
1. Activate mobile viewport (375x812)
2. Navigate to login page
3. Login on mobile
4. Verify dashboard displays correctly
5. Access profile edit on mobile
6. Verify forms are mobile-friendly
7. Edit profile on mobile
8. Save changes
9. Access order history on mobile
10. Verify all account features work on mobile

#### Expected Outcomes
- [ ] Login works on mobile
- [ ] Dashboard mobile-optimized
- [ ] Forms easily fillable
- [ ] All features accessible
- [ ] Touch targets >= 44px
- [ ] No horizontal scrolling

#### Success Criteria
✅ Account features work on mobile

---

## Test Execution Summary

**Tester Name**: _____________________  
**Test Date**: _____________________  

| Scenario | Status | Issues | Notes |
|----------|--------|--------|-------|
| 1. Registration Page | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 2. Create Account | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 3. Form Validation | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 4. Email Confirmation | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 5. Valid Login | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 6. Invalid Login | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 7. Account Lockout | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 8. Dashboard | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 9. Edit Profile | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 10. Change Password | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 11. Manage Addresses | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 12. Default Address | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 13. Order History | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 14. Reorder | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 15. Logout | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 16. Password Reset | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 17. Mobile Account | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |

### Overall Assessment
- [ ] **PASS** - All scenarios passed
- [ ] **FAIL** - Issues found
- [ ] **CONDITIONAL PASS** - Minor issues

---

**Workflow Sign-Off**: _______________  
**Date**: _______________  
