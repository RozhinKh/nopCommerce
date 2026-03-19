using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Razor;
using Nop.Core.Infrastructure;

namespace Nop.Web.Framework.Themes
{
    /// <summary>
    /// ASP.NET Core view location expander for theme support
    /// </summary>
    public class ThemeViewLocationExpander : IViewLocationExpander
    {
        /// <summary>
        /// Populate values in the view location expander context
        /// </summary>
        public void PopulateValues(ViewLocationExpanderContext context)
        {
            // Get the current theme name and store it in context values
            // This is called to prepare any data needed for ExpandViewLocations
            try
            {
                var themeContext = EngineContext.Current.Resolve<IThemeContext>();
                if (themeContext != null)
                {
                    context.Values["theme"] = themeContext.WorkingThemeName ?? "DefaultClean";
                }
                else
                {
                    context.Values["theme"] = "DefaultClean";
                }
            }
            catch
            {
                // If theme resolution fails, use default theme
                context.Values["theme"] = "DefaultClean";
            }
        }

        /// <summary>
        /// Expand view locations to include theme-specific paths
        /// </summary>
        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            // Get the theme name from context values (set in PopulateValues)
            string theme = "DefaultClean";
            if (context.Values.TryGetValue("theme", out var themeValue))
            {
                theme = themeValue as string ?? "DefaultClean";
            }

            var expandedFormats = new List<string>();

            // Get the controller name and area name (if applicable)
            var controllerName = context.ControllerName;
            var areaName = context.ControllerName.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

            // Check if this is an area request
            bool isAreaRequest = context.AreaName != null;

            if (isAreaRequest)
            {
                areaName = context.AreaName;

                // Special handling for Admin area - use ~/Administration/ instead of ~/Areas/Admin/
                if (areaName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    // Theme-specific admin views
                    expandedFormats.Add($"/Themes/{theme}/Administration/Views/{{1}}/{{0}}.cshtml");
                    expandedFormats.Add($"/Themes/{theme}/Administration/Views/Shared/{{0}}.cshtml");

                    // Default admin views
                    expandedFormats.Add($"/Administration/Views/{{1}}/{{0}}.cshtml");
                    expandedFormats.Add($"/Administration/Views/Shared/{{0}}.cshtml");
                }
                else
                {
                    // Theme-specific area views
                    expandedFormats.Add($"/Themes/{theme}/Areas/{{2}}/Views/{{1}}/{{0}}.cshtml");
                    expandedFormats.Add($"/Themes/{theme}/Areas/{{2}}/Views/Shared/{{0}}.cshtml");

                    // Default area views
                    expandedFormats.Add($"/Areas/{{2}}/Views/{{1}}/{{0}}.cshtml");
                    expandedFormats.Add($"/Areas/{{2}}/Views/Shared/{{0}}.cshtml");
                }
            }
            else
            {
                // Theme-specific standard views
                expandedFormats.Add($"/Themes/{theme}/Views/{{1}}/{{0}}.cshtml");
                expandedFormats.Add($"/Themes/{theme}/Views/Shared/{{0}}.cshtml");

                // Default standard views (already defined in default formats, but explicitly add them here for clarity)
                expandedFormats.Add($"/Views/{{1}}/{{0}}.cshtml");
                expandedFormats.Add($"/Views/Shared/{{0}}.cshtml");

                // Admin views (as fallback for non-area views that might be admin-related)
                expandedFormats.Add($"/Administration/Views/{{1}}/{{0}}.cshtml");
                expandedFormats.Add($"/Administration/Views/Shared/{{0}}.cshtml");
            }

            return expandedFormats;
        }
    }
}
