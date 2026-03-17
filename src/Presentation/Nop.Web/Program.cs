using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nop.Core.Data;
using Nop.Core.Infrastructure;
using Nop.Services.Tasks;
using Nop.Web.Framework.Themes;

namespace Nop.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create the web application builder
            var builder = WebApplication.CreateBuilder(args);

            // Configure Kestrel web server options
            builder.WebHost.ConfigureKestrel((context, serverOptions) =>
            {
                // Configure request limits
                serverOptions.Limits.MaxRequestBodySize = 31457280; // 30 MB for file uploads
                serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(1);
                serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
                
                // Enable HTTP/1.1 and HTTP/2 protocols
                serverOptions.ConfigureEndpointDefaults(listenOptions =>
                {
                    listenOptions.Protocols = HttpProtocols.Http1AndHttp2;
                });
            });

            // Add IIS Integration for Windows hosting compatibility
            builder.WebHost.UseIISIntegration();

            // Configure logging providers
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();
            builder.Logging.AddEventSourceLogger();

            // Initialize nopCommerce engine context
            // This must happen before building the app to ensure plugin discovery,
            // dependency registration, and service configuration are properly set up
            EngineContext.Initialize(false);

            // Add services to the container
            // Note: MVC services and other infrastructure will be added in subsequent tasks
            builder.Services.AddControllersWithViews();

            // Configure Razor view engine with theme support and custom view locations
            // The ThemeViewLocationExpander enables multi-theme capability by injecting
            // theme-specific view paths before default locations, allowing per-store or
            // per-user theme selection while maintaining fallback to default views
            builder.Services.Configure<RazorViewEngineOptions>(options =>
            {
                // Add custom view location expander for theme support
                options.ViewLocationExpanders.Add(new ThemeViewLocationExpander());

                // Add custom view locations for Admin area
                // nopCommerce uses /Administration/ directory instead of /Areas/Admin/
                // These paths are checked in addition to the standard area paths
                options.AreaViewLocationFormats.Insert(0, "/Administration/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Insert(1, "/Administration/Views/Shared/{0}.cshtml");
            });

            // Configure form options for multipart body length limit (for file uploads)
            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 31457280; // 30 MB
            });

            // Build the application
            var app = builder.Build();

            // Initialize scheduled tasks if database is installed
            // This is done after app is built to ensure all services are available
            bool databaseInstalled = DataSettingsHelper.DatabaseIsInstalled();
            if (databaseInstalled)
            {
                TaskManager.Instance.Initialize();
                TaskManager.Instance.Start();
            }

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // Use HTTP Strict Transport Security Protocol (HSTS) in production
                app.UseHsts();
                // Enable HTTPS redirection in production
                app.UseHttpsRedirection();
            }

            // Enable static files middleware
            app.UseStaticFiles();

            // Enable routing
            app.UseRouting();

            // Enable authorization (placeholder for future authentication/authorization setup)
            app.UseAuthorization();

            // Map default controller route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Start the web server
            app.Run();
        }
    }
}
