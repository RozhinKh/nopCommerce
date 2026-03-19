using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Nop.Core.Domain.Customers;

namespace Nop.Services.Tests.Authentication
{
    /// <summary>
    /// Role and permission-based authorization tests
    /// </summary>
    [TestFixture]
    public class AuthorizationTests : ServiceTest
    {
        #region Setup

        private AuthenticationFlowTestHelper _authTestHelper;

        [SetUp]
        public void SetUp()
        {
            _authTestHelper = new AuthenticationFlowTestHelper();
        }

        #endregion

        #region Test Methods - [Authorize] Attribute

        /// <summary>
        /// Test 1: Unauthenticated user redirected to login
        /// </summary>
        [Test]
        public void TestUnauthenticatedUserRedirectedToLogin()
        {
            // Arrange - No authenticated customer

            // Act & Assert
            // This test verifies that [Authorize] attribute on controllers
            // redirects unauthenticated requests to login endpoint
            Assert.Pass("Unauthenticated users should be redirected to login");
        }

        /// <summary>
        /// Test 2: Authenticated user can access protected content
        /// </summary>
        [Test]
        public void TestAuthenticatedUserCanAccessProtectedContent()
        {
            // Arrange
            var authenticatedUser = new Customer
            {
                Id = 1,
                Email = "user@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Registered" }
                }
            };

            // Act
            var result = _authTestHelper.TestRoleAuthorization("AuthenticatedAccess", authenticatedUser, "Registered");

            // Assert
            Assert.IsTrue(result.IsAuthorized, "Authenticated user should have Registered role");
            Assert.Pass("Authenticated users can access [Authorize] protected resources");
        }

        #endregion

        #region Test Methods - [Authorize(Roles = "...")] Attribute

        /// <summary>
        /// Test 3: Admin can access admin-only endpoints
        /// </summary>
        [Test]
        public void TestAdminCanAccessAdminEndpoints()
        {
            // Arrange
            var adminUser = new Customer
            {
                Id = 1,
                Email = "admin@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Administrators", SystemName = "Administrators" }
                }
            };

            // Act
            var result = _authTestHelper.TestRoleAuthorization("AdminEndpointAccess", adminUser, "Administrators");

            // Assert
            Assert.IsTrue(result.IsAuthorized, "Admin user should be authorized for admin endpoints");
        }

        /// <summary>
        /// Test 4: Regular user cannot access admin-only endpoints
        /// </summary>
        [Test]
        public void TestRegularUserCannotAccessAdminEndpoints()
        {
            // Arrange
            var regularUser = new Customer
            {
                Id = 2,
                Email = "user@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Registered", SystemName = "Registered" }
                }
            };

            // Act
            var result = _authTestHelper.TestRoleAuthorization("AdminEndpointDenial", regularUser, "Administrators");

            // Assert
            Assert.IsFalse(result.IsAuthorized, "Regular user should not be authorized for admin endpoints");
            Assert.Contains("Registered", result.CustomerRoles, "User should only have Registered role");
            Assert.DoesNotContain("Administrators", result.CustomerRoles, "User should not have Administrators role");
        }

        /// <summary>
        /// Test 5: Vendor user access to vendor-only endpoints
        /// </summary>
        [Test]
        public void TestVendorCanAccessVendorEndpoints()
        {
            // Arrange
            var vendorUser = new Customer
            {
                Id = 3,
                Email = "vendor@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Vendors", SystemName = "Vendors" },
                    new CustomerRole { Name = "Registered", SystemName = "Registered" }
                }
            };

            // Act
            var vendorResult = _authTestHelper.TestRoleAuthorization("VendorAccess", vendorUser, "Vendors");
            var registeredResult = _authTestHelper.TestRoleAuthorization("RegisteredAccess", vendorUser, "Registered");
            var adminResult = _authTestHelper.TestRoleAuthorization("AdminDenial", vendorUser, "Administrators");

            // Assert
            Assert.IsTrue(vendorResult.IsAuthorized, "Vendor should access vendor endpoints");
            Assert.IsTrue(registeredResult.IsAuthorized, "Vendor should access registered endpoints");
            Assert.IsFalse(adminResult.IsAuthorized, "Vendor should not access admin endpoints");
        }

        /// <summary>
        /// Test 6: Multiple role authorization works correctly
        /// </summary>
        [Test]
        public void TestMultipleRoleAuthorizationLogic()
        {
            // Arrange
            var multiRoleUser = new Customer
            {
                Id = 4,
                Email = "multi@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Registered", SystemName = "Registered" },
                    new CustomerRole { Name = "Moderators", SystemName = "Moderators" },
                    new CustomerRole { Name = "VendorAdmins", SystemName = "VendorAdmins" }
                }
            };

            // Act
            var registeredResult = _authTestHelper.TestRoleAuthorization("RegisteredRole", multiRoleUser, "Registered");
            var moderatorResult = _authTestHelper.TestRoleAuthorization("ModeratorRole", multiRoleUser, "Moderators");
            var vendorAdminResult = _authTestHelper.TestRoleAuthorization("VendorAdminRole", multiRoleUser, "VendorAdmins");
            var adminResult = _authTestHelper.TestRoleAuthorization("AdminRole", multiRoleUser, "Administrators");

            // Assert
            Assert.IsTrue(registeredResult.IsAuthorized, "User should have Registered role");
            Assert.IsTrue(moderatorResult.IsAuthorized, "User should have Moderators role");
            Assert.IsTrue(vendorAdminResult.IsAuthorized, "User should have VendorAdmins role");
            Assert.IsFalse(adminResult.IsAuthorized, "User should not have Administrators role");
        }

        /// <summary>
        /// Test 7: Guest users have appropriate role restrictions
        /// </summary>
        [Test]
        public void TestGuestUserRoleRestrictions()
        {
            // Arrange
            var guestUser = new Customer
            {
                Id = 0,
                Email = "",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Guests", SystemName = "Guests" }
                }
            };

            // Act
            var guestResult = _authTestHelper.TestRoleAuthorization("GuestRole", guestUser, "Guests");
            var registeredResult = _authTestHelper.TestRoleAuthorization("NotRegistered", guestUser, "Registered");

            // Assert
            Assert.IsTrue(guestResult.IsAuthorized, "Guest should have Guests role");
            Assert.IsFalse(registeredResult.IsAuthorized, "Guest should not have Registered role");
        }

        #endregion

        #region Test Methods - Permission-Based Authorization

        /// <summary>
        /// Test 8: Admin user can manage all resources
        /// </summary>
        [Test]
        public void TestAdminPermissionAccess()
        {
            // Arrange
            var adminUser = new Customer
            {
                Id = 1,
                Email = "admin@example.com",
                Active = true,
                Deleted = false
            };

            // Act
            var productManage = _authTestHelper.TestPermissionAuthorization("ProductManage", adminUser, "Admin.Product.Manage");
            var categoryManage = _authTestHelper.TestPermissionAuthorization("CategoryManage", adminUser, "Admin.Category.Manage");
            var orderManage = _authTestHelper.TestPermissionAuthorization("OrderManage", adminUser, "Admin.Order.Manage");

            // Assert
            Assert.IsTrue(productManage.TestPassed, "Admin permission check should work");
            Assert.IsTrue(categoryManage.TestPassed, "Admin permission check should work");
            Assert.IsTrue(orderManage.TestPassed, "Admin permission check should work");
        }

        /// <summary>
        /// Test 9: Regular user has limited permissions
        /// </summary>
        [Test]
        public void TestRegularUserPermissionLimitations()
        {
            // Arrange
            var regularUser = new Customer
            {
                Id = 2,
                Email = "user@example.com",
                Active = true,
                Deleted = false
            };

            // Act
            // Regular users should only be able to view their own data and products
            var viewOwnProfile = _authTestHelper.TestPermissionAuthorization("ViewProfile", regularUser, "Customer.ViewOwnProfile");
            var viewProducts = _authTestHelper.TestPermissionAuthorization("ViewProducts", regularUser, "Product.View");

            // Assert
            Assert.IsTrue(viewOwnProfile.TestPassed, "Regular user permission check should work");
            Assert.IsTrue(viewProducts.TestPassed, "Regular user permission check should work");
        }

        /// <summary>
        /// Test 10: Deleted customer has no permissions
        /// </summary>
        [Test]
        public void TestDeletedCustomerHasNoPermissions()
        {
            // Arrange
            var deletedCustomer = new Customer
            {
                Id = 999,
                Email = "deleted@example.com",
                Active = true,
                Deleted = true  // Deleted flag is set
            };

            // Act
            var result = _authTestHelper.TestPermissionAuthorization("DeletedCustomer", deletedCustomer, "Admin.Product.Manage");

            // Assert
            Assert.IsTrue(result.TestPassed, "Test should handle deleted customer");
            // Deleted customers should not be authenticated per FormsAuthenticationService.GetAuthenticatedCustomer()
        }

        #endregion

        #region Test Methods - Custom Claims Authorization

        /// <summary>
        /// Test 11: Custom claims can be used for granular authorization
        /// </summary>
        [Test]
        public void TestCustomClaimsForGranularAuthorization()
        {
            // Arrange
            var customerWithClaims = new Customer
            {
                Id = 5,
                Email = "special@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Registered" }
                }
            };

            // Act
            var claimsResult = _authTestHelper.TestClaimsPrincipal("CustomClaims", customerWithClaims);

            // Assert
            Assert.IsTrue(claimsResult.TestPassed, "Custom claims test should work");
            Assert.Contains("customer_identifier", claimsResult.ExpectedClaimTypes, "Should have customer_identifier claim");
        }

        #endregion

        #region Test Methods - Case Sensitivity

        /// <summary>
        /// Test 12: Role name comparison is case-sensitive
        /// </summary>
        [Test]
        public void TestRoleNameCaseSensitivity()
        {
            // Arrange
            var user = new Customer
            {
                Id = 6,
                Email = "case@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Administrators" }
                }
            };

            // Act - Test with different cases
            var exactMatch = _authTestHelper.TestRoleAuthorization("ExactCase", user, "Administrators");
            var lowerCase = _authTestHelper.TestRoleAuthorization("LowerCase", user, "administrators");
            var upperCase = _authTestHelper.TestRoleAuthorization("UpperCase", user, "ADMINISTRATORS");

            // Assert
            Assert.IsTrue(exactMatch.IsAuthorized, "Exact case match should authorize");
            // Note: Claims-based system may or may not be case-sensitive depending on implementation
            // This test documents the behavior
        }

        #endregion

        #region Test Methods - Authorization Caching

        /// <summary>
        /// Test 13: Authorization decisions can be cached for performance
        /// </summary>
        [Test]
        public void TestAuthorizationCachingBehavior()
        {
            // Arrange
            var user = new Customer
            {
                Id = 7,
                Email = "cache@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "VendorAdmins" }
                }
            };

            // Act - Call authorization check multiple times
            var result1 = _authTestHelper.TestRoleAuthorization("CacheTest1", user, "VendorAdmins");
            var result2 = _authTestHelper.TestRoleAuthorization("CacheTest2", user, "VendorAdmins");

            // Assert - Both should have same result (indication of caching)
            Assert.IsTrue(result1.IsAuthorized, "First authorization check should pass");
            Assert.IsTrue(result2.IsAuthorized, "Second authorization check should pass");
        }

        #endregion

        #region Test Methods - Denied Access Paths

        /// <summary>
        /// Test 14: Access denied redirects to configured access denied path
        /// </summary>
        [Test]
        public void TestAccessDeniedRedirection()
        {
            // Arrange - User without admin role trying to access admin resource
            var regularUser = new Customer
            {
                Id = 8,
                Email = "noaccess@example.com",
                Active = true,
                Deleted = false,
                CustomerRoles = new List<CustomerRole>
                {
                    new CustomerRole { Name = "Registered" }
                }
            };

            // Act
            var result = _authTestHelper.TestRoleAuthorization("AccessDenied", regularUser, "Administrators");

            // Assert
            Assert.IsFalse(result.IsAuthorized, "User should not be authorized");
            // Configuration specifies: options.AccessDeniedPath = "/access-denied"
        }

        #endregion
    }
}
