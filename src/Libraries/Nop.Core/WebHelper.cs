using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Nop.Core.Data;
using Nop.Core.Infrastructure;

namespace Nop.Core
{
    /// <summary>
    /// Represents a common helper for ASP.NET Core
    /// </summary>
    public partial class WebHelper : IWebHelper
    {
        #region Fields 

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string[] _staticFileExtensions;
        private readonly IConfiguration _configuration;

        #endregion

        #region Constructor

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="httpContextAccessor">HTTP context accessor</param>
        public WebHelper(IHttpContextAccessor httpContextAccessor)
        {
            this._httpContextAccessor = httpContextAccessor;
            this._staticFileExtensions = new[] { ".axd", ".ashx", ".bmp", ".css", ".gif", ".htm", ".html", ".ico", ".jpeg", ".jpg", ".js", ".png", ".rar", ".zip" };
            this._configuration = null;
        }

        /// <summary>
        /// Ctor with configuration
        /// </summary>
        /// <param name="httpContextAccessor">HTTP context accessor</param>
        /// <param name="configuration">Configuration</param>
        public WebHelper(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            this._httpContextAccessor = httpContextAccessor;
            this._staticFileExtensions = new[] { ".axd", ".ashx", ".bmp", ".css", ".gif", ".htm", ".html", ".ico", ".jpeg", ".jpg", ".js", ".png", ".rar", ".zip" };
            this._configuration = configuration;
        }

        #endregion

        #region Utilities

        protected virtual bool IsRequestAvailable()
        {
            var httpContext = _httpContextAccessor?.HttpContext;
            if (httpContext == null)
                return false;

            try
            {
                if (httpContext.Request == null)
                    return false;
            }
            catch (HttpException)
            {
                return false;
            }

            return true;
        }

        protected virtual bool TryWriteWebConfig()
        {
            try
            {
                // In ASP.NET Core, web.config is not used
                // This method is kept for backward compatibility but does nothing
                return true;
            }
            catch
            {
                return false;
            }
        }

        protected virtual bool TryWriteGlobalAsax()
        {
            try
            {
                // In ASP.NET Core, Global.asax is not used
                // This method is kept for backward compatibility but does nothing
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get configuration value from appsettings or environment
        /// </summary>
        protected virtual string GetConfigurationValue(string key)
        {
            try
            {
                if (_configuration != null)
                {
                    return _configuration[key];
                }
            }
            catch { }

            return null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get URL referrer
        /// </summary>
        /// <returns>URL referrer</returns>
        public virtual string GetUrlReferrer()
        {
            string referrerUrl = string.Empty;

            //URL referrer is null in some case (for example, in IE 8)
            if (IsRequestAvailable() && _httpContextAccessor?.HttpContext?.Request.Headers.ContainsKey("Referer") == true)
                referrerUrl = _httpContextAccessor.HttpContext.Request.Headers["Referer"].ToString();

            return referrerUrl;
        }

        /// <summary>
        /// Get context IP address
        /// </summary>
        /// <returns>URL referrer</returns>
        public virtual string GetCurrentIpAddress()
        {
            if (!IsRequestAvailable())
                return string.Empty;

            var httpContext = _httpContextAccessor?.HttpContext;
            var result = "";
            try
            {
                if (httpContext?.Request.Headers != null)
                {
                    //The X-Forwarded-For (XFF) HTTP header field is a de facto standard
                    //for identifying the originating IP address of a client
                    //connecting to a web server through an HTTP proxy or load balancer.
                    var forwardedHttpHeader = "X-FORWARDED-FOR";
                    var customHeader = GetConfigurationValue("AppSettings:ForwardedHTTPheader");
                    if (!String.IsNullOrEmpty(customHeader))
                    {
                        //but in some cases server use other HTTP header
                        //in these cases an administrator can specify a custom Forwarded HTTP header
                        //e.g. CF-Connecting-IP, X-FORWARDED-PROTO, etc
                        forwardedHttpHeader = customHeader;
                    }

                    //it's used for identifying the originating IP address of a client connecting to a web server
                    //through an HTTP proxy or load balancer. 
                    if (httpContext.Request.Headers.TryGetValue(forwardedHttpHeader, out var xff))
                    {
                        result = xff.FirstOrDefault()?.Split(',').FirstOrDefault()?.Trim() ?? string.Empty;
                    }

                    //if you want to exclude private IP addresses, then see http://stackoverflow.com/questions/2577496/how-can-i-get-the-clients-ip-address-in-asp-net-mvc
                    if (String.IsNullOrEmpty(result))
                    {
                        result = httpContext.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;
                    }
                }
            }
            catch 
            {
                return result;
            }

            //some validation
            if (result == "::1")
                result = "127.0.0.1";
            //remove port
            if (!String.IsNullOrEmpty(result))
            {
                int index = result.IndexOf(":", StringComparison.InvariantCultureIgnoreCase);
                if (index > 0)
                    result = result.Substring(0, index);
            }
            return result;
        }

        /// <summary>
        /// Gets this page name
        /// </summary>
        /// <param name="includeQueryString">Value indicating whether to include query strings</param>
        /// <returns>Page name</returns>
        public virtual string GetThisPageUrl(bool includeQueryString)
        {
            bool useSsl = IsCurrentConnectionSecured();
            return GetThisPageUrl(includeQueryString, useSsl);
        }

        /// <summary>
        /// Gets this page name
        /// </summary>
        /// <param name="includeQueryString">Value indicating whether to include query strings</param>
        /// <param name="useSsl">Value indicating whether to get SSL protected page</param>
        /// <returns>Page name</returns>
        public virtual string GetThisPageUrl(bool includeQueryString, bool useSsl)
        {
            if (!IsRequestAvailable())
                return string.Empty;
            
            var httpContext = _httpContextAccessor?.HttpContext;
            //get the host considering using SSL
            var url = GetStoreHost(useSsl).TrimEnd('/');

            //get full URL with or without query string
            url += includeQueryString ? 
                (httpContext.Request.PathBase + httpContext.Request.Path + httpContext.Request.QueryString) : 
                (httpContext.Request.PathBase + httpContext.Request.Path);

            return url.ToLowerInvariant();
        }

        /// <summary>
        /// Gets a value indicating whether current connection is secured
        /// </summary>
        /// <returns>true - secured, false - not secured</returns>
        public virtual bool IsCurrentConnectionSecured()
        {
            bool useSsl = false;
            if (IsRequestAvailable())
            {
                var httpContext = _httpContextAccessor?.HttpContext;
                //when your hosting uses a load balancer on their server then the Request.IsSecureConnection is never got set to true

                //1. use HTTP_CLUSTER_HTTPS?
                var useClusterHttps = GetConfigurationValue("AppSettings:Use_HTTP_CLUSTER_HTTPS");
                if (!string.IsNullOrEmpty(useClusterHttps) && Convert.ToBoolean(useClusterHttps))
                {
                    useSsl = ServerVariables("HTTP_CLUSTER_HTTPS") == "on";
                }
                //2. use HTTP_X_FORWARDED_PROTO?
                else
                {
                    var useXForwarded = GetConfigurationValue("AppSettings:Use_HTTP_X_FORWARDED_PROTO");
                    if (!string.IsNullOrEmpty(useXForwarded) && Convert.ToBoolean(useXForwarded))
                    {
                        useSsl = string.Equals(ServerVariables("HTTP_X_FORWARDED_PROTO"), "https", StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        useSsl = httpContext?.Request.IsHttps ?? false;
                    }
                }
            }

            return useSsl;
        }

        /// <summary>
        /// Gets server variable by name
        /// </summary>
        /// <param name="name">Name</param>
        /// <returns>Server variable</returns>
        public virtual string ServerVariables(string name)
        {
            string result = string.Empty;

            try
            {
                if (!IsRequestAvailable())
                    return result;

                var httpContext = _httpContextAccessor?.HttpContext;
                //put this method is try-catch 
                //as described here http://www.nopcommerce.com/boards/t/21356/multi-store-roadmap-lets-discuss-update-done.aspx?p=6#90196
                if (httpContext?.Request.Headers.TryGetValue(name, out var headerValue) == true)
                {
                    result = headerValue.ToString();
                }
                else if (httpContext?.Request.Headers.TryGetValue(name.ToUpper(), out var headerValueUpper) == true)
                {
                    result = headerValueUpper.ToString();
                }
            }
            catch
            {
                result = string.Empty;
            }
            return result;
        }

        /// <summary>
        /// Gets store host location
        /// </summary>
        /// <param name="useSsl">Use SSL</param>
        /// <returns>Store host location</returns>
        public virtual string GetStoreHost(bool useSsl)
        {
            var result = "";
            var httpHost = ServerVariables("HTTP_HOST");
            if (!String.IsNullOrEmpty(httpHost))
            {
                result = "http://" + httpHost;
                if (!result.EndsWith("/"))
                    result += "/";
            }

            if (DataSettingsHelper.DatabaseIsInstalled())
            {
                #region Database is installed

                //let's resolve IWorkContext  here.
                //Do not inject it via constructor  because it'll cause circular references
                var storeContext = EngineContext.Current.Resolve<IStoreContext>();
                var currentStore = storeContext.CurrentStore;
                if (currentStore == null)
                    throw new Exception("Current store cannot be loaded");

                if (String.IsNullOrWhiteSpace(httpHost))
                {
                    //HTTP_HOST variable is not available.
                    //This scenario is possible only when HttpContext is not available (for example, running in a schedule task)
                    //in this case use URL of a store entity configured in admin area
                    result = currentStore.Url;
                    if (!result.EndsWith("/"))
                        result += "/";
                }

                if (useSsl)
                {
                    result = !String.IsNullOrWhiteSpace(currentStore.SecureUrl) ?
                        //Secure URL specified. 
                        //So a store owner don't want it to be detected automatically.
                        //In this case let's use the specified secure URL
                        currentStore.SecureUrl :
                        //Secure URL is not specified.
                        //So a store owner wants it to be detected automatically.
                        result.Replace("http:/", "https:/");
                }
                else
                {
                    if (currentStore.SslEnabled && !String.IsNullOrWhiteSpace(currentStore.SecureUrl))
                    {
                        //SSL is enabled in this store and secure URL is specified.
                        //So a store owner don't want it to be detected automatically.
                        //In this case let's use the specified non-secure URL
                        result = currentStore.Url;
                    }
                }
                #endregion
            }
            else
            {
                #region Database is not installed
                if (useSsl)
                {
                    //Secure URL is not specified.
                    //So a store owner wants it to be detected automatically.
                    result = result.Replace("http:/", "https:/");
                }
                #endregion
            }


            if (!result.EndsWith("/"))
                result += "/";
            return result.ToLowerInvariant();
        }

        /// <summary>
        /// Gets store location
        /// </summary>
        /// <returns>Store location</returns>
        public virtual string GetStoreLocation()
        {
            bool useSsl = IsCurrentConnectionSecured();
            return GetStoreLocation(useSsl);
        }

        /// <summary>
        /// Gets store location
        /// </summary>
        /// <param name="useSsl">Use SSL</param>
        /// <returns>Store location</returns>
        public virtual string GetStoreLocation(bool useSsl)
        {
            //return HostingEnvironment.ApplicationVirtualPath;

            string result = GetStoreHost(useSsl);
            if (result.EndsWith("/"))
                result = result.Substring(0, result.Length - 1);
            if (IsRequestAvailable())
            {
                var httpContext = _httpContextAccessor?.HttpContext;
                result = result + httpContext?.Request.PathBase;
            }
            if (!result.EndsWith("/"))
                result += "/";

            return result.ToLowerInvariant();
        }

        /// <summary>
        /// Returns true if the requested resource is one of the typical resources that needn't be processed by the cms engine.
        /// </summary>
        /// <param name="request">HTTP Request</param>
        /// <returns>True if the request targets a static resource file.</returns>
        /// <remarks>
        /// These are the file extensions considered to be static resources:
        /// .css
        ///	.gif
        /// .png 
        /// .jpg
        /// .jpeg
        /// .js
        /// .axd
        /// .ashx
        /// </remarks>
        public virtual bool IsStaticResource(HttpRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            string path = request.Path;
            string extension = Path.GetExtension(path);

            if (extension == null) return false;

            return _staticFileExtensions.Contains(extension);
        }

        #endregion
    }
}
