using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Converters;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Infrastructure;
using Nop.Services.Localization;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Security;

namespace Nop.Admin.Controllers
{
    [Area("Administration")]
    [NopHttpsRequirement(SslRequirement.Yes)]
    [AdminValidateIpAddress]
    [AdminAuthorize]
    [AdminAntiForgery]
    [AdminVendorValidation]
    public abstract partial class BaseAdminController : BaseController
    {
        /// <summary>
        /// Access denied view
        /// </summary>
        /// <returns>Access denied view</returns>
        protected virtual IActionResult AccessDeniedView()
        {
            //return new HttpUnauthorizedResult();
            return RedirectToAction("AccessDenied", "Security", new { pageUrl = this.Request.Path });
        }

        /// <summary>
        /// Access denied json data for kendo grid
        /// </summary>
        /// <returns>Access denied json data</returns>
        protected JsonResult AccessDeniedKendoGridJson()
        {
            var localizationService = EngineContext.Current.Resolve<ILocalizationService>();
            
            return ErrorForKendoGridJson(localizationService.GetResource("Admin.AccessDenied.Description"));
        }

        /// <summary>
        /// Save selected TAB name
        /// </summary>
        /// <param name="tabName">Tab name to save; empty to automatically detect it</param>
        /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request</param>
        protected virtual void SaveSelectedTabName(string tabName = "", bool persistForTheNextRequest = true)
        {
            //keep this method synchronized with
            //"GetSelectedTabName" method of \Nop.Web.Framework\HtmlExtensions.cs
            if (string.IsNullOrEmpty(tabName))
            {
                tabName = this.Request.Form["selected-tab-name"];
            }
            
            if (!string.IsNullOrEmpty(tabName))
            {
                const string dataKey = "nop.selected-tab-name";
                if (persistForTheNextRequest)
                {
                    TempData[dataKey] = tabName;
                }
                else
                {
                    ViewData[dataKey] = tabName;
                }
            }
        }

        /// <summary>
        /// Override Json method to handle Kendo UI grid date serialization
        /// </summary>
        /// <param name="data">The JavaScript object graph to serialize.</param>
        /// <returns>The result object that serializes the specified object to JSON format.</returns>
        protected override JsonResult Json(object data)
        {
            //Json fix issue with dates in KendoUI grid
            //use json with IsoDateTimeConverter
            var adminAreaSettings = EngineContext.Current.Resolve<AdminAreaSettings>();
            if (adminAreaSettings.UseIsoDateTimeConverterInJson)
            {
                return new ConverterJsonResult(new IsoDateTimeConverter()) 
                { 
                    Data = data 
                };
            }

            return base.Json(data);
        }

        /// <summary>
        /// Override Json method to handle Kendo UI grid date serialization with content type
        /// </summary>
        protected override JsonResult Json(object data, string contentType)
        {
            //Json fix issue with dates in KendoUI grid
            //use json with IsoDateTimeConverter
            var adminAreaSettings = EngineContext.Current.Resolve<AdminAreaSettings>();
            var result = adminAreaSettings.UseIsoDateTimeConverterInJson
                ? new ConverterJsonResult(new IsoDateTimeConverter()) 
                : new JsonResult();

            result.Data = data;
            result.ContentType = contentType;

            //Json fix for admin area
            //sometime our entities have big text values returned (e.g. product desriptions)
            //of course, we can set and return them as "empty" (we already do it so). Furthermore, it's a perfoemance optimization
            //but it's better to avoid exceptions for other entities and allow maximum JSON length
            if (result is JsonResult jsonResult)
            {
                jsonResult.SerializerSettings = new System.Text.Json.JsonSerializerOptions 
                { 
                    MaxDepth = int.MaxValue 
                };
            }

            return result;
        }

    }
}
