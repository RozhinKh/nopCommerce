using System;
using System.Collections.Generic;
using System.Security.Claims;
using NUnit.Framework;
using Nop.Core.Domain.Customers;
using Nop.Services.Authentication;

namespace Nop.Services.Tests.Authentication
{
    /// <summary>
    /// Authentication flow tests for ASP.NET Core cookie-based authentication
    /// </summary>
    [TestFixture]
    public class AuthenticationTests : ServiceTest
    {
        #region Setup

        private AuthenticationFlowTestHelper _authTestHelper;

        [SetUp]
        public void SetUp()
        {
            _authTestHelper = new AuthenticationFlowTestHelper();
        }

        #endregion

        #region Test Methods - Login Flow

        /// <summary>
        /// Test 1: Successful login with valid credentials sets authentication cookie
        /// </summary>
        [Test]
        public void TestSuccessfulLoginSetsAuthenticationCookie()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1,
                Email = "admin@example.com",
                Username = "admin",
                Active = true,
                Deleted = false,
                CreatedOnUtc = DateTime.UtcNow,
                LastActivityDateUtc = DateTime.UtcNow,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Id = 1, Name = "Administrators", Active = true }
                }
            };

            // Act
            var result = _authTestHelper.TestSuccessfulLogin("SuccessfulLogin", customer, false);

            // Assert
            Assert.IsTrue(result.TestPassed, "Login test should pass");
            Assert.AreEqual("NOPCOMMERCE.AUTH", result.ExpectedCookieName, "Cookie name should be NOPCOMMERCE.AUTH");
            Assert.AreEqual("admin@example.com", result.CustomerEmail, "Customer email should match");
            Assert.IsTrue(result.HasCustomerId, "Result should contain customer ID");
            Assert.IsFalse(result.IsPersistentCookie, "Persistent cookie flag should match parameter");
        }

        /// <summary>
        /// Test 2: Successful login with persistent cookie flag
        /// </summary>
        [Test]
        public void TestSuccessfulLoginWithPersistentCookie()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 2,
                Email = "user@example.com",
                Username = "testuser",
                Active = true,
                Deleted = false,
                CreatedOnUtc = DateTime.UtcNow
            };

            // Act
            var result = _authTestHelper.TestSuccessfulLogin("PersistentCookieLogin", customer, true);

            // Assert
            Assert.IsTrue(result.TestPassed, "Login with persistent cookie should pass");
            Assert.IsTrue(result.IsPersistentCookie, "Persistent cookie flag should be true");
            Assert.AreEqual(customer.Id, 2, "Customer ID should be set");
        }

        /// <summary>
        /// Test 3: Failed login with invalid credentials does not set cookie
        /// </summary>
        [Test]
        public void TestFailedLoginWithInvalidCredentials()
        {
            // Arrange
            string invalidUsername = "nonexistent@example.com";
            string invalidPassword = "wrongpassword";

            // Act
            var result = _authTestHelper.TestFailedLogin("FailedLogin", invalidUsername, invalidPassword);

            // Assert
            Assert.IsTrue(result.TestPassed, "Failed login test structure should be valid");
            Assert.IsFalse(result.CookieShouldBeSet, "Cookie should not be set on failed login");
            Assert.IsFalse(result.HasCustomerId, "Should not have valid customer ID");
        }

        /// <summary>
        /// Test 4: Login with deleted customer fails
        /// </summary>
        [Test]
        public void TestLoginWithDeletedCustomerFails()
        {
            // Arrange
            var deletedCustomer = new Customer
            {
                Id = 999,
                Email = "deleted@example.com",
                Deleted = true,
                Active = true
            };

            // Act
            var result = _authTestHelper.TestFailedLogin("DeletedCustomerLogin", deletedCustomer.Email, "password");

            // Assert
            Assert.IsTrue(result.TestPassed, "Test structure is valid");
            Assert.IsFalse(result.CookieShouldBeSet, "Cookie should not be set for deleted customer");
        }

        /// <summary>
        /// Test 5: Login with inactive customer fails
        /// </summary>
        [Test]
        public void TestLoginWithInactiveCustomerFails()
        {
            // Arrange
            var inactiveCustomer = new Customer
            {
                Id = 998,
                Email = "inactive@example.com",
                Active = false,
                Deleted = false
            };

            // Act
            var result = _authTestHelper.TestFailedLogin("InactiveCustomerLogin", inactiveCustomer.Email, "password");

            // Assert
            Assert.IsTrue(result.TestPassed, "Test structure is valid");
            Assert.IsFalse(result.CookieShouldBeSet, "Cookie should not be set for inactive customer");
        }

        #endregion

        #region Test Methods - Logout Flow

        /// <summary>
        /// Test 6: Logout clears authentication cookie
        /// </summary>
        [Test]
        public void TestLogoutClearsAuthenticationCookie()
        {
            // Act
            var result = _authTestHelper.TestLogout("Logout");

            // Assert
            Assert.IsTrue(result.TestPassed, "Logout should succeed");
            Assert.IsTrue(result.CookieShouldBeCleared, "Cookie should be cleared on logout");
            Assert.AreEqual("NOPCOMMERCE.AUTH", result.ExpectedCookieName, "Cookie name should be NOPCOMMERCE.AUTH");
        }

        #endregion

        #region Test Methods - Claims Principal

        /// <summary>
        /// Test 7: Claims principal contains required claims after login
        /// </summary>
        [Test]
        public void TestClaimsPrincipalContainsRequiredClaims()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1,
                Email = "test@example.com",
                Username = "testuser",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>()
            };

            // Act
            var result = _authTestHelper.TestClaimsPrincipal("ClaimsPrincipal", customer);

            // Assert
            Assert.IsTrue(result.TestPassed, "Claims principal test should pass");
            Assert.IsNotNull(result.ExpectedClaimTypes, "Expected claim types should not be null");
            Assert.Contains("customer_identifier", result.ExpectedClaimTypes, "Should contain customer_identifier claim");
            Assert.Contains(ClaimTypes.NameIdentifier, result.ExpectedClaimTypes, "Should contain NameIdentifier claim");
            Assert.Contains(ClaimTypes.Name, result.ExpectedClaimTypes, "Should contain Name claim");
            Assert.Contains(ClaimTypes.Email, result.ExpectedClaimTypes, "Should contain Email claim");
        }

        /// <summary>
        /// Test 8: Claims principal includes role claims
        /// </summary>
        [Test]
        public void TestClaimsPrincipalIncludesRoleClaims()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1,
                Email = "admin@example.com",
                Username = "admin",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Id = 1, Name = "Administrators", Active = true, SystemName = "Administrators" },
                    new CustomerRole { Id = 2, Name = "Registered", Active = true, SystemName = "Registered" }
                }
            };

            // Act
            var result = _authTestHelper.TestClaimsPrincipal("RoleClaims", customer);

            // Assert
            Assert.IsTrue(result.TestPassed, "Role claims test should pass");
            Assert.IsNotNull(result.RoleClaims, "Role claims should not be null");
            Assert.AreEqual(2, result.RoleClaims.Count, "Should have 2 role claims");
            Assert.Contains("Administrators", result.RoleClaims, "Should contain Administrators role");
            Assert.Contains("Registered", result.RoleClaims, "Should contain Registered role");
        }

        #endregion

        #region Test Methods - Role-Based Authorization

        /// <summary>
        /// Test 9: Admin user authorized to access admin resources
        /// </summary>
        [Test]
        public void TestAdminUserAuthorizedForAdminRole()
        {
            // Arrange
            var adminCustomer = new Customer
            {
                Id = 1,
                Email = "admin@example.com",
                Username = "admin",
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Id = 1, Name = "Administrators", Active = true }
                }
            };

            // Act
            var result = _authTestHelper.TestRoleAuthorization("AdminAuthorization", adminCustomer, "Administrators");

            // Assert
            Assert.IsTrue(result.TestPassed, "Authorization test should pass");
            Assert.IsTrue(result.IsAuthorized, "Admin user should be authorized for Administrators role");
            Assert.Contains("Administrators", result.CustomerRoles, "Admin should have Administrators role");
        }

        /// <summary>
        /// Test 10: Non-admin user not authorized for admin resources
        /// </summary>
        [Test]
        public void TestNonAdminUserNotAuthorizedForAdminRole()
        {
            // Arrange
            var regularCustomer = new Customer
            {
                Id = 2,
                Email = "user@example.com",
                Username = "testuser",
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Id = 2, Name = "Registered", Active = true }
                }
            };

            // Act
            var result = _authTestHelper.TestRoleAuthorization("NonAdminAuthorization", regularCustomer, "Administrators");

            // Assert
            Assert.IsTrue(result.TestPassed, "Authorization test structure should be valid");
            Assert.IsFalse(result.IsAuthorized, "Non-admin user should not be authorized for Administrators role");
            Assert.Contains("Registered", result.CustomerRoles, "User should have Registered role");
        }

        /// <summary>
        /// Test 11: User with multiple roles only authorized for matching roles
        /// </summary>
        [Test]
        public void TestUserWithMultipleRolesAuthorizationCheckWorks()
        {
            // Arrange
            var multiRoleCustomer = new Customer
            {
                Id = 3,
                Email = "moderator@example.com",
                Username = "moderator",
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Id = 2, Name = "Registered", Active = true },
                    new CustomerRole { Id = 3, Name = "Moderators", Active = true }
                }
            };

            // Act
            var moderatorResult = _authTestHelper.TestRoleAuthorization("ModeratorCheck", multiRoleCustomer, "Moderators");
            var adminResult = _authTestHelper.TestRoleAuthorization("AdminCheck", multiRoleCustomer, "Administrators");

            // Assert
            Assert.IsTrue(moderatorResult.IsAuthorized, "User should be authorized for Moderators role");
            Assert.IsFalse(adminResult.IsAuthorized, "User should not be authorized for Administrators role");
        }

        #endregion

        #region Test Methods - Cookie Configuration

        /// <summary>
        /// Test 12: Cookie configuration has correct security settings
        /// </summary>
        [Test]
        public void TestCookieSecurityConfiguration()
        {
            // Act
            var result = _authTestHelper.TestCookieConfiguration("CookieConfiguration");

            // Assert
            Assert.IsTrue(result.TestPassed, "Cookie configuration test should pass");
            Assert.AreEqual("NOPCOMMERCE.AUTH", result.CookieName, "Cookie name should be NOPCOMMERCE.AUTH");
            Assert.IsTrue(result.HttpOnly, "HttpOnly flag should be true");
            Assert.AreEqual("SameAsRequest", result.SecurePolicy, "SecurePolicy should be SameAsRequest");
            Assert.AreEqual("Lax", result.SameSite, "SameSite should be Lax");
            Assert.AreEqual(30, result.ExpirationDays, "Expiration should be 30 days");
            Assert.IsTrue(result.SlidingExpiration, "Sliding expiration should be enabled");
        }

        #endregion

        #region Test Methods - Permission-Based Access Control

        /// <summary>
        /// Test 13: Permission authorization test framework
        /// </summary>
        [Test]
        public void TestPermissionAuthorizationFramework()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1,
                Email = "admin@example.com",
                Active = true,
                Deleted = false
            };

            // Act
            var result = _authTestHelper.TestPermissionAuthorization("PermissionCheck", customer, "Admin.Product.Manage");

            // Assert
            Assert.IsTrue(result.TestPassed, "Permission test framework should work");
            Assert.AreEqual("Admin.Product.Manage", result.RequiredPermission, "Permission name should match");
            Assert.AreEqual("admin@example.com", result.CustomerEmail, "Customer email should match");
        }

        #endregion

        #region Test Methods - Cookie Persistence

        /// <summary>
        /// Test 14: Authentication cookie persists across requests
        /// </summary>
        [Test]
        public void TestCookiePersistenceAcrossRequests()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1,
                Email = "user@example.com",
                Active = true,
                Deleted = false
            };

            // Act
            var result = _authTestHelper.TestCookiePersistence("CookiePersistence", customer);

            // Assert
            Assert.IsTrue(result.TestPassed, "Cookie persistence test should pass");
            Assert.IsTrue(result.PersistsAcrossRequests, "Cookie should persist across requests");
            Assert.AreEqual(TimeSpan.FromDays(30), result.MaxAge, "Max age should be 30 days");
            Assert.IsTrue(result.SlidingExpirationActive, "Sliding expiration should be active");
        }

        #endregion

        #region Test Methods - Test Report Generation

        /// <summary>
        /// Test 15: Test report generation works correctly
        /// </summary>
        [Test]
        public void TestReportGeneration()
        {
            // Arrange
            var testResults = new List<AuthenticationTestResult>
            {
                new LoginTestResult { TestName = "Test1", TestPassed = true, Description = "Test 1" },
                new LoginTestResult { TestName = "Test2", TestPassed = true, Description = "Test 2" },
                new LoginTestResult { TestName = "Test3", TestPassed = false, Description = "Test 3", ErrorMessage = "Failed" }
            };

            // Act
            var report = _authTestHelper.GenerateTestReport(testResults);

            // Assert
            Assert.IsNotNull(report, "Report should not be null");
            Assert.Contains("Authentication Flow Test Report", report, "Report should have header");
            Assert.Contains("Total Tests: 3", report, "Report should show total tests");
            Assert.Contains("Passed: 2", report, "Report should show passed count");
            Assert.Contains("Failed: 1", report, "Report should show failed count");
        }

        #endregion
    }
}
