# Error Handling and 404 Behavior Testing Guide

## Quick Start

This guide provides step-by-step procedures to manually test error handling and 404 page behavior in the migrated ASP.NET Core nopCommerce application.

## Prerequisites

- Application running on localhost (e.g., http://localhost:5000)
- Database installed and configured
- Logging configured (check log files in App_Data/)

## Test Scenarios

### 1. Test 404 Error - Invalid Route

**Objective**: Verify that invalid routes display custom 404 page

**Steps**:
1. Start the application
2. Navigate to: `http://localhost:5000/invalid/path`
3. Observe the response

**Expected Results**:
- [ ] HTTP Status Code is 404
- [ ] Custom PageNotFound.cshtml page is displayed
- [ ] Page includes "Page not found" title
- [ ] Page displays helpful message
- [ ] Header and footer are visible
- [ ] Layout is consistent with site theme
- [ ] No raw exception text is shown
- [ ] Navigation back to home page is available

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 2. Test 404 Error - Case Sensitivity

**Objective**: Verify 404 works with different case routes

**Steps**:
1. Navigate to: `http://localhost:5000/Invalid/Path` (different case)
2. Observe the response

**Expected Results**:
- [ ] HTTP Status Code is 404
- [ ] Same custom error page is displayed as Test 1

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 3. Test 404 Error - Deep Invalid Path

**Objective**: Verify deeply nested invalid routes return 404

**Steps**:
1. Navigate to: `http://localhost:5000/some/long/invalid/path/here`
2. Observe the response

**Expected Results**:
- [ ] HTTP Status Code is 404
- [ ] Custom PageNotFound page displayed
- [ ] Navigation functions properly

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 4. Test 404 Error - Invalid Static File

**Objective**: Verify missing static files return appropriate error

**Steps**:
1. Navigate to: `http://localhost:5000/css/invalid-file-that-does-not-exist.css`
2. Open browser developer tools (F12)
3. Check Network tab status code

**Expected Results**:
- [ ] HTTP Status Code is 404
- [ ] No error page displays (just 404 response)
- [ ] Application continues to work normally

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 5. Test 500 Error - Unhandled Exception

**Objective**: Verify unhandled exceptions display 500 error page

**Steps**:
1. Create a test endpoint that throws an exception (for testing only)
   ```csharp
   public ActionResult TestException()
   {
       throw new InvalidOperationException("Test exception for error handling");
   }
   ```
2. Register route in RouteProvider
3. Navigate to the test endpoint
4. Observe the response

**Expected Results**:
- [ ] HTTP Status Code is 500
- [ ] Error.cshtml page is displayed
- [ ] Page shows user-friendly message
- [ ] Message acknowledges error occurred
- [ ] No stack trace or exception details shown
- [ ] Suggests retrying later
- [ ] No source code exposure

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 6. Test Error Logging - Exception Logged

**Objective**: Verify exceptions are logged with proper context

**Steps**:
1. Trigger an exception (from Test 5)
2. Check log file in App_Data/Logs/ or via logging provider
3. Look for the exception entry

**Expected Results**:
- [ ] Exception is logged
- [ ] Exception message is present
- [ ] Stack trace is included
- [ ] Customer context is captured (customer ID or email)
- [ ] Timestamp is recorded
- [ ] Inner exceptions are included

**Log Entry Format** (should look like):
```
[ERROR] 2024-01-01 12:34:56 - Unhandled exception in middleware pipeline
System.InvalidOperationException: Test exception for error handling
   at TestController.TestException()...
Customer: user@example.com (ID: 5)
```

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 7. Test Error Page Layout - Branding

**Objective**: Verify error pages maintain site branding and layout

**Steps**:
1. Navigate to invalid route to trigger 404
2. Check page elements

**Expected Results**:
- [ ] Site header is visible with logo
- [ ] Navigation menu is visible
- [ ] Footer is visible with site info
- [ ] CSS styling is applied (colors, fonts match theme)
- [ ] Responsive layout works
- [ ] Page is not plain text/exception dump

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 8. Test Error Page Content - No Exception Details

**Objective**: Verify error pages don't expose technical details

**Steps**:
1. Navigate to invalid route (404) and inspect page source
2. Search page for keywords: "Exception", "StackTrace", "InnerException", "System."
3. Trigger 500 error and repeat

**Expected Results**:
- [ ] No exception type names found
- [ ] No stack traces found
- [ ] No source file paths found
- [ ] No sensitive URLs or internal server paths shown
- [ ] Only user-friendly messages visible

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 9. Test Middleware Pipeline - Subsequent Requests Work

**Objective**: Verify error handling doesn't break the pipeline

**Steps**:
1. Trigger a 404 error (navigate to invalid page)
2. Navigate to valid page (e.g., home page)
3. Observe if site works normally

**Expected Results**:
- [ ] Home page loads normally after 404
- [ ] All subsequent pages load correctly
- [ ] No errors or hangs
- [ ] Session/authentication still works
- [ ] No performance degradation

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 10. Test Middleware Pipeline - Multiple Errors Sequential

**Objective**: Verify handling multiple errors doesn't break pipeline

**Steps**:
1. Navigate to invalid route 1: `/invalid1`
2. Navigate to invalid route 2: `/invalid2`
3. Navigate to invalid route 3: `/invalid3`
4. Navigate to home page

**Expected Results**:
- [ ] Each returns 404 error page
- [ ] Home page still loads normally
- [ ] No degradation in response time

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 11. Test Status Codes - Correct HTTP Codes

**Objective**: Verify correct HTTP status codes are returned

**Steps**:
1. Use browser DevTools or curl to check status codes
2. Test various scenarios:
   - Valid page: `http://localhost:5000/`
   - Invalid route: `http://localhost:5000/invalid`
   - Missing static file: `http://localhost:5000/css/invalid.css`

**Expected Results**:
- [ ] Valid page: HTTP 200 OK
- [ ] Invalid route: HTTP 404 Not Found
- [ ] Missing static file: HTTP 404 Not Found
- [ ] Unhandled exception: HTTP 500 Internal Server Error

**Actual Results**:
```
Valid page: ___
Invalid route: ___
Missing static file: ___
Unhandled exception: ___
```

---

### 12. Test 404 Page - User Navigation

**Objective**: Verify users can navigate away from 404 page

**Steps**:
1. Navigate to invalid route (404)
2. Look for navigation elements
3. Click on home link/logo
4. Verify it returns to home page

**Expected Results**:
- [ ] Header with logo is clickable
- [ ] Home link is present
- [ ] Clicking navigates back to home page
- [ ] Navigation menu is functional

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 13. Test Error Messages - Localization

**Objective**: Verify error messages respect localization

**Steps**:
1. Switch language in settings (if multi-language enabled)
2. Trigger 404 error
3. Check if message is in expected language

**Expected Results**:
- [ ] Error page title is in selected language
- [ ] Error message is in selected language
- [ ] Topic block content displays in language
- [ ] Navigation text is in language

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 14. Test Database Connection Loss

**Objective**: Verify graceful handling when database is unavailable

**Steps**:
1. Stop database server
2. Navigate to valid page that requires database
3. Observe error handling

**Expected Results**:
- [ ] Appropriate error is displayed
- [ ] Application doesn't crash
- [ ] Error is logged safely
- [ ] No recursive error loops

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

### 15. Test Development vs Production Mode

**Objective**: Verify error display differs between environments

**Steps**:
1. In development environment: trigger 404
2. Observe detailed error page (DeveloperExceptionPage)
3. In production environment: trigger 404
4. Observe user-friendly error page

**Expected Results**:
- [ ] Development: Shows detailed error information
- [ ] Production: Shows user-friendly message
- [ ] Different error pages for different environments

**Actual Results**:
- [ ] Pass
- [ ] Fail (describe issue)

---

## Automated Test Execution

### Running xUnit Tests

```bash
# Navigate to test project
cd src/Tests/Nop.Web.MVC.Tests

# Run all error handling tests
dotnet test --filter "Category=ErrorHandling"

# Run specific test class
dotnet test --filter "ClassName=ErrorHandlingAndNotFoundTests"

# Run with verbose output
dotnet test --verbosity detailed
```

### Test Files

- `ErrorHandlingAndNotFoundTests.cs` - 16 tests
- `Error404HandlingTests.cs` - 20 tests
- `ExceptionLoggingTests.cs` - 15 tests
- `ErrorPageDisplayTests.cs` - 25 tests
- `ErrorMiddlewarePipelineTests.cs` - 20 tests

**Total**: 96 unit tests

### Expected Test Results

All tests should pass with the following output:
```
Total tests run: 96
Passed: 96
Failed: 0
Skipped: 0
```

---

## Logging Verification

### Check Logs

**Location**: `App_Data/Logs/` (or configured logging destination)

**What to Look For**:

1. **Application Start**:
   ```
   [INFO] Application started
   [INFO] Middleware pipeline configured successfully
   ```

2. **Normal Request**:
   ```
   [DEBUG] Request: GET /
   [DEBUG] Response: 200 OK
   ```

3. **404 Error**:
   ```
   [INFO] Request: GET /invalid/path
   [INFO] Response: 404 Not Found
   ```

4. **500 Error**:
   ```
   [ERROR] Unhandled exception in middleware pipeline
   [ERROR] System.InvalidOperationException: Test error
   [ERROR] Stack trace: at TestController.TestException()...
   ```

---

## Performance Testing

### Response Times

Test response times for error pages:
- 404 page: Should load < 100ms
- 500 page: Should load < 200ms (might be slower due to logging)

```bash
# Using curl to measure response time
curl -w "@curl-format.txt" -o /dev/null -s http://localhost:5000/invalid

# Output should show timing information
    time_namelookup:  0.001s
    time_connect:     0.004s
    time_appconnect:  0.000s
    time_pretransfer: 0.000s
    time_redirect:    0.000s
    time_starttransfer: 0.050s
    time_total:       0.055s
```

---

## Troubleshooting Test Failures

### Issue: 404 Page Not Displaying

**Diagnosis**:
- Check PageNotFound.cshtml exists
- Verify routing configuration
- Check application logs for errors

**Solution**:
```
1. Verify file exists: src/Presentation/Nop.Web/Views/Common/PageNotFound.cshtml
2. Check RouteProvider includes GenericUrl mapping
3. Restart application
```

---

### Issue: Exceptions Not Logged

**Diagnosis**:
- Check database is installed
- Verify logging is configured
- Check log file location

**Solution**:
```
1. Verify database is installed and accessible
2. Check appsettings.json logging configuration
3. Verify log file directory has write permissions
4. Check EngineContext is properly initialized
```

---

### Issue: Error Page Has No Styling

**Diagnosis**:
- Static files not loading
- Layout template not found
- CSS classes not matching

**Solution**:
```
1. Verify static files middleware enabled
2. Check _ColumnsOne.cshtml layout exists
3. Verify CSS files are in correct location
4. Check browser cache (clear and retry)
```

---

## Test Report Template

Use this template to document test results:

```markdown
# Error Handling Test Report
Date: ___________
Tester: _________
Environment: ____

## Test Results

| Test | Scenario | Status | Notes |
|------|----------|--------|-------|
| 1 | 404 Invalid Route | PASS/FAIL | _________ |
| 2 | 404 Case Sensitivity | PASS/FAIL | _________ |
| 3 | 404 Deep Path | PASS/FAIL | _________ |
| 4 | 404 Static File | PASS/FAIL | _________ |
| 5 | 500 Unhandled Exception | PASS/FAIL | _________ |
| 6 | Error Logging | PASS/FAIL | _________ |
| 7 | Error Page Layout | PASS/FAIL | _________ |
| 8 | Error Details Hidden | PASS/FAIL | _________ |
| 9 | Pipeline Continuation | PASS/FAIL | _________ |
| 10 | Multiple Errors Sequential | PASS/FAIL | _________ |
| 11 | HTTP Status Codes | PASS/FAIL | _________ |
| 12 | 404 Navigation | PASS/FAIL | _________ |
| 13 | Localization | PASS/FAIL | _________ |
| 14 | DB Unavailable | PASS/FAIL | _________ |
| 15 | Dev vs Production | PASS/FAIL | _________ |

## Summary
Total Tests: 15
Passed: ___
Failed: ___
Issues Found: ___________

## Sign-off
Tester Signature: __________ Date: __________
```

---

## Next Steps

After completing all tests:

1. ✅ Document any issues found
2. ✅ Create bug reports for failures
3. ✅ Verify fixes work
4. ✅ Update configuration if needed
5. ✅ Deploy to staging environment
6. ✅ Run full regression tests
7. ✅ Deploy to production

---

## References

- [HTTP Status Codes](https://httpwg.org/specs/rfc7231.html#status.codes)
- [ASP.NET Core Error Handling](https://docs.microsoft.com/aspnet/core/fundamentals/error-handling)
- [nopCommerce Documentation](https://docs.nopcommerce.com/)

---

**Document Version**: 1.0  
**Last Updated**: 2024  
**Status**: Ready for use
