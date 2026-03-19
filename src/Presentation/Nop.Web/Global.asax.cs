using System;
using System.Globalization;
using System.Net;
using System.Threading;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using FluentValidation.AspNetCore;
using Nop.Core;
using Nop.Core.Data;
using Nop.Core.Domain;
using Nop.Core.Domain.Common;
using Nop.Core.Infrastructure;
using Nop.Services.Logging;
using Nop.Services.Tasks;
using Nop.Web.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Mvc.Routes;
using Nop.Web.Framework.Themes;
using StackExchange.Profiling;

namespace Nop.Web
{
    /// <summary>
    /// Global.asax is legacy ASP.NET. In ASP.NET Core, application configuration is handled in Startup.cs/Program.cs.
    /// This file is kept for backward compatibility but is not actively used.
    /// </summary>
    public partial class MvcApplication
    {
        public static void RegisterRoutes(IRouteBuilder routeBuilder)
        {
            if (routeBuilder == null)
                throw new ArgumentNullException(nameof(routeBuilder));

            //register custom routes (plugins, etc)
            var routePublisher = EngineContext.Current.Resolve<IRoutePublisher>();
            routePublisher.RegisterRoutes(routeBuilder);
        }

        protected void Application_Start()
        {
            //most of API providers require TLS 1.2 nowadays
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            //disable "X-AspNetMvc-Version" header name (not applicable in ASP.NET Core)
            
            //initialize engine context
            EngineContext.Initialize(false);

            bool databaseInstalled = DataSettingsHelper.DatabaseIsInstalled();
            if (databaseInstalled)
            {
                //start scheduled tasks
                TaskManager.Instance.Initialize();
                TaskManager.Instance.Start();

                //log application start
                try
                {
                    //log
                    var logger = EngineContext.Current.Resolve<ILogger>();
                    logger.Information("Application started", null, null);
                }
                catch (Exception)
                {
                    //don't throw new exception if occurs
                }
            }
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            //ignore static resources
            var webHelper = EngineContext.Current.Resolve<IWebHelper>();
            //if (webHelper.IsStaticResource(this.Request))
            //    return;

            //keep alive page requested (we ignore it to prevent creating a guest customer records)
            //string keepAliveUrl = string.Format("{0}keepalive/index", webHelper.GetStoreLocation());
            //if (webHelper.GetThisPageUrl(false).StartsWith(keepAliveUrl, StringComparison.InvariantCultureIgnoreCase))
            //    return;

            //ensure database is installed
            if (!DataSettingsHelper.DatabaseIsInstalled())
            {
                //string installUrl = string.Format("{0}install", webHelper.GetStoreLocation());
                //if (!webHelper.GetThisPageUrl(false).StartsWith(installUrl, StringComparison.InvariantCultureIgnoreCase))
                //{
                //    this.Response.Redirect(installUrl);
                //}
            }

            if (!DataSettingsHelper.DatabaseIsInstalled())
                return;
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            //miniprofiler
            //var miniProfilerStarted = HttpContext.Current.Items.Contains("nop.MiniProfilerStarted") &&
            //     Convert.ToBoolean(HttpContext.Current.Items["nop.MiniProfilerStarted"]);
            //if (miniProfilerStarted)
            //{
            //    MiniProfiler.Stop();
            //}
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        { 
            //we don't do it in Application_BeginRequest because a user is not authenticated yet
            SetWorkingCulture();
        }

        protected void Application_Error(Object sender, EventArgs e)
        {
            //var exception = Server.GetLastError();
            //TODO: implement error handling for ASP.NET Core
        }
        
        protected void SetWorkingCulture()
        {
            if (!DataSettingsHelper.DatabaseIsInstalled())
                return;

            //ignore static resources
            var webHelper = EngineContext.Current.Resolve<IWebHelper>();
            //if (webHelper.IsStaticResource(this.Request))
            //    return;

            //keep alive page requested (we ignore it to prevent creation of guest customer records)
            //string keepAliveUrl = string.Format("{0}keepalive/index", webHelper.GetStoreLocation());
            //if (webHelper.GetThisPageUrl(false).StartsWith(keepAliveUrl, StringComparison.InvariantCultureIgnoreCase))
            //    return;


            //if (webHelper.GetThisPageUrl(false).StartsWith(string.Format("{0}admin", webHelper.GetStoreLocation()),
            //    StringComparison.InvariantCultureIgnoreCase))
            //{
            //    //admin area
            //    //always set culture to 'en-US'
            //    CommonHelper.SetTelerikCulture();
            //}
            //else
            //{
            //    //public store
            //    var workContext = EngineContext.Current.Resolve<IWorkContext>();
            //    var culture = new CultureInfo(workContext.WorkingLanguage.LanguageCulture);
            //    Thread.CurrentThread.CurrentCulture = culture;
            //    Thread.CurrentThread.CurrentUICulture = culture;
            //}
        }

        protected void LogException(Exception exc)
        {
            if (exc == null)
                return;
            
            if (!DataSettingsHelper.DatabaseIsInstalled())
                return;

            try
            {
                //log
                var logger = EngineContext.Current.Resolve<ILogger>();
                var workContext = EngineContext.Current.Resolve<IWorkContext>();
                logger.Error(exc.Message, exc, workContext.CurrentCustomer);
            }
            catch (Exception)
            {
                //don't throw new exception if occurs
            }
        }
    }
}
