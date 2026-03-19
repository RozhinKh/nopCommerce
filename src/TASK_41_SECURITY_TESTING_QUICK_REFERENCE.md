# Task 41: Security Testing - Quick Reference

**Duration**: 5-10 minutes  
**Purpose**: Copy-paste verification steps and expected results  
**Prerequisite**: Application running on localhost (HTTP and HTTPS)

---

## 🚀 30-Second Overview

The nopCommerce application has been migrated from .NET Framework 4.5.1 to .NET 8 with ASP.NET Core. This guide verifies that security controls (authentication, authorization, HTTPS, CSRF) are working correctly.

**What to verify**:
- Login sets secure cookies ✅
- Logout clears cookies ✅
- Admin area requires authentication ✅
- HTTPS redirection works ✅
- CSRF tokens are validated ✅

---

## 🔍 Browser-Based Quick Tests (5 minutes)

### Test 1: Login and Inspect Cookie
```
1. Open http://localhost:5000 (or your domain)
2. Click "Login" link
3. Enter valid credentials (admin/admin or test user)
4. Press Ctrl+Shift+I to open DevTools
5. Go to "Application" tab
6. Click "Cookies" → Select your domain
7. Find "NOPCOMMERCE.AUTH" cookie
8. VERIFY: Shows secure, httponly, samesite=lax attributes
```

**Expected Result**:
```
Name: NOPCOMMERCE.AUTH
Domain: localhost (or your domain)
Path: /
HttpOnly: ✅ (checkmark)
Secure: ✅ (checkmark)
SameSite: Lax
Expires: ~30 days from login
```

---

### Test 2: Logout and Verify Cookie Cleared
```
1. While logged in, click Logout
2. Keep DevTools open (Application tab)
3. Refresh the page
4. Check cookies again
5. VERIFY: NOPCOMMERCE.AUTH cookie is no longer there
```

**Expected Result**: Cookie is gone or expired

---

### Test 3: Admin Area Access Control
```
1. Logout (if logged in)
2. Navigate to http://localhost:5000/admin
3. VERIFY: Redirected to login page
4. Login as admin user
5. Navigate to http://localhost:5000/admin
6. VERIFY: Admin dashboard loads successfully
```

**Expected Result**:
- Unauthenticated: Redirected to /login
- Authenticated admin: Access granted
- Authenticated non-admin: Access denied (403)

---

### Test 4: HTTPS Redirection
```
1. Try accessing: https://localhost:5001 (if HTTPS configured)
2. Or from browser address bar type: http://yourdomain.com
3. VERIFY: Automatically redirects to https://yourdomain.com
4. Check browser address bar shows green lock icon
```

**Expected Result**: 
- HTTP → HTTPS redirect (307 or 308)
- Green lock icon visible
- No security warnings

---

### Test 5: CSRF Token Verification
```
1. Login as admin
2. Navigate to any admin form (e.g., product edit)
3. Press F12 to open DevTools
4. Inspect the form HTML
5. VERIFY: Hidden field __RequestVerificationToken is present
```

**Expected Result**:
```html
<input type="hidden" name="__RequestVerificationToken" value="...long token value..." />
```

---

### Test 6: Cookie Security Attributes (Detailed)
```
1. Login to application
2. Open DevTools (F12)
3. Go to "Network" tab
4. Reload page
5. Look for "login" or "signin" request
6. Click it, go to "Response Headers"
7. VERIFY: See "Set-Cookie" header with attributes
```

**Expected Header**:
```
Set-Cookie: NOPCOMMERCE.AUTH=...encrypted...value...; 
            path=/; 
            httponly; 
            samesite=lax; 
            expires=...
            secure (if HTTPS)
```

---

## 🛠️ Configuration Verification Commands

### Verify Program.cs Has Cookie Configuration
```bash
# From project root
grep -n "AddCookie" Presentation/Nop.Web/Program.cs

# Expected output shows:
# Lines with: .AddCookie("Cookies", options =>
#            options.Cookie.HttpOnly = true;
#            options.Cookie.SecurePolicy = ...
#            options.Cookie.SameSite = ...
```

### Verify HTTPS Middleware
```bash
# Check HTTPS redirection is configured
grep -n "UseHttpsRedirection\|UseHsts" Presentation/Nop.Web/Program.cs

# Expected output:
# app.UseHttpsRedirection();
# app.UseHsts();
```

### Verify CSRF Attributes
```bash
# Check admin area uses CSRF protection
grep -n "AdminAntiForgery\|ValidateAntiForgeryToken" \
  Presentation/Nop.Web.Framework/Security/*.cs

# Expected output shows multiple attribute implementations
```

---

## ✅ Expected Test Results

### Cookie Attributes Checklist
```
Cookie: NOPCOMMERCE.AUTH
├── HttpOnly: ✅ YES (prevents XSS)
├── Secure: ✅ YES (HTTPS only)
├── SameSite: ✅ Lax or Strict (prevents CSRF)
├── Path: ✅ / (application root)
├── Domain: ✅ your.domain.com (or localhost)
├── Expires: ✅ 30 days (or session expiry)
└── Encrypted: ✅ YES (not readable in DevTools)
```

### Authentication Flow Checklist
```
LOGIN
├── Username/Email + Password: ✅ Accepted
├── Cookie Set: ✅ NOPCOMMERCE.AUTH appears
├── Redirect: ✅ To dashboard or return URL
└── Session: ✅ User.Identity.IsAuthenticated = true

LOGOUT
├── Cookie Cleared: ✅ NOPCOMMERCE.AUTH removed
├── Redirect: ✅ To home page
└── Session: ✅ User.Identity.IsAuthenticated = false
```

### Authorization Checklist
```
ADMIN AREA
├── Unauthenticated Access: ✅ Redirects to /login
├── Authenticated Admin: ✅ Access granted
├── Authenticated Non-Admin: ✅ Access denied (403)
└── Special Roles: ✅ Vendor, Registered roles work correctly
```

### HTTPS Checklist
```
HTTPS
├── HTTP Redirect: ✅ 307/308 to HTTPS
├── Green Lock: ✅ Browser shows secure icon
├── HSTS Header: ✅ Present in responses (if configured)
├── Certificate: ✅ Valid and not expired
└── Mixed Content: ✅ No warnings in console
```

### CSRF Checklist
```
CSRF PROTECTION
├── Form Tokens: ✅ __RequestVerificationToken present
├── Token Validation: ✅ Forms rejected without token
├── AJAX Headers: ✅ X-CSRF-TOKEN header included
├── Admin Forms: ✅ [AdminAntiForgery] working
└── Public Forms: ✅ [PublicAntiForgery] working
```

---

## ❌ Common Issues & Quick Fixes

### Issue 1: Cookie appears to be missing HttpOnly
**Symptom**: Cookie visible in `document.cookie` in browser console

**Fix**:
```csharp
// In Program.cs, verify:
options.Cookie.HttpOnly = true;  // Should be true

// Check it's applied:
grep "HttpOnly = true" Presentation/Nop.Web/Program.cs
```

---

### Issue 2: Secure flag not set
**Symptom**: Cookie sent over HTTP (security issue)

**Fix**:
```csharp
// In Program.cs:
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // or SameAsRequest

// For development (HTTP):
options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
// For production (HTTPS):
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
```

---

### Issue 3: Admin area not requiring authentication
**Symptom**: Can access /admin without login

**Fix**:
```csharp
// In Admin controllers, add:
[Authorize(Roles = "Administrators")]
public class AdminController : BaseAdminController { }

// Or in Program.cs, verify authentication middleware order:
app.UseAuthentication();
app.UseAuthorization();
```

---

### Issue 4: HTTPS redirect not working
**Symptom**: HTTP requests don't redirect to HTTPS

**Fix**:
```csharp
// In Program.cs, ensure in ConfigurePipeline:
app.UseHttpsRedirection();

// Also check:
// 1. HTTPS certificate is installed
// 2. Application listening on port 443
// 3. appsettings.json has correct HTTPS settings
```

---

### Issue 5: CSRF tokens not validating
**Symptom**: Forms rejected with 400 Bad Request

**Fix**:
```csharp
// For public forms, verify:
[HttpPost]
[PublicAntiForgery]  // or [ValidateAntiForgeryToken]
public IActionResult MyAction() { }

// For admin forms:
[HttpPost]
[AdminAntiForgery]
public IActionResult AdminAction() { }

// Verify token is in form:
@Html.AntiForgeryToken()  // in .cshtml views
```

---

## 📊 Quick Test Checklist

### 5-Minute Verification
```
□ Login → Cookie appears with HttpOnly & Secure flags
□ Logout → Cookie removed
□ Admin area → Unauthenticated redirected to login
□ HTTPS → Requests redirect from HTTP to HTTPS
□ CSRF → Forms have __RequestVerificationToken field
```

### 15-Minute Verification
```
□ All of above plus:
□ SameSite attribute is set to Lax or Strict
□ Cookie encryption verified (not readable)
□ Cookie expiration ~30 days
□ HSTS headers present (if HTTPS)
□ Admin user can access admin area
□ Non-admin cannot access admin area
```

### 30-Minute Verification
```
□ All of above plus:
□ Vendor users have proper restrictions
□ Form submission without token fails
□ AJAX requests include CSRF token headers
□ Tampered cookies rejected
□ User roles in database match claimed roles
□ Permission checks working for custom features
□ No security warnings in browser console
```

---

## 📌 Files to Check

| File | Location | Purpose |
|------|----------|---------|
| Cookie config | `Program.cs` lines 99-116 | Authentication middleware setup |
| HTTPS config | `Program.cs` lines 551-552 | Redirection and HSTS |
| Auth service | `Libraries/Nop.Services/Authentication/FormsAuthenticationService.cs` | Cookie creation |
| CSRF attributes | `Presentation/Nop.Web.Framework/Security/AdminAntiForgeryAttribute.cs` | CSRF validation |
| Auth middleware order | `Program.cs` lines 566-571 | Authentication before Authorization |

---

## 🎯 Success Criteria Summary

**All of the following MUST be true for security testing to PASS**:

1. ✅ NOPCOMMERCE.AUTH cookie has HttpOnly flag
2. ✅ NOPCOMMERCE.AUTH cookie has Secure flag  
3. ✅ NOPCOMMERCE.AUTH cookie has SameSite attribute (Lax/Strict)
4. ✅ Cookie content is encrypted (not human-readable)
5. ✅ Unauthenticated users cannot access /admin
6. ✅ Non-admin users cannot perform admin actions
7. ✅ HTTP requests redirect to HTTPS
8. ✅ Forms without CSRF tokens are rejected
9. ✅ AJAX requests include CSRF token validation
10. ✅ Cookie expires after ~30 days of inactivity

---

## 🚀 What's Next?

✅ **If all checks pass**: 
- Document results in `TASK_41_SECURITY_TEST_REPORT_TEMPLATE.md`
- Move to next task

🔧 **If issues found**:
- Read `TASK_41_SECURITY_TESTING_FRAMEWORK.md` for detailed procedures
- Check `TASK_41_SECURITY_CONFIGURATION_REFERENCE.md` for configuration details
- Use `TASK_41_SECURITY_VALIDATION_TOOL.cs` for automated checks
- Read `TASK_41_MANUAL_TESTING_GUIDE.md` for step-by-step instructions

---

**Estimated Time**: 5-10 minutes  
**Complexity**: Low - Just verify what's already configured  
**Prerequisite**: Application running and accessible
