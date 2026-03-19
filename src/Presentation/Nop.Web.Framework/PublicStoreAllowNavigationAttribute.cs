using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core.Data;
using Nop.Core.Infrastructure;
using Nop.Services.Security;

namespace Nop.Web.Framework
{
    public class PublicStoreAllowNavigationAttribute : IAsyncActionFilter
    {
        private readonly bool _ignore;

        /// <summary>
        /// Ctor 
        /// </summary>
        /// <param name="ignore">Pass false in order to ignore this functionality for a certain action method</param>
        public PublicStoreAllowNavigationAttribute(bool ignore = false)
        {
            this._ignore = ignore;
        }
        
        public async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            if (filterContext == null || filterContext.HttpContext == null)
            {
                await next();
                return;
            }

            //search the solution by "[PublicStoreAllowNavigation(true)]" keyword 
            //in order to find method available even when a store is closed
            if (_ignore)
            {
                await next();
                return;
            }

            var request = filterContext.HttpContext.Request;
            if (request == null)
            {
                await next();
                return;
            }

            string actionName = filterContext.ActionDescriptor.DisplayName;
            if (String.IsNullOrEmpty(actionName))
            {
                await next();
                return;
            }

            string controllerName = filterContext.RouteData.Values["controller"]?.ToString();
            if (String.IsNullOrEmpty(controllerName))
            {
                await next();
                return;
            }

            if (!DataSettingsHelper.DatabaseIsInstalled())
            {
                await next();
                return;
            }
            
            var permissionService = EngineContext.Current.Resolve<IPermissionService>();
            var publicStoreAllowNavigation = permissionService.Authorize(StandardPermissionProvider.PublicStoreAllowNavigation);
            if (publicStoreAllowNavigation)
            {
                await next();
                return;
            }

            filterContext.Result = new UnauthorizedResult();
        }
    }
}
