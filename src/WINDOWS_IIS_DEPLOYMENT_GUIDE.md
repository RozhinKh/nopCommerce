# Windows/IIS Deployment Guide for nopCommerce (ASP.NET Core 8.0)

This guide provides comprehensive instructions for deploying the migrated nopCommerce application to Windows IIS servers, ensuring proper configuration and operation under the IIS hosting environment.

## Prerequisites

### System Requirements
- **Operating System**: Windows Server 2019 or later, or Windows 10/11 Pro/Enterprise
- **.NET Runtime**: .NET 8.0 Hosting Bundle (includes runtime and IIS module)
- **IIS Version**: IIS 10.0 or later (included with Windows Server 2019+)
- **Database**: SQL Server 2016 or later, or SQL Express
- **Disk Space**: Minimum 1 GB for application files, plus database storage

### Required Software Installation

#### 1. Install .NET 8.0 Hosting Bundle
The .NET 8.0 Hosting Bundle is **required** for ASP.NET Core 8.0 applications on IIS.

**Download**: Visit https://dotnet.microsoft.com/en-us/download/dotnet/8.0
- Look for "Hosting Bundle (.NET Runtime + IIS support)"
- Download the Windows version matching your server architecture (x64 or x86)

**Installation Steps**:
1. Run the installer with administrator privileges
2. Follow the installation wizard
3. **Important**: After installation, restart IIS by running:
   ```cmd
   net stop was /y
   net start w3svc
   ```
   Or use IIS Manager: Right-click "Application Pools" → "Restart All"

#### 2. Enable Required IIS Features
Open IIS Manager or use PowerShell to enable the following features:

**Using GUI (IIS Manager)**:
1. Open IIS Manager (inetmgr.exe)
2. Verify that ASP.NET Core Module is installed (should appear in "Modules" view)

**Using PowerShell (Administrator)**:
```powershell
# Install required IIS features
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServer
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ApplicationInit
Enable-WindowsOptionalFeature -Online -FeatureName IIS-URLRewrite
Enable-WindowsOptionalFeature -Online -FeatureName IIS-Logging
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpLogging
Enable-WindowsOptionalFeature -Online -FeatureName IIS-FailedRequestTracing

# Optional: For SSL/HTTPS support
Enable-WindowsOptionalFeature -Online -FeatureName IIS-SslModule
```

## Application Build and Publishing

### 1. Publish Application in Release Configuration

**Using Visual Studio**:
1. Right-click the "Nop.Web" project
2. Select "Publish..."
3. Create new publish profile (Target: "Folder")
4. Configure settings:
   - **Configuration**: Release
   - **Target Framework**: .NET 8.0
   - **Publish Mode**: Self-contained or Framework-dependent (Framework-dependent is recommended)
5. Click "Publish"

**Using Command Line** (from solution root):
```cmd
cd src\Presentation\Nop.Web
dotnet publish -c Release -o "C:\path\to\deployment\folder"
```

**Output Structure**:
The published folder should contain:
- `Nop.Web.dll` (main application assembly)
- `Nop.Web.exe` (executable wrapper for IIS)
- `appsettings.json` (base configuration)
- `appsettings.Production.json` (production-specific settings)
- `Web.config` (IIS configuration)
- `wwwroot/` (static files: CSS, JS, images)
- `Themes/` (nopCommerce theme files)
- `Plugins/bin/` (plugin assemblies)
- `App_Data/` (application data files)
- Other supporting files and libraries

### 2. Prepare Deployment Directory

Create the deployment directory on your IIS server:
```cmd
mkdir C:\inetpub\wwwroot\nopcommerce
```

Copy all published files to this directory.

## IIS Configuration

### 1. Create Application Pool

**Using IIS Manager**:
1. Open IIS Manager (inetmgr.exe)
2. Right-click "Application Pools" → "Add Application Pool"
3. Configure as follows:
   - **Name**: `nopCommerce` (or your preferred name)
   - **.NET CLR version**: `No Managed Code` (ASP.NET Core runs independently)
   - **Managed Pipeline Mode**: `Integrated` (required for ASP.NET Core Module)
   - **Process Model → Identity**: `ApplicationPoolIdentity` (or custom service account)
4. Click "OK"

**Application Pool Identity Considerations**:
- **ApplicationPoolIdentity**: Default, sufficient for most scenarios. IIS creates a virtual identity for each pool.
- **NetworkService**: Alternative if you need specific networking permissions
- **Custom Account**: Use if you need specific file access or network permissions

### 2. Configure Application Pool Advanced Settings

1. Right-click the application pool → "Advanced Settings"
2. Configure:
   - **General**
     - Enable 32-Bit Applications: `False` (unless running on x86)
     - Start Mode: `OnDemand` (can be changed to `AlwaysRunning` for critical apps)
   - **Process Model**
     - Idle Time-out (minutes): `20` (default)
     - Regular Time Interval (minutes): `1740` (29 hours - IIS default)
     - Maximum Worked Processes: `1` (unless you have a web farm)
   - **Recycling**
     - Regular Time Interval (minutes): `1740` (adjust based on your needs)
     - Specific Time: Configure for off-peak hours if needed
   - **Failure to Respond**
     - Ping: `True`
     - Ping Interval (seconds): `30`
     - Ping Response Time (seconds): `90`

### 3. Create IIS Website/Application

**Using IIS Manager**:
1. Expand "Sites" in the left panel
2. Right-click "Sites" → "Add Website"
3. Configure:
   - **Site Name**: `nopCommerce` (or your preferred name)
   - **Application Pool**: Select the pool created above
   - **Physical Path**: `C:\inetpub\wwwroot\nopcommerce` (or your deployment path)
   - **Host Name**: Leave blank for local or enter your domain name
   - **Port**: `80` (HTTP) - configure as needed
4. Click "OK"

### 4. Configure HTTPS/SSL (Recommended for Production)

1. In IIS Manager, select your site
2. Right-click → "Edit Bindings"
3. Click "Add"
4. Configure:
   - **Type**: `https`
   - **Port**: `443`
   - **SSL Certificate**: Select or import your SSL certificate
5. (Optional) Add a redirect from HTTP to HTTPS:
   - In the site, open "URL Rewrite"
   - Add rule to redirect HTTP → HTTPS

**Enable HTTPS Redirect in web.config** (optional):
Uncomment the HTTPS redirect rule in `Web.config` under `<system.webServer><rewrite><rules>`:
```xml
<rule name="HTTPS Redirect" stopProcessing="true">
  <match url="(.*)" />
  <conditions>
    <add input="{HTTPS}" pattern="^OFF$" />
  </conditions>
  <action type="Redirect" url="https://{HTTP_HOST}{REQUEST_URI}" redirectType="Permanent" />
</rule>
```

### 5. File System Permissions

The IIS application pool identity needs appropriate permissions:

```cmd
# Run as Administrator
icacls "C:\inetpub\wwwroot\nopcommerce" /grant "IIS AppPool\nopCommerce:(OI)(CI)Modify"
```

**Required Permissions**:
- `App_Data` folder: Read, Write, Modify (for database, logs, cache)
- `Plugins` folder: Read, Execute (plugin DLLs)
- `Themes` folder: Read, Execute
- `Content` folder: Read, Execute
- `wwwroot` folder: Read, Execute

## Configuration Files

### 1. appsettings.Production.json

Update the production settings file with your environment configuration:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "System": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=YOUR_SQL_SERVER;Initial Catalog=nopCommerce;Integrated Security=false;User ID=sa;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;"
  },
  "AppSettings": {
    "Use_HTTP_CLUSTER_HTTPS": "false",
    "Use_HTTP_X_FORWARDED_PROTO": "false"
  },
  "NopConfig": {
    "Startup": {
      "IgnoreStartupTasks": false
    },
    "Installation": {
      "DisableSampleDataDuringInstallation": true
    },
    "WebFarms": {
      "MultipleInstancesEnabled": false,
      "RunOnAzureWebApps": false
    }
  }
}
```

### 2. web.config for IIS

The updated `web.config` includes:
- **ASP.NET Core Module configuration** for IIS integration
- **Static file caching** for performance
- **Security headers** (X-Powered-By removal)
- **MIME type mappings** for JSON, fonts, SVG, etc.
- **Request filtering** to prevent access to sensitive files
- **URL rewriting rules** (optional for HTTPS redirect)
- **Logging configuration** for diagnostics

Key elements in web.config:
```xml
<!-- ASP.NET Core Module - handles request forwarding to Kestrel -->
<aspNetCore processPath="dotnet" arguments=".\Nop.Web.dll" stdoutLogEnabled="false" />

<!-- Static file caching - improves performance -->
<staticContent>
  <clientCache cacheControlMode="UseMaxAge" cacheControlMaxAge="7.00:00:00" />
</staticContent>

<!-- URL compression - reduces bandwidth -->
<urlCompression doStaticCompression="true" doDynamicCompression="true" />
```

## Deployment Verification

### 1. Start Application Pool and Website

1. Open IIS Manager
2. Right-click the application pool → "Start" (if not running)
3. Right-click the website → "Start" (if not running)

### 2. Verify Application Startup

**Check Application Accessibility**:
- Open browser and navigate to: `http://localhost/` (or your configured hostname)
- You should see the nopCommerce installation or admin page

**Check IIS Logs**:
- Navigate to: `%SystemRoot%\System32\LogFiles\W3SVC\<site-id>\`
- Verify recent requests appear in `u_ex*.log` files

**Check Windows Event Viewer** (for errors):
1. Open Event Viewer (eventvwr.msc)
2. Navigate to Windows Logs → Application
3. Look for entries from "IIS-ASPNETCORE"
4. Check for any error messages related to application startup

### 3. Verify Middleware and Initialization

The application logs to the Windows Event Log via the event log provider. Check Event Viewer for:
- "Nop.Web application starting up..." (startup message)
- "Nop engine initialized successfully" (engine initialization)
- "Application initialization completed successfully" (startup completion)
- Any errors during plugin discovery or DI container resolution

### 4. Test Key Features

**Static Files**:
- CSS files load correctly: `http://localhost/Content/css/...`
- JavaScript files load: `http://localhost/Scripts/...`
- Images display properly

**Authentication**:
- Login page appears at: `http://localhost/login`
- Forms authentication cookie is set (check browser developer tools)
- Login/logout functionality works end-to-end

**Error Handling**:
- 404 errors display custom error page
- 500 errors display appropriate error handling
- Error logging appears in Windows Event Log

**URL Routing**:
- Default route works: `http://localhost/`
- Admin area accessible: `http://localhost/admin/` (with admin credentials)
- Product pages load: `http://localhost/p/...`

## Diagnostics and Troubleshooting

### 1. Enable Failed Request Tracing (FREB)

FREB captures detailed diagnostic information on failed requests:

**Using IIS Manager**:
1. Select your website
2. Open "Failed Request Tracing Rules"
3. Click "Add..." in the Actions pane
4. Configure:
   - **Requested URL**: `*` (trace all requests, or specify pattern)
   - **Status codes**: `400-599` (all client/server errors), or specific codes
5. Click "Next" → "Finish"

**View Traced Requests**:
1. Select your website
2. Open "Failed Request Tracing" in Features View
3. Double-click a trace file to view detailed request/response data

### 2. Enable Detailed Logging

**In web.config**:
```xml
<!-- Uncomment to enable detailed logging -->
<aspNetCore processPath="dotnet" arguments=".\Nop.Web.dll" 
            stdoutLogEnabled="true" 
            stdoutLogFile=".\logs\stdout" />
```

This captures stdout/stderr output to a file at `.\logs\stdout_*.log`

### 3. Check Application Logs

**Windows Event Log**:
1. Open Event Viewer (eventvwr.msc)
2. Windows Logs → Application
3. Filter by Source: "IIS-ASPNETCORE" or "nopCommerce"

**File-based Logging**:
- Check `App_Data/Logs/` folder for NLog output
- Verify log files are being created and updated

**IIS Logs**:
- Location: `%SystemRoot%\System32\LogFiles\W3SVC\<site-id>\`
- Format: W3C extended log format (u_ex*.log)

### 4. Common Issues and Solutions

**Issue**: "ASP.NET Core Module not found"
- **Solution**: Reinstall .NET 8.0 Hosting Bundle and restart IIS

**Issue**: "500 - Internal Server Error"
- **Check**: Windows Event Log for detailed error messages
- **Check**: Failed Request Tracing for request details
- **Check**: App_Data/Logs for application errors
- **Common causes**: 
  - Connection string misconfiguration
  - Database not installed/accessible
  - Missing file permissions on App_Data
  - Plugin loading issues

**Issue**: "Application pool keeps recycling"
- **Check**: Verify application pool identity has file permissions
- **Check**: Review application logs for unhandled exceptions
- **Solution**: Increase failure detection timeout in advanced settings

**Issue**: "Database not found" or "Cannot connect"
- **Verify**: Connection string in appsettings.Production.json
- **Verify**: SQL Server is running and accessible
- **Verify**: Database credentials are correct
- **Verify**: Network/firewall allows IIS server to reach database server

**Issue**: "Plugins not loading"
- **Verify**: `Plugins/bin/` folder exists and is accessible
- **Verify**: Plugin DLL files are in `Plugins/bin/` folder
- **Check**: Application logs for plugin loading errors
- **Check**: File permissions on Plugins folder

**Issue**: "Static files (CSS, JS) not loading"
- **Verify**: MIME types are configured in web.config for `.css`, `.js`, `.json`
- **Verify**: Static files are in `wwwroot/` folder
- **Check**: IIS request logs to see if static file requests are returning 404

## Production Considerations

### 1. Application Pool Recycling

Configure appropriate recycling schedule to minimize user impact:
```
- Daily recycle at off-peak hours (e.g., 2:00 AM)
- Monitor application logs for memory leaks
- Adjust if application has high availability requirements
```

### 2. Session State

By default, ASP.NET Core uses in-memory sessions. For web farms or scale-out scenarios:
- Configure Redis session store in appsettings.Production.json
- Ensure all servers can access the Redis instance

### 3. Health Checks

Monitor application health endpoints:
- Access `/health` endpoint (if configured) to verify application status
- Monitor Windows Event Log for warnings and errors
- Monitor application performance: memory usage, request count, error rates

### 4. Security

**Implement the following security practices**:
- Use HTTPS for all production deployments
- Configure firewall rules to restrict database access
- Regularly update .NET runtime and NuGet packages
- Implement anti-DDoS measures at the network level
- Configure Windows Firewall on the server
- Use strong database credentials
- Enable SSL/TLS 1.2+ only

### 5. Backup and Recovery

- Backup database regularly
- Backup `App_Data` folder for user uploads and settings
- Maintain version control for plugins and theme customizations
- Document your IIS configuration for recovery scenarios

## Load Balancing and Web Farms

For high-availability deployments with multiple servers:

1. **Enable Web Farm Mode** in NopConfig:
   ```json
   "WebFarms": {
     "MultipleInstancesEnabled": true,
     "RunOnAzureWebApps": false
   }
   ```

2. **Configure Shared Storage** (optional):
   - Use network share for App_Data to share plugins and settings
   - Ensure all servers can write to shared directories

3. **Configure Distributed Caching**:
   - Use Redis for distributed caching across servers
   - Configure connection string in appsettings.json

4. **Database Replication** (optional):
   - Use SQL Server replication or Always-On for database redundancy

## Support and Additional Resources

- **nopCommerce Documentation**: https://docs.nopcommerce.com/
- **ASP.NET Core IIS Hosting**: https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/iis/
- **Windows IIS Documentation**: https://docs.microsoft.com/en-us/iis/
- **Troubleshooting ASP.NET Core**: https://learn.microsoft.com/en-us/aspnet/core/test/troubleshoot-aspnet-core/

## Checklist for Production Deployment

- [ ] .NET 8.0 Hosting Bundle installed and verified
- [ ] Required IIS features enabled
- [ ] Application published in Release configuration
- [ ] Application pool created with correct settings
- [ ] Website/application created and configured
- [ ] HTTPS/SSL configured (if required)
- [ ] File permissions set correctly
- [ ] appsettings.Production.json configured with correct connection string
- [ ] Database created and initialized
- [ ] Application starts without errors
- [ ] Static files load correctly
- [ ] Authentication and authorization work properly
- [ ] Error pages display correctly
- [ ] Logging and diagnostics configured and verified
- [ ] Failed Request Tracing enabled for troubleshooting
- [ ] Application pool recycling schedule configured
- [ ] Backup and recovery procedures documented
- [ ] Security measures implemented
- [ ] Monitoring and health checks in place
- [ ] Load balancing configured (if multi-server deployment)

---

**Document Version**: 1.0  
**Last Updated**: 2024  
**Applicable To**: nopCommerce ASP.NET Core 8.0 Migration  
