using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core;
using Nop.Core.Data;
using Nop.Core.Infrastructure;
using Nop.Services.Customers;

namespace Nop.Web.Framework
{
    /// <summary>
    /// Represents filter attribute to validate customer password expiration
    /// </summary>
    public class ValidatePasswordAttribute : IAsyncActionFilter
    {
        /// <summary>
        /// Called by the ASP.NET Core MVC framework before the action method executes
        /// </summary>
        /// <param name="filterContext">The filter context</param>
        /// <param name="next">The next filter</param>
        public async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            if (filterContext == null || filterContext.HttpContext == null || filterContext.HttpContext.Request == null)
            {
                await next();
                return;
            }

            var actionName = filterContext.ActionDescriptor.DisplayName;
            if (string.IsNullOrEmpty(actionName) || actionName.Contains("ChangePassword", StringComparison.InvariantCultureIgnoreCase))
            {
                await next();
                return;
            }

            var controllerName = filterContext.RouteData.Values["controller"]?.ToString();
            if (string.IsNullOrEmpty(controllerName) || controllerName.Equals("Customer", StringComparison.InvariantCultureIgnoreCase))
            {
                await next();
                return;
            }

            if (!DataSettingsHelper.DatabaseIsInstalled())
            {
                await next();
                return;
            }

            //get current customer
            var customer = EngineContext.Current.Resolve<IWorkContext>().CurrentCustomer;

            //check password expiration
            if (customer.PasswordIsExpired())
            {
                var urlHelper = new UrlHelper(filterContext);
                var changePasswordUrl = urlHelper.RouteUrl("CustomerChangePassword");
                filterContext.Result = new RedirectResult(changePasswordUrl);
                return;
            }

            await next();
        }
    }
}
