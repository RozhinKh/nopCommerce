using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.DependencyInjection;

namespace Nop.Web.Framework.Themes
{
    /// <summary>
    /// Provides theme-aware view location expansion for ASP.NET Core Razor views.
    /// This class enables the view engine to search for views in theme-specific directories
    /// before falling back to default locations, supporting multi-theme capability.
    /// </summary>
    public class ThemeViewLocationExpander : IViewLocationExpander
    {
        private const string ThemeKey = "nop.themename";

        /// <summary>
        /// Invoked by the view engine to determine the current theme.
        /// This method populates the theme name into the context values for use in view location expansion.
        /// </summary>
        /// <param name="context">The context for view location expansion</param>
        public void PopulateValues(ViewLocationExpanderContext context)
        {
            if (context.ActionContext.HttpContext == null)
                return;

            // Resolve the theme context from the request services
            // IThemeContext determines the active theme based on store settings or user preferences
            var themeContext = context.ActionContext.HttpContext.RequestServices
                .GetService<IThemeContext>();

            if (themeContext != null)
            {
                // Store the current theme name in the context for cache key generation
                // and use in ExpandViewLocations
                context.Values[ThemeKey] = themeContext.WorkingThemeName;
            }
        }

        /// <summary>
        /// Invoked by the view engine to expand view locations with theme-specific paths.
        /// Theme-specific paths are prepended to the default view locations to ensure
        /// theme views are discovered before default views.
        /// </summary>
        /// <param name="context">The context for view location expansion</param>
        /// <param name="viewLocations">The default view locations provided by the framework</param>
        /// <returns>An enumerable of view locations including theme-specific paths</returns>
        public IEnumerable<string> ExpandViewLocations(
            ViewLocationExpanderContext context, 
            IEnumerable<string> viewLocations)
        {
            // Check if a theme was resolved
            if (context.Values.TryGetValue(ThemeKey, out string theme) && !string.IsNullOrEmpty(theme))
            {
                // Define theme-specific view location formats
                // Format parameters: {0} = view name, {1} = controller name, {2} = area name
                var themeLocations = new List<string>
                {
                    // Theme-specific locations for non-area views
                    $"/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                    $"/Themes/{theme}/Views/Shared/{{0}}.cshtml",
                };

                // Check if we're in an area context
                if (context.AreaName != null)
                {
                    // Add theme-specific locations for area views
                    // These are searched before the non-area theme locations
                    themeLocations.InsertRange(0, new[]
                    {
                        $"/Areas/{{2}}/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                        $"/Areas/{{2}}/Themes/{theme}/Views/Shared/{{0}}.cshtml"
                    });
                }

                // Return theme locations first, then append default framework locations
                // This ensures theme-specific views override default views
                return themeLocations.Concat(viewLocations);
            }

            // If no theme is available, return default locations unchanged
            return viewLocations;
        }
    }
}
