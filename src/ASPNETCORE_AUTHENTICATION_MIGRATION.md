# ASP.NET Core Cookie-Based Authentication Migration

## Overview

This document describes the migration of nopCommerce from `System.Web.Security.FormsAuthentication` (ASP.NET MVC) to ASP.NET Core's built-in cookie-based authentication middleware.

## Changes Made

### 1. FormsAuthenticationService Refactoring

**File**: `src/Libraries/Nop.Services/Authentication/FormsAuthenticationService.cs`

#### Key Changes:

- **Removed Dependencies**:
  - Removed `System.Web` and `System.Web.Security` using statements
  - Removed `HttpContextBase` dependency (replaced with `IHttpContextAccessor`)
  - Removed `FormsAuthenticationTicket` and `FormsAuthentication` static methods

- **New Dependencies**:
  - `Microsoft.AspNetCore.Authentication`
  - `Microsoft.AspNetCore.Authentication.Cookies`
  - `Microsoft.AspNetCore.Http`
  - `System.Security.Claims`
  - `System.Threading.Tasks`

- **Constructor Changes**:
  ```csharp
  // Old
  public FormsAuthenticationService(HttpContextBase httpContext,
      ICustomerService customerService, CustomerSettings customerSettings)
  
  // New
  public FormsAuthenticationService(IHttpContextAccessor httpContextAccessor,
      ICustomerService customerService, CustomerSettings customerSettings)
  ```

#### Implementation Details:

**Claims-Based Authentication**:
- Customer information is now stored in `System.Security.Claims` instead of encrypted tickets
- Created `CreateClaimsPrincipal()` method that generates claims from customer data:
  - `customer_identifier`: Custom claim storing username or email
  - `ClaimTypes.NameIdentifier`: Customer ID
  - `ClaimTypes.Name`: Username or email
  - `ClaimTypes.Email`: Customer email
  - `ClaimTypes.Role`: One claim for each customer role (for role-based authorization)

**SignIn/SignOut Flow**:
- `SignIn(Customer, bool)`: Synchronous method that calls `SignInAsync()` internally
  - Uses `HttpContext.SignInAsync()` with `CookieAuthenticationDefaults.AuthenticationScheme`
  - Sets `AuthenticationProperties` with expiration and persistence settings
  
- `SignOut()`: Synchronous method that calls `SignOutAsync()` internally
  - Uses `HttpContext.SignOutAsync()` to clear the authentication cookie

- `SignInAsync()` and `SignOutAsync()`: Async versions for direct use when needed

**Customer Resolution**:
- `GetAuthenticatedCustomer()`: Reads from `HttpContext.User.Identity` (claims principal)
  - Extracts the `customer_identifier` claim
  - Loads the full Customer entity from database using username or email
  - Validates customer status (Active, not deleted, not requiring re-login)
  - Caches the customer object for request scope

#### Async-Over-Sync Pattern:

The `IAuthenticationService` interface uses synchronous methods, but ASP.NET Core's authentication uses async:

```csharp
public virtual void SignIn(Customer customer, bool createPersistentCookie)
{
    // Bridge pattern: call async method from sync
    var task = SignInAsync(customer, createPersistentCookie);
    task.GetAwaiter().GetResult();
}
```

This is necessary because:
1. Controllers are still using synchronous action methods
2. The interface contract requires synchronous methods
3. ASP.NET Core's auth middleware is async

### 2. Program.cs Updates

**File**: `src/Presentation/Nop.Web/Program.cs`

#### Changes in `ConfigureServices()`:

```csharp
// 1. Added HTTP context accessor registration
builder.Services.AddHttpContextAccessor();

// 2. Updated cookie authentication configuration
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        // Cookie name (preserved from Forms Authentication)
        options.Cookie.Name = "NOPCOMMERCE.AUTH";
        
        // Security settings
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
        
        // Authentication paths
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
        
        // Expiration (30 days, matching Forms Authentication)
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });
```

#### Cookie Settings Mapping:

| Forms Authentication | ASP.NET Core Cookie Auth | Value |
|---|---|---|
| Cookie Name | `options.Cookie.Name` | "NOPCOMMERCE.AUTH" |
| HttpOnly | `options.Cookie.HttpOnly` | `true` |
| Secure | `options.Cookie.SecurePolicy` | `SameAsRequest` |
| SameSite | `options.Cookie.SameSite` | `Lax` |
| Timeout | `options.ExpireTimeSpan` | 30 days |
| IsPersistent | `AuthenticationProperties.IsPersistent` | From `createPersistentCookie` param |

#### Encryption:

- **Automatic**: ASP.NET Core's cookie authentication handler automatically encrypts/decrypts cookies using the Data Protection API (DPAPI)
- **No Custom Logic Needed**: Unlike Forms Authentication which required explicit `Encrypt()`/`Decrypt()` calls, ASP.NET Core handles this transparently

### 3. Middleware Pipeline

The cookie authentication middleware is configured in the request pipeline:

```
Static Files → Install Detection → Routing → Authentication → Authorization → Session → Culture
```

The authentication middleware validates the cookie and populates `HttpContext.User` with the claims principal before reaching the authorization middleware.

## Role-Based Authorization

The claims-based system supports `[Authorize(Roles = "...")]` attributes:

```csharp
[Authorize(Roles = "Administrators")]
public ActionResult AdminPanel()
{
    // Only users with "Administrators" role can access
}
```

How it works:
1. Customer roles are added as `ClaimTypes.Role` claims during sign-in
2. The authorization middleware checks if `HttpContext.User.IsInRole("RoleName")`
3. For role-based authorization, the framework checks claims of type `ClaimTypes.Role`

## Claims-Based Authorization

For permission-based access control, use custom claims:

```csharp
// In CreateClaimsPrincipal(), add permission claims if needed
claims.Add(new Claim("permission", "product.manage"));

// In controller or handler
if (User.HasClaim("permission", "product.manage"))
{
    // User has the permission
}
```

## Database Compatibility

**No Database Changes Required**:
- Customer roles are fetched from the database as before
- No schema changes to `Customer` or `CustomerRole` tables
- Permissions can be loaded dynamically if needed

## Backward Compatibility

**Breaking Changes**:
- No direct access to `FormsAuthenticationTicket` (replaced with claims)
- HttpContextBase no longer available in FormsAuthenticationService (use IHttpContextAccessor)

**Non-Breaking**:
- `IAuthenticationService` interface unchanged
- Controller login/logout endpoints work the same
- Customer.CustomerRoles collection works the same
- Existing role checks continue to work

## Configuration Files

No web.config changes needed. All configuration is in `Program.cs` and `appsettings.json`.

### appsettings.json (if customization needed)

The current implementation uses hardcoded values in Program.cs. To make it configurable:

```json
{
  "NopConfig": {
    "Authentication": {
      "CookieName": "NOPCOMMERCE.AUTH",
      "LoginPath": "/login",
      "LogoutPath": "/logout",
      "AccessDeniedPath": "/access-denied",
      "ExpireTimeSpan": "30.00:00:00"
    }
  }
}
```

## Testing Checklist

- [ ] User can log in with correct credentials
- [ ] Authentication cookie is set with correct name and flags
- [ ] User is redirected to login page when accessing protected content while unauthenticated
- [ ] `[Authorize]` attribute blocks unauthenticated access
- [ ] `[Authorize(Roles = "Admin")]` blocks non-admin users
- [ ] User roles appear in `User.IsInRole()` checks
- [ ] Cookie is cleared on logout
- [ ] User cannot access protected content after logout
- [ ] Cookie persists across requests (within 30-day window)
- [ ] Cookie is HttpOnly and Secure (when applicable)
- [ ] Sliding expiration extends cookie lifetime on each request

## Troubleshooting

**Issue**: Users not authenticated after login
- **Check**: Ensure `IHttpContextAccessor` is registered (done in Program.cs)
- **Check**: Verify `AddHttpContextAccessor()` is called before Autofac setup
- **Check**: Confirm cookie name matches in configuration

**Issue**: Roles not working with `[Authorize(Roles = "...")]`
- **Check**: Ensure customer.CustomerRoles are loaded from database
- **Check**: Verify role names match exactly (case-sensitive)
- **Check**: Check that CreateClaimsPrincipal() adds role claims

**Issue**: Cookie not being set
- **Check**: Verify authentication middleware is in pipeline before authorization
- **Check**: Ensure `SignInAsync()` completes without exceptions
- **Check**: Check browser console for HTTPS/secure flag issues

## Related Files

- `src/Libraries/Nop.Services/Authentication/IAuthenticationService.cs` - Interface (unchanged)
- `src/Presentation/Nop.Web/Controllers/CustomerController.cs` - Login/logout endpoints (unchanged)
- `src/Presentation/Nop.Web.Framework/DependencyRegistrar.cs` - DI registration (line 284 unchanged)
- `src/Presentation/Nop.Web.Framework/WebWorkContext.cs` - Uses IAuthenticationService (unchanged)

## References

- [ASP.NET Core Cookie Authentication](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/cookies)
- [Claims-Based Authorization](https://docs.microsoft.com/en-us/aspnet/core/security/authorization/claims)
- [Data Protection in ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/security/data-protection/introduction)
