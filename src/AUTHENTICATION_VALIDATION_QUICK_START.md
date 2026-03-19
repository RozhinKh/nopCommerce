# Authentication Flow Validation - Quick Start

**Duration**: 5-10 minutes
**Goal**: Quickly validate that Forms Authentication migration works
**Audience**: Developers, QA, DevOps

---

## 60-Second Smoke Test

### Step 1: Build & Run Tests (30 seconds)

```bash
cd src
dotnet build NopCommerce.sln
dotnet test Tests/Nop.Services.Tests/Authentication/ --logger=console
```

### Step 2: Check Results (30 seconds)

✅ **Expected Output**:
```
  AuthenticationTests
    ✓ TestSuccessfulLoginSetsAuthenticationCookie
    ✓ TestSuccessfulLoginWithPersistentCookie
    ✓ TestFailedLoginWithInvalidCredentials
    ✓ TestLogoutClearsAuthenticationCookie
    ✓ TestClaimsPrincipalContainsRequiredClaims

  AuthorizationTests
    ✓ TestAdminCanAccessAdminEndpoints
    ✓ TestRegularUserCannotAccessAdminEndpoints
    ✓ TestRoleNameCaseSensitivity

Test Run Summary: All tests passed!
```

❌ **If tests fail**:
- Check error message for specific test failure
- See Troubleshooting section below
- Verify prerequisites are met

---

## 5-Minute Manual Smoke Test

### Setup
1. Open browser (Chrome recommended)
2. Open DevTools (F12)
3. Go to Application → Cookies tab

### Test 1: Login (1 minute)

1. Navigate to `http://localhost:port/login`
2. Enter valid credentials:
   - Email/Username: `admin@example.com` or `admin`
   - Password: `123456` (test password)
3. Click "Log In"

**Expected**:
- Page redirects to home page
- In DevTools → Cookies, see `NOPCOMMERCE.AUTH` cookie
- Cookie shows:
  - Value: `<long encrypted string>`
  - Domain: `localhost`
  - Path: `/`
  - HttpOnly: ✓ (checked)
  - Secure: varies (checked if HTTPS)
  - SameSite: Lax
  - Max-Age: 2592000 (30 days)

### Test 2: Verify Claims (1 minute)

1. Stay logged in
2. Open browser console (F12 → Console tab)
3. Navigate to any protected page like `/account/info`
4. Check network tab for authentication in request

**Expected**:
- Page loads without redirect to login
- Request headers contain `Cookie: NOPCOMMERCE.AUTH=...`
- Page shows authenticated user information

### Test 3: Role-Based Authorization (1 minute)

1. Logged in as regular user (not admin)
2. Try accessing `/admin/dashboard`

**Expected**:
- Redirected to `/access-denied` page
- Message: "You do not have permission to access this resource"

3. Try accessing `/admin/dashboard` as admin user

**Expected**:
- Admin dashboard loads successfully
- Can see admin controls and menu

### Test 4: Logout (1 minute)

1. Click "Logout" button
2. Open DevTools → Cookies

**Expected**:
- Page redirects to home page
- `NOPCOMMERCE.AUTH` cookie disappears from Cookies tab
- Trying to access protected page redirects to login

### Test 5: Invalid Login (1 minute)

1. Navigate to `/login`
2. Enter invalid credentials:
   - Email: `nonexistent@example.com`
   - Password: `wrongpassword`
3. Click "Log In"

**Expected**:
- Login form redisplays with error message
- No `NOPCOMMERCE.AUTH` cookie created
- DevTools → Cookies tab is empty (no auth cookie)

---

## Quick Validation Checklist

### Authentication ✓
- [ ] Login with valid credentials sets `NOPCOMMERCE.AUTH` cookie
- [ ] Invalid credentials don't set cookie
- [ ] Logout clears cookie
- [ ] Subsequent requests include cookie

### Security ✓
- [ ] Cookie has `HttpOnly` flag
- [ ] Cookie has `Secure` flag (HTTPS only)
- [ ] Cookie has `SameSite=Lax`
- [ ] Cookie expires in 30 days

### Authorization ✓
- [ ] Admin can access `/admin/*` pages
- [ ] Regular user cannot access `/admin/*` pages
- [ ] Non-authenticated users redirected to `/login`
- [ ] Invalid URL returns 404 or access denied

### Claims ✓
- [ ] Authenticated user shows name/email on pages
- [ ] User roles display correctly
- [ ] Profile page shows correct user information

### Persistence ✓
- [ ] Click through multiple pages while logged in
- [ ] All pages recognize authentication (no unexpected logouts)
- [ ] Cookie value remains same across requests

---

## Automated Tests Quick Reference

### Run Specific Test Category

```bash
# Login/logout tests only
dotnet test Tests/Nop.Services.Tests/Authentication/AuthenticationTests.cs `
    -k "Login or Logout"

# Authorization tests only
dotnet test Tests/Nop.Services.Tests/Authentication/AuthorizationTests.cs

# Cookie tests only
dotnet test Tests/Nop.Services.Tests/Authentication/AuthenticationTests.cs `
    -k "Cookie"

# Claims tests only
dotnet test Tests/Nop.Services.Tests/Authentication/AuthenticationTests.cs `
    -k "Claims"
```

### View Test Results in Detail

```bash
# Generate detailed HTML report
dotnet test Tests/Nop.Services.Tests/Authentication/ `
    --logger:"trx;LogFileName=auth-tests.trx" `
    --results-directory="TestResults"

# View in Visual Studio Test Explorer
# Test → Test Explorer (Ctrl+E, T)
# Right-click test → View Output
```

---

## Common Issues & Quick Fixes

### Issue: Login succeeds but no cookie appears

**Quick Fix**:
```csharp
// Check in Program.cs - verify this line exists
builder.Services.AddHttpContextAccessor();
```

**Also check**:
- Is authentication middleware in pipeline? (`app.UseAuthentication()`)
- Is HttpContext accessible in FormsAuthenticationService?

---

### Issue: [Authorize(Roles = "...")] not working

**Quick Fix**:
```csharp
// Verify role claims are added in FormsAuthenticationService.CreateClaimsPrincipal()
foreach (var role in customer.CustomerRoles)
{
    claims.Add(new Claim(ClaimTypes.Role, role.Name));
}
```

**Also check**:
- Role names exactly match (case-sensitive)
- Customer.CustomerRoles is loaded (not null/empty)

---

### Issue: Cookie not persisting across requests

**Quick Fix**:
- Clear browser cookies completely
- Close and reopen browser
- Try different browser
- Check if cookie is being deleted by redirect response

---

### Issue: "HttpContext is not available" error

**Quick Fix**:
```csharp
// Ensure FormsAuthenticationService is initialized with IHttpContextAccessor
// In dependency registration:
builder.Register<IAuthenticationService, FormsAuthenticationService>()
    .InstancePerLifetimeScope();

// And verify this is registered:
builder.Services.AddHttpContextAccessor();
```

---

## Performance Tips

- ✅ Sliding expiration reduces re-login frequency
- ✅ HttpOnly flag prevents JavaScript overhead
- ✅ SameSite=Lax provides CSRF protection without extra redirects
- ✅ Cached customer lookups reduce database queries

---

## Security Best Practices

1. **Always use HTTPS in production**
   - Enables `Secure` cookie flag
   - Prevents man-in-the-middle attacks

2. **Never log authentication cookies**
   - Cookie values contain encrypted sensitive data
   - Always hash/redact in logs

3. **Monitor authentication failures**
   - Log failed login attempts
   - Alert on repeated failures (brute force detection)

4. **Keep credentials secure**
   - Use password hashing (already done by nopCommerce)
   - Never send passwords in clear text
   - Use HTTPS for login form

5. **Implement account lockout**
   - Lock after N failed attempts
   - nopCommerce has this built-in

---

## Test Data for Quick Testing

### Admin User
- Email: `admin@example.com`
- Username: `admin` (if enabled)
- Password: `123456` (default test password)
- Role: Administrators

### Regular User
- Email: `user@example.com`
- Username: `testuser`
- Password: `password`
- Role: Registered

### Vendor User
- Email: `vendor@example.com`
- Username: `vendor`
- Password: `password`
- Role: Vendors, Registered

---

## Next Steps

If all quick validation passes:
1. ✅ Forms Authentication migration successful
2. ✅ Cookie-based authentication working
3. ✅ Role-based authorization functional

If issues found:
1. ❌ Review detailed testing guide: `AUTHENTICATION_TESTING_GUIDE.md`
2. ❌ Check troubleshooting section in detailed guide
3. ❌ Review implementation in `FormsAuthenticationService.cs`
4. ❌ Verify `Program.cs` configuration matches specifications

---

**Duration**: 5-10 minutes
**Result**: Pass/Fail determination for authentication migration

