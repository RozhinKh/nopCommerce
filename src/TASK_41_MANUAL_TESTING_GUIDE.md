# Task 41: Manual Security Testing Guide

**Purpose**: Step-by-step browser-based security testing procedures  
**Duration**: 1-2 hours for complete testing  
**Tools Required**: Modern web browser (Chrome, Edge, Firefox) with DevTools  
**Prerequisites**: Application running (HTTP and HTTPS if available)

---

## 📋 Table of Contents

1. [Authentication Cookie Testing](#authentication-cookie-testing)
2. [Authorization Testing](#authorization-testing)
3. [HTTPS Configuration Testing](#https-configuration-testing)
4. [CSRF Protection Testing](#csrf-protection-testing)
5. [Cookie Encryption Testing](#cookie-encryption-testing)
6. [Session & Timeout Testing](#session--timeout-testing)

---

## 🔓 Authentication Cookie Testing

### Test A1: Login and Inspect Cookie Attributes

**Objective**: Verify that authentication cookies have proper security flags

**Prerequisites**:
- Browser with DevTools (Chrome, Edge, Firefox)
- Application login available
- Valid test account credentials

**Steps**:

1. **Open the application**
   ```
   Navigate to: http://localhost:5000 (or your domain)
   Expected: Homepage loads
   ```

2. **Open DevTools**
   ```
   Keyboard: Press F12 or Ctrl+Shift+I
   Menu: Click ⋮ → More tools → Developer tools
   Expected: DevTools panel opens at bottom or side
   ```

3. **Navigate to Cookies**
   ```
   Click "Application" tab (or "Storage" in Firefox)
   Left sidebar: Expand "Cookies"
   Select: localhost (or your domain)
   Expected: Shows all cookies for the domain
   ```

4. **Clear existing cookies** (optional but recommended)
   ```
   Right-click in cookies list: "Clear all"
   Refresh page
   Expected: All cookies removed
   ```

5. **Navigate to login page**
   ```
   Click login link or navigate to: /login
   Expected: Login form loads
   ```

6. **Enter credentials**
   ```
   Email/Username: [valid test account]
   Password: [correct password]
   Click: Submit/Login
   Expected: Form submits, page redirects
   ```

7. **Inspect authentication cookie**
   ```
   In DevTools, click "Application" → "Cookies"
   Find: NOPCOMMERCE.AUTH
   Click: To select it
   Expected: Shows cookie details
   ```

8. **Record cookie attributes**

| Attribute | Expected Value | ✅ Pass/❌ Fail | Notes |
|-----------|----------------|-----------------|-------|
| Name | NOPCOMMERCE.AUTH | | Cookie identifier |
| Value | [encrypted string] | | Should not be readable |
| Domain | localhost | | Your domain |
| Path | / | | Application root |
| HttpOnly | ✅ Checked | | Prevents XSS |
| Secure | ✅ Checked | | (If HTTPS) |
| SameSite | Lax | | Prevents CSRF |
| Expires | ~30 days | | From login time |

**Expected Result**:
```
✅ HttpOnly: Checked (prevents JavaScript access)
✅ Secure: Checked (if HTTPS) or unchecked (if HTTP)
✅ SameSite: Lax (prevents CSRF attacks)
✅ Expires: ~30 days from now
✅ Value: Encrypted (not human-readable)
```

**Verification Failure**:
If any attribute is missing, document it:
- Missing HttpOnly → XSS vulnerability
- Missing Secure (on HTTPS) → MITM vulnerability
- Missing SameSite → CSRF vulnerability
- Human-readable value → Encryption not working

---

### Test A2: Verify Cookie Cannot Be Accessed via JavaScript

**Objective**: Confirm that HttpOnly flag prevents JavaScript access

**Steps**:

1. **Open browser console**
   ```
   Press: F12 → Console tab
   Expected: JavaScript console ready
   ```

2. **Try to access cookie from JavaScript**
   ```javascript
   // Type in console:
   console.log(document.cookie);
   ```

3. **Check result**
   ```
   If HttpOnly is set:   Shows empty or just other cookies (not NOPCOMMERCE.AUTH)
   If HttpOnly not set:  Shows NOPCOMMERCE.AUTH cookie
   ```

4. **Verify specific cookie access**
   ```javascript
   // Try to access just authentication cookie
   var authCookie = document.cookie.split(';')
       .find(c => c.trim().startsWith('NOPCOMMERCE.AUTH'));
   console.log(authCookie);  // Should be undefined or empty
   ```

**Expected Result**:
```
✅ NOPCOMMERCE.AUTH is NOT in document.cookie
✅ Console shows other cookies but not auth cookie
✅ Proves HttpOnly flag is working
```

**Failure Case**:
```
❌ NOPCOMMERCE.AUTH appears in document.cookie
❌ JavaScript can read authentication cookie
❌ Vulnerability: XSS attack can steal session
```

---

### Test A3: Login Persistence Across Requests

**Objective**: Verify that cookie persists and authenticates subsequent requests

**Steps**:

1. **Login to application** (if not already)
   ```
   Navigate to /login
   Enter credentials
   Submit
   Expected: Redirected to home or dashboard
   ```

2. **Open DevTools Network tab**
   ```
   Click: Network tab in DevTools
   Make sure: Recording is enabled (red dot visible)
   ```

3. **Navigate to authenticated page**
   ```
   Click a link or navigate to: /admin or /customer/account
   Expected: Page loads (if allowed), or redirects to login (if not)
   ```

4. **Inspect request headers**
   ```
   In Network tab, find the request to /admin or /customer/account
   Click on it
   Go to: Request Headers or Headers tab
   Look for: Cookie header
   ```

5. **Verify cookie is sent**
   ```
   Should see:
   Cookie: NOPCOMMERCE.AUTH=...encrypted...value...; (other cookies)
   ```

**Expected Result**:
```
✅ Cookie automatically sent with each request
✅ Authorization enforces proper access control
✅ User can access authorized pages
✅ User cannot access unauthorized pages
```

**Failure Case**:
```
❌ Cookie not sent in requests
❌ User remains unauthenticated after login
❌ Cannot access protected areas
```

---

## 🔐 Authorization Testing

### Test B1: Unauthenticated Access Denial

**Objective**: Verify that unauthenticated users cannot access protected areas

**Prerequisites**:
- Logged out of application
- Admin area available at /admin or /administration

**Steps**:

1. **Clear cookies** (to ensure logged out)
   ```
   DevTools → Application → Cookies → Clear all
   Refresh page
   Expected: Should be logged out
   ```

2. **Try to access admin area directly**
   ```
   Navigate to: http://localhost:5000/admin
   Expected: Redirect to login page
   ```

3. **Check redirect details**
   ```
   Open DevTools → Network tab
   Check the request to /admin
   Look for: 302 or 307 redirect status
   Response header: Location: /login?returnUrl=%2Fadmin
   Expected: Redirects to /login with returnUrl parameter
   ```

4. **Attempt direct navigation to other protected areas**
   ```
   Try: /customer/account
   Try: /order/list
   Expected: Redirected to /login in each case
   ```

**Expected Result**:
```
✅ All unauthenticated access redirects to /login
✅ returnUrl parameter preserves original request
✅ After login, redirected to original page
```

**Failure Case**:
```
❌ Can access admin area without login
❌ Can access customer account without authentication
❌ Security vulnerability: Authentication not enforced
```

---

### Test B2: Admin Role Authorization

**Objective**: Verify that non-admin users cannot access admin functions

**Prerequisites**:
- Two test accounts: one admin, one non-admin
- Both accounts working and logged in separately

**Steps**:

1. **Login as non-admin user**
   ```
   Navigate to: /login
   Enter: Regular customer credentials
   Expected: Logged in as regular user
   ```

2. **Attempt admin access**
   ```
   Navigate directly to: /admin
   Expected: Either:
     Option A: Redirect to /access-denied page, or
     Option B: Show empty/error page, or
     Option C: Redirect back to home page
   ```

3. **Check DevTools for response**
   ```
   Network tab → Look for /admin request
   Response status: Should be 403 (Forbidden) or 302 (Redirect)
   Not: 200 (Success)
   ```

4. **Verify authorization headers**
   ```
   The request has Cookie header with NOPCOMMERCE.AUTH
   But the response still denies access
   This proves authorization is checking roles, not just authentication
   ```

5. **Logout and login as admin**
   ```
   Click Logout
   Login with admin credentials
   Expected: Logged in as admin
   ```

6. **Verify admin access**
   ```
   Navigate to: /admin
   Expected: Admin dashboard loads successfully
   No errors or redirects
   ```

**Expected Result**:
```
✅ Non-admin: Redirected or denied access to /admin
✅ Admin: Can access /admin successfully
✅ Role-based authorization is working
✅ Proves [Authorize(Roles = "Admin")] is enforced
```

**Failure Case**:
```
❌ Non-admin can access /admin
❌ Regular users have admin privileges
❌ Security vulnerability: Authorization bypass
```

---

### Test B3: Permission-Based Access Control

**Objective**: Verify that granular permissions are enforced

**Steps**:

1. **Login with different user roles**
   ```
   Login as: Admin, Vendor (if available), Registered customer
   Try accessing different features
   ```

2. **Check vendor-specific areas**
   ```
   If available, try: /vendor/dashboard
   Non-vendor: Should be denied
   Vendor: Should have access
   ```

3. **Check admin-only functions**
   ```
   Try admin functions as regular user
   Expected: Denied with 403 or redirect
   ```

4. **Verify permission denied responses**
   ```
   DevTools → Network tab
   Check response status: 403 Forbidden or 302 Redirect
   Response body: Shows access denied message or redirects
   ```

**Expected Result**:
```
✅ Different roles have different access levels
✅ Admin has all access
✅ Vendors limited to vendor area
✅ Customers limited to customer area
✅ Permissions are enforced correctly
```

---

## 🔒 HTTPS Configuration Testing

### Test C1: HTTPS Redirect Verification

**Objective**: Verify that HTTP requests automatically redirect to HTTPS

**Prerequisites**:
- Application supports both HTTP and HTTPS
- HTTPS certificate is installed and valid

**Steps**:

1. **Attempt HTTP access**
   ```
   Type in browser: http://yourdomain.com (not https)
   Press Enter
   Expected: Browser automatically redirects
   ```

2. **Watch the redirect**
   ```
   DevTools → Network tab (clear it first)
   Type HTTP URL in address bar: http://localhost:5001
   Press Enter
   Look at first request: Should show redirect status
   ```

3. **Check redirect details**
   ```
   First request URL: http://...
   Response status: 307 Temporary Redirect or 308 Permanent Redirect
   Response header: Location: https://...same-path...
   Second request: Goes to HTTPS URL
   Expected: Final page loads over HTTPS
   ```

4. **Verify green lock icon**
   ```
   After redirect completes
   Check browser address bar: Should show 🔒 lock icon
   Color: Green (secure) not orange or red
   Hover on lock: Shows certificate info
   ```

5. **Verify HTTPS only**
   ```
   Address bar shows: https://yourdomain.com
   Not: http://...
   ```

**Expected Result**:
```
✅ HTTP requests redirect to HTTPS (307/308 status)
✅ Green lock icon in browser
✅ All content loads over HTTPS
✅ No mixed-content warnings
✅ Certificate shows valid and secure
```

**Failure Case**:
```
❌ HTTP requests do NOT redirect
❌ Page loads over plain HTTP
❌ No lock icon or red/orange icon
❌ Security vulnerability: Unencrypted traffic possible
```

---

### Test C2: HSTS Header Verification

**Objective**: Verify that HSTS headers are present for enforced HTTPS

**Steps**:

1. **Check response headers**
   ```
   DevTools → Network tab
   Make any request (homepage or any page)
   Click on the request
   Go to: Response Headers (or Headers tab in Firefox)
   ```

2. **Look for HSTS header**
   ```
   Find: Strict-Transport-Security header
   Expected value: max-age=31536000; includeSubDomains; preload
   ```

3. **Understand HSTS values**
   ```
   max-age=31536000  → 1 year in seconds
   includeSubDomains → Apply to subdomains too
   preload           → Include in browser HSTS preload list
   ```

4. **Verify HSTS is enforced**
   ```
   DevTools Console tab
   Type: 
   navigator.sendBeacon('/check');
   
   The browser uses HTTPS for all requests to this domain
   Even if you type http:// in address bar
   Browser automatically converts to https://
   ```

**Expected Result** (Production):
```
✅ Strict-Transport-Security header is present
✅ max-age is set to 1 year or more
✅ includeSubDomains is set
✅ Browser enforces HTTPS for all future requests
```

**Expected Result** (Development):
```
⚠️ HSTS header might not be present (OK for dev)
✅ HTTPS redirection still works
✅ For production, must enable HSTS
```

---

### Test C3: Certificate Validation

**Objective**: Verify that SSL certificate is valid and trusted

**Steps**:

1. **Click the lock icon**
   ```
   In browser address bar: Click 🔒 lock icon
   Expected: Shows certificate info popup
   ```

2. **Check certificate details**
   ```
   Click: "Certificate" or "Connection is secure"
   Look for:
     - Subject: yourdomain.com (matches your domain)
     - Issuer: Trusted CA (not self-signed for production)
     - Valid from: Before today
     - Valid to: After today (not expired)
   ```

3. **Verify no warnings**
   ```
   ✅ Green lock icon (not orange or red)
   ✅ "Secure" or "Connection is secure" message
   ✅ No warning symbols
   ```

4. **Check certificate chain**
   ```
   In certificate details, look for chain
   Should show: Your cert → Intermediate → Root CA
   Root should be well-known like DigiCert, Let's Encrypt, etc.
   ```

**Expected Result**:
```
✅ Certificate issued to correct domain
✅ Certificate is currently valid (not expired)
✅ Issued by trusted Certificate Authority
✅ No mixed content warnings
✅ Secure connection indicator shown
```

**Failure Cases**:
```
❌ Certificate issued to different domain (mismatch)
❌ Certificate expired (check date)
❌ Certificate issued by untrusted CA (self-signed)
❌ Red/orange warning icon
```

---

## 🛡️ CSRF Protection Testing

### Test D1: CSRF Token Presence in Forms

**Objective**: Verify that forms include CSRF tokens

**Steps**:

1. **Navigate to any form page**
   ```
   Login to application
   Go to a form that modifies data, such as:
   - Product edit form (admin)
   - Profile edit (customer)
   - Settings form
   - Checkout form
   Expected: Form page loads
   ```

2. **Inspect form HTML**
   ```
   Right-click on form: Inspect
   Or: DevTools → Elements tab, find form element
   ```

3. **Look for CSRF token field**
   ```
   Find: <input type="hidden" name="__RequestVerificationToken"...
   Expected: Token field with long random value
   Example:
   <input type="hidden" 
          name="__RequestVerificationToken" 
          value="CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW..." />
   ```

4. **Inspect multiple forms**
   ```
   Repeat for different forms:
   - Login form
   - Product edit
   - Customer profile
   - Admin settings
   Expected: All POST forms have token
   ```

5. **Verify token uniqueness**
   ```
   Copy token value from one form
   Navigate away and back
   Copy token again
   Expected: Tokens are different (unique per page load)
   ```

**Expected Result**:
```
✅ All POST forms include __RequestVerificationToken
✅ Token is long random string (30+ characters)
✅ Each page load has unique token
✅ Token is properly encrypted/encoded
```

**Failure Case**:
```
❌ Forms missing __RequestVerificationToken field
❌ Token field is empty or placeholder
❌ Same token repeated on different page loads
❌ CSRF vulnerability: Forms can be forged
```

---

### Test D2: Form Submission Without CSRF Token

**Objective**: Verify that forms are rejected without valid CSRF token

**Prerequisites**:
- Admin form (more strict CSRF validation)
- Logged in as admin

**Steps**:

1. **Prepare form request**
   ```
   Find an admin form that modifies data
   Example: Admin → Products → Edit Product
   ```

2. **Copy the form HTML**
   ```
   Right-click form → Inspect → Copy HTML
   Save or prepare to manually create form
   ```

3. **Remove CSRF token**
   ```
   Delete this line:
   <input type="hidden" name="__RequestVerificationToken" value="..." />
   
   Keep form otherwise intact
   ```

4. **Create and submit form** (two options)

   **Option A: Using curl/Postman**
   ```bash
   curl -X POST http://localhost:5000/admin/product/save \
     -H "Cookie: NOPCOMMERCE.AUTH=..." \
     -d "Name=TestProduct&Sku=TEST"
   
   Expected: 400 Bad Request
   Response: CSRF validation failed
   ```

   **Option B: Using browser console**
   ```javascript
   // Create form without token
   var form = document.createElement('form');
   form.method = 'POST';
   form.action = '/admin/product/save';
   
   var input = document.createElement('input');
   input.name = 'Name';
   input.value = 'TestProduct';
   // Do NOT add __RequestVerificationToken
   
   form.appendChild(input);
   document.body.appendChild(form);
   form.submit();
   
   Expected: Form rejected with error
   ```

5. **Check response**
   ```
   DevTools → Network tab
   Response status: 400 Bad Request or 403 Forbidden
   Response body: Contains error message about invalid token
   ```

**Expected Result**:
```
✅ Form rejected with 400/403 status
✅ Error message: "Invalid token" or "Antiforgery token validation failed"
✅ Data is NOT saved/processed
✅ Proves CSRF token validation is working
```

**Failure Case**:
```
❌ Form accepted without token (200 response)
❌ Data is saved despite missing token
❌ CSRF vulnerability: Forms can be forged from other sites
```

---

### Test D3: AJAX CSRF Token in Headers

**Objective**: Verify that AJAX requests include CSRF tokens

**Prerequisites**:
- Application using AJAX
- Admin area with AJAX operations

**Steps**:

1. **Find AJAX request on page**
   ```
   DevTools → Network tab
   Filter: XHR (XMLHttpRequest)
   Perform an AJAX action on the page
   Expected: AJAX request appears in Network tab
   ```

2. **Inspect AJAX request headers**
   ```
   Click on AJAX request
   Go to: Request Headers
   Look for: X-CSRF-TOKEN or similar header
   ```

3. **Check for token**
   ```
   Expected to see something like:
   X-CSRF-TOKEN: CfDJ8EawmL8N2nJpYFx1zGqKvYkB...
   
   Or alternative headers:
   X-RequestVerificationToken: ...
   ```

4. **Verify token value**
   ```
   Copy CSRF token from HTML form
   Compare with header value
   Expected: Header token matches form token
   ```

5. **Test with missing token**
   ```javascript
   // Make AJAX request without token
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
   
   Expected: 400 Bad Request response
   ```

**Expected Result**:
```
✅ AJAX requests include CSRF token headers
✅ Token header matches form token value
✅ Requests without token are rejected
✅ CSRF protection for AJAX is working
```

**Failure Case**:
```
❌ AJAX requests missing CSRF token headers
❌ Requests go through without token
❌ CSRF vulnerability: AJAX can be exploited from other sites
```

---

### Test D4: Tampered Token Rejection

**Objective**: Verify that modified/invalid tokens are rejected

**Steps**:

1. **Get a valid CSRF token**
   ```
   Load any form page
   Inspect form: Find __RequestVerificationToken
   Copy the token value
   ```

2. **Modify the token**
   ```
   Original: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...
   Modified: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qX...
             (change last character)
   ```

3. **Prepare tampered request** (using console)
   ```javascript
   var form = document.createElement('form');
   form.method = 'POST';
   form.action = '/admin/product/save';
   
   // Add tampered token
   var tokenInput = document.createElement('input');
   tokenInput.type = 'hidden';
   tokenInput.name = '__RequestVerificationToken';
   tokenInput.value = 'CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qX'; // Modified
   form.appendChild(tokenInput);
   
   // Add data
   var dataInput = document.createElement('input');
   dataInput.name = 'Name';
   dataInput.value = 'TestProduct';
   form.appendChild(dataInput);
   
   document.body.appendChild(form);
   form.submit();
   ```

4. **Check response**
   ```
   DevTools → Network tab
   Response status: 400 Bad Request or 403 Forbidden
   Response message: Invalid token error
   ```

**Expected Result**:
```
✅ Tampered tokens are detected and rejected
✅ Response: 400/403 status code
✅ Error message indicates token validation failure
✅ Tamper detection is working
```

**Failure Case**:
```
❌ Tampered token accepted
❌ Form processed successfully
❌ Token validation not checking integrity
```

---

## 🔐 Cookie Encryption Testing

### Test E1: Verify Cookie Encryption

**Objective**: Confirm that cookie values are encrypted and not readable

**Steps**:

1. **Login and get authentication cookie**
   ```
   Navigate to /login
   Login with valid credentials
   DevTools → Application → Cookies → NOPCOMMERCE.AUTH
   ```

2. **Copy cookie value**
   ```
   In DevTools, find NOPCOMMERCE.AUTH row
   Copy the entire Value field
   Example: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...9+Q7h2jK0=
   ```

3. **Check if readable**
   ```
   Is the value:
   ✅ Long string of random characters (encrypted)
   ✅ Contains special characters and numbers
   ✅ Different every time you login (unique)
   
   Or:
   ❌ Contains readable text (email, username)
   ❌ Looks like Base64 with visible data
   ❌ Same value for same user
   ```

4. **Try to decode value**
   ```javascript
   // Get cookie value
   var cookieValue = 'CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...';
   
   // Try Base64 decode (most encryption uses this)
   try {
       var decoded = atob(cookieValue);
       console.log('Decoded:', decoded);
       // If you see readable text with email/ID → NOT encrypted
       // If you see gibberish → Probably encrypted
   } catch(e) {
       console.log('Cannot decode → Encrypted');
   }
   ```

5. **Check data protection**
   ```
   Expected behavior:
   - Cookie is encrypted with Data Protection API (DPAPI)
   - Only server can decrypt it
   - Cookie value changes on each request (sliding expiration)
   - Cannot be read or modified by client
   ```

**Expected Result**:
```
✅ Cookie value is encrypted gibberish
✅ Cannot be decoded to readable text
✅ Different value on each login
✅ Even if cookie is stolen, cannot be read
```

**Failure Case**:
```
❌ Cookie value contains readable information
❌ Can decode to see email or user ID
❌ Same value for same user session
❌ Encryption not working
```

---

### Test E2: Tampered Cookie Rejection

**Objective**: Verify that modified cookies are rejected by server

**Steps**:

1. **Get valid authentication cookie**
   ```
   Login to application
   DevTools → Cookies → NOPCOMMERCE.AUTH
   Copy value
   Example: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...
   ```

2. **Tamper with cookie**
   ```
   Change one character at end:
   Original: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...9+Q7h2jK0=
   Modified: CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...9+Q7h2jK0X
                                                            ^ changed
   ```

3. **Apply modified cookie**
   
   **Option A: Using DevTools**
   ```
   DevTools → Application → Cookies → NOPCOMMERCE.AUTH
   Click Value field
   Edit it (change last character)
   Press Enter
   ```
   
   **Option B: Using console**
   ```javascript
   // Modify cookie
   document.cookie = "NOPCOMMERCE.AUTH=CfDJ8EawmL8N2nJpYFx1zGqKvYkB4xY0qW...9+Q7h2jK0X; path=/; SameSite=Lax";
   // Note: HttpOnly cookies cannot be modified from JavaScript
   // This is just for demonstration purposes
   ```

4. **Refresh page and check**
   ```
   After modifying cookie, press F5 to refresh
   Expected: Page shows you as logged out
   ```

5. **Check server response**
   ```
   DevTools → Network tab
   The request with tampered cookie should:
   - Not show authenticated user
   - Cookies may be cleared (if tampering detected)
   - User treated as anonymous
   ```

**Expected Result**:
```
✅ Server rejects tampered cookie
✅ User is logged out automatically
✅ No security exceptions or errors exposed
✅ Application handles tampering gracefully
```

**Failure Case**:
```
❌ Tampered cookie is accepted
❌ User remains authenticated
❌ Server doesn't detect tampering
❌ Vulnerability: Cookie can be modified
```

---

## ⏱️ Session & Timeout Testing

### Test F1: Cookie Expiration

**Objective**: Verify that cookies expire after configured timeout

**Steps**:

1. **Login and note time**
   ```
   Login to application
   Note current time from system clock
   Expected expiration: ~30 days from now
   ```

2. **Inspect cookie**
   ```
   DevTools → Application → Cookies → NOPCOMMERCE.AUTH
   Look for: Expires/Expiration Time field
   Expected: Shows date about 30 days in future
   ```

3. **Calculate expected expiration**
   ```
   Login time: Today at 14:32
   + 30 days = Expiration time approximately 30 days later
   
   Check if matches cookie expiration time
   ✅ Should be approximately 30 days
   ⚠️ May be few minutes off (rounding)
   ❌ If drastically different (1 day, 1 hour) → Wrong config
   ```

4. **Wait and verify** (optional long test)
   ```
   // For testing actual expiration:
   // This cannot be done practically in real-time
   // But the expiration date should be set correctly
   
   // Practical verification:
   // Change config to short timeout (e.g., 5 minutes)
   // Login
   // Wait 5 minutes
   // Try to access authenticated page
   // Should be logged out
   ```

**Expected Result**:
```
✅ Cookie Expires field shows ~30 days in future
✅ Matches configured ExpireTimeSpan in Program.cs
✅ After expiration, user is logged out automatically
```

**Failure Case**:
```
❌ Expiration is too short (1 hour, 1 day)
❌ Expiration is missing (session cookie)
❌ Users logged out prematurely
```

---

### Test F2: Sliding Expiration

**Objective**: Verify that cookie timeout extends with activity

**Steps**:

1. **Login and check cookie**
   ```
   Login to application
   DevTools → Cookies → NOPCOMMERCE.AUTH
   Note Expires time: Example 2024-12-15 14:32:00
   ```

2. **Make a page request**
   ```
   Click a link or refresh page
   Wait a few seconds (at least 5 seconds)
   DevTools → Cookies → NOPCOMMERCE.AUTH
   Check Expires time again
   ```

3. **Compare expiration times**
   ```
   Before request: 2024-12-15 14:32:00
   After request:  2024-12-15 14:32:15 (or later)
   
   Expected: Expiration time is extended
   ✅ Proves sliding expiration is working
   ```

4. **Repeat multiple times**
   ```
   Make several requests
   Check expiration each time
   Expected: Expiration extends with each activity
   ```

**Expected Result**:
```
✅ Cookie expiration extends with each request
✅ Active users never get logged out
✅ Idle users eventually logged out after 30 days
✅ Sliding expiration is working correctly
```

**Failure Case**:
```
❌ Expiration never changes despite activity
❌ Users logged out even while active
❌ Sliding expiration not working
```

---

## 📋 Test Execution Checklist

Use this checklist to track your testing progress:

### Authentication Cookie Tests
- [ ] Test A1: Login and inspect cookie attributes
- [ ] Test A2: Verify JavaScript cannot access HttpOnly cookie
- [ ] Test A3: Login persistence across requests

### Authorization Tests
- [ ] Test B1: Unauthenticated access denial
- [ ] Test B2: Admin role authorization
- [ ] Test B3: Permission-based access control

### HTTPS Tests
- [ ] Test C1: HTTPS redirect verification
- [ ] Test C2: HSTS header verification
- [ ] Test C3: Certificate validation

### CSRF Tests
- [ ] Test D1: CSRF token presence in forms
- [ ] Test D2: Form submission without CSRF token
- [ ] Test D3: AJAX CSRF token in headers
- [ ] Test D4: Tampered token rejection

### Cookie Encryption Tests
- [ ] Test E1: Verify cookie encryption
- [ ] Test E2: Tampered cookie rejection

### Session Tests
- [ ] Test F1: Cookie expiration timing
- [ ] Test F2: Sliding expiration

---

## 🎯 Test Results Summary

| Test | Expected | Actual | Status |
|------|----------|--------|--------|
| A1: Cookie HttpOnly | ✅ Set | | |
| A1: Cookie Secure | ✅ Set | | |
| A1: Cookie SameSite | ✅ Lax | | |
| A2: JavaScript access | ❌ Blocked | | |
| A3: Cookie persistence | ✅ Works | | |
| B1: Unauth denial | ✅ Denied | | |
| B2: Admin authorization | ✅ Enforced | | |
| B3: Permission check | ✅ Working | | |
| C1: HTTPS redirect | ✅ Works | | |
| C2: HSTS header | ✅ Present | | |
| C3: Certificate | ✅ Valid | | |
| D1: CSRF tokens | ✅ Present | | |
| D2: Form without token | ✅ Rejected | | |
| D3: AJAX token | ✅ Included | | |
| D4: Tampered token | ✅ Rejected | | |
| E1: Cookie encryption | ✅ Encrypted | | |
| E2: Tampered cookie | ✅ Rejected | | |
| F1: Cookie expiration | ✅ 30 days | | |
| F2: Sliding expiration | ✅ Works | | |

---

**Estimated Duration**: 1-2 hours for complete manual testing  
**Difficulty**: Intermediate (familiarity with browser DevTools required)  
**Prerequisites**: Running application, test accounts, HTTPS (optional)

