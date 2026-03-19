using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;

namespace Nop.Services.Authentication
{
    /// <summary>
    /// Authentication service (ASP.NET Core implementation using cookie-based authentication)
    /// </summary>
    public partial class FormsAuthenticationService : IAuthenticationService
    {
        #region Fields

        private readonly HttpContext _httpContext;
        private readonly ICustomerService _customerService;
        private readonly CustomerSettings _customerSettings;
        private readonly TimeSpan _expirationTimeSpan;

        private Customer _cachedCustomer;

        #endregion

        #region Ctor

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="httpContextAccessor">HTTP context accessor</param>
        /// <param name="customerService">Customer service</param>
        /// <param name="customerSettings">Customer settings</param>
        public FormsAuthenticationService(IHttpContextAccessor httpContextAccessor,
            ICustomerService customerService, CustomerSettings customerSettings)
        {
            this._httpContext = httpContextAccessor?.HttpContext;
            this._customerService = customerService;
            this._customerSettings = customerSettings;
            // Default 30-day timeout (was FormsAuthentication.Timeout)
            this._expirationTimeSpan = TimeSpan.FromDays(30);
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Get authenticated customer from claims principal
        /// </summary>
        /// <param name="principal">Claims principal</param>
        /// <returns>Customer</returns>
        protected virtual Customer GetAuthenticatedCustomerFromPrincipal(ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));

            // Get the customer identifier from claims
            var customerIdentifierClaim = principal.FindFirst("customer_identifier");
            if (customerIdentifierClaim == null || string.IsNullOrWhiteSpace(customerIdentifierClaim.Value))
                return null;

            var usernameOrEmail = customerIdentifierClaim.Value;

            var customer = _customerSettings.UsernamesEnabled
                ? _customerService.GetCustomerByUsername(usernameOrEmail)
                : _customerService.GetCustomerByEmail(usernameOrEmail);
            return customer;
        }

        /// <summary>
        /// Create claims principal from customer
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>Claims principal</returns>
        protected virtual ClaimsPrincipal CreateClaimsPrincipal(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            var claims = new List<Claim>
            {
                // Store the customer identifier (username or email) for later lookup
                new Claim("customer_identifier", _customerSettings.UsernamesEnabled ? customer.Username : customer.Email),
                // Standard claims
                new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new Claim(ClaimTypes.Name, _customerSettings.UsernamesEnabled ? customer.Username : customer.Email),
                new Claim(ClaimTypes.Email, customer.Email),
            };

            // Add role claims from customer roles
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
            var principal = new ClaimsPrincipal(identity);

            return principal;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sign in
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <param name="createPersistentCookie">A value indicating whether to create a persistent cookie</param>
        public virtual void SignIn(Customer customer, bool createPersistentCookie)
        {
            // This method needs to be async but interface is sync
            // Using async-over-sync bridge pattern
            var task = SignInAsync(customer, createPersistentCookie);
            task.GetAwaiter().GetResult();
        }

        /// <summary>
        /// Sign in (async version)
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <param name="createPersistentCookie">A value indicating whether to create a persistent cookie</param>
        public virtual async Task SignInAsync(Customer customer, bool createPersistentCookie)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (_httpContext == null)
                throw new InvalidOperationException("HttpContext is not available");

            var principal = CreateClaimsPrincipal(customer);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = createPersistentCookie,
                ExpiresUtc = DateTimeOffset.UtcNow.Add(_expirationTimeSpan),
                AllowRefresh = true
            };

            // Sign in with ASP.NET Core cookie authentication
            await _httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);

            _cachedCustomer = customer;
        }

        /// <summary>
        /// Sign out
        /// </summary>
        public virtual void SignOut()
        {
            // This method needs to be async but interface is sync
            // Using async-over-sync bridge pattern
            var task = SignOutAsync();
            task.GetAwaiter().GetResult();
        }

        /// <summary>
        /// Sign out (async version)
        /// </summary>
        public virtual async Task SignOutAsync()
        {
            if (_httpContext == null)
                throw new InvalidOperationException("HttpContext is not available");

            _cachedCustomer = null;
            await _httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        /// <summary>
        /// Get authenticated customer
        /// </summary>
        /// <returns>Customer</returns>
        public virtual Customer GetAuthenticatedCustomer()
        {
            if (_cachedCustomer != null)
                return _cachedCustomer;

            if (_httpContext == null ||
                _httpContext.User == null ||
                !_httpContext.User.Identity.IsAuthenticated)
            {
                return null;
            }

            var customer = GetAuthenticatedCustomerFromPrincipal(_httpContext.User);
            if (customer != null && customer.Active && !customer.RequireReLogin && !customer.Deleted && customer.IsRegistered())
                _cachedCustomer = customer;
            return _cachedCustomer;
        }

        #endregion

    }
}
