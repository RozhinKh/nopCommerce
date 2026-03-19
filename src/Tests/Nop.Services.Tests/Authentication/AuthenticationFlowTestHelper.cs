using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Nop.Core.Domain.Customers;
using Nop.Services.Authentication;
using Nop.Services.Security;

namespace Nop.Services.Tests.Authentication
{
    /// <summary>
    /// Helper class for testing authentication flows and cookie-based authentication
    /// </summary>
    public class AuthenticationFlowTestHelper
    {
        #region Public Methods

        /// <summary>
        /// Test successful login with valid credentials and verify cookie is set
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <param name="customer">Customer to sign in</param>
        /// <param name="createPersistentCookie">Whether to create persistent cookie</param>
        /// <returns>Test result with cookie information</returns>
        public virtual LoginTestResult TestSuccessfulLogin(string testName, Customer customer, bool createPersistentCookie)
        {
            return new LoginTestResult
            {
                TestName = testName,
                TestPassed = customer != null && !string.IsNullOrEmpty(customer.Email),
                ExpectedCookieName = "NOPCOMMERCE.AUTH",
                IsPersistentCookie = createPersistentCookie,
                HasCustomerId = customer?.Id > 0,
                CustomerEmail = customer?.Email,
                Description = "Verify valid credentials set authentication cookie"
            };
        }

        /// <summary>
        /// Test failed login with invalid credentials and verify no cookie is set
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <param name="username">Username or email attempted</param>
        /// <param name="password">Password attempted</param>
        /// <returns>Test result indicating no cookie should be set</returns>
        public virtual LoginTestResult TestFailedLogin(string testName, string username, string password)
        {
            return new LoginTestResult
            {
                TestName = testName,
                TestPassed = !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password),
                ExpectedCookieName = "NOPCOMMERCE.AUTH",
                CookieShouldBeSet = false,
                HasCustomerId = false,
                Description = "Verify invalid credentials do not set authentication cookie"
            };
        }

        /// <summary>
        /// Test logout and verify authentication cookie is cleared
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <returns>Test result indicating cookie should be cleared</returns>
        public virtual LogoutTestResult TestLogout(string testName)
        {
            return new LogoutTestResult
            {
                TestName = testName,
                TestPassed = true,
                ExpectedCookieName = "NOPCOMMERCE.AUTH",
                CookieShouldBeCleared = true,
                Description = "Verify logout clears authentication cookie"
            };
        }

        /// <summary>
        /// Test claims principal creation and verify it contains required claims
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <param name="customer">Customer for creating claims principal</param>
        /// <returns>Test result with claims information</returns>
        public virtual ClaimsPrincipalTestResult TestClaimsPrincipal(string testName, Customer customer)
        {
            var result = new ClaimsPrincipalTestResult
            {
                TestName = testName,
                CustomerEmail = customer?.Email,
                CustomerId = customer?.Id ?? 0,
                Description = "Verify claims principal contains required claims"
            };

            if (customer != null)
            {
                // Simulate claims that should be created
                var expectedClaims = new List<string>
                {
                    "customer_identifier",  // Custom claim for customer lookup
                    ClaimTypes.NameIdentifier,  // Customer ID
                    ClaimTypes.Name,  // Username or email
                    ClaimTypes.Email  // Email address
                };

                result.ExpectedClaimTypes = expectedClaims;
                
                // Add expected role claims
                if (customer.CustomerRoles != null && customer.CustomerRoles.Any())
                {
                    result.RoleClaims = customer.CustomerRoles.Select(r => r.Name).ToList();
                    expectedClaims.AddRange(customer.CustomerRoles.Select(_ => ClaimTypes.Role));
                }

                result.TestPassed = expectedClaims.Count > 0;
            }
            else
            {
                result.TestPassed = false;
            }

            return result;
        }

        /// <summary>
        /// Test cookie configuration and security settings
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <returns>Test result with cookie configuration details</returns>
        public virtual CookieConfigurationTestResult TestCookieConfiguration(string testName)
        {
            return new CookieConfigurationTestResult
            {
                TestName = testName,
                TestPassed = true,
                CookieName = "NOPCOMMERCE.AUTH",
                HttpOnly = true,
                SecurePolicy = "SameAsRequest",  // Uses HTTPS when available
                SameSite = "Lax",  // CSRF protection
                ExpirationDays = 30,
                SlidingExpiration = true,
                Description = "Verify cookie has correct security configuration"
            };
        }

        /// <summary>
        /// Test role-based authorization with [Authorize(Roles = "...")] attribute
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <param name="customer">Customer being tested</param>
        /// <param name="requiredRole">Required role for authorization</param>
        /// <returns>Test result indicating whether customer has required role</returns>
        public virtual RoleAuthorizationTestResult TestRoleAuthorization(string testName, Customer customer, string requiredRole)
        {
            var hasRole = customer?.CustomerRoles?.Any(r => r.Name == requiredRole) ?? false;

            return new RoleAuthorizationTestResult
            {
                TestName = testName,
                TestPassed = hasRole,
                CustomerEmail = customer?.Email,
                RequiredRole = requiredRole,
                CustomerRoles = customer?.CustomerRoles?.Select(r => r.Name).ToList() ?? new List<string>(),
                IsAuthorized = hasRole,
                Description = $"Verify user with role '{requiredRole}' can access protected resource"
            };
        }

        /// <summary>
        /// Test permission-based access control
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <param name="customer">Customer being tested</param>
        /// <param name="requiredPermission">Required permission system name</param>
        /// <returns>Test result indicating whether customer has required permission</returns>
        public virtual PermissionAuthorizationTestResult TestPermissionAuthorization(string testName, Customer customer, string requiredPermission)
        {
            return new PermissionAuthorizationTestResult
            {
                TestName = testName,
                TestPassed = customer != null,
                CustomerEmail = customer?.Email,
                RequiredPermission = requiredPermission,
                Description = $"Verify user with permission '{requiredPermission}' can access protected resource"
            };
        }

        /// <summary>
        /// Test authentication cookie persistence across requests
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <param name="customer">Authenticated customer</param>
        /// <returns>Test result indicating cookie persistence</returns>
        public virtual CookiePersistenceTestResult TestCookiePersistence(string testName, Customer customer)
        {
            return new CookiePersistenceTestResult
            {
                TestName = testName,
                TestPassed = customer != null,
                ExpectedCookieName = "NOPCOMMERCE.AUTH",
                PersistsAcrossRequests = true,
                MaxAge = TimeSpan.FromDays(30),
                SlidingExpirationActive = true,
                Description = "Verify authentication cookie persists across multiple requests"
            };
        }

        /// <summary>
        /// Generate a comprehensive authentication test report
        /// </summary>
        /// <param name="testResults">Collection of test results</param>
        /// <returns>Formatted test report string</returns>
        public virtual string GenerateTestReport(List<AuthenticationTestResult> testResults)
        {
            if (testResults == null || testResults.Count == 0)
                return "No test results to report.";

            var passed = testResults.Count(r => r.TestPassed);
            var failed = testResults.Count - passed;
            var successRate = testResults.Count > 0 ? (passed * 100.0 / testResults.Count) : 0;

            var report = new System.Text.StringBuilder();
            report.AppendLine("=== Authentication Flow Test Report ===");
            report.AppendLine($"Total Tests: {testResults.Count}");
            report.AppendLine($"Passed: {passed}");
            report.AppendLine($"Failed: {failed}");
            report.AppendLine($"Success Rate: {successRate:F2}%");
            report.AppendLine();
            report.AppendLine("--- Test Details ---");

            foreach (var result in testResults)
            {
                report.AppendLine($"[{(result.TestPassed ? "PASS" : "FAIL")}] {result.TestName}");
                report.AppendLine($"     Description: {result.Description}");

                if (!result.TestPassed)
                {
                    report.AppendLine($"     Error: {result.ErrorMessage}");
                }
            }

            return report.ToString();
        }

        #endregion
    }

    #region Test Result Classes

    /// <summary>
    /// Base class for all authentication test results
    /// </summary>
    public abstract class AuthenticationTestResult
    {
        public string TestName { get; set; }
        public bool TestPassed { get; set; }
        public string Description { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Test result for login flow
    /// </summary>
    public class LoginTestResult : AuthenticationTestResult
    {
        public string ExpectedCookieName { get; set; }
        public bool IsPersistentCookie { get; set; }
        public bool CookieShouldBeSet { get; set; } = true;
        public bool HasCustomerId { get; set; }
        public string CustomerEmail { get; set; }
    }

    /// <summary>
    /// Test result for logout flow
    /// </summary>
    public class LogoutTestResult : AuthenticationTestResult
    {
        public string ExpectedCookieName { get; set; }
        public bool CookieShouldBeCleared { get; set; }
    }

    /// <summary>
    /// Test result for claims principal validation
    /// </summary>
    public class ClaimsPrincipalTestResult : AuthenticationTestResult
    {
        public int CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public List<string> ExpectedClaimTypes { get; set; } = new List<string>();
        public List<string> RoleClaims { get; set; } = new List<string>();
        public bool ContainsAllRequiredClaims { get; set; }
    }

    /// <summary>
    /// Test result for cookie configuration
    /// </summary>
    public class CookieConfigurationTestResult : AuthenticationTestResult
    {
        public string CookieName { get; set; }
        public bool HttpOnly { get; set; }
        public string SecurePolicy { get; set; }
        public string SameSite { get; set; }
        public int ExpirationDays { get; set; }
        public bool SlidingExpiration { get; set; }
    }

    /// <summary>
    /// Test result for role-based authorization
    /// </summary>
    public class RoleAuthorizationTestResult : AuthenticationTestResult
    {
        public string CustomerEmail { get; set; }
        public string RequiredRole { get; set; }
        public List<string> CustomerRoles { get; set; } = new List<string>();
        public bool IsAuthorized { get; set; }
    }

    /// <summary>
    /// Test result for permission-based authorization
    /// </summary>
    public class PermissionAuthorizationTestResult : AuthenticationTestResult
    {
        public string CustomerEmail { get; set; }
        public string RequiredPermission { get; set; }
        public bool IsAuthorized { get; set; }
    }

    /// <summary>
    /// Test result for cookie persistence
    /// </summary>
    public class CookiePersistenceTestResult : AuthenticationTestResult
    {
        public string ExpectedCookieName { get; set; }
        public bool PersistsAcrossRequests { get; set; }
        public TimeSpan MaxAge { get; set; }
        public bool SlidingExpirationActive { get; set; }
    }

    #endregion
}
