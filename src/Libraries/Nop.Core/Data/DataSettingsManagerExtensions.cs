using System;
using Microsoft.Extensions.Configuration;

namespace Nop.Core.Data
{
    /// <summary>
    /// Extension methods for DataSettingsManager to support ASP.NET Core IConfiguration
    /// </summary>
    public static class DataSettingsManagerExtensions
    {
        /// <summary>
        /// Load settings from IConfiguration (appsettings.json)
        /// Falls back to Settings.txt if configuration is not available
        /// </summary>
        /// <param name="manager">DataSettingsManager instance</param>
        /// <param name="configuration">IConfiguration instance from ASP.NET Core</param>
        /// <returns>DataSettings loaded from configuration or file</returns>
        public static DataSettings LoadSettingsFromConfiguration(this DataSettingsManager manager, IConfiguration configuration)
        {
            if (configuration == null)
            {
                // Fall back to file-based settings
                return manager.LoadSettings();
            }

            var settings = new DataSettings();

            // Try to load from appsettings.json
            var dataProvider = configuration["DataProvider"];
            var connectionString = configuration.GetConnectionString("nopCommerce");

            if (!string.IsNullOrEmpty(dataProvider) && !string.IsNullOrEmpty(connectionString))
            {
                settings.DataProvider = dataProvider;
                settings.DataConnectionString = connectionString;
                return settings;
            }

            // Fall back to Settings.txt if appsettings.json doesn't have the values
            return manager.LoadSettings();
        }
    }
}
