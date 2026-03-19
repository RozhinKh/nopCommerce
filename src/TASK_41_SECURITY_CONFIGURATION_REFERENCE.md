# Task 41: Security Configuration Reference

**Purpose**: Deep-dive into current security settings  
**Audience**: Developers and security auditors  
**Location**: `Presentation/Nop.Web/Program.cs`

---

## 📋 Table of Contents

1. [Cookie Authentication Configuration](#cookie-authentication-configuration)
2. [HTTPS & HSTS Configuration](#https--hsts-configuration)
3. [Authentication Middleware Pipeline](#authentication-middleware-pipeline)
4. [CSRF Protection](#csrf-protection)
5. [Session Security](#session-security)
6. [Security Attributes Explained](#security-attributes-explained)
7. [ASP.NET Core Security Features](#aspnet-core-security-features)
8. [Configuration Best Practices](#configuration-best-practices)

---

## 🔒 Cookie Authentication Configuration

### Location
File: `Presentation/Nop.Web/Program.cs`  
Lines: 97-116  
Method: `ConfigureServices()`

### Current Configuration
```csharp
// Add authentication middleware (cookie-based)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        // Cookie configuration matching nopCommerce requirements
        options.Cookie.Name = "NOPCOMMERCE.AUTH";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
        
        // Authentication paths
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
        
        // Timeout settings (30 days for persistent cookies)
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });
```

### Configuration Details

#### Cookie.Name = "NOPCOMMERCE.AUTH"
- **Purpose**: Identifies the authentication cookie
- **Value**: Custom name specific to nopCommerce
- **Security Impact**: Non-standard name makes cookie harder to target
- **Recommendation**: Keep as is

---

#### Cookie.HttpOnly = true
- **Purpose**: Prevents JavaScript from accessing the cookie
- **Value**: `true` (enabled)
- **Security Impact**: Prevents XSS attacks from stealing session cookies
- **How it works**: 
  - Browser prevents `document.cookie` from reading this cookie
  - Cookie is only sent automatically by browser with HTTP requests
  - Cannot be accessed from JavaScript: `console.log(document.cookie)` won't show it

**Verification**:
```javascript
// This will NOT show NOPCOMMERCE.AUTH in console (if HttpOnly is set)
console.log(document.cookie);

// Only server-side can access it via HTTP headers
// Browser automatically sends it with each request
```

**Recommendation**: ✅ Keep `true` (current setting)

---

#### Cookie.SecurePolicy = SameAsRequest
- **Purpose**: Determines when the Secure flag is set on cookies
- **Value**: `SameAsRequest`
- **Options Available**:
  - `Always`: Secure flag always set (HTTPS-only)
  - `Never`: Secure flag never set (HTTP allowed)
  - `SameAsRequest`: Depends on request protocol (HTTP or HTTPS)

**Behavior with SameAsRequest**:
```
If request is HTTP:   Cookie sent WITHOUT Secure flag (can be sent over HTTP)
If request is HTTPS:  Cookie sent WITH Secure flag (HTTPS-only)
```

**Security Impact**:
- Good for development: Allows HTTP testing without configuration issues
- Not ideal for production: Should use `Always` for production
- Risk: If accessed via HTTP, cookies could be intercepted

**Recommendation**: 
- **Development**: Keep `SameAsRequest` (current setting) ✅
- **Production**: Change to `Always` to force HTTPS-only

```csharp
// Production setting
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
```

---

#### Cookie.SameSite = Lax
- **Purpose**: Controls when cookies are sent with cross-site requests
- **Value**: `Lax`
- **Options Available**:
  - `Strict`: Cookie only sent to same site (most secure, can break functionality)
  - `Lax`: Cookie sent with top-level navigation, not embedded requests (good balance)
  - `None`: Cookie sent with all cross-site requests (requires Secure flag)

**Behavior with Lax**:
```
Same-site requests:         ✅ Cookie sent (normal)
Top-level navigation:       ✅ Cookie sent (e.g., clicking link from another site)
Embedded requests:          ❌ Cookie NOT sent (e.g., iframe, img, script tags)
Form submissions:           ✅ Depends on method (POST yes, GET maybe)
```

**Security Impact**: 
- Prevents CSRF attacks from embedded content
- Allows normal link following from other sites
- Good balance between security and functionality

**Recommendation**: ✅ Keep `Lax` (current setting) - good default

---

#### LoginPath = "/login"
- **Purpose**: Redirect target for unauthenticated users
- **Value**: `/login` (custom route)
- **Action**: When accessing a protected resource without authentication, redirects here
- **Return URL**: Original URL appended as `returnUrl` query parameter

**Example**:
```
Access: http://localhost/admin
Not authenticated → Redirect to: http://localhost/login?returnUrl=%2Fadmin
After login → Redirect to: http://localhost/admin
```

**Recommendation**: ✅ Keep as configured

---

#### LogoutPath = "/logout"
- **Purpose**: Logout action path
- **Value**: `/logout`
- **Action**: Where logout form POSTs to
- **Recommendation**: ✅ Keep as configured

---

#### AccessDeniedPath = "/access-denied"
- **Purpose**: Redirect target when authorized but not sufficient role
- **Value**: `/access-denied`
- **Example**: Admin user tries to access vendor area (has different role)
- **Recommendation**: ✅ Keep as configured

---

#### ExpireTimeSpan = TimeSpan.FromDays(30)
- **Purpose**: Cookie validity period
- **Value**: 30 days
- **Behavior**: Cookie automatically expires after 30 days from creation
- **Sliding Expiration**: Extends expiration on each request (see below)
- **Recommendation**: ✅ Keep as configured (reasonable timeout)

---

#### SlidingExpiration = true
- **Purpose**: Automatically extends cookie expiration with each request
- **Value**: `true` (enabled)
- **Behavior**: 
  - Without sliding expiration: Cookie expires exactly 30 days after login
  - With sliding expiration: Cookie expiration resets on each request (never expires if actively used)

**Example**:
```
Login at 12:00 → Cookie expires at 12:00 + 30 days
Request at 12:30 → Expiration extends to 12:30 + 30 days
Request at 13:00 → Expiration extends to 13:00 + 30 days

User goes idle for 30+ days → Cookie expires automatically
```

**Recommendation**: ✅ Keep `true` (common for e-commerce)

---

## 🔐 HTTPS & HSTS Configuration

### Location
File: `Presentation/Nop.Web/Program.cs`  
Lines: 551-552  
Method: `ConfigurePipeline()`

### Current Configuration
```csharp
// 2. HTTPS redirection
app.UseHttpsRedirection();

// ... later in non-development environments
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
```

### HTTPS Redirection
**Purpose**: Automatically redirects HTTP requests to HTTPS

**How it works**:
```
Client Request:  http://example.com/store
Middleware:      Detects HTTP protocol
Action:          Issues 307 or 308 redirect
Response:        Redirect to https://example.com/store
Browser:         Follows redirect, makes HTTPS request
```

**Verification**:
```bash
# Test HTTPS redirect
curl -I http://localhost:5000
# Expected: 307 Temporary Redirect
# Location: https://localhost:5443

# Or test in browser
# Type: http://yourdomain.com
# Expected: Automatically redirects to https://yourdomain.com
```

**Configuration Details**:
```csharp
app.UseHttpsRedirection();
```

- **No parameters needed**: Automatically handles HTTP to HTTPS
- **Port mapping**: Assumes HTTPS on standard port 443 (or 5001 in development)
- **Custom ports**: For non-standard HTTPS ports, configure in `appsettings.json`

### HSTS (HTTP Strict Transport Security)

**Purpose**: Browser-level enforcement of HTTPS-only access

**How it works**:
```
Server sends header: Strict-Transport-Security: max-age=31536000; includeSubDomains
Browser reads header: Remember this domain requires HTTPS
Next access to domain:  Browser automatically uses HTTPS (even if user types http://)
```

**Verification**:
```bash
# Check HSTS header in response
curl -I https://localhost:5001

# Expected response includes:
# Strict-Transport-Security: max-age=31536000; includeSubDomains; preload
```

**ASP.NET Core Implementation**:
```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();  // Enables HSTS middleware
}
```

**Default HSTS Settings** (ASP.NET Core):
```csharp
// Default values (can be customized):
// MaxAge: 30 days (31536000 seconds)
// IncludeSubDomains: true
// Preload: false (not submitted to HSTS preload list)
```

**Recommendation**: ✅ Keep as configured

---

### Development vs Production

**Development (HTTP OK)**:
```
Protocol:  Can use HTTP or HTTPS
Cookie Secure: SameAsRequest (no forced HTTPS)
HSTS:      Disabled
Debug:     Enabled
```

**Production (HTTPS Required)**:
```
Protocol:      HTTPS only (HTTP redirects)
Cookie Secure: Always (force HTTPS)
HSTS:          Enabled (enforces browser-level HTTPS)
Debug:         Disabled
```

**Configuration in appsettings.json**:
```json
{
  "NopConfig": {
    "Https": {
      "Enabled": true,
      "ForceHttpsForAllPages": true
    }
  }
}
```

---

## 🔄 Authentication Middleware Pipeline

### Location
File: `Presentation/Nop.Web/Program.cs`  
Lines: 563-580  
Method: `ConfigurePipeline()`

### Middleware Order (CRITICAL FOR SECURITY)
```csharp
// ... earlier middleware ...

// 5. Routing
app.UseRouting();

// 6. Authentication middleware (cookie-based)
app.UseAuthentication();
logger.LogInformation("Authentication middleware configured");

// 7. Authorization middleware
app.UseAuthorization();
logger.LogInformation("Authorization middleware configured");

// 8. Session middleware
app.UseSession();

// 9. Custom culture/language middleware
app.UseMiddleware<CultureMiddleware>();

// 10. Register plugin-contributed routes
// 11. Controller routes
```

### Why Middleware Order Matters

**Correct Order**:
```
1. Routing (identify which controller/action)
2. Authentication (identify who the user is)
3. Authorization (check if user has permission)
4. Business logic (execute the controller action)
```

**If Authentication AFTER Authorization**:
```
❌ Authorization middleware can't see who the user is
❌ Unprotected access to all routes
❌ Security vulnerability
```

**Current Order Check**:
```csharp
// In ConfigurePipeline:
app.UseRouting();         // ✅ 1st (identify endpoint)
app.UseAuthentication();  // ✅ 2nd (identify user)
app.UseAuthorization();   // ✅ 3rd (check permissions)
```

**Recommendation**: ✅ Current order is correct

---

## 🛡️ CSRF Protection

### Location
File: `Presentation/Nop.Web.Framework/Security/AdminAntiForgeryAttribute.cs`  
Also: Various views use `@Html.AntiForgeryToken()`

### How CSRF Works

**CSRF Attack Scenario** (without protection):
```
1. User logs into: bank.com
2. User opens new tab and visits: malicious-site.com
3. Malicious site contains hidden form:
   <form action="https://bank.com/transfer" method="POST">
     <input name="amount" value="1000">
     <input name="to-account" value="attacker@evil.com">
   </form>
4. JavaScript automatically submits form
5. Bank transfers money using user's active session cookie
```

**With CSRF Protection** (current implementation):
```
1. Bank form includes token: __RequestVerificationToken=abc123xyz789
2. Malicious site cannot get token (different domain origin)
3. Malicious form submission fails: Token validation fails
4. Transfer rejected
```

### ASP.NET Core CSRF Protection

**How it works**:
1. Server generates random token: 32+ bytes, cryptographically secure
2. Server stores token in session or cookie (encrypted)
3. Form includes hidden field with token copy
4. User submits form with token
5. Server compares submitted token with stored token
6. If match: Request is legitimate
7. If mismatch: Request is rejected (400 Bad Request)

**Token Properties**:
```
- Unique per user session
- Unique per form/page
- Expires with session
- Encrypted in cookie/hidden field
- Not readable/guessable
```

### Admin Area CSRF Protection
**File**: `AdminAntiForgeryAttribute.cs`

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AdminAntiForgeryAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Only applies to POST requests
        if (context.HttpContext.Request.Method != "POST")
            return;
        
        // Only if XSRF protection enabled in settings
        var securitySettings = EngineContext.Current.Resolve<SecuritySettings>();
        if (!securitySettings.EnableXsrfProtectionForAdminArea)
            return;
        
        // Validate CSRF token
        var validator = new ValidateAntiForgeryTokenAttribute();
        validator.OnAuthorization(context);
    }
}
```

**Usage in Controllers**:
```csharp
[HttpPost]
[AdminAntiForgery]  // Validates CSRF token
public IActionResult SaveProduct(ProductModel model)
{
    // Token already validated
    // Safe to save changes
}
```

**Usage in Views**:
```html
<form method="post" action="/admin/product/save">
    @Html.AntiForgeryToken()  <!-- Generates hidden field -->
    
    <input type="text" name="Name" />
    <button type="submit">Save</button>
</form>
```

**Rendered HTML**:
```html
<form method="post" action="/admin/product/save">
    <input type="hidden" 
           name="__RequestVerificationToken" 
           value="CfDJ8EawmL8N2nJpYFx1...long encrypted value..." />
    
    <input type="text" name="Name" />
    <button type="submit">Save</button>
</form>
```

### Public Area CSRF Protection
**Attribute**: `[PublicAntiForgery]`

**Usage**:
```csharp
[HttpPost]
[PublicAntiForgery]
public IActionResult Subscribe(string email)
{
    // Newsletter subscription with CSRF protection
}
```

### AJAX CSRF Protection

**For AJAX requests**, CSRF token is typically sent via header:

```javascript
// Get token from page
var token = document.querySelector('[name="__RequestVerificationToken"]').value;

// Include in AJAX request
fetch('/api/cart/add', {
    method: 'POST',
    headers: {
        'X-CSRF-TOKEN': token,
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({ productId: 123 })
});
```

**Or using jQuery**:
```javascript
var token = $('[name="__RequestVerificationToken"]').val();

$.ajaxSetup({
    headers: {
        'X-CSRF-TOKEN': token
    }
});

$.post('/api/cart/add', { productId: 123 });
```

**Verification**:
```javascript
// Check if token is available
var token = document.querySelector('[name="__RequestVerificationToken"]');
console.log('CSRF Token:', token ? 'Present' : 'Missing');
console.log('Token Value:', token ? token.value : 'N/A');
```

**Recommendation**: ✅ Current implementation is solid

---

## 🔐 Session Security

### Location
File: `Presentation/Nop.Web/Program.cs`  
Lines: 90-95

### Session Configuration
```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
```

### IdleTimeout = 20 minutes
- **Purpose**: Session expires after 20 minutes of inactivity
- **Benefit**: Reduces risk if computer is left unattended
- **Recommendation**: ✅ Good default, can be adjusted per business requirements

### Session Cookie HttpOnly = true
- **Purpose**: Prevents JavaScript from accessing session cookie
- **Security**: Protects against XSS attacks
- **Recommendation**: ✅ Keep as `true`

### IsEssential = true
- **Purpose**: Session cookie can be set even when consent is not given
- **Reason**: Sessions are required for authentication
- **GDPR**: Session is essential for functionality, not tracking
- **Recommendation**: ✅ Keep as `true`

---

## 🔑 Security Attributes Explained

### HttpOnly Flag
| Aspect | Details |
|--------|---------|
| What | Prevents JavaScript from accessing cookie |
| Why | Mitigates XSS attacks stealing session cookies |
| How | Browser blocks `document.cookie` from reading it |
| Check | DevTools → Application → Cookies → HttpOnly column |
| Value | true/false |

**Code Check**:
```csharp
options.Cookie.HttpOnly = true;  // ✅ Should be true
```

---

### Secure Flag
| Aspect | Details |
|--------|---------|
| What | Cookie only sent over HTTPS |
| Why | Prevents MITM attacks intercepting cookies on HTTP |
| How | Browser only sends cookie to HTTPS sites |
| Check | DevTools → Network → Response Headers → Set-Cookie |
| Value | true/false or CookieSecurePolicy enum |

**Code Check**:
```csharp
// Development (can be HTTP)
options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

// Production (HTTPS only)
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
```

---

### SameSite Attribute
| Aspect | Details |
|--------|---------|
| What | Restricts cross-site cookie sending |
| Why | Prevents CSRF attacks from other websites |
| How | Browser prevents sending to cross-site requests |
| Check | DevTools → Application → Cookies → SameSite column |
| Values | Strict, Lax, None |

**Code Check**:
```csharp
options.Cookie.SameSite = SameSiteMode.Lax;  // ✅ Good default
```

---

## 🏗️ ASP.NET Core Security Features

### Automatic Security Features

#### 1. Data Protection (Encryption)
```csharp
// Automatically enabled in ASP.NET Core
// Encrypts:
// - Cookie values
// - ViewState alternative
// - Protected user data

// Data Protection Key Storage:
// Windows: DPAPI (Windows Data Protection API)
// Linux: Files in ~/.aspnet/DataProtection-Keys
// Docker: Must mount volume or use key ring
```

#### 2. Anti-Forgery Token Validation
```csharp
// Automatically validates on controllers with [ValidateAntiForgeryToken]
// ASP.NET Core checks:
// - Token presence in form/header
// - Token format validity
// - Token claim set matches user
// - Token not expired
```

#### 3. Model Validation
```csharp
// Input validation on models
// Prevents injection attacks
// Sanitizes data before use
```

---

## 📋 Configuration Best Practices

### 1. Development Configuration
```csharp
// Development: Allow HTTP for testing
if (app.Environment.IsDevelopment())
{
    // Don't require HTTPS in development
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    
    // Allow detailed error pages
    app.UseDeveloperExceptionPage();
}
```

### 2. Production Configuration
```csharp
// Production: Enforce HTTPS
else
{
    // Require HTTPS for all cookies
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    
    // Enable HSTS
    app.UseHsts();
    
    // Use error handler instead of detailed exceptions
    app.UseExceptionHandler("/Home/Error");
}
```

### 3. Cookie Security Checklist

```csharp
builder.Services.AddAuthentication()
    .AddCookie(options =>
    {
        // ✅ 1. HttpOnly prevents XSS
        options.Cookie.HttpOnly = true;
        
        // ✅ 2. Secure limits to HTTPS
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // Production
        
        // ✅ 3. SameSite prevents CSRF
        options.Cookie.SameSite = SameSiteMode.Lax;
        
        // ✅ 4. Reasonable expiration
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        
        // ✅ 5. Sliding expiration extends on activity
        options.SlidingExpiration = true;
        
        // ✅ 6. Unique cookie name (not default)
        options.Cookie.Name = "NOPCOMMERCE.AUTH";
    });
```

### 4. HTTPS/HSTS Checklist

```csharp
// ✅ 1. HTTPS redirection
app.UseHttpsRedirection();

// ✅ 2. HSTS headers (production)
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// ✅ 3. Strict content security headers
// (May be configured elsewhere)

// ✅ 4. Valid SSL certificate (infrastructure)
// (Ensure certificate is installed on server)
```

### 5. CSRF Protection Checklist

```csharp
// ✅ 1. Forms include anti-forgery token
@Html.AntiForgeryToken()

// ✅ 2. Actions validate token
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult MyAction() { }

// ✅ 3. AJAX includes token in headers
// (JavaScript sends X-CSRF-TOKEN header)

// ✅ 4. Admin area has CSRF enabled
// (Check SecuritySettings.EnableXsrfProtectionForAdminArea)
```

---

## 🔍 Verification Commands

### Verify Cookie Configuration in Code
```bash
grep -A 15 "AddCookie" Presentation/Nop.Web/Program.cs
```

### Verify HTTPS Middleware
```bash
grep -E "UseHttpsRedirection|UseHsts" Presentation/Nop.Web/Program.cs
```

### Verify CSRF Attributes
```bash
grep -r "AdminAntiForgery\|PublicAntiForgery" Presentation/Nop.Web/
```

### Verify Session Configuration
```bash
grep -A 5 "AddSession" Presentation/Nop.Web/Program.cs
```

---

## ✅ Security Configuration Scorecard

| Feature | Status | Location | Notes |
|---------|--------|----------|-------|
| Cookie HttpOnly | ✅ Enabled | Program.cs:104 | Prevents XSS |
| Cookie SecurePolicy | ✅ SameAsRequest | Program.cs:105 | Good for dev, change for prod |
| Cookie SameSite | ✅ Lax | Program.cs:106 | Good CSRF protection |
| Cookie Name | ✅ Custom | Program.cs:103 | Non-standard name |
| Cookie Expiration | ✅ 30 days | Program.cs:114 | Reasonable timeout |
| Sliding Expiration | ✅ Enabled | Program.cs:115 | Extends on activity |
| HTTPS Redirection | ✅ Enabled | Program.cs:552 | Redirects HTTP to HTTPS |
| HSTS | ✅ Enabled (prod) | Program.cs:547 | Disabled in dev |
| Auth Middleware Order | ✅ Correct | Program.cs:566-571 | Auth before Authorization |
| CSRF Protection | ✅ Implemented | AdminAntiForgeryAttribute.cs | Admin and public areas |
| Session Security | ✅ Configured | Program.cs:90-95 | HttpOnly, 20min timeout |

---

**Summary**: The security configuration is well-implemented with proper cookie attributes, HTTPS support, CSRF protection, and middleware ordering. Production deployments should adjust SecurePolicy to `Always` for enforced HTTPS.

