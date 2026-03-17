using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace Nop.Data
{
    /// <summary>
    /// Entity Framework 6 configuration for .NET Core
    /// Registers SQL Server provider for EF6 on .NET Core
    /// </summary>
    /// <remarks>
    /// EF6 on .NET Core requires code-based provider registration instead of web.config.
    /// This configuration must be registered before any EF operations.
    /// Call EnsureEF6ProviderRegistration() in Program.cs or Startup.cs before using DbContext.
    /// </remarks>
    public class EntityFrameworkConfiguration : DbConfiguration
    {
        private static bool _isRegistered = false;
        private static readonly object _lockObject = new object();

        public EntityFrameworkConfiguration()
        {
            // Register SQL Server provider for EF6
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new SqlConnectionFactory());
        }

        /// <summary>
        /// Ensures EF6 provider is registered before any database operations.
        /// Call this method early in application startup (e.g., in Program.cs).
        /// </summary>
        /// <remarks>
        /// Thread-safe singleton registration to prevent multiple registrations.
        /// </remarks>
        public static void EnsureEF6ProviderRegistration()
        {
            if (!_isRegistered)
            {
                lock (_lockObject)
                {
                    if (!_isRegistered)
                    {
                        // Register the configuration
                        DbConfiguration.SetConfiguration(new EntityFrameworkConfiguration());
                        _isRegistered = true;
                    }
                }
            }
        }
    }
}
