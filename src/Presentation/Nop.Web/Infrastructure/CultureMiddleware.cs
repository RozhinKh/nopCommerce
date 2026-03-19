using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Nop.Core;
using Nop.Core.Domain.Localization;
using Nop.Services.Localization;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Middleware for setting the current culture/language per request
    /// Replaces Application_AuthenticateRequest functionality from ASP.NET Framework
    /// </summary>
    public class CultureMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CultureMiddleware> _logger;

        public CultureMiddleware(RequestDelegate next, ILogger<CultureMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Invoke middleware to set culture for current request
        /// </summary>
        public async Task InvokeAsync(HttpContext context, IWorkContext workContext, ILanguageService languageService)
        {
            try
            {
                // Get the current user's working language from the work context
                Language workingLanguage = null;
                try
                {
                    workingLanguage = workContext.WorkingLanguage;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error getting working language from work context");
                }

                // If we have a working language, set the culture
                if (workingLanguage != null && !string.IsNullOrEmpty(workingLanguage.LanguageCulture))
                {
                    try
                    {
                        var cultureInfo = new CultureInfo(workingLanguage.LanguageCulture);
                        
                        // Set the current culture and UI culture for this thread
                        Thread.CurrentThread.CurrentCulture = cultureInfo;
                        Thread.CurrentThread.CurrentUICulture = cultureInfo;

                        _logger.LogDebug($"Set culture to {workingLanguage.LanguageCulture} for request path {context.Request.Path}");
                    }
                    catch (CultureNotFoundException ex)
                    {
                        _logger.LogWarning(ex, $"Culture '{workingLanguage.LanguageCulture}' is not valid. Falling back to invariant culture.");
                        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
                    }
                }
                else
                {
                    // Fall back to invariant culture if no language is configured
                    Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
                    Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
                    _logger.LogDebug("No working language configured, using invariant culture");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CultureMiddleware");
                // Don't rethrow - just log and continue with default culture
            }

            // Call the next middleware in the pipeline
            await _next(context);
        }
    }
}
