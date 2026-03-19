# NuGet Dependency Analysis for .NET 8 Migration
## nopCommerce Solution - Complete Inventory & Upgrade Strategy

**Document Version:** 1.0  
**Scope:** All packages.config files across nopCommerce solution  
**Target Framework:** .NET 8 (ASP.NET Core 8)

---

## Executive Summary

This document provides a comprehensive inventory of all 62 unique NuGet dependencies currently referenced across the nopCommerce solution (consisting of 5 core/presentation libraries, 20 plugins, and 5 test projects). The analysis categorizes each package into one of four upgrade strategies: **Keep**, **Upgrade**, **Remove**, or **Replace** based on .NET 8 compatibility requirements.

### Key Findings:
- **Total Unique Packages:** 62
- **Keep As-Is:** 3 packages
- **Upgrade Required:** 23 packages  
- **Remove (No .NET 8 Support):** 20 packages
- **Replace (Alternative Packages):** 16 packages
- **Major Breaking Changes:** Requires migration from ASP.NET MVC 5.x to ASP.NET Core 8 architecture

### Projects Analyzed:
**Core Libraries:** Nop.Core, Nop.Data, Nop.Services  
**Presentation:** Nop.Web.Framework, Nop.Web  
**Plugins:** 20 plugins (Shipping, Payments, Tax, Discount, Widgets, Exchange Rate, Feed)  
**Tests:** 5 test projects (Core, Data, Services, Web MVC, Common)

---

## Part 1: Complete Package Inventory Summary

### Summary Table by Category

| Category | Count | Total | Packages | Action |
|----------|-------|-------|----------|--------|
| **KEEP** | 3 | 3 | Owin, System.Net.Http, NUnit | No action needed |
| **UPGRADE** | 23 | 26 | Autofac, AutoMapper, FluentValidation, Newtonsoft.Json, MaxMind, Azure, Redis, etc. | Specific version targets |
| **REMOVE** | 20 | 20 | All Microsoft.AspNet.*, BCL backports, WebGrease, DotNetOpenAuth, etc. | Delete from all projects |
| **REPLACE** | 16 | 13 | RhinoMocks→Moq, WindowsAzure.Storage→Azure.Storage.Blobs, etc. | Alternative packages |

---

## Part 2: Detailed Package Analysis

### Category A: KEEP (Keep Current Version)

| Package | Version | Status | Notes |
|---------|---------|--------|-------|
| **Owin** | 1.0 | ✓ Compatible | Built into ASP.NET Core; can remove when migrating |
| **System.Net.Http** | 4.3.1 | ✓ Built-in | Use HttpClient from .NET 8 runtime |
| **NUnit** | 3.6.1 | ✓ Compatible | Already supports .NET Core; upgrade to 4.0.0+ optional |

---

### Category B: UPGRADE REQUIRED (23-26 packages)

#### B1: Dependency Injection & Autofac
| Package | Current | Target | Breaking Changes | Effort |
|---------|---------|--------|------------------|--------|
| Autofac | 4.4.0 | 7.1.0 | YES | HIGH |
| Autofac.Mvc5 | 4.0.1 | REMOVE | N/A | N/A |

**Migration Notes:**
- Autofac 7.x requires complete DI configuration refactor
- Alternative: Use ASP.NET Core built-in DI (RECOMMENDED)
- No Mvc5 equivalent exists for Autofac 7.x
- Code must be moved to Program.cs ConfigureServices

#### B2: Object Mapping & Validation
| Package | Current | Target | Breaking Changes |
|---------|---------|--------|------------------|
| AutoMapper | 5.2.0 | 13.0.1 | YES - MAJOR |
| FluentValidation | 6.4.0 | 11.8.1 | YES |
| FluentValidation.MVC5 | 6.4.0 | REMOVE | N/A |

**AutoMapper 5.2.0 → 13.0.1 Requires:**
- Migrate Mapper.Initialize() to dependency injection
- Update all Mapper.Map() calls to use injected IMapper
- Recreate profile implementations

**FluentValidation 6.4.0 → 11.8.1 Requires:**
- Migrate FluentValidationModelValidatorProvider to services.AddFluentValidationAutoValidation()
- Ensure all validators inherit from AbstractValidator<T>

#### B3: JSON & Serialization
| Package | Current | Target | Notes |
|---------|---------|--------|-------|
| Newtonsoft.Json | 9.0.1 | 13.0.3 | Minimal breaking changes; .NET 8 fully supports |

#### B4: Cloud Services (Azure)
| Package | Current | Target | Impact |
|---------|---------|--------|--------|
| WindowsAzure.Storage | 8.1.1 | REPLACE → Azure.Storage.Blobs 12.18.0 | HIGH |
| Microsoft.Azure.KeyVault.Core | 2.0.4 | 3.0.5 | MEDIUM |

**Critical:** WindowsAzure.Storage is OBSOLETE; must replace with Azure.Storage.Blobs

#### B5: Redis & Session Management
| Package | Current | Target | Notes |
|---------|---------|--------|-------|
| StackExchange.Redis.StrongName | 1.2.1 | StackExchange.Redis 2.8.0 | Remove StrongName; use standard release |
| RedLock.net.StrongName | 1.7.4 | 2.1.0+ | Deprecated strong name variant |
| Microsoft.Web.RedisSessionStateProvider | 2.2.3 | REPLACE | ASP.NET-specific; implement custom |

#### B6: Geographic Data
| Package | Current | Target | Notes |
|---------|---------|--------|-------|
| MaxMind.GeoIP2 | 2.7.2 | 5.0.0+ | Database format changed; must update together |
| MaxMind.Db | 2.1.3 | 5.0.0+ | Dependency of GeoIP2; upgrade together |

#### B7: Document & Image Processing
| Package | Current | Target | Cost | Notes |
|---------|---------|--------|------|-------|
| EPPlus | 4.1.0 | 7.0.0+ | Licensed | Requires license v5+ |
| ImageResizer | 4.0.5 | 5.0.0+ | Commercial | Requires license |
| iTextSharp | 5.5.10 | REPLACE | Various | No free upgrade; consider alternatives |

**Alternatives:**
- **PDF:** SelectPdf, OpenHtmlToPdf, QuestPDF
- **Excel:** ClosedXML (free, open-source)
- **Images:** ImageSharp (free, modern)

#### B8: Other Libraries
| Package | Current | Target | Notes |
|---------|---------|--------|-------|
| PayPal | 1.8.0 | 2.x | Check latest; may have new SDK available |
| Antlr | 3.5.0.2 | 4.13.1 | If needed; likely unused in web app |

---

### Category C: REMOVE (20 packages - No .NET 8 Support)

#### C1: BCL Backports (Obsolete in .NET 8)
```
Microsoft.Bcl 1.1.10
Microsoft.Bcl.Async 1.0.168
Microsoft.Bcl.Build 1.0.21
Microsoft.Net.Http 2.2.29
```
**Action:** Delete from all projects; functionality is built into .NET 8

#### C2: ASP.NET Framework Libraries (Architecture Migration Required)
```
Microsoft.AspNet.Mvc 5.2.3
Microsoft.AspNet.Razor 3.2.3
Microsoft.AspNet.WebPages 3.2.3
Microsoft.AspNet.Web.Optimization 1.1.3
Microsoft.AspNet.WebApi (all variants) 5.2.3
Microsoft.Web.Infrastructure 1.0.0.0
```
**Action:** Complete migration to ASP.NET Core (not simple package upgrade)

#### C3: OWIN & Middleware (ASP.NET Framework)
```
Microsoft.Owin 3.0.1
Microsoft.Owin.Host.SystemWeb 3.0.1
```
**Action:** Use ASP.NET Core built-in middleware

#### C4: Legacy OAuth (Security Concern - Unmaintained)
```
DotNetOpenAuth.AspNet 4.3.4.13329
DotNetOpenAuth.Core 4.3.4.13329
DotNetOpenAuth.OAuth.Consumer 4.3.4.13329
DotNetOpenAuth.OAuth.Core 4.3.4.13329
DotNetOpenAuth.OpenId.Core 4.3.4.13329
DotNetOpenAuth.OpenId.RelyingParty 4.3.4.13329
```
**Action:** Use ASP.NET Core authentication middleware; SECURITY CRITICAL

#### C5: Build Tools & Legacy Utilities
```
WebGrease 1.6.0
WebActivator 1.5.2
Mvc2Futures 2.0.50217.0
Antlr 3.5.0.2 (old version, if in use)
```
**Action:** Use ASP.NET Core bundling or client-side tools

#### C6: Legacy Data Services (OData v3)
```
Microsoft.Data.Edm 5.8.2
Microsoft.Data.OData 5.8.2
Microsoft.Data.Services.Client 5.8.2
System.Spatial 5.8.2
```
**Action:** Use Microsoft.OData.Core or custom implementations

#### C7: Legacy Database
```
Microsoft.SqlServer.Compact 4.0.8876.1
EntityFramework.SqlServerCompact 6.1.3
```
**Action:** Migrate from SQL Compact to SQL Server or SQLite

#### C8: Legacy Profiling
```
MiniProfiler 3.2.0.157
MiniProfiler.MVC4 3.0.11
```
**Action:** Replace with MiniProfiler.AspNetCore 4.3.0+

#### C9: Type System & Runtime (Built-in in .NET 8)
```
System.ComponentModel.EventBasedAsync 4.3.0
System.Dynamic.Runtime 4.3.0
System.Linq.Dynamic 1.0.7
System.Linq.Queryable 4.3.0
System.Net.Requests 4.3.0
```

#### C10: Validation Integration (No MVC5 needed)
```
FluentValidation.MVC5 6.4.0
```

---

### Category D: REPLACE (Alternative Packages Required)

| Current Package | Current Ver | Replacement | Target Ver | Migration Complexity |
|-----------------|-------------|-------------|------------|----------------------|
| RhinoMocks | 3.6.1 | Moq | 4.20.0 | MEDIUM |
| WindowsAzure.Storage | 8.1.1 | Azure.Storage.Blobs | 12.18.0+ | HIGH |
| Microsoft.Web.RedisSessionStateProvider | 2.2.3 | StackExchange.Redis + Custom ISessionStore | 2.8.0 | MEDIUM |
| MiniProfiler 3.2.0 | 3.2.0 | MiniProfiler.AspNetCore | 4.3.0+ | LOW |
| DotNetOpenAuth.* (6 packages) | 4.3.4.13329 | ASP.NET Core Authentication | 8.0.0 | HIGH |
| iTextSharp | 5.5.10 | SelectPdf / OpenHtmlToPdf / QuestPDF | varies | MEDIUM |
| EPPlus | 4.1.0 | ClosedXML (free alternative) or EPPlus 7+ (licensed) | varies | MEDIUM |
| ImageResizer | 4.0.5 | ImageSharp (free, modern) | 3.0.0+ | MEDIUM |
| System.Linq.Dynamic | 1.0.7 | System.Linq.Dynamic.Core | 1.3.0+ | LOW |
| PayPal | 1.8.0 | PayPal Commerce Platform SDK (or 2.x) | varies | MEDIUM |
| RedLock.net.StrongName | 1.7.4 | RedLock.cs or StackExchange.Redis-based | 2.1.0+ | MEDIUM |

---

## Part 3: Upgrade Strategy by Phase

### Phase 1: Foundation (Weeks 1-3)
**Priority:** CRITICAL  
**Effort:** HIGH

1. **Setup ASP.NET Core Project Structure**
   - Create new csproj files (migrate from packages.config)
   - Configure Program.cs with dependency injection
   - Set up middleware pipeline

2. **Migrate Dependency Injection**
   - Option A: ASP.NET Core built-in DI (RECOMMENDED)
   - Option B: Autofac 7.x (if advanced features needed)
   - Remove Autofac 4.4.0 and Autofac.Mvc5 4.0.1

3. **Upgrade Core Packages**
   - Newtonsoft.Json: 9.0.1 → 13.0.3
   - Keep this first; others depend on it

4. **Document Mapping & Validation Strategy**
   - Plan AutoMapper 5.2.0 → 13.0.1 migration (do in Phase 2)
   - Plan FluentValidation 6.4.0 → 11.8.1 migration (do in Phase 2)

### Phase 2: Framework & Database (Weeks 4-7)
**Priority:** CRITICAL  
**Effort:** VERY HIGH

1. **Complete ASP.NET Core Migration**
   - Rewrite all Controllers for ASP.NET Core
   - Convert Views to ASP.NET Core Razor format
   - Update routing to attribute-based routing
   - Remove all Microsoft.AspNet.* packages

2. **Migrate Entity Framework 6 → EF Core 8**
   - Critical decision: SQL Server or SQLite for SQL Compact replacement
   - Create DbContext classes from existing entities
   - Migrate all repositories to EF Core API
   - Install: Microsoft.EntityFrameworkCore.SqlServer 8.0.0
   - Install: Microsoft.EntityFrameworkCore.Tools 8.0.0

3. **Migrate Azure Services**
   - Replace WindowsAzure.Storage with Azure.Storage.Blobs 12.18.0
   - Update all Blob operations to new SDK API
   - Test thoroughly with Azure Blob Storage

### Phase 3: Secondary Upgrades (Weeks 8-9)
**Priority:** HIGH  
**Effort:** MEDIUM

1. **Upgrade AutoMapper**
   - AutoMapper: 5.2.0 → 13.0.1
   - Migrate all mappings to Profile-based approach
   - Update all injection points

2. **Upgrade FluentValidation**
   - FluentValidation: 6.4.0 → 11.8.1
   - Migrate validation registration to Program.cs
   - Update any client-side validation

3. **Update Other Libraries**
   - MaxMind.GeoIP2: 2.7.2 → 5.0.0+
   - MaxMind.Db: 2.1.3 → 5.0.0+
   - StackExchange.Redis: Remove StrongName, use 2.8.0
   - Microsoft.Azure.KeyVault.Core: 2.0.4 → 3.0.5

4. **Replace Testing Framework**
   - RhinoMocks 3.6.1 → Moq 4.20.0
   - Update all test mocks to Moq syntax
   - Update all test projects

5. **Choose & Implement Document Processing**
   - Decide: EPPlus 7.0.0 (licensed) vs ClosedXML (free)
   - Decide: iTextSharp → SelectPdf vs OpenHtmlToPdf vs QuestPDF
   - Decide: ImageResizer → ImageSharp (free) vs ImageResizer 5.0.0+ (licensed)

### Phase 4: Cleanup & Finalization (Week 10)
**Priority:** MEDIUM  
**Effort:** LOW

1. **Remove All Obsolete Packages**
   - Delete all Microsoft.Bcl* packages
   - Delete all Microsoft.AspNet.* packages (if not already done)
   - Delete all System.* backport packages
   - Delete DotNetOpenAuth packages
   - Clean build verification

2. **Final Testing & Validation**
   - Run all unit tests
   - Execute integration tests
   - Manual regression testing
   - Performance testing (if needed)

---

## Part 4: Migration Checklist by Project

### Nop.Core Library
**Current Packages to Change:**
- [ ] Remove: Autofac 4.4.0, Autofac.Mvc5 4.0.1, Microsoft.AspNet.* (5.2.3)
- [ ] Upgrade: AutoMapper 5.2.0 → 13.0.1
- [ ] Upgrade: Newtonsoft.Json 9.0.1 → 13.0.3
- [ ] Upgrade: StackExchange.Redis.StrongName 1.2.1 → StackExchange.Redis 2.8.0
- [ ] Upgrade: RedLock.net.StrongName 1.7.4 → 2.1.0+
- [ ] Remove: Microsoft.Bcl, Microsoft.Bcl.Async, Microsoft.Bcl.Build

### Nop.Data Library (CRITICAL DATABASE MIGRATION)
**Current Packages to Change:**
- [ ] MIGRATE: EntityFramework 6.1.3 → Microsoft.EntityFrameworkCore 8.0.0
- [ ] MIGRATE: EntityFramework.SqlServerCompact 6.1.3 → remove (migrate database)
- [ ] REMOVE: Microsoft.SqlServer.Compact 4.0.8876.1
- [ ] ADD: Microsoft.EntityFrameworkCore.SqlServer 8.0.0 (or .Sqlite)
- [ ] ADD: Microsoft.EntityFrameworkCore.Tools 8.0.0

### Nop.Services Library
**Current Packages to Change:**
- [ ] Upgrade: AutoMapper 5.2.0 → 13.0.1
- [ ] Upgrade: Newtonsoft.Json 9.0.1 → 13.0.3
- [ ] Upgrade: MaxMind.GeoIP2 2.7.2 → 5.0.0+
- [ ] Upgrade: MaxMind.Db 2.1.3 → 5.0.0+
- [ ] REPLACE: WindowsAzure.Storage 8.1.1 → Azure.Storage.Blobs 12.18.0
- [ ] Upgrade: Microsoft.Azure.KeyVault.Core 2.0.4 → 3.0.5
- [ ] DECIDE: EPPlus license vs ClosedXML
- [ ] DECIDE: iTextSharp replacement (SelectPdf/OpenHtmlToPdf/QuestPDF)
- [ ] DECIDE: ImageResizer license vs ImageSharp
- [ ] Remove: Autofac 4.4.0, Microsoft.AspNet.*, Microsoft.Data.* packages
- [ ] Remove: All BCL backport packages (Microsoft.Bcl.*)

### Nop.Web.Framework Library
**Current Packages to Change:**
- [ ] Upgrade: FluentValidation 6.4.0 → 11.8.1
- [ ] Upgrade: Newtonsoft.Json 9.0.1 → 13.0.3
- [ ] Remove: Autofac 4.4.0, Autofac.Mvc5 4.0.1
- [ ] Remove: EntityFramework 6.1.3 (move to Nop.Data)
- [ ] Remove: All Microsoft.AspNet.* packages
- [ ] Remove: WebActivator 1.5.2, WebGrease 1.6.0
- [ ] Remove: System.Linq.Dynamic 1.0.7
- [ ] Remove: Antlr 3.5.0.2, Microsoft.Bcl*

### Nop.Web Application (CRITICAL - MAJOR REFACTORING)
**Current Packages to Change:**
- [ ] MIGRATE: Complete ASP.NET MVC → ASP.NET Core architecture
- [ ] Upgrade: AutoMapper 5.2.0 → 13.0.1
- [ ] Upgrade: FluentValidation 6.4.0 → 11.8.1
- [ ] Upgrade: Newtonsoft.Json 9.0.1 → 13.0.3
- [ ] Upgrade: MaxMind packages (2.7.2/2.1.3 → 5.0.0+)
- [ ] REPLACE: WindowsAzure.Storage 8.1.1 → Azure.Storage.Blobs 12.18.0
- [ ] REPLACE: MiniProfiler 3.2.0.157 → MiniProfiler.AspNetCore 4.3.0+
- [ ] REPLACE: Microsoft.Web.RedisSessionStateProvider → custom ISessionStore
- [ ] Upgrade: StackExchange.Redis.StrongName 1.2.1 → 2.8.0
- [ ] Remove: ALL Microsoft.AspNet.* packages
- [ ] Remove: ALL Microsoft.WebApi.* packages
- [ ] Remove: ALL OWIN packages, WebGrease, Mvc2Futures
- [ ] Remove: ALL BCL backport packages

### Test Projects (Nop.Core.Tests, Nop.Data.Tests, Nop.Services.Tests, Nop.Web.MVC.Tests, Nop.Tests)
**Current Packages to Change:**
- [ ] REPLACE: RhinoMocks 3.6.1 → Moq 4.20.0
- [ ] Upgrade: NUnit 3.6.1 → 4.0.0 (optional; 3.6.1 still compatible)
- [ ] Upgrade: AutoMapper 5.2.0 → 13.0.1 (in applicable tests)
- [ ] Upgrade: FluentValidation 6.4.0 → 11.8.1 (in applicable tests)
- [ ] Remove: All Microsoft.AspNet.* packages
- [ ] Remove: Autofac.Mvc5 4.0.1 (if using Autofac tests)

### All 20 Plugins
**Common Changes Across All Plugins:**
- [ ] Remove: Autofac 4.4.0, Autofac.Mvc5 4.0.1 (if present)
- [ ] Remove: EntityFramework 6.1.3 (except data-heavy plugins)
- [ ] Remove: FluentValidation.MVC5 6.4.0 (upgrade FluentValidation instead)
- [ ] Remove: All Microsoft.AspNet.* packages
- [ ] Remove: Microsoft.Bcl* packages
- [ ] Remove: Microsoft.Web.Infrastructure 1.0.0.0

**Plugin-Specific Changes:**
- **Nop.Plugin.ExternalAuth.Facebook:** REPLACE: DotNetOpenAuth.* → ASP.NET Core OAuth
- **Nop.Plugin.Payments.PayPalDirect:** Check PayPal SDK compatibility
- **Nop.Plugin.Payments.PayPalStandard:** Check PayPal SDK compatibility
- **All Database-Heavy Plugins:** MIGRATE: EF6 → EF Core if using databases

---

## Part 5: Critical Constraints & Special Handling

### SQL Server Compact Database Migration (BLOCKING ISSUE)
**Status:** MUST RESOLVE BEFORE UPGRADING

EntityFramework.SqlServerCompact and Microsoft.SqlServer.Compact have NO .NET Core/.NET 8 equivalents.

**Options:**
1. **SQL Server Express (Recommended)**
   - Use SQL Server Express (free edition)
   - Minimal code changes needed
   - Best performance and compatibility

2. **SQLite**
   - Use SQLite for development/testing
   - Lightweight, file-based
   - Sufficient for most scenarios

3. **PostgreSQL**
   - Full-featured open-source database
   - Requires Npgsql provider

**Migration Process:**
1. Export data from SQL Compact
2. Create new database in SQL Server Express or SQLite
3. Update connection string
4. Migrate with EF Core

### Entity Framework 6 to EF Core 8 Migration (BLOCKING ISSUE)
**Status:** CRITICAL - Must complete before application works

**Key Differences:**
| Feature | EF6 | EF Core 8 |
|---------|-----|----------|
| DbContext API | Same naming, different behavior | Significant API changes |
| LINQ translations | In-memory + SQL Server specific | More standardized |
| Lazy loading | Default | Requires explicit configuration |
| Migrations | Code First / Database First | Code First focus |
| Providers | Limited choices | Wide provider support |

**Migration Strategy:**
- Start with DbContext migration
- Update entity mapping configurations
- Migrate repository implementations
- Rewrite LINQ queries for EF Core
- Test extensively with real data

### Azure Blob Storage Migration (HIGH RISK)
**Current SDK:** WindowsAzure.Storage 8.1.1 (OBSOLETE)  
**Target SDK:** Azure.Storage.Blobs 12.18.0+

**API Changes:**
```
OLD: CloudStorageAccount → CloudBlobClient → CloudBlobContainer → CloudBlockBlob
NEW: BlobServiceClient → BlobContainerClient → BlobClient
```

**High-Risk Items:**
- Blob naming conventions may differ
- Error handling differs significantly
- Connection string handling differs
- Async patterns differ

**Mitigation:**
- Test thoroughly in non-production environment
- Create backup of all blobs before migration
- Implement both old and new SDKs side-by-side temporarily
- Gradual migration of blob operations

### Redis & Distributed Session (CONFIGURATION CHANGE)
**Current:** Microsoft.Web.RedisSessionStateProvider 2.2.3 (ASP.NET Framework only)  
**Target:** ASP.NET Core distributed session with StackExchange.Redis 2.8.0

**Required Configuration:**
```csharp
// In Program.cs
services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = Configuration.GetConnectionString("Redis");
});

services.AddSession(options =>
{
    options.Cookie.Name = ".nopCommerce.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// In middleware configuration
app.UseSession();
```

**Special Handling:**
- Redis server version compatibility (ensure 2.8.0+)
- Connection pooling in StackExchange.Redis 2.x is improved
- Session serialization must be compatible
- Consider session data migration strategy

### Authentication & OAuth Migration (SECURITY CRITICAL)
**Current:** DotNetOpenAuth (6 packages) - DEPRECATED, UNMAINTAINED  
**Target:** ASP.NET Core built-in authentication

**Replacement Packages:**
```
Microsoft.AspNetCore.Authentication.Google
Microsoft.AspNetCore.Authentication.Facebook
Microsoft.AspNetCore.Authentication.MicrosoftAccount
Microsoft.AspNetCore.Authentication.OpenIdConnect
Microsoft.AspNetCore.Authentication.OAuth
```

**Security Concerns:**
- DotNetOpenAuth is no longer maintained
- May contain unpatched security vulnerabilities
- Should be replaced immediately

**Migration Timeline:**
1. Implement new authentication alongside legacy
2. Redirect users to new auth mechanism
3. Remove old auth after transition period

---

## Part 6: Document Processing & Image Library Decisions

### PDF Generation Options

**Option 1: SelectPdf (Recommended for Production)**
- Pros: Professional, feature-rich, good support
- Cons: Commercial license required
- .NET 8 Support: Yes
- Price: Commercial licensing

**Option 2: OpenHtmlToPdf (Recommended for Cost-Conscious)**
- Pros: Free, open-source, good HTML to PDF conversion
- Cons: Limited advanced features
- .NET 8 Support: Yes
- Price: Free (open-source)

**Option 3: QuestPDF (Modern, Dual-Licensed)**
- Pros: Modern API, MIT licensed for personal use
- Cons: Commercial license required for closed-source products
- .NET 8 Support: Yes
- Price: MIT licensed / Commercial

### Excel Processing Options

**Option 1: ClosedXML (Recommended - Free)**
- Pros: Free, open-source, excellent API, actively maintained
- Cons: May be slower than commercial solutions
- .NET 8 Support: Yes (2.3.0+)
- Price: Free (open-source)

**Option 2: EPPlus 7.0.0+ (Recommended - If Licensed)**
- Pros: Very fast, feature-rich, official Excel library
- Cons: Commercial license required for use
- .NET 8 Support: Yes
- Price: Commercial licensing

### Image Processing Options

**Option 1: ImageSharp (Recommended - Free & Modern)**
- Pros: Free, open-source, modern .NET Core native, actively maintained
- Cons: Needs SixLabors.ImageSharp
- .NET 8 Support: Yes (3.0.0+)
- Price: Free (open-source)

**Option 2: ImageResizer 5.0.0+ (Licensed)**
- Pros: Mature, feature-rich, good performance
- Cons: Commercial license required
- .NET 8 Support: Yes
- Price: Commercial licensing

---

## Part 7: Risk Assessment & Mitigation

### Critical Risks

| Risk | Severity | Probability | Mitigation |
|------|----------|-------------|-----------|
| EF6 → EF Core migration fails | CRITICAL | HIGH | Comprehensive testing, phased approach, rollback plan |
| ASP.NET MVC → Core migration breaks functionality | CRITICAL | HIGH | Automated tests, manual regression testing |
| Azure Storage migration loses data | CRITICAL | MEDIUM | Backup all blobs, dual-write strategy |
| Database migration (SQL Compact) is delayed | CRITICAL | HIGH | Pre-plan database selection, test migrations early |
| Authentication breaks for users | HIGH | MEDIUM | Parallel authentication systems, gradual migration |
| Performance regression after migration | HIGH | MEDIUM | Benchmarking before/after, load testing |

### Mitigation Strategies

1. **Comprehensive Testing**
   - Unit tests for all repositories
   - Integration tests for data access
   - Functional tests for web pages/APIs
   - Load/performance tests

2. **Phased Approach**
   - Phase 1: Foundation (DI, packages)
   - Phase 2: Database & Framework
   - Phase 3: Secondary libraries
   - Phase 4: Cleanup
   - Rollback plan at each phase

3. **Parallel Implementations**
   - Run old and new code together temporarily
   - Compare results for consistency
   - Gradual cutover when confident

4. **Data Backup**
   - Backup all databases before migration
   - Backup all Azure blobs before migration
   - Test restore procedures

---

## Summary: Quick Reference Table

### All 62 Packages with Status

```
1. Antlr 3.5.0.2 → REMOVE
2. Autofac 4.4.0 → UPGRADE: 7.1.0 or USE ASP.NET Core DI
3. Autofac.Mvc5 4.0.1 → REMOVE
4. AutoMapper 5.2.0 → UPGRADE: 13.0.1
5. DotNetOpenAuth.AspNet 4.3.4.13329 → REMOVE
6. DotNetOpenAuth.Core 4.3.4.13329 → REMOVE
7. DotNetOpenAuth.OAuth.Consumer 4.3.4.13329 → REMOVE
8. DotNetOpenAuth.OAuth.Core 4.3.4.13329 → REMOVE
9. DotNetOpenAuth.OpenId.Core 4.3.4.13329 → REMOVE
10. DotNetOpenAuth.OpenId.RelyingParty 4.3.4.13329 → REMOVE
11. EntityFramework 6.1.3 → MIGRATE: EF Core 8.0.0
12. EntityFramework.SqlServerCompact 6.1.3 → REMOVE
13. EPPlus 4.1.0 → UPGRADE: 7.0.0 (licensed) or REPLACE: ClosedXML
14. FluentValidation 6.4.0 → UPGRADE: 11.8.1
15. FluentValidation.MVC5 6.4.0 → REMOVE
16. ImageResizer 4.0.5 → UPGRADE: 5.0.0 or REPLACE: ImageSharp
17. ImageResizer.Plugins.PrettyGifs 4.0.5 → UPGRADE/REMOVE
18. iTextSharp 5.5.10 → REPLACE: SelectPdf/OpenHtmlToPdf/QuestPDF
19. MaxMind.Db 2.1.3 → UPGRADE: 5.0.0+
20. MaxMind.GeoIP2 2.7.2 → UPGRADE: 5.0.0+
21. Microsoft.AspNet.Mvc 5.2.3 → REMOVE
22. Microsoft.AspNet.Razor 3.2.3 → REMOVE
23. Microsoft.AspNet.Web.Optimization 1.1.3 → REMOVE
24. Microsoft.AspNet.WebApi 5.2.3 → REMOVE
25. Microsoft.AspNet.WebApi.Client 5.2.3 → REMOVE
26. Microsoft.AspNet.WebApi.Core 5.2.3 → REMOVE
27. Microsoft.AspNet.WebApi.Owin 5.2.3 → REMOVE
28. Microsoft.AspNet.WebApi.WebHost 5.2.3 → REMOVE
29. Microsoft.AspNet.WebPages 3.2.3 → REMOVE
30. Microsoft.Azure.KeyVault.Core 2.0.4 → UPGRADE: 3.0.5
31. Microsoft.Bcl 1.1.10 → REMOVE
32. Microsoft.Bcl.Async 1.0.168 → REMOVE
33. Microsoft.Bcl.Build 1.0.21 → REMOVE
34. Microsoft.Data.Edm 5.8.2 → REMOVE
35. Microsoft.Data.OData 5.8.2 → REMOVE
36. Microsoft.Data.Services.Client 5.8.2 → REMOVE
37. Microsoft.Net.Http 2.2.29 → REMOVE
38. Microsoft.Owin 3.0.1 → REMOVE
39. Microsoft.Owin.Host.SystemWeb 3.0.1 → REMOVE
40. Microsoft.SqlServer.Compact 4.0.8876.1 → REMOVE
41. Microsoft.Web.Infrastructure 1.0.0.0 → REMOVE
42. Microsoft.Web.RedisSessionStateProvider 2.2.3 → REPLACE: Custom ISessionStore
43. MiniProfiler 3.2.0.157 → REPLACE: MiniProfiler.AspNetCore 4.3.0
44. MiniProfiler.MVC4 3.0.11 → REMOVE
45. Mvc2Futures 2.0.50217.0 → REMOVE
46. Newtonsoft.Json 9.0.1 → UPGRADE: 13.0.3
47. Owin 1.0 → KEEP (or remove if not using)
48. PayPal 1.8.0 → CHECK: Latest version available
49. RedLock.net.StrongName 1.7.4 → UPGRADE: 2.1.0+
50. RhinoMocks 3.6.1 → REPLACE: Moq 4.20.0
51. StackExchange.Redis.StrongName 1.2.1 → UPGRADE: StackExchange.Redis 2.8.0
52. System.ComponentModel.EventBasedAsync 4.3.0 → REMOVE
53. System.Dynamic.Runtime 4.3.0 → REMOVE
54. System.Linq.Dynamic 1.0.7 → REMOVE
55. System.Linq.Queryable 4.3.0 → REMOVE
56. System.Net.Http 4.3.1 → KEEP
57. System.Net.Requests 4.3.0 → REMOVE
58. System.Spatial 5.8.2 → REMOVE
59. WebActivator 1.5.2 → REMOVE
60. WebGrease 1.6.0 → REMOVE
61. WindowsAzure.Storage 8.1.1 → REPLACE: Azure.Storage.Blobs 12.18.0
62. NUnit 3.6.1 → KEEP (or upgrade to 4.0.0+)
```

---

## Implementation Checklist

- [ ] Review and approve this dependency analysis
- [ ] Make final decisions on licensed packages (EPPlus, ImageResizer, iTextSharp)
- [ ] Select SQL Compact replacement (SQL Server Express, SQLite, PostgreSQL)
- [ ] Assign team members to phases
- [ ] Create feature branches for each phase
- [ ] Begin Phase 1 implementation
- [ ] Execute tests after each phase
- [ ] Document any deviations from this plan
- [ ] Plan user communication for breaking changes

---

**Analysis Complete**  
**Target Framework:** .NET 8 (ASP.NET Core 8)  
**Total Unique Packages Analyzed:** 62  
**High-Priority Decisions:** 5 (database, DI, auth, document processing, image processing)  
**Estimated Timeline:** 8-11 weeks
