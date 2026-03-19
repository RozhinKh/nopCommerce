# NuGet Package Compatibility Reference

**Purpose**: Quick reference for package versions and compatibility status  
**Updated**: After Task #9 - NuGet Validation  
**Target**: .NET 8.0 and .NET 8.0-windows

---

## All Current Packages

### Tier 1: Production-Ready ✅

These packages are modern, well-maintained, and fully compatible with .NET 8:

| Package | Version | Type | Usage | Status |
|---------|---------|------|-------|--------|
| AutoMapper | 13.0.1 | NuGet | Nop.Core, Nop.Web.MVC.Tests | ✅ Modern |
| Newtonsoft.Json | 13.0.3 | NuGet | Most projects | ✅ Current |
| Microsoft.EntityFrameworkCore | 8.0.0 | NuGet | Nop.Data | ✅ Native .NET 8 |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.0 | NuGet | Nop.Data | ✅ Native .NET 8 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.0 | NuGet | Nop.Data | ✅ Native .NET 8 |
| FluentValidation | 11.8.1 | NuGet | Nop.Web.Framework, Nop.Web, Plugins | ✅ Modern |
| StackExchange.Redis | 2.8.0 | NuGet | Nop.Core, Nop.Web | ✅ Current |
| RedLock.net | 2.1.0 | NuGet | Nop.Core | ✅ Modern |
| MiniProfiler.AspNetCore | 4.3.0 | NuGet | Nop.Web | ✅ Modern |
| MaxMind.GeoIP2 | 5.0.0 | NuGet | Nop.Services, Nop.Web | ✅ Current |
| MaxMind.Db | 5.0.0 | NuGet | Nop.Services, Nop.Web | ✅ Current |
| Azure.Storage.Blobs | 12.18.0 | NuGet | Nop.Services | ✅ Modern |
| Microsoft.Azure.KeyVault.Core | 3.0.5 | NuGet | Nop.Services | ✅ Current |
| xunit | 2.6.0 | NuGet | All test projects | ✅ Modern |
| xunit.runner.visualstudio | 2.5.0 | NuGet | All test projects | ✅ Modern |
| Moq | 4.20.0 | NuGet | All test projects | ✅ Modern |
| NUnit | 3.6.1 | NuGet | All test projects | ⚠️ Older (3.x) |

---

### Tier 2: Works But Requires Verification ⚠️

These packages have licensing or deprecation concerns:

| Package | Version | Type | Issue | Action | Usage |
|---------|---------|------|-------|--------|-------|
| EPPlus | 7.0.0 | NuGet | Commercial license required | Verify license or replace with ClosedXML | Nop.Services |
| ImageResizer | 5.0.0 | NuGet | Commercial license required | Verify license or replace with ImageSharp | Nop.Services |
| ImageResizer.Plugins.PrettyGifs | 5.0.0 | NuGet | Commercial license required | Same as ImageResizer | Nop.Services |
| iTextSharp | 5.5.13 | NuGet | EOL since 2015 | MUST REPLACE with QuestPDF/SelectPdf | Nop.Services |

---

### Tier 3: ⚠️ INCOMPATIBLE - BLOCKING ❌

These packages are in **Nop.Admin.csproj** ONLY and will cause restore failure:

| Package | Version | Framework | Status | Action Required |
|---------|---------|-----------|--------|-----------------|
| Antlr | 3.5.0.2 | .NET Framework | ❌ Incompatible | REMOVE - not needed in ASP.NET Core |
| Autofac | 4.4.0 | .NET Framework | ❌ Very old | UPDATE to 7.0.0+ |
| AutoMapper | 5.2.0 | .NET Framework | ❌ EOL | UPDATE to 13.0.1 |
| FluentValidation | 6.4.0 | .NET Framework | ❌ EOL | UPDATE to 11.8.1 |
| Microsoft.AspNet.Mvc | 5.2.3 | .NET Framework | ❌ Incompatible | REMOVE - use ASP.NET Core |
| Microsoft.AspNet.Razor | 3.2.3 | .NET Framework | ❌ Incompatible | REMOVE - use ASP.NET Core |
| Microsoft.AspNet.Web.Optimization | 1.1.3 | .NET Framework | ❌ Incompatible | REMOVE - not needed |
| Microsoft.AspNet.WebPages | 3.2.3 | .NET Framework | ❌ Incompatible | REMOVE - use ASP.NET Core |
| Microsoft.Bcl | 1.1.10 | Backport | ❌ Incompatible | REMOVE - part of .NET 8 |
| Microsoft.Bcl.Async | 1.0.168 | Backport | ❌ Incompatible | REMOVE - part of .NET 8 |
| Microsoft.Net.Http | 2.2.29 | Backport | ❌ Incompatible | REMOVE - use System.Net.Http |
| Microsoft.Web.Infrastructure | 1.0.0.0 | .NET Framework | ❌ Incompatible | REMOVE - not needed |
| Newtonsoft.Json | 9.0.1 | (any) | ⚠️ OLD | UPDATE to 13.0.3 |
| WebGrease | 1.6.0 | .NET Framework | ❌ Incompatible | REMOVE - not needed |

**Impact**: Any one of these packages causes:
```
error NU1202: Package X does not support framework net8.0
```

---

## Migration Paths

### For .NET Framework Packages

**Pattern**: .NET Framework packages cannot be used in .NET 8

| Old Package | New Equivalent | Notes |
|-------------|---|-------|
| Microsoft.AspNet.Mvc 5.2.3 | Built-in ASP.NET Core | No NuGet package needed |
| Microsoft.AspNet.Razor 3.2.3 | Built-in ASP.NET Core | No NuGet package needed |
| Antlr 3.5.0.2 | Remove (not needed) | No equivalent in ASP.NET Core |
| WebGrease 1.6.0 | Remove (not needed) | CSS/JS minification built-in |
| Autofac 4.4.0 | Autofac 7.0.0+ | Modern, ASP.NET Core integrated |

### For Deprecated Packages

| Old Package | Version | Recommendation |
|-------------|---------|---|
| iTextSharp | 5.5.13 | **QuestPDF** (free, modern) or **SelectPdf** (commercial) |
| EPPlus | 7.0.0 | **ClosedXML** (free alternative) if license unavailable |
| ImageResizer | 5.0.0 | **ImageSharp** (free, open-source, modern) |

---

## Dependency Tree

### Safe Dependencies (No Conflicts)

```
✅ Nop.Core
   ├── AutoMapper 13.0.1 (no dependencies)
   ├── Newtonsoft.Json 13.0.3 (no dependencies)
   ├── StackExchange.Redis 2.8.0
   │   ├── System.IO.Pipelines (available)
   │   └── System.Net.Sockets (available)
   └── RedLock.net 2.1.0 (no external dependencies)

✅ Nop.Data
   └── Microsoft.EntityFrameworkCore 8.0.0
       ├── System.Collections.Immutable (available)
       ├── System.ComponentModel.Annotations (available)
       └── System.Linq.Async (available)

✅ Nop.Services
   ├── Azure.Storage.Blobs 12.18.0
   │   ├── Azure.Core (available)
   │   └── Azure.Storage.Common (available)
   ├── MaxMind.GeoIP2 5.0.0
   │   └── MaxMind.Db 5.0.0 (same package)
   ├── iTextSharp 5.5.13 (EOL - no dependencies)
   ├── EPPlus 7.0.0 (no external dependencies)
   └── ImageResizer 5.0.0 (no external dependencies)

✅ Nop.Web
   ├── FluentValidation 11.8.1 (no dependencies)
   ├── MiniProfiler.AspNetCore 4.3.0
   │   └── MiniProfiler 4.3.0 (available)
   ├── MaxMind.GeoIP2 5.0.0
   └── StackExchange.Redis 2.8.0

✅ Test Projects
   ├── xunit 2.6.0 (built-in .NET 8)
   ├── xunit.runner.visualstudio 2.5.0 (compatible)
   ├── Moq 4.20.0 (no external dependencies)
   └── NUnit 3.6.1 (no external dependencies)
```

### Problematic Dependencies (Nop.Admin)

```
❌ Nop.Admin (RESTORE WILL FAIL)
   ├── Antlr 3.5.0.2 ✗ .NET FW
   ├── Autofac 4.4.0 ✗ Old/Framework
   ├── AutoMapper 5.2.0 ✗ Old/Framework
   ├── FluentValidation 6.4.0 ✗ Old/Framework
   ├── Microsoft.AspNet.Mvc 5.2.3 ✗ .NET FW
   ├── Microsoft.AspNet.Razor 3.2.3 ✗ .NET FW
   ├── Microsoft.AspNet.Web.Optimization 1.1.3 ✗ .NET FW
   ├── Microsoft.AspNet.WebPages 3.2.3 ✗ .NET FW
   ├── Microsoft.Bcl 1.1.10 ✗ Backport
   ├── Microsoft.Bcl.Async 1.0.168 ✗ Backport
   ├── Microsoft.Net.Http 2.2.29 ✗ Backport
   ├── Microsoft.Web.Infrastructure 1.0.0.0 ✗ .NET FW
   ├── Newtonsoft.Json 9.0.1 ✗ Old
   └── WebGrease 1.6.0 ✗ .NET FW
```

---

## Package Version Guidelines

### What Version Should I Use?

**Rule**: Always use the HIGHEST version available on nuget.org that:
1. Targets .NET 8.0 (not .NET Framework)
2. Is actively maintained (not EOL)
3. Has no known critical vulnerabilities

| Scenario | Action |
|----------|--------|
| "I'm adding a new NuGet package" | Check nuget.org for latest version, verify .NET 8 support |
| "A package in my project is different version than others" | Update to the latest version in NUGET_RESTORE_VALIDATION_REPORT.md |
| "I see .NET Framework packages" | Use migration path from section above, do NOT use in .NET 8 projects |
| "A package shows orange/yellow warning in Visual Studio" | Check deprecation status, plan replacement |

---

## NuGet Restore Commands

### Full Solution Restore
```bash
cd ./src
dotnet restore NopCommerce.sln
```

### Restore Single Project
```bash
dotnet restore ./src/Libraries/Nop.Core/Nop.Core.csproj
```

### List All Packages
```bash
dotnet list package --include-transitive
```

### Check for Vulnerabilities
```bash
dotnet list package --vulnerable
```

### Check for Outdated Packages
```bash
dotnet outdated
```

---

## Pre-Flight Checklist for Development

Before working on code that uses NuGet packages:

- [ ] Package referenced in .csproj is in Tier 1 or verified Tier 2
- [ ] Latest version matches NUGET_RESTORE_VALIDATION_REPORT.md
- [ ] No .NET Framework packages (.NET Framework only)
- [ ] Transitive dependencies are compatible
- [ ] License requirements understood (if applicable)
- [ ] No security vulnerabilities in package version

---

## FAQ

### Q: Why is Nop.Admin restore failing?
**A**: Nop.Admin contains .NET Framework packages (Microsoft.AspNet.*) that don't support .NET 8. These must be removed and replaced with ASP.NET Core equivalents.

### Q: Can I use NUnit 3.6.1 instead of upgrading to 4.x?
**A**: Yes, NUnit 3.6.1 works with .NET 8 despite being from 2016. However, upgrading to 4.x is recommended for best practices.

### Q: What should I do about iTextSharp?
**A**: iTextSharp 5.5.13 is EOL. Before production, replace it with QuestPDF (free) or SelectPdf (commercial). The application currently has a blocker on this.

### Q: Do I need a license for EPPlus?
**A**: EPPlus 7.0.0 requires a commercial license. Verify your license is current or replace with ClosedXML (free).

### Q: Can I use an older version of AutoMapper?
**A**: Nop.Admin currently references AutoMapper 5.2.0 while other projects use 13.0.1. NuGet resolves to 13.0.1, but Nop.Admin code must be compatible with the newer API.

---

## Resources

- **NuGet.org**: https://www.nuget.org/
- **Entity Framework Core 8**: https://learn.microsoft.com/en-us/ef/core/
- **ASP.NET Core Documentation**: https://learn.microsoft.com/en-us/aspnet/core/

---

**Last Updated**: Task #9 - NuGet Validation  
**Next Review**: After Nop.Admin fixes are applied
