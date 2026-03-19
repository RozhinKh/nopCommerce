# IIS Deployment Quick Reference - nopCommerce ASP.NET Core 8.0

## Prerequisites Verification Checklist

```
□ Windows Server 2019+ or Windows 10/11 Pro/Enterprise installed
□ IIS 10.0+ installed and enabled
□ .NET 8.0 Hosting Bundle downloaded
□ SQL Server 2016+ or SQL Express installed
□ Administrator access to IIS server
```

## Step-by-Step Setup (5 Minutes)

### 1. Install .NET 8.0 Hosting Bundle
```batch
# Download from: https://dotnet.microsoft.com/en-us/download/dotnet/8.0
# Run installer as Administrator

# Verify Installation - Open PowerShell as Administrator
dotnet --version

# Restart IIS
iisreset
```

### 2. Publish Application
```batch
# From Visual Studio: Right-click Nop.Web → Publish
# Select Release configuration
# Or use command line:

cd src\Presentation\Nop.Web
dotnet publish -c Release -o "C:\publish\nopcommerce"
```

### 3. Create IIS Application Pool
```batch
# PowerShell (as Administrator)
New-WebAppPool -Name "nopCommerce" -Force
Set-ItemProperty "IIS:\AppPools\nopCommerce" -Name "processModel.identityType" -Value "ApplicationPoolIdentity"
Set-ItemProperty "IIS:\AppPools\nopCommerce" -Name "managedRuntimeVersion" -Value ""
```

### 4. Create IIS Website
```batch
# PowerShell (as Administrator)
New-Website -Name "nopCommerce" `
    -PhysicalPath "C:\inetpub\wwwroot\nopcommerce" `
    -ApplicationPool "nopCommerce" `
    -Port 80 `
    -Force
```

### 5. Set File Permissions
```batch
# PowerShell (as Administrator)
icacls "C:\inetpub\wwwroot\nopcommerce" /grant "IIS AppPool\nopCommerce:(OI)(CI)Modify" /T

# Verify
icacls "C:\inetpub\wwwroot\nopcommerce"
```

### 6. Configure Connection String
Edit `C:\inetpub\wwwroot\nopcommerce\appsettings.Production.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=nopCommerce;User ID=sa;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;"
}
```

### 7. Start Application
```batch
# PowerShell (as Administrator)
Start-WebAppPool -Name "nopCommerce"
Start-Website -Name "nopCommerce"
```

### 8. Verify Access
Open browser and visit: `http://localhost/`

## Environment Variables (if needed)

Set environment variables for IIS application pool:
```batch
# PowerShell (as Administrator)
$pool = Get-IISAppPool -Name "nopCommerce"
$pool.Environment["ASPNETCORE_ENVIRONMENT"] = "Production"
$pool.CommitChanges()
```

## Common Commands Reference

### Check Application Pool Status
```batch
# PowerShell
Get-WebAppPool -Name "nopCommerce" | Select-Object Name, State, autoStart

# Or: Open IIS Manager → Application Pools → Right-click → Refresh
```

### Restart Application Pool
```batch
# PowerShell (as Administrator)
Restart-WebAppPool -Name "nopCommerce"

# Or: IIS Manager → Application Pools → Right-click → Recycle
```

### View IIS Logs
```batch
# Last 20 entries
Get-Content "C:\inetpub\logs\LogFiles\W3SVC\1\u_ex*.log" -Tail 20

# Or: C:\inetpub\logs\LogFiles\W3SVC\<site-id>\u_ex*.log
```

### Check Event Log for Errors
```batch
# PowerShell
Get-EventLog -LogName Application -Source "IIS-ASPNETCORE" -Newest 20

# Or: Event Viewer → Windows Logs → Application
```

### Remove Website and Pool
```batch
# PowerShell (as Administrator)
Stop-Website -Name "nopCommerce"
Remove-Website -Name "nopCommerce" -Force
Stop-WebAppPool -Name "nopCommerce"
Remove-WebAppPool -Name "nopCommerce" -Force
```

## Port Configuration

### Change HTTP Port
```batch
# PowerShell (as Administrator)
# Remove existing binding
Remove-WebBinding -Name "nopCommerce" -Protocol http -Port 80 -Force

# Add new binding on port 8080
New-WebBinding -Name "nopCommerce" -Protocol http -Port 8080 -Force
```

### Add HTTPS/SSL
```batch
# PowerShell (as Administrator)
# Use self-signed cert (testing only)
$cert = New-SelfSignedCertificate -CertStoreLocation cert:\LocalMachine\My `
    -DnsName "localhost" -FriendlyName "nopCommerce Cert"

# Create HTTPS binding
New-WebBinding -Name "nopCommerce" -Protocol https -Port 443 `
    -CertificateThumbprint $cert.Thumbprint -Force
```

## Environment Setup Template

### Development (Kestrel - for testing)
```json
// appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=.\\SQLEXPRESS;Initial Catalog=nopCommerce;Integrated Security=true;MultipleActiveResultSets=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

### Production (IIS)
```json
// appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=PRODSERVER;Initial Catalog=nopCommerce;User ID=sa;Password=XXXXX;MultipleActiveResultSets=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "NopConfig": {
    "Installation": {
      "DisableSampleDataDuringInstallation": true
    }
  }
}
```

## Troubleshooting Quick Links

| Issue | Solution |
|-------|----------|
| **500 - Internal Server Error** | Check Windows Event Log and App_Data/Logs |
| **Cannot connect to database** | Verify connection string, SQL Server running |
| **CSS/JS files not loading** | Check MIME types in web.config |
| **Application pool keeps stopping** | Check App_Data folder permissions |
| **Plugins not loading** | Verify Plugins/bin folder exists and has files |
| **Plugin DLL access denied** | Check file permissions on Plugins folder |
| **ASP.NET Core Module not found** | Reinstall .NET 8.0 Hosting Bundle |
| **404 error page shows blank** | Verify ErrorPage.htm file exists |

## Performance Tuning

### Increase Request Size Limit (for uploads)
```xml
<!-- In web.config -->
<system.webServer>
  <security>
    <requestFiltering>
      <requestLimits maxAllowedContentLength="104857600" />
    </requestFiltering>
  </security>
</system.webServer>
```

### Enable Compression
Already configured in web.config:
```xml
<urlCompression doStaticCompression="true" doDynamicCompression="true" />
```

### Application Pool Warm-up
Enable "Always Running" start mode in Advanced Settings for critical deployments.

## Monitoring

### Enable Failed Request Tracing (FREB)
```batch
# PowerShell (as Administrator)
Get-WebConfiguration -PSPath "IIS:\Sites\nopCommerce" `
    -Filter "system.webServer/tracing/traceFailedRequests"

# In IIS Manager: Site → Failed Request Tracing Rules → Add
```

### Check Application Health
```batch
# Verify application pool is running
Get-WebAppPool -Name "nopCommerce" | Select-Object State

# Check recent requests
Get-Content "C:\inetpub\logs\LogFiles\W3SVC\1\u_ex*.log" -Tail 50
```

## Deployment Checklist

```
Pre-Deployment:
□ .NET 8.0 Hosting Bundle installed
□ SQL Server/Express installed and running
□ Database backup taken (if updating existing installation)
□ Application published in Release configuration

IIS Setup:
□ Application pool created
□ Website created and configured
□ File permissions set
□ Connection string configured

Verification:
□ Application pool started
□ Website running
□ Application accessible via HTTP/HTTPS
□ Database connected and initialized
□ Static files loading
□ Authentication working
□ Error logging functional

Post-Deployment:
□ Test all major features
□ Monitor application logs
□ Verify backup procedures in place
□ Document any custom configuration
```

## Related Documents

- **WINDOWS_IIS_DEPLOYMENT_GUIDE.md** - Comprehensive deployment guide with detailed instructions
- **Deploying.Readme.txt** - Basic publishing instructions
- **appsettings.Production.json** - Production environment configuration

## Support Resources

- **IIS Documentation**: https://docs.microsoft.com/en-us/iis/
- **ASP.NET Core on IIS**: https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/iis/
- **nopCommerce Docs**: https://docs.nopcommerce.com/
- **Windows Event Viewer**: eventvwr.msc
- **IIS Manager**: inetmgr.exe

---

**Quick Reference Version**: 1.0  
**Last Updated**: 2024  
