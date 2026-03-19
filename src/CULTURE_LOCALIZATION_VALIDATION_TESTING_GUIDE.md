# Culture and Localization Validation Testing Guide

## Quick Start

This guide provides step-by-step instructions for testing and validating the culture and localization handling in the ASP.NET Core migration.

## Prerequisites

- .NET 8.0 SDK installed
- NopCommerce database installed and configured
- Application running and accessible
- Test framework: xUnit

## Test Execution

### Running All Localization Tests

```bash
# Run all culture/localization related tests
dotnet test src/Tests/Nop.Web.MVC.Tests/Framework/ --filter "CultureMiddleware or LanguagePersistence or LocaleFormatting or LocalizationResource or CultureRoleArea"

# Or run each test file individually
dotnet test src/Tests/Nop.Web.MVC.Tests/Framework/CultureMiddlewareTests.cs -v
dotnet test src/Tests/Nop.Web.MVC.Tests/Framework/LanguagePersistenceTests.cs -v
dotnet test src/Tests/Nop.Web.MVC.Tests/Framework/LocaleFormattingTests.cs -v
dotnet test src/Tests/Nop.Web.MVC.Tests/Framework/LocalizationResourceTests.cs -v
dotnet test src/Tests/Nop.Web.MVC.Tests/Framework/CultureRoleAreaTests.cs -v
```

## Manual Testing Procedures

### Test 1: Verify CultureMiddleware Sets Thread.CurrentCulture

**Objective:** Ensure middleware correctly sets thread culture based on user language preference

**Steps:**
1. Start the application
2. Log in as an English user
3. Add a debug breakpoint in `CultureMiddleware.InvokeAsync()`
4. Make a request to any page
5. Verify `Thread.CurrentThread.CurrentCulture.Name` equals "en-US" (or appropriate language culture)
6. Switch to a German user
7. Make another request
8. Verify `Thread.CurrentThread.CurrentCulture.Name` equals "de-DE"

**Expected Result:** Thread culture changes based on user's language preference

### Test 2: Verify Language Selection Persists Across Requests

**Objective:** Confirm language preference persists in user profile across multiple requests

**Steps:**
1. Create a test customer account
2. Set language preference to German (de-DE)
3. Navigate to different pages (home, catalog, cart, etc.)
4. Check browser developer tools → Application → Cookies
5. Refresh the page multiple times
6. Navigate back to language selection
7. Verify German is still selected

**Expected Result:** Language preference persists across all page navigations

### Test 3: Verify Date Formatting Respects Culture

**Objective:** Ensure dates display correctly for each culture

**Steps:**
1. Set user language to English (en-US)
2. Navigate to order history or any page with dates
3. Verify date format is MM/dd/yyyy (e.g., 12/25/2024)
4. Switch language to German (de-DE)
5. Refresh and verify date format is dd.MM.yyyy (e.g., 25.12.2024)
6. Switch language to French (fr-FR)
7. Refresh and verify date format is dd/MM/yyyy (e.g., 25/12/2024)

**Expected Result:** Date formatting changes based on selected culture

### Test 4: Verify Number and Currency Formatting

**Objective:** Confirm locale-specific number and currency formatting

**Steps:**
1. Add a product with price 1000.50 to cart
2. Set language to English (en-US)
3. Verify price displays as $1,000.50
4. Set language to German (de-DE)
5. Refresh cart
6. Verify price displays as 1.000,50 € or similar German format
7. Set language to French (fr-FR)
8. Refresh cart
9. Verify price displays in French locale format

**Expected Result:** Currency formatting and thousand separators change based on culture

### Test 5: Verify Translation Resources Load Correctly

**Objective:** Ensure UI text translates correctly for different languages

**Steps:**
1. Set language to English
2. Navigate to admin dashboard
3. Note the button labels, menu items (e.g., "Dashboard", "Products", "Orders")
4. Switch language to German
5. Navigate to admin dashboard
6. Verify all text has been translated (e.g., "Armaturenbrett", "Produkte", "Bestellungen")
7. Switch language to French
8. Verify French translations appear

**Expected Result:** All UI elements translate correctly for each language

### Test 6: Verify Fallback to Default Language

**Objective:** Test fallback when translation is missing

**Steps:**
1. Add a custom resource string that's only translated in English
2. Set user language to German (de-DE)
3. Navigate to page using that resource
4. Verify either:
   - Default English translation is used, OR
   - Resource key is displayed, OR
   - Empty string is returned (as configured)
5. Verify no application error occurs

**Expected Result:** Graceful fallback handling with no crashes

### Test 7: Verify Culture Changes in Admin Area

**Objective:** Ensure culture middleware works in admin area

**Steps:**
1. Log in as admin user
2. Set admin language to German
3. Navigate to /admin
4. Verify admin panel displays in German
5. Set admin language to English
6. Refresh
7. Verify admin panel displays in English

**Expected Result:** Culture changes apply to both public and admin areas

### Test 8: Verify Guest Users Use Default Language

**Objective:** Confirm guest customers use store's default language

**Steps:**
1. Clear all cookies/log out
2. Access the store as a guest
3. Check which language is selected
4. Verify it matches the store's default language setting
5. Switch to a different language
6. Close browser and clear cookies
7. Access store again
8. Verify it reverts to default language

**Expected Result:** Guests use default language; preference doesn't persist without authentication

### Test 9: Verify RTL Language Support

**Objective:** Test right-to-left language display (if configured)

**Steps:**
1. Configure Arabic language (ar-SA) with Rtl = true
2. Set user language to Arabic
3. Navigate to a page
4. In browser developer tools, check element direction
5. Verify layout is right-to-left
6. Check that `Language.Rtl` property is true
7. Switch to LTR language (English)
8. Refresh and verify layout is left-to-right

**Expected Result:** RTL languages display and layout correctly

### Test 10: Verify Performance - No Excessive Database Calls

**Objective:** Ensure culture middleware doesn't cause performance issues

**Steps:**
1. Install SQL Profiler or similar database monitoring tool
2. Start application with monitoring active
3. Make 10 requests to various pages without changing language
4. Monitor number of language-related database queries
5. Verify that language is cached and not queried every request

**Expected Result:** Language queries are minimal (cached per request at least)

## Test Scenarios for Different Configurations

### Scenario A: SEO-Friendly URLs Enabled

**Configuration:** `LocalizationSettings.SeoFriendlyUrlsForLanguagesEnabled = true`

**Test Steps:**
1. Navigate to `/en/products` (English products)
2. Verify English products are shown
3. Navigate to `/de/products` (German products)
4. Verify German products are shown and language is set to German
5. Verify language preference is saved

**Expected Result:** URL-based language detection works correctly

### Scenario B: Automatic Language Detection Enabled

**Configuration:** `LocalizationSettings.AutomaticallyDetectLanguage = true`

**Test Steps:**
1. Clear customer attributes
2. Set browser Accept-Language header to German
3. Access store as new guest
4. Verify German language is automatically selected
5. Verify customer attribute is saved to prevent detection on subsequent visits

**Expected Result:** Browser language is detected and saved on first visit

### Scenario C: Multiple Stores with Different Languages

**Test Steps:**
1. Configure Store 1 with default language English
2. Configure Store 2 with default language German
3. Access Store 1 - verify English is default
4. Switch to Store 2 - verify German is default
5. Verify each store respects its own language settings

**Expected Result:** Each store maintains independent language settings

## Debugging Tips

### Enable Debug Logging

```csharp
// In CultureMiddleware or relevant code
_logger.LogDebug($"Set culture to {workingLanguage.LanguageCulture} for request");
```

### Check Thread Culture in Controllers

```csharp
public IActionResult Index()
{
    var currentCulture = Thread.CurrentThread.CurrentCulture;
    var uiCulture = Thread.CurrentThread.CurrentUICulture;
    
    // Log or inspect in debugger
    System.Diagnostics.Debug.WriteLine($"Culture: {currentCulture.Name}, UI: {uiCulture.Name}");
    
    return View();
}
```

### Monitor Database Queries

```csharp
// In WebWorkContext.WorkingLanguage getter
System.Diagnostics.Debug.WriteLine("Loading working language...");
// This will show how often language is queried vs cached
```

## Common Issues and Solutions

### Issue: Culture Not Changing After Language Selection

**Solution:**
1. Verify middleware is registered in correct order (after authentication, before routing)
2. Check that `IWorkContext.WorkingLanguage` returns the correct language
3. Verify customer attributes are being saved: `SystemCustomerAttributeNames.LanguageId`
4. Clear browser cache and cookies
5. Check application logs for errors in middleware

### Issue: Invalid Culture Exception

**Solution:**
1. Verify culture codes are in correct format: "en-US", "de-DE", etc.
2. Check that language culture strings are not null or empty
3. Verify .NET Framework supports the culture code
4. Implement try-catch with fallback to invariant culture (already done in middleware)

### Issue: Translations Not Showing

**Solution:**
1. Verify resources exist in database: `LocaleStringResource` table
2. Check that `LanguageId` matches the user's language
3. Verify `ILocalizationService.GetResource()` returns value (not null/empty)
4. Check if resource key is correct (case-sensitive)
5. Verify language is published: `Language.Published = true`

### Issue: Language Preference Not Persisting

**Solution:**
1. Verify customer is authenticated (not guest for persistence)
2. Check that generic attributes are being saved: `IGenericAttributeService.SaveAttribute()`
3. Verify `SystemCustomerAttributeNames.LanguageId` is correct constant
4. Clear customer cache between requests
5. Check database: `CustomerAttribute` table for saved language ID

## Performance Benchmarks

**Target Metrics:**
- Middleware execution time: < 5ms
- Language lookup time: < 1ms (with caching)
- Translation retrieval: < 2ms (with caching)
- Date/number formatting: < 0.1ms

**Measurement Steps:**
1. Use `Stopwatch` to measure execution time
2. Run performance tests multiple times
3. Compare results against benchmarks
4. Profile database queries using SQL Profiler

## Acceptance Checklist

Before considering this task complete, verify:

- [ ] CultureMiddleware exists and runs for each request
- [ ] Thread.CurrentThread.CurrentCulture is set per request
- [ ] Language preference persists across requests
- [ ] Dates format correctly for different cultures
- [ ] Numbers format correctly for different cultures
- [ ] Currency formatting respects culture
- [ ] Translations load from database
- [ ] Fallback to default language works
- [ ] Admin area respects culture settings
- [ ] Guest users see default language
- [ ] No unhandled exceptions from culture/localization
- [ ] Performance meets benchmarks
- [ ] All unit tests pass
- [ ] All integration tests pass

## References

- `src/Presentation/Nop.Web/Infrastructure/CultureMiddleware.cs` - Middleware implementation
- `src/Presentation/Nop.Web.Framework/WebWorkContext.cs` - Language persistence
- `src/Libraries/Nop.Core/Domain/Localization/Language.cs` - Language entity
- `src/Libraries/Nop.Services/Localization/ILocalizationService.cs` - Localization service
- `src/Tests/Nop.Web.MVC.Tests/Framework/` - Test files

## Next Steps

After validation is complete:

1. Document any issues found in the application log
2. Create bug tickets for any failures
3. Update configuration if needed
4. Proceed to next task (Error handling and 404 behavior)
5. Monitor production deployment for culture/localization issues
