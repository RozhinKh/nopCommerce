namespace Nop.Core.Configuration
{
    /// <summary>
    /// Represents strongly-typed nopCommerce configuration settings for ASP.NET Core Options pattern
    /// </summary>
    public partial class NopConfig
    {
        /// <summary>
        /// Gets or sets startup configuration settings
        /// </summary>
        public StartupConfig Startup { get; set; } = new StartupConfig();

        /// <summary>
        /// Gets or sets web farm configuration settings
        /// </summary>
        public WebFarmsConfig WebFarms { get; set; } = new WebFarmsConfig();

        /// <summary>
        /// Gets or sets Azure Blob Storage configuration settings
        /// </summary>
        public AzureBlobStorageConfig AzureBlobStorage { get; set; } = new AzureBlobStorageConfig();

        /// <summary>
        /// Gets or sets Redis caching configuration settings
        /// </summary>
        public RedisCachingConfig RedisCaching { get; set; } = new RedisCachingConfig();

        /// <summary>
        /// Gets or sets user agent strings configuration settings
        /// </summary>
        public UserAgentStringsConfig UserAgentStrings { get; set; } = new UserAgentStringsConfig();

        /// <summary>
        /// Gets or sets support for previous nopCommerce versions configuration settings
        /// </summary>
        public SupportPreviousNopcommerceVersionsConfig SupportPreviousNopcommerceVersions { get; set; } = new SupportPreviousNopcommerceVersionsConfig();

        /// <summary>
        /// Gets or sets installation configuration settings
        /// </summary>
        public InstallationConfig Installation { get; set; } = new InstallationConfig();

        /// <summary>
        /// Startup configuration
        /// </summary>
        public class StartupConfig
        {
            /// <summary>
            /// Gets or sets a value indicating whether to ignore startup tasks during application initialization.
            /// Set to true in testing environments to skip startup task execution.
            /// </summary>
            public bool IgnoreStartupTasks { get; set; } = false;
        }

        /// <summary>
        /// Web farms configuration
        /// </summary>
        public class WebFarmsConfig
        {
            /// <summary>
            /// Gets or sets a value indicating whether the site is run on multiple instances (e.g. web farm, Windows Azure with multiple instances, etc).
            /// Do not enable it if you run on Azure but use one instance only.
            /// </summary>
            public bool MultipleInstancesEnabled { get; set; } = false;

            /// <summary>
            /// Gets or sets a value indicating whether the site is run on Windows Azure Web Apps (not cloud services).
            /// </summary>
            public bool RunOnAzureWebApps { get; set; } = false;
        }

        /// <summary>
        /// Azure Blob Storage configuration
        /// </summary>
        public class AzureBlobStorageConfig
        {
            /// <summary>
            /// Gets or sets the connection string for Azure BLOB storage.
            /// Required when using Azure Blob Storage for file storage.
            /// </summary>
            public string ConnectionString { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the container name for Azure BLOB storage.
            /// </summary>
            public string ContainerName { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the endpoint URL for Azure BLOB storage.
            /// </summary>
            public string EndPoint { get; set; } = string.Empty;
        }

        /// <summary>
        /// Redis caching configuration
        /// </summary>
        public class RedisCachingConfig
        {
            /// <summary>
            /// Gets or sets a value indicating whether to use Redis server for caching (instead of default in-memory caching).
            /// Useful for web farms and distributed caching scenarios.
            /// Find more at https://azure.microsoft.com/en-us/documentation/articles/cache-dotnet-how-to-use-azure-redis-cache/
            /// </summary>
            public bool Enabled { get; set; } = false;

            /// <summary>
            /// Gets or sets the Redis connection string. Used when Redis caching is enabled.
            /// Example: "localhost" or "your-redis-server:6379,password=yourpassword"
            /// </summary>
            public string ConnectionString { get; set; } = "localhost";
        }

        /// <summary>
        /// User agent strings configuration
        /// </summary>
        public class UserAgentStringsConfig
        {
            /// <summary>
            /// Gets or sets the path to the database file with user agent strings.
            /// You can get the latest version of user agent strings at http://browscap.org/
            /// </summary>
            public string DatabasePath { get; set; } = "~/App_Data/browscap.xml";

            /// <summary>
            /// Gets or sets the path to the database file with crawler-only user agent strings.
            /// Leave empty if you want to use the full version of browscap.xml file.
            /// Using crawlers-only database can improve performance.
            /// </summary>
            public string CrawlersOnlyDatabasePath { get; set; } = "~/App_Data/browscap.crawlersonly.xml";
        }

        /// <summary>
        /// Support for previous nopCommerce versions configuration
        /// </summary>
        public class SupportPreviousNopcommerceVersionsConfig
        {
            /// <summary>
            /// Gets or sets a value indicating whether to support previous nopCommerce versions.
            /// Set to false if you did not upgrade from one of the previous versions. It can slightly improve performance.
            /// </summary>
            public bool Enabled { get; set; } = true;
        }

        /// <summary>
        /// Installation configuration
        /// </summary>
        public class InstallationConfig
        {
            /// <summary>
            /// Gets or sets a value indicating whether a store owner can install sample data during installation.
            /// Set to true to prevent sample data installation.
            /// </summary>
            public bool DisableSampleDataDuringInstallation { get; set; } = false;

            /// <summary>
            /// Gets or sets a value indicating whether to use fast installation service.
            /// By default this setting should always be set to false (only for advanced users).
            /// </summary>
            public bool UseFastInstallationService { get; set; } = false;

            /// <summary>
            /// Gets or sets a comma-separated list of plugins to ignore during nopCommerce installation.
            /// Example: "Plugin1,Plugin2,Plugin3"
            /// </summary>
            public string PluginsIgnoredDuringInstallation { get; set; } = string.Empty;
        }
    }
}
