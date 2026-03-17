# Entity Framework 6 Configuration Migration Notes

## Overview
This document describes the changes needed to integrate EF6 with ASP.NET Core configuration system.

## Changes Made

### 1. Connection Strings Migration
- **Location**: `appsettings.json` and `appsettings.Development.json`
- **Connection String Name**: `nopCommerce`
- **Data Provider**: Configured via `DataProvider` setting (value: `sqlserver` or `sqlce`)

### 2. EF6 Provider Registration
- **File**: `src/Libraries/Nop.Data/EntityFrameworkConfiguration.cs`
- **Purpose**: EF6 on .NET Core requires code-based provider registration (no longer in web.config)
- **Implementation**: DbConfiguration class that registers SQL Server provider

### 3. Configuration Extension Methods
- **File**: `src/Libraries/Nop.Core/Data/DataSettingsManagerExtensions.cs`
- **Purpose**: Extension methods to load DataSettings from IConfiguration
- **Backward Compatibility**: Falls back to Settings.txt if configuration is not available

## Integration with Program.cs

### Required Changes in Program.cs or Startup

Add the following code **before** any database operations:

```csharp
// Register EF6 provider before any database operations
Nop.Data.EntityFrameworkConfiguration.EnsureEF6ProviderRegistration();
```

### Update DependencyRegistrar.cs

The `DependencyRegistrar.Register` method needs to be updated to accept IConfiguration:

```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config, IConfiguration configuration)
{
    // ... existing code ...

    // Updated data layer registration
    var dataSettingsManager = new DataSettingsManager();
    var dataProviderSettings = dataSettingsManager.LoadSettingsFromConfiguration(configuration);
    builder.Register(c => dataProviderSettings).As<DataSettings>();
    
    // ... rest of the code ...
}
```

## Configuration Format

### appsettings.json
```json
{
  "ConnectionStrings": {
    "nopCommerce": "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=nopCommerce;Integrated Security=True;Persist Security Info=False"
  },
  "DataProvider": "sqlserver"
}
```

### Legacy Settings.txt (still supported)
```
DataProvider: sqlserver
DataConnectionString: Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=nopCommerce;Integrated Security=True
```

## SQL Server Compact Support

**Note**: SQL Server Compact has limited support on .NET Core. Consider migrating to SQL Server or SQLite for better compatibility.

If SQL Server Compact is required:
1. Set `DataProvider` to `sqlce`
2. Update `EntityFrameworkConfiguration.cs` to conditionally register SqlCe provider
3. Ensure required native libraries are available

## Migration Checklist

- [x] Connection strings added to appsettings.json
- [x] DataProvider setting added to appsettings.json
- [x] EF6 DbConfiguration class created
- [x] DataSettingsManagerExtensions created for IConfiguration support
- [ ] Program.cs updated to call `EnsureEF6ProviderRegistration()`
- [ ] DependencyRegistrar.cs updated to use IConfiguration
- [ ] Tested database connectivity
- [ ] Verified EF migrations still work

## Testing Database Connectivity

After integration, verify database connectivity:

```csharp
// In a controller or service
public void TestConnection(IDbContext dbContext)
{
    try
    {
        var canConnect = dbContext.Database.Connection.State == System.Data.ConnectionState.Open ||
                        dbContext.Database.Exists();
        // Log success
    }
    catch (Exception ex)
    {
        // Log error
    }
}
```

## NuGet Package Requirements

The following packages need to be added to support ASP.NET Core configuration:

### Nop.Core Project
- `Microsoft.Extensions.Configuration.Abstractions` (version 6.0.0 or later)

### Nop.Data Project
- `EntityFramework` (version 6.4.4 - EF6 on .NET Core support)
- `EntityFramework.SqlServer` (version 6.4.4)

These packages should be added when migrating the projects to SDK-style .csproj format for .NET Core/.NET 6+.

## Troubleshooting

### "No Entity Framework provider found for the ADO.NET provider"
- Ensure `EnsureEF6ProviderRegistration()` is called early in application startup
- Verify EntityFramework.SqlServer package is referenced

### Connection string not found
- Check appsettings.json has "nopCommerce" in ConnectionStrings section
- Verify DataProvider setting is present
- Ensure Settings.txt exists as fallback (if needed)

### Migrations not working
- Ensure migrations can access the connection string
- Update migration configuration to use new settings pattern
