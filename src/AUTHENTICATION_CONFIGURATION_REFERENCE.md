# Authentication Configuration Reference

**Purpose**: Complete reference for authentication configuration in ASP.NET Core migration
**Scope**: Cookie configuration, claims setup, authorization, and security settings
**Audience**: Developers, DevOps, Security teams

---

## Table of Contents

1. [Configuration Files](#configuration-files)
2. [Cookie Authentication Settings](#cookie-authentication-settings)
3. [Claims Configuration](#claims-configuration)
4. [Authorization Attributes](#authorization-attributes)
5. [Middleware Pipeline](#middleware-pipeline)
6. [Dependency Injection](#dependency-injection)
7. [Security Settings](#security-settings)
8. [Custom Configuration](#custom-configuration)

---

## Configuration Files

### Program.cs

**File**: `src/Presentation/Nop.Web/Program.cs`
**Lines**: 97-119 (Authentication configuration section)

```csharp
// Step 1: Register HTTP context accessor (required for authentication service)
builder.Services.AddHttpContextAccessor();

// Step 2: Configure authentication middleware
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        // Cookie configuration
        options.Cookie.Name = "NOPCOMMERCE.AUTH";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        
        // Paths
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
        
        // Timeout
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });

// Step 3: Register authorization service
builder.Services.AddAuthorization();
```

### appsettings.json

**File**: `src/Presentation/Nop.Web/appsettings.json`

Current configuration uses hardcoded values in Program.cs. To make it configurable:

```json
{
  "NopConfig": {
    "Authentication": {
      "CookieName": "NOPCOMMERCE.AUTH",
      "CookieTimeout": "30.00:00:00",
      "LoginPath": "/login",
      "LogoutPath": "/logout",
      "AccessDeniedPath": "/access-denied",
      "HttpOnly": true,
      "SecurePolicy": "SameAsRequest",
      "SameSite": "Lax",
      "SlidingExpiration": true
    }
  }
}
```

---

## Cookie Authentication Settings

### Complete Cookie Configuration

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `options.Cookie.Name` | string | `"NOPCOMMERCE.AUTH"` | Cookie identifier name |
| `options.Cookie.HttpOnly` | bool | `true` | Prevents JavaScript access (XSS protection) |
| `options.Cookie.SecurePolicy` | CookieSecurePolicy | `SameAsRequest` | `Always` = HTTPS only, `Never` = HTTP ok, `SameAsRequest` = context-aware |
| `options.Cookie.SameSite` | SameSiteMode | `Lax` | `Strict` = no cross-site, `Lax` = safe methods allowed, `None` = all cross-site (needs Secure) |
| `options.Cookie.Domain` | string | null | Cookie domain scope (null = current domain only) |
| `options.Cookie.Path` | string | `"/"` | Cookie path scope |
| `options.Cookie.Expiration` | TimeSpan | null | Absolute expiration (use ExpireTimeSpan instead) |
| `options.ExpireTimeSpan` | TimeSpan | 30 days | Sliding window expiration period |
| `options.SlidingExpiration` | bool | `true` | Reset expiration on each request |
| `options.LoginPath` | PathString | `"/login"` | Redirect path for unauthenticated users |
| `options.LogoutPath` | PathString | `"/logout"` | Logout endpoint path |
| `options.AccessDeniedPath` | PathString | `"/access-denied"` | Redirect path for unauthorized users |

### Cookie Behavior Examples

#### Scenario 1: User Logs In
```
Time: Day 1, 10:00 AM
Action: User logs in
Result: Cookie set with expiration = Day 31, 10:00 AM
```

#### Scenario 2: Sliding Expiration Active
```
Time: Day 1, 10:00 AM → Login
       Day 5, 3:00 PM → User visits page
Action: User makes request while logged in
Result: Cookie expiration extended to Day 35, 3:00 PM (resets counter)
```

#### Scenario 3: Inactive User
```
Time: Day 1, 10:00 AM → Login
      Day 31, 10:01 AM → User returns
Action: No requests made between login and day 31
Result: Cookie expired, user must re-login
```

#### Scenario 4: Persistent Cookie (Remember Me)
```
Time: Day 1, 10:00 AM
Action: Login with "Remember Me" checked
Parameter: IsPersistent = true
Result: Cookie marked as persistent
        Browser keeps cookie even after browser closes
```

---

## Claims Configuration

### CreateClaimsPrincipal Implementation

**File**: `src/Libraries/Nop.Services/Authentication/FormsAuthenticationService.cs`
**Lines**: 80-111

```csharp
protected virtual ClaimsPrincipal CreateClaimsPrincipal(Customer customer)
{
    var claims = new List<Claim>
    {
        // Custom claim for customer identification and lookup
        new Claim("customer_identifier", 
            _customerSettings.UsernamesEnabled ? customer.Username : customer.Email),
        
        // Standard identity claims
        new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
        new Claim(ClaimTypes.Name, 
            _customerSettings.UsernamesEnabled ? customer.Username : customer.Email),
        new Claim(ClaimTypes.Email, customer.Email),
    };

    // Add role claims (one per role)
    if (customer.CustomerRoles != null)
    {
        foreach (var customerRole in customer.CustomerRoles)
        {
            if (customerRole != null && !string.IsNullOrEmpty(customerRole.Name))
            {
                claims.Add(new Claim(ClaimTypes.Role, customerRole.Name));
            }
        }
    }

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    return new ClaimsPrincipal(identity);
}
```

### Standard Claims Reference

| Claim Type | Value | Purpose |
|-----------|-------|---------|
| `customer_identifier` | `"admin"` or `"admin@example.com"` | Custom claim for database lookup |
| `ClaimTypes.NameIdentifier` | `"1"` (customer ID) | Unique customer identifier |
| `ClaimTypes.Name` | `"admin"` or `"admin@example.com"` | Display name |
| `ClaimTypes.Email` | `"admin@example.com"` | Customer email address |
| `ClaimTypes.Role` | `"Administrators"` | Role claim (repeats for each role) |
| `ClaimTypes.Role` | `"Registered"` | Additional role |

### Accessing Claims in Controllers

```csharp
[Authorize]
public IActionResult Dashboard()
{
    // Check if authenticated
    if (!User.Identity.IsAuthenticated)
        return RedirectToAction("Login", "Customer");
    
    // Get individual claims
    var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var email = User.FindFirst(ClaimTypes.Email)?.Value;
    var identifier = User.FindFirst("customer_identifier")?.Value;
    
    // Check roles
    var isAdmin = User.IsInRole("Administrators");
    
    // Get all claims
    var allClaims = User.Claims.ToList();
    
    return View();
}
```

---

## Authorization Attributes

### [Authorize] - Basic Authentication Check

**Purpose**: Require user to be authenticated

**Usage**:
```csharp
[Authorize]
public IActionResult AccountInfo()
{
    // Only authenticated users can access
    return View();
}
```

**Behavior**:
- Unauthenticated users → Redirect to `/login?returnUrl=/account/info`
- Authenticated users → Access granted
- After login → Redirect back to original URL

**Example: Customer Controller**
```csharp
[Authorize]
public IActionResult Orders()
{
    var customer = _workContext.CurrentCustomer;
    var orders = _orderService.SearchOrders(customerId: customer.Id);
    return View(orders);
}
```

### [Authorize(Roles = "RoleName")] - Role-Based Authorization

**Purpose**: Require user to have specific role

**Single Role**:
```csharp
[Authorize(Roles = "Administrators")]
public IActionResult AdminPanel()
{
    // Only admins can access
    return View();
}
```

**Multiple Roles** (user needs ONE of these roles):
```csharp
[Authorize(Roles = "Administrators,VendorAdmins,Moderators")]
public IActionResult StaffDashboard()
{
    // Users with any of these roles can access
    return View();
}
```

**Behavior**:
- User has role → Access granted
- User lacks role → Redirect to `/access-denied`
- User not authenticated → Redirect to `/login`

**Common Role Names**:
| Role | Constant | Description |
|------|----------|-------------|
| Administrators | `"Administrators"` | System administrators with full access |
| Registered | `"Registered"` | Standard registered customers |
| Guests | `"Guests"` | Anonymous/guest users |
| Vendors | `"Vendors"` | Vendor/seller users |
| VendorAdmins | `"VendorAdmins"` | Vendor administrators |
| Moderators | `"Moderators"` | Forum/content moderators |

### [AllowAnonymous] - Override Authorization

**Purpose**: Allow unauthenticated access to specific action

**Usage**:
```csharp
[AllowAnonymous]
public IActionResult Login(string returnUrl)
{
    // Everyone can access login page
    return View();
}

[Authorize]
public partial class CustomerController : BasePublicController
{
    [AllowAnonymous]
    public ActionResult DownloadGuestOrder(Guid orderNumber)
    {
        // Guest can download their order without login
        return File(...);
    }
}
```

---

## Middleware Pipeline

### Required Middleware Order

The authentication and authorization middleware must be in specific order:

```csharp
var app = builder.Build();

// 1. Static files (no authentication needed)
app.UseStaticFiles();

// 2. Install detection middleware
if (needsInstallation)
{
    app.UseInstallationMiddleware();
}

// 3. Routing (must come before auth for correct behavior)
app.UseRouting();

// 4. Authentication (reads cookie, validates, populates User)
app.UseAuthentication();

// 5. Authorization (checks [Authorize] attributes)
app.UseAuthorization();

// 6. Session middleware (if using sessions)
app.UseSession();

// 7. Culture/localization
app.UseRequestLocalization();

// 8. Endpoint mapping (where authorization checks happen)
app.MapControllers();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
```

**Key Points**:
- Authentication must come BEFORE Authorization
- Authorization must come AFTER Routing
- If order is wrong, [Authorize] attributes won't work
- Session middleware can come after Authorization if needed

---

## Dependency Injection

### Registering Authentication Service

**File**: `src/Libraries/Nop.Services/Infrastructure/DependencyRegistrar.cs`

```csharp
public void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register authentication service
    builder.RegisterType<FormsAuthenticationService>()
        .As<IAuthenticationService>()
        .InstancePerLifetimeScope();
    
    // Register permission service (for permission checks)
    builder.RegisterType<PermissionService>()
        .As<IPermissionService>()
        .SingleInstance();
}
```

### Constructor Injection Example

```csharp
public partial class CustomerController : BasePublicController
{
    private readonly IAuthenticationService _authenticationService;
    
    public CustomerController(
        IAuthenticationService authenticationService,
        ICustomerService customerService,
        // ... other dependencies
    )
    {
        _authenticationService = authenticationService;
    }
    
    public ActionResult Login(LoginModel model, string returnUrl)
    {
        if (modelIsValid)
        {
            // Use authentication service
            _authenticationService.SignIn(customer, model.RememberMe);
        }
    }
}
```

---

## Security Settings

### HTTPS Configuration

**Production (HTTPS)**:
```csharp
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
```

**Development (HTTP)**:
```csharp
options.Cookie.SecurePolicy = CookieSecurePolicy.Never;
```

**Context-Aware (Recommended)**:
```csharp
options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
// Automatically uses Secure flag if request is HTTPS
// No Secure flag if request is HTTP
```

### SameSite Protection

**Lax (Recommended)**:
```csharp
options.Cookie.SameSite = SameSiteMode.Lax;
// Cookie sent in safe cross-site requests (GET)
// Cookie NOT sent in unsafe cross-site requests (POST)
```

**Strict**:
```csharp
options.Cookie.SameSite = SameSiteMode.Strict;
// Cookie NEVER sent in cross-site requests
// May break some functionality (external redirects, federated auth)
```

**None** (requires Secure):
```csharp
options.Cookie.SameSite = SameSiteMode.None;
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
// Cookie sent in all cross-site requests
// Only if connection is HTTPS (Secure flag required)
```

### HttpOnly Flag

**Always Enabled**:
```csharp
options.Cookie.HttpOnly = true;
```

**Why**:
- Prevents JavaScript access: `document.cookie` returns empty for HttpOnly cookies
- Protects against XSS attacks that try to steal authentication tokens
- Minimal performance impact (JavaScript cookies aren't needed for authentication)

---

## Custom Configuration

### Making Cookie Settings Configurable

**Option 1: Configuration File (appsettings.json)**

```json
{
  "NopConfig": {
    "Authentication": {
      "CookieName": "NOPCOMMERCE.AUTH",
      "CookieTimeout": "30.00:00:00",
      "LoginPath": "/login",
      "LogoutPath": "/logout",
      "AccessDeniedPath": "/access-denied",
      "CookieHttpOnly": true,
      "CookieSecurePolicy": "SameAsRequest",
      "CookieSameSite": "Lax",
      "SlidingExpiration": true
    }
  }
}
```

**Option 2: Configuration Code**

```csharp
var authConfig = configuration.GetSection("NopConfig:Authentication");

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.Cookie.Name = authConfig["CookieName"] ?? "NOPCOMMERCE.AUTH";
        options.LoginPath = authConfig["LoginPath"] ?? "/login";
        options.LogoutPath = authConfig["LogoutPath"] ?? "/logout";
        options.AccessDeniedPath = authConfig["AccessDeniedPath"] ?? "/access-denied";
        
        options.Cookie.HttpOnly = bool.Parse(authConfig["CookieHttpOnly"] ?? "true");
        options.Cookie.SameSite = Enum.Parse<SameSiteMode>(
            authConfig["CookieSameSite"] ?? "Lax");
        
        options.ExpireTimeSpan = TimeSpan.Parse(
            authConfig["CookieTimeout"] ?? "30.00:00:00");
        options.SlidingExpiration = bool.Parse(
            authConfig["SlidingExpiration"] ?? "true");
    });
```

### Custom Claims Addition

To add custom claims (beyond standard claims), modify `CreateClaimsPrincipal()`:

```csharp
protected virtual ClaimsPrincipal CreateClaimsPrincipal(Customer customer)
{
    var claims = new List<Claim>
    {
        // ... existing claims ...
        new Claim(ClaimTypes.Email, customer.Email),
    };

    // Add custom claims
    if (customer.IsActive)
    {
        claims.Add(new Claim("status", "active"));
    }
    
    if (customer.VendorId.HasValue)
    {
        claims.Add(new Claim("vendor_id", customer.VendorId.ToString()));
    }
    
    if (customer.IsSystemAccount)
    {
        claims.Add(new Claim("system_account", "true"));
    }

    // ... rest of method ...
    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    return new ClaimsPrincipal(identity);
}
```

### Custom Authorization Policies

```csharp
// In Program.cs
builder.Services.AddAuthorization(options =>
{
    // Role-based policy
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Administrators"));
    
    // Custom claim policy
    options.AddPolicy("VendorOnly", policy =>
        policy.RequireClaim("vendor_id"));
    
    // Complex policy
    options.AddPolicy("StaffAccess", policy =>
        policy.RequireAssertion(context =>
            context.User.IsInRole("Administrators") ||
            context.User.IsInRole("VendorAdmins") ||
            context.User.IsInRole("Moderators")));
});

// Usage in controller
[Authorize(Policy = "AdminOnly")]
public IActionResult AdminPanel() { }

[Authorize(Policy = "VendorOnly")]
public IActionResult VendorDashboard() { }

[Authorize(Policy = "StaffAccess")]
public IActionResult StaffTools() { }
```

---

## Troubleshooting Configuration Issues

### Issue: Cookie Not Set

**Check**:
1. `builder.Services.AddHttpContextAccessor()` is called (line 87 in Program.cs)
2. `IHttpContextAccessor` is available in FormsAuthenticationService
3. `app.UseAuthentication()` is in middleware pipeline

**Fix**:
```csharp
// Program.cs line 87
builder.Services.AddHttpContextAccessor();

// Program.cs middleware section
app.UseAuthentication();
app.UseAuthorization();
```

### Issue: [Authorize] Not Working

**Check**:
1. Middleware order: Authentication before Authorization
2. Role names match exactly (case-sensitive)
3. Customer.CustomerRoles is loaded from database

**Fix**:
```csharp
// Correct middleware order
app.UseRouting();
app.UseAuthentication();  // BEFORE Authorization
app.UseAuthorization();   // AFTER Authentication
```

### Issue: Cookie Persists When It Shouldn't

**Check**:
1. SlidingExpiration is enabled (extends on every request)
2. Logout properly calls SignOutAsync
3. Cookie Max-Age not infinite

**Fix**:
```csharp
// Verify logout is called
public IActionResult Logout()
{
    _authenticationService.SignOut();  // Clears cookie
    return RedirectToRoute("HomePage");
}
```

---

## Performance Considerations

1. **Claims Caching**: Claims are stored in cookie (encrypted), not fetched per request
2. **Database Lookups**: Customer resolved from claims identifier, then loaded once per request
3. **Sliding Expiration**: Extends cookie on every request (small overhead)
4. **Role Checks**: In-memory claim comparison (no database lookup)

---

## Migration Notes

**From Forms Authentication**:
- Old: `HttpContext.User` type was `System.Web.Security.FormsAuthenticationTicket`
- New: `HttpContext.User` type is `System.Security.Claims.ClaimsPrincipal`
- Behavior: Functionally equivalent, implementation changed

---

**End of Configuration Reference**

