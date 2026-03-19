# Task 41: Security Testing Framework

**Purpose**: Complete testing procedures for authentication, authorization, HTTPS, and CSRF  
**Audience**: QA Engineers, Security Testers, Developers  
**Duration**: 2-3 hours for complete framework  
**Scope**: All security aspects mentioned in Task 41

---

## 📋 Table of Contents

1. [Authentication Cookie Testing](#authentication-cookie-testing)
2. [Authorization Testing](#authorization-testing)
3. [HTTPS Configuration Testing](#https-configuration-testing)
4. [CSRF Protection Testing](#csrf-protection-testing)
5. [Cookie Encryption Testing](#cookie-encryption-testing)
6. [Integration Test Scenarios](#integration-test-scenarios)
7. [Test Result Documentation](#test-result-documentation)

---

## 🔐 Authentication Cookie Testing

### TC-AUTH-001: Successful Login Sets Authentication Cookie

**Objective**: Verify that successful login creates authentication cookie with proper attributes

**Preconditions**:
- Application is running
- Test user account exists with valid credentials
- Browser DevTools available
- Application not in FIPS mode (FIPS may affect algorithms)

**Test Steps**:

1. **Clear all cookies**
   ```
   DevTools → Application → Cookies → [domain] → Clear all
   Verify all cookies are gone
   ```

2. **Navigate to login page**
   ```
   URL: /login
   Verify: Login form is displayed
   ```

3. **Enter valid credentials**
   ```
   Email/Username: [valid account - see test data below]
   Password: [correct password]
   Remember Me: [depends on test variant]
   ```

4. **Submit login form**
   ```
   Action: Click Login button
   Verify: Form submits (Network tab shows POST request)
   Expected: 302 redirect to home or dashboard
   ```

5. **Verify cookie is created**
   ```
   Location: DevTools → Application → Cookies → [domain]
   Expected cookie:
   - Name: NOPCOMMERCE.AUTH
   - Value: [encrypted string, not empty]
   - HttpOnly: ✅ (checked)
   - Secure: ✅ (checked if HTTPS, unchecked if HTTP)
   - SameSite: Lax
   - Expires: ~30 days from now
   - Domain: [your domain]
   - Path: /
   ```

6. **Verify user is authenticated**
   ```
   Check page content: Shows logged-in user name
   Check navigation: Shows logout link (not login link)
   Navigate to /customer/account: Should load (not redirect)
   ```

**Test Data**:
| Field | Value |
|-------|-------|
| Test User Email | admin@example.com |
| Test User Password | [password stored in test config] |
| Expected Status | Login successful, cookie set |

**Expected Result**: ✅ PASS
```
✅ Cookie NOPCOMMERCE.AUTH is created
✅ HttpOnly flag is set (prevents JavaScript access)
✅ Secure flag is set appropriately (HTTPS)
✅ SameSite is Lax (prevents CSRF)
✅ Expires time is ~30 days
✅ User is authenticated and authorized
```

**Failure Indicators**: ❌ FAIL
```
❌ Cookie not created after login
❌ Cookie missing HttpOnly flag
❌ Cookie missing Secure flag (if HTTPS expected)
❌ SameSite not set or wrong value
❌ User not authenticated (still on login page)
❌ Cookie expires immediately (wrong timeout)
```

**Remediation**:
- Check Program.cs AddCookie configuration
- Verify HTTPS certificate is installed (for Secure flag)
- Review FormsAuthenticationService SignInAsync method
- Check middleware order in ConfigurePipeline

---

### TC-AUTH-002: Logout Clears Authentication Cookie

**Objective**: Verify that logout invalidates authentication cookie

**Preconditions**:
- User is logged in
- NOPCOMMERCE.AUTH cookie exists
- Logout functionality available

**Test Steps**:

1. **Verify logged-in state**
   ```
   Page should show: User name, logout link
   Cookie: NOPCOMMERCE.AUTH should exist
   DevTools → Application → Cookies: Should be visible
   ```

2. **Navigate to logout**
   ```
   Method A: Click Logout link
   Method B: Navigate to /logout
   Expected: Request sent to logout endpoint
   Network tab: Should show POST to logout
   ```

3. **Verify logout completes**
   ```
   Expected redirect: To home page or login page
   Status code: 302 or 303 redirect
   ```

4. **Verify cookie is removed**
   ```
   DevTools → Application → Cookies
   NOPCOMMERCE.AUTH: Should NOT appear or be expired
   
   Or check Set-Cookie header in logout response:
   Network tab → logout request → Response Headers
   Should show: Set-Cookie with expires=past date
   ```

5. **Verify user is logged out**
   ```
   Page content: Should show login link, not user name
   Navigate to /admin: Should redirect to /login
   Navigate to /customer/account: Should redirect to /login
   ```

**Expected Result**: ✅ PASS
```
✅ Cookie is cleared or expired
✅ User cannot access authenticated pages
✅ User is redirected to login for protected resources
✅ Session is properly terminated
```

**Failure Indicators**: ❌ FAIL
```
❌ Cookie still exists after logout
❌ Cookie expires far in future (not cleared)
❌ User can still access protected pages after logout
❌ User identity still present in session
```

---

### TC-AUTH-003: Invalid Credentials Rejected

**Objective**: Verify that login fails with incorrect credentials

**Preconditions**:
- Login page is accessible
- No cookie before attempting login

**Test Steps**:

1. **Clear cookies**
   ```
   Ensure no NOPCOMMERCE.AUTH cookie exists
   ```

2. **Navigate to login**
   ```
   URL: /login
   Expected: Login form displayed
   ```

3. **Enter invalid credentials**
   ```
   Email/Username: test@invalid.com (non-existent)
   Password: wrongpassword123
   Click: Login
   ```

4. **Verify login fails**
   ```
   Expected: 200 response (not 302 redirect)
   Page: Should show login form again
   Error message: Should display "Invalid credentials" or similar
   ```

5. **Verify no cookie created**
   ```
   DevTools → Cookies: NOPCOMMERCE.AUTH should NOT exist
   User should not be authenticated
   Navigation: Logout link should not appear
   ```

**Expected Result**: ✅ PASS
```
✅ Login is rejected
✅ No authentication cookie is created
✅ User remains logged out
✅ Error message is displayed
```

---

## 🔓 Authorization Testing

### TC-AUTHZ-001: Unauthenticated Access to Protected Resource

**Objective**: Verify that unauthenticated users cannot access protected resources

**Preconditions**:
- Clear all cookies (ensure logged out)
- Admin area is protected and requires authentication
- Application running

**Test Steps**:

1. **Verify logged out**
   ```
   Clear cookies
   DevTools → Cookies: Should be empty or no auth cookie
   ```

2. **Attempt admin access**
   ```
   Navigate to: http://localhost:5000/admin
   Expected: Redirect to /login
   ```

3. **Verify redirect details**
   ```
   Network tab: First request to /admin
   Response status: 302 or 307
   Response header Location: /login?returnUrl=%2Fadmin
   
   Second request: To /login
   Response: 200 OK (login page loads)
   ```

4. **Verify return URL**
   ```
   URL in address bar: /login?returnUrl=%2Fadmin
   After login: Should redirect to /admin (not home)
   This verifies returnUrl parameter works
   ```

**Expected Result**: ✅ PASS
```
✅ Unauthenticated access is denied
✅ Redirect to /login occurs
✅ returnUrl parameter is preserved
✅ After login, user goes to original URL
```

**Failure Indicators**: ❌ FAIL
```
❌ Can access /admin without login
❌ No redirect to login page
❌ returnUrl parameter not working
```

---

### TC-AUTHZ-002: Non-Admin Cannot Access Admin Area

**Objective**: Verify role-based authorization blocking non-admin users

**Preconditions**:
- Non-admin test account exists (e.g., registered customer)
- Admin area requires "Administrators" role
- Both accounts have correct roles in database

**Test Steps**:

1. **Login as non-admin**
   ```
   Navigate to: /login
   Email: customer@example.com
   Password: [correct password]
   Submit: Login
   Expected: Logged in as regular customer
   ```

2. **Attempt admin access**
   ```
   Navigate to: /admin
   Expected: Access denied (no redirect)
   
   Possible responses:
   - 403 Forbidden status
   - Redirect to /access-denied
   - Redirect to home page
   - Show error message
   ```

3. **Verify in Network tab**
   ```
   Request to /admin includes:
   - Cookie: NOPCOMMERCE.AUTH=[valid customer cookie]
   - User is authenticated (cookie is valid)
   
   But response is:
   - 403 Forbidden, or
   - 302 redirect to /access-denied
   
   This proves authorization (not authentication) is blocking
   ```

4. **Try other admin functions**
   ```
   Attempt: /admin/product/list
   Attempt: /admin/customer/list
   Attempt: /admin/dashboard
   Expected: All blocked
   ```

5. **Login as admin and verify access**
   ```
   Logout
   Login with admin account: admin@example.com
   Navigate to: /admin
   Expected: Admin dashboard loads successfully (200 OK)
   ```

**Expected Result**: ✅ PASS
```
✅ Non-admin user is blocked from /admin
✅ Admin user can access /admin
✅ [Authorize(Roles = "Administrators")] is enforced
✅ Role-based authorization is working
```

---

### TC-AUTHZ-003: Admin User Can Access Admin Area

**Objective**: Verify that admin users have proper access to admin functions

**Preconditions**:
- Admin test account exists with "Administrators" role
- Database confirms role assignment
- Admin area is configured

**Test Steps**:

1. **Login as admin**
   ```
   Navigate to: /login
   Email: admin@example.com
   Password: [admin password]
   Submit: Login
   Expected: Logged in successfully
   ```

2. **Navigate to admin area**
   ```
   Click: Admin link or navigate to /admin
   Expected: Admin dashboard loads (200 OK)
   No redirect, no error
   ```

3. **Verify access to admin functions**
   ```
   Try accessing:
   - /admin/dashboard: Should work
   - /admin/product/list: Should work
   - /admin/customer/list: Should work
   - /admin/settings: Should work
   Expected: All pages load successfully
   ```

4. **Verify admin privileges**
   ```
   Check page elements:
   - Admin menu visible
   - Edit/Delete buttons visible
   - Settings accessible
   - All expected functionality available
   ```

**Expected Result**: ✅ PASS
```
✅ Admin user can access /admin
✅ All admin functions are accessible
✅ Admin menu and features are visible
✅ Authorization grants proper access
```

---

### TC-AUTHZ-004: Vendor User Restricted to Vendor Area

**Objective**: Verify that vendor users are restricted to vendor-specific functionality

**Preconditions**:
- Vendor test account exists with "Vendors" role
- Vendor area exists at /vendor or similar
- Admin area should be restricted from vendors

**Test Steps**:

1. **Login as vendor**
   ```
   Navigate to: /login
   Email: vendor@example.com
   Password: [vendor password]
   Submit: Login
   ```

2. **Test vendor area access**
   ```
   Navigate to: /vendor/dashboard (or your vendor URL)
   Expected: Access granted (200 OK)
   ```

3. **Test admin area denial**
   ```
   Navigate to: /admin
   Expected: Access denied (403 or redirect)
   ```

4. **Verify vendor-specific features**
   ```
   Should see: Vendor dashboard, products, orders
   Should NOT see: Admin settings, customer list, etc.
   ```

**Expected Result**: ✅ PASS
```
✅ Vendor can access /vendor area
✅ Vendor cannot access /admin area
✅ [Authorize(Roles = "Vendors")] is enforced
```

---

## 🔒 HTTPS Configuration Testing

### TC-HTTPS-001: HTTP Redirects to HTTPS

**Objective**: Verify automatic HTTP to HTTPS redirection

**Preconditions**:
- HTTPS is configured on server
- Valid SSL certificate installed
- App.UseHttpsRedirection() is configured

**Test Steps**:

1. **Prepare test**
   ```
   Clear browser cache (optional)
   Open DevTools → Network tab
   Enable "Preserve log" checkbox
   ```

2. **Attempt HTTP access**
   ```
   Type in address bar: http://yourdomain.com (not https)
   Press Enter
   ```

3. **Verify redirect**
   ```
   Network tab should show:
   
   Request 1:
   - Method: GET
   - URL: http://yourdomain.com/
   - Status: 307 Temporary Redirect (or 308 Permanent)
   - Response header: Location: https://yourdomain.com/
   
   Request 2:
   - Method: GET
   - URL: https://yourdomain.com/
   - Status: 200 OK
   - Content: Homepage HTML
   ```

4. **Verify address bar**
   ```
   Final URL: https://yourdomain.com (with 🔒 lock)
   No https errors
   No security warnings
   ```

5. **Test multiple paths**
   ```
   Try: http://yourdomain.com/products
   Try: http://yourdomain.com/admin
   Try: http://yourdomain.com/login
   Expected: All redirect to https version
   ```

**Expected Result**: ✅ PASS
```
✅ HTTP requests redirect to HTTPS
✅ Redirect status is 307 or 308 (temporary or permanent)
✅ Final response is over HTTPS
✅ Green lock icon appears in browser
```

**Failure Indicators**: ❌ FAIL
```
❌ HTTP requests do NOT redirect
❌ Page loads insecurely over HTTP
❌ No lock icon in browser
❌ Mixed content warnings in console
```

---

### TC-HTTPS-002: HSTS Header Present

**Objective**: Verify that HSTS headers are sent in responses

**Preconditions**:
- Application running on HTTPS
- HSTS middleware is configured (app.UseHsts())
- Not in development environment

**Test Steps**:

1. **Make HTTPS request**
   ```
   Navigate to: https://yourdomain.com
   DevTools → Network tab
   ```

2. **Inspect response headers**
   ```
   Click on any request
   Go to: Response Headers section
   Look for: Strict-Transport-Security
   ```

3. **Verify HSTS header**
   ```
   Expected header:
   Strict-Transport-Security: max-age=31536000; includeSubDomains; preload
   
   Header components:
   - max-age: Number of seconds (31536000 = 1 year)
   - includeSubDomains: (optional) Apply to subdomains
   - preload: (optional) Include in browser HSTS preload list
   ```

4. **Verify HSTS enforcement**
   ```
   Future requests to domain:
   - Even if user types http://, browser converts to https://
   - Based on HSTS header cached in browser
   - Duration: Based on max-age value
   ```

**Expected Result** (Production): ✅ PASS
```
✅ HSTS header is present
✅ max-age is set to reasonable value (1 year+)
✅ includeSubDomains is set
✅ Browser enforces HTTPS for duration of max-age
```

**Expected Result** (Development): ⚠️ OK
```
⚠️ HSTS might not be present (disabled in dev)
✅ HTTPS redirection still works
```

---

### TC-HTTPS-003: SSL Certificate Validation

**Objective**: Verify that SSL certificate is valid and trusted

**Preconditions**:
- HTTPS is configured
- Valid certificate installed

**Test Steps**:

1. **Click lock icon in address bar**
   ```
   In browser address bar: Find 🔒 icon
   Click on it
   Expected: Certificate info popup appears
   ```

2. **Inspect certificate details**
   ```
   Look for:
   - Issued to: yourdomain.com (matches your domain)
   - Issued by: Well-known CA (DigiCert, Let's Encrypt, etc.)
   - Valid from: Date before today
   - Valid until: Date after today (not expired)
   ```

3. **Check for warnings**
   ```
   Color of lock icon: Green (not orange, red, or grey)
   Text: "Secure" or "Connection is secure"
   NO warnings like:
   - "This site's certificate has errors"
   - "Certificate does not match domain"
   - "Certificate expired"
   ```

4. **View certificate chain**
   ```
   In details, find "Certificate path" or "Details" tab
   Should show:
   1. Your site certificate
   2. Intermediate certificate
   3. Root CA certificate (trusted)
   ```

**Expected Result**: ✅ PASS
```
✅ Certificate issued to correct domain
✅ Certificate is currently valid (not expired)
✅ Issued by trusted Certificate Authority
✅ No warnings or errors
✅ Green lock icon indicates secure connection
```

**Failure Indicators**: ❌ FAIL
```
❌ Certificate issued to different domain
❌ Certificate is expired (date before today)
❌ Certificate issued by unknown/untrusted CA
❌ Red or orange warning icon
❌ "Not secure" message
```

---

## 🛡️ CSRF Protection Testing

### TC-CSRF-001: CSRF Tokens Present in Forms

**Objective**: Verify that all POST forms include CSRF tokens

**Preconditions**:
- Application is running
- User is logged in
- Forms that modify data are accessible

**Test Steps**:

1. **Navigate to form page**
   ```
   Login to application
   Go to: Product edit form (admin) or Profile edit (customer)
   Or any form that modifies data with POST method
   ```

2. **Inspect form HTML**
   ```
   Right-click on form: Inspect Element
   Or: DevTools → Elements tab, find <form> tag
   ```

3. **Look for CSRF token field**
   ```
   Find HTML:
   <input type="hidden" 
          name="__RequestVerificationToken" 
          value="..." />
   
   Expected: Token field present in form
   Token value: Long string (30+ characters)
   ```

4. **Verify token uniqueness**
   ```
   Copy token value from this form
   Navigate to different form page
   Copy token from new form
   Expected: Tokens are different (unique)
   ```

5. **Inspect multiple forms**
   ```
   Repeat for:
   - Admin product edit
   - Admin customer edit
   - Customer profile edit
   - Any POST form
   Expected: All have __RequestVerificationToken
   ```

**Expected Result**: ✅ PASS
```
✅ All POST forms include __RequestVerificationToken
✅ Token is present as hidden input field
✅ Token values are long random strings
✅ Each form/page has unique token
```

**Failure Indicators**: ❌ FAIL
```
❌ Forms missing __RequestVerificationToken
❌ Token field is empty or placeholder
❌ Same token on different pages
❌ Token in visible input (security issue)
```

---

### TC-CSRF-002: Form Rejected Without CSRF Token

**Objective**: Verify that POST requests without valid CSRF token are rejected

**Preconditions**:
- Admin form with CSRF protection
- Logged in as admin user
- curl or Postman available (or browser console)

**Test Steps**:

1. **Get valid form token**
   ```
   Login to admin area
   Navigate to: Product edit form (or any admin form)
   Copy the __RequestVerificationToken value
   ```

2. **Prepare malicious request (without token)**
   ```
   Using curl:
   curl -X POST http://localhost:5000/admin/product/save \
     -H "Cookie: NOPCOMMERCE.AUTH=..." \
     -d "Name=TestProduct&Sku=TEST"
   
   Note: NOT including __RequestVerificationToken parameter
   ```

3. **Submit request**
   ```
   Send curl command (or Postman request)
   ```

4. **Verify rejection**
   ```
   Expected response: 400 Bad Request or 403 Forbidden
   Response body: Should contain error about invalid token
   Expected message: "Antiforgery token validation failed" or similar
   ```

5. **Verify data not saved**
   ```
   Check database or admin list
   New product should NOT exist
   Proves form was rejected, not processed
   ```

**Expected Result**: ✅ PASS
```
✅ Request rejected with 400 or 403 status
✅ Error message about invalid token
✅ Data is NOT saved/processed
✅ CSRF protection is working
```

**Failure Indicators**: ❌ FAIL
```
❌ Request accepted (200 status)
❌ Data is saved despite missing token
❌ No error about token validation
❌ CSRF vulnerability: Forms can be forged
```

---

### TC-CSRF-003: AJAX Requests Include CSRF Token

**Objective**: Verify that AJAX requests include CSRF token validation

**Preconditions**:
- Application using AJAX
- Admin area with AJAX functionality
- Browser DevTools available

**Test Steps**:

1. **Find AJAX action on page**
   ```
   Navigate to admin page with AJAX (grid, autocomplete, etc.)
   Perform AJAX action (sort, delete, save, etc.)
   DevTools → Network tab
   Filter: XHR (XMLHttpRequest)
   Expected: AJAX request appears
   ```

2. **Inspect AJAX request headers**
   ```
   Click on AJAX request in Network tab
   Go to: Request Headers section
   Look for CSRF token in:
   - Header: X-CSRF-TOKEN
   - Header: X-RequestVerificationToken
   - Or in request body as parameter
   ```

3. **Verify token presence**
   ```
   Expected: Token header present
   Header name: X-CSRF-TOKEN or similar
   Token value: Long random string (matches form token)
   ```

4. **Test with missing token**
   ```javascript
   // In browser console, make AJAX without token:
   fetch('/admin/api/save', {
       method: 'POST',
       headers: {
           'Content-Type': 'application/json'
           // DO NOT include X-CSRF-TOKEN
       },
       body: JSON.stringify({ name: 'test' })
   })
   .then(r => r.text())
   .then(d => console.log(d));
   
   Expected: 400 Bad Request
   Response: Error about invalid token
   ```

**Expected Result**: ✅ PASS
```
✅ AJAX requests include CSRF token headers
✅ Token header has correct name
✅ Token value matches form token
✅ Requests without token are rejected
```

---

## 🔐 Cookie Encryption Testing

### TC-ENCRYPT-001: Cookie Values Are Encrypted

**Objective**: Verify that cookie values are encrypted and not readable

**Preconditions**:
- User is logged in
- NOPCOMMERCE.AUTH cookie exists

**Test Steps**:

1. **Get cookie value**
   ```
   DevTools → Application → Cookies
   Select: NOPCOMMERCE.AUTH
   Copy: Value field
   Example: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...9+Q7h2jK0=
   ```

2. **Analyze cookie value**
   ```
   Is the value:
   ✅ Long string (100+ characters): Indicates encryption
   ✅ Random characters (no pattern): Indicates encryption
   ✅ Contains special characters: Indicates encoding/encryption
   ✅ Unique on each login: Indicates new encryption
   
   Or:
   ❌ Contains readable text (email, user ID): NOT encrypted
   ❌ Short (under 50 chars): Probably not encrypted
   ❌ Same on each login: Probably not encrypted
   ```

3. **Try to decode cookie**
   ```javascript
   // In browser console:
   var cookieValue = 'CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...9+Q7h2jK0=';
   
   // Try Base64 decoding
   try {
       var decoded = atob(cookieValue);
       console.log('Decoded:', decoded);
       // If readable: Encryption might not be working
       // If gibberish: Encrypted properly
   } catch(e) {
       console.log('Cannot decode (might be encrypted)');
   }
   ```

4. **Check cookie properties**
   ```
   Cookie should be:
   - Encrypted with Data Protection API (DPAPI) on Windows
   - Encrypted with key file on Linux
   - Not human-readable in any way
   - Cannot be reverse-engineered without server key
   ```

**Expected Result**: ✅ PASS
```
✅ Cookie value is encrypted gibberish
✅ Cannot be decoded to readable information
✅ Different value each time (if using DPAPI)
✅ Server is only one who can decrypt
```

**Failure Indicators**: ❌ FAIL
```
❌ Cookie contains readable user information
❌ Can decode to see email or ID
❌ Same value on each login
❌ Encryption not working properly
```

---

## 📊 Integration Test Scenarios

### Scenario 1: Complete Login-Logout Cycle

**Steps**:
1. Logout (clear cookies)
2. Login with valid credentials
3. Verify cookie is set
4. Navigate to protected area
5. Verify access granted
6. Click logout
7. Verify cookie is cleared
8. Navigate to protected area
9. Verify redirect to login

**Expected Outcome**: ✅ All steps succeed

---

### Scenario 2: Admin Access Control

**Steps**:
1. Login as non-admin
2. Navigate to /admin
3. Verify access denied
4. Logout
5. Login as admin
6. Navigate to /admin
7. Verify access granted
8. Verify admin menu and functions visible

**Expected Outcome**: ✅ All steps succeed

---

### Scenario 3: HTTPS Security

**Steps**:
1. Access http://yourdomain.com
2. Verify redirect to https://yourdomain.com
3. Check for green lock icon
4. Verify HSTS header in response
5. Verify cookie has Secure flag
6. Navigate around site over HTTPS
7. Verify all content loads securely

**Expected Outcome**: ✅ All steps succeed

---

## 📋 Test Result Documentation

### Test Execution Template

```
Date: ___________
Tester: ___________
Environment: ___________
Browser: ___________

Test Case: TC-AUTH-001: Successful Login Sets Authentication Cookie
Status: ☐ PASS  ☐ FAIL  ☐ BLOCKED
Expected: Cookie NOPCOMMERCE.AUTH created with HttpOnly, Secure, SameSite
Actual: _________________________________________________
Notes: _________________________________________________

Test Case: TC-AUTH-002: Logout Clears Authentication Cookie
Status: ☐ PASS  ☐ FAIL  ☐ BLOCKED
Expected: Cookie removed after logout
Actual: _________________________________________________
Notes: _________________________________________________

[Continue for all test cases...]
```

### Pass/Fail Criteria

**PASS**: 
- All expected attributes present and correct
- No security flags missing
- Behavior matches specification
- No errors or warnings

**FAIL**:
- Any attribute missing or incorrect
- Security vulnerability exists
- Behavior deviates from spec
- Errors or warnings present

**BLOCKED**:
- Cannot test due to environment issue
- Prerequisite not met
- Application not accessible
- Feature not available

---

**Framework Completion**: ✅ All test procedures documented and ready for execution

