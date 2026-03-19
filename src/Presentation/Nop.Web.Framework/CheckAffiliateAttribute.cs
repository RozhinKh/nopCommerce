using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core;
using Nop.Core.Domain.Affiliates;
using Nop.Core.Infrastructure;
using Nop.Services.Affiliates;
using Nop.Services.Customers;

namespace Nop.Web.Framework
{
    public class CheckAffiliateAttribute : IAsyncActionFilter
    {
        private const string AFFILIATE_ID_QUERY_PARAMETER_NAME = "affiliateid";
        private const string AFFILIATE_FRIENDLYURLNAME_QUERY_PARAMETER_NAME = "affiliate";

        public async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            if (filterContext == null || filterContext.HttpContext == null)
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

            Affiliate affiliate = null;

            if (request.Query.Count > 0)
            {
                //try to find by ID ("affiliateId" parameter)
                if (request.Query.ContainsKey(AFFILIATE_ID_QUERY_PARAMETER_NAME))
                {
                    var affiliateIdValue = request.Query[AFFILIATE_ID_QUERY_PARAMETER_NAME].ToString();
                    if (!string.IsNullOrEmpty(affiliateIdValue) && int.TryParse(affiliateIdValue, out var affiliateId) && affiliateId > 0)
                    {
                        var affiliateService = EngineContext.Current.Resolve<IAffiliateService>();
                        affiliate = affiliateService.GetAffiliateById(affiliateId);
                    }
                }
                //try to find by friendly name ("affiliate" parameter)
                else if (request.Query.ContainsKey(AFFILIATE_FRIENDLYURLNAME_QUERY_PARAMETER_NAME))
                {
                    var friendlyUrlName = request.Query[AFFILIATE_FRIENDLYURLNAME_QUERY_PARAMETER_NAME].ToString();
                    if (!String.IsNullOrEmpty(friendlyUrlName))
                    {
                        var affiliateService = EngineContext.Current.Resolve<IAffiliateService>();
                        affiliate = affiliateService.GetAffiliateByFriendlyUrlName(friendlyUrlName);
                    }
                }
            }


            if (affiliate != null && !affiliate.Deleted && affiliate.Active)
            {
                var workContext = EngineContext.Current.Resolve<IWorkContext>();
                if (workContext.CurrentCustomer.AffiliateId != affiliate.Id)
                {
                    workContext.CurrentCustomer.AffiliateId = affiliate.Id;
                    var customerService = EngineContext.Current.Resolve<ICustomerService>();
                    customerService.UpdateCustomer(workContext.CurrentCustomer);
                }
            }

            await next();
        }
    }
}
