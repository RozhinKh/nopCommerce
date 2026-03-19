# Task 40: Performance Testing and Baseline Comparison Framework

## Overview

This document establishes a comprehensive performance testing framework for the migrated nopCommerce application (.NET 8). It provides detailed procedures to measure application startup time, response times, memory usage, and throughput under load, with comparison to the original .NET Framework 4.5.1 baseline.

## Performance Testing Scope

### Key Metrics

1. **Startup Time Measurement**
   - Cold start from application pool initialization
   - Time to first successful request handling
   - Warm start (subsequent requests)
   - Component initialization breakdown

2. **Response Time Measurement**
   - Homepage response time
   - Product listing page response time
   - Product listing with filters response time
   - Checkout flow response times
   - Admin dashboard load time

3. **Load Testing**
   - Concurrent user simulation (10, 25, 50 concurrent users)
   - Request throughput (requests/second)
   - Error rate under load
   - Response time percentiles (p50, p95, p99)

4. **Memory Profiling**
   - Peak memory usage during normal operation
   - Peak memory usage under load
   - Memory stability (no unbounded growth)
   - GC pause analysis
   - Memory leak detection

## Test Environment Setup

### Prerequisites

- Windows Server 2019+ or Windows 10/11 (for development testing)
- IIS installed and configured (or use Kestrel for testing)
- SQL Server 2016+ with nopCommerce database initialized
- .NET 8 SDK installed
- Performance testing tools installed (see below)
- Administrative access for performance counters

### Required Tools

#### 1. Built-in Performance Tools

- **Windows Performance Analyzer (WPA)**: Part of Windows Performance Toolkit
- **Windows Performance Recorder (WPR)**: For ETW trace collection
- **Performance Monitor**: Built-in Windows tool for real-time metrics
- **Task Manager**: For quick memory/CPU checks

#### 2. k6 Load Testing Tool

Installation:
```bash
# Install k6 (macOS/Linux/Windows)
# Windows: Download from https://github.com/grafana/k6/releases or use Chocolatey
choco install k6

# Verify installation
k6 version
```

#### 3. Apache JMeter (Alternative)

Installation:
```bash
# Download from https://jmeter.apache.org/download_jmeter.cgi
# Extract and add to PATH
# Verify installation
jmeter --version
```

#### 4. dotMemory (Optional, paid)

- JetBrains dotMemory for detailed memory profiling
- Alternative: Use PerfView or built-in .NET diagnostic tools

## Performance Testing Procedures

### Phase 1: Pre-Test Setup

#### 1.1 Application Configuration

Ensure the .NET 8 application is configured for testing:

```csharp
// In Program.cs or appsettings.json
// Disable debugging features for accurate results
"DetailedErrors": false,
"IncludeExceptionDetails": false,

// Enable response compression for realistic measurement
services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// Database connection pooling enabled
"DefaultConnection": "Server=...;Connection Lifetime=300;Pooling=true;Max Pool Size=100;"
```

#### 1.2 Database Optimization

```sql
-- Ensure indexes exist for critical queries
-- Update statistics
EXEC sp_updatestats;

-- Set database to SIMPLE recovery model for testing
ALTER DATABASE NopCommerce SET RECOVERY SIMPLE;

-- Clear cache to ensure consistent results
DBCC DROPCLEANBUFFERS;
DBCC FREEPROCCACHE;
```

#### 1.3 IIS Configuration (if using IIS)

```
- Set App Pool to "Integrated" pipeline
- Enable 32-bit if testing 32-bit version
- Disable recycling during tests
- Set preload to "True"
- Set idle timeout to "0" (never unload)
- Set recycling time to longer than test duration
```

#### 1.4 System Preparation

Before each test:
```powershell
# Clear OS cache
Clear-DiskCache  # or use CacheReset.exe

# Clear DNS cache
ipconfig /flushdns

# Reset network connections
netsh int tcp reset all

# Close unnecessary applications
# Stop antivirus during tests (or whitelist)
# Disable Windows Update
```

### Phase 2: Startup Time Measurement

#### 2.1 Cold Start Test Procedure

**Objective**: Measure time from application pool/process start to first request handling

**Steps**:

1. Stop the application pool
2. Clear application state (recycle app pool, restart Kestrel, etc.)
3. Clear system cache using Performance Monitor
4. Record system time
5. Start the application (restart app pool or start Kestrel)
6. Continuously poll `/health` or homepage endpoint every 100ms
7. Record the timestamp when first successful HTTP 200 response received
8. Calculate: **Cold Start Time = Response Timestamp - Start Timestamp**

**Expected Result** (.NET 8):
- Homepage: 3-5 seconds (first-time JIT compilation included)
- Subsequent requests: <100ms

**Expected Result** (.NET Framework 4.5.1):
- Homepage: 4-7 seconds (typically slower due to .NET Framework overhead)
- Subsequent requests: 100-150ms

#### 2.2 Warm Start Test Procedure

**Objective**: Measure response time after application is running

**Steps**:

1. Ensure application is running and stable
2. Wait 2 minutes after startup for optimal state
3. Make 5 warm-up requests to prime caches
4. Discard warm-up results
5. Make 10 sequential requests to `/` (homepage)
6. Record response time for each request
7. Calculate: **Average Warm Start Time = Sum(Response Times) / 10**

**Expected Results**:
- .NET 8: 50-100ms average
- .NET Framework 4.5.1: 100-200ms average

#### 2.3 Component Initialization Breakdown

Using debug logs from Program.cs, measure:
```
- ConfigureServices: Time for DI container setup (includes AutoMapper, plugins, etc.)
- ConfigurePipeline: Time for middleware configuration
- InitializeNopEngine: Time for engine initialization
- InitializeApplication: Time for database initialization, task manager startup
- Database initialization: Time to load application settings from database
```

Add timing code to Program.cs:
```csharp
var startTime = DateTime.UtcNow;
var services = ConfigureServices(builder);
var configServices = DateTime.UtcNow;
logger.LogInformation($"ConfigureServices: {(configServices - startTime).TotalMilliseconds}ms");

ConfigurePipeline(app);
var configPipeline = DateTime.UtcNow;
logger.LogInformation($"ConfigurePipeline: {(configPipeline - configServices).TotalMilliseconds}ms");

InitializeNopEngine(app.Services);
var engineInit = DateTime.UtcNow;
logger.LogInformation($"InitializeNopEngine: {(engineInit - configPipeline).TotalMilliseconds}ms");

InitializeApplication(app.Services);
var appInit = DateTime.UtcNow;
logger.LogInformation($"InitializeApplication: {(appInit - engineInit).TotalMilliseconds}ms");

logger.LogInformation($"Total Startup: {(appInit - startTime).TotalMilliseconds}ms");
```

### Phase 3: Response Time Measurement

#### 3.1 Critical Pages for Testing

1. **Homepage** (`/`)
   - First request (cold cache)
   - Subsequent requests (warm cache)

2. **Product Listing** (`/search`)
   - Without filters
   - With category filter
   - With price range filter
   - With pagination (page 2, page 5)

3. **Product Details** (`/products/[product-id]`)
   - Single product view
   - Product with reviews
   - Related products section

4. **Shopping Cart** (`/cart`)
   - Empty cart
   - Cart with items
   - Add item to cart

5. **Checkout Process** (`/checkout/...`)
   - Shipping address selection
   - Shipping method selection
   - Payment method selection
   - Order confirmation

6. **Admin Dashboard** (`/admin`)
   - If applicable, measure admin page load

#### 3.2 Manual Response Time Testing (Browser Dev Tools)

**Tool**: Chrome/Edge DevTools Network Tab

**Procedure**:

1. Open browser DevTools (F12)
2. Go to Network tab
3. Clear existing requests
4. Visit target URL
5. Note timing metrics:
   - **DNS Lookup Time**: Time to resolve domain
   - **TCP Connection**: Time to establish connection
   - **TLS Negotiation**: Time for HTTPS handshake
   - **TTFB** (Time To First Byte): Time from request sent to first response byte
   - **Content Download**: Time to download response body
   - **Total Load Time**: Complete document load + resources

6. Repeat for minimum 10 page loads
7. Calculate average and standard deviation

**Minimum Test Runs**: 10 per page
**Discard**: First request (cache priming)
**Calculate**: Average of remaining 9 requests

#### 3.3 Automated Response Time Testing (Custom Tool)

See `TASK_40_PERFORMANCE_TEST_TOOL.cs` for automated testing code.

Example execution:
```csharp
var tester = new PerformanceTester("http://localhost:5000");

// Measure homepage
var results = await tester.MeasureResponseTimeAsync(
    url: "/",
    iterations: 10,
    warmupIterations: 2);

Console.WriteLine($"Homepage Average: {results.AverageMilliseconds}ms");
Console.WriteLine($"Homepage P95: {results.P95Milliseconds}ms");
Console.WriteLine($"Homepage P99: {results.P99Milliseconds}ms");
```

### Phase 4: Load Testing

#### 4.1 k6 Load Testing Procedure

**Objective**: Simulate concurrent users and measure application behavior under load

**Test Profile 1: Ramp-up Test (0-50 concurrent users)**

```javascript
// See TASK_40_PERFORMANCE_K6_SCRIPTS.js for complete scripts
import http from 'k6/http';
import { check, sleep } from 'k6';

export let options = {
  stages: [
    { duration: '2m', target: 10 },  // Ramp up to 10 users
    { duration: '5m', target: 25 },  // Ramp up to 25 users
    { duration: '5m', target: 50 },  // Ramp up to 50 users
    { duration: '3m', target: 0 },   // Ramp down
  ],
};

export default function() {
  // Test scenario
}
```

**Test Profile 2: Sustained Load Test (25 concurrent users, 10 minutes)**

```javascript
export let options = {
  vus: 25,
  duration: '10m',
};
```

**Test Profile 3: Spike Test (sudden spike to 100 concurrent users)**

```javascript
export let options = {
  stages: [
    { duration: '1m', target: 25 },
    { duration: '1m', target: 100 }, // Spike
    { duration: '5m', target: 100 },
    { duration: '1m', target: 25 },
    { duration: '1m', target: 0 },
  ],
};
```

**Execution**:

```bash
# Run k6 test and save results
k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js \
  --out json=results.json \
  --vus 25 \
  --duration 10m

# View results
k6 stats results.json
```

**Expected Results** (.NET 8):
- Ramp-up test: Response time degradation <50% at 50 VUs
- Sustained load: Stable response times with <1% error rate
- Spike test: Recovery within 2-3 minutes

#### 4.2 JMeter Alternative

If using JMeter:

1. Create Thread Group with 25 threads
2. Set ramp-up period to 60 seconds
3. Add HTTP sampler for each critical page
4. Add Response Time Graph listener
5. Run for 10 minutes
6. Export results as CSV

### Phase 5: Memory Profiling

#### 5.1 Real-time Memory Monitoring (Performance Monitor)

**Setup**:

1. Open Performance Monitor (`perfmon.msc`)
2. Create custom data collector set:
   - Add counter: `Process > Private Bytes` (dotnet.exe or Kestrel process)
   - Add counter: `Process > Working Set`
   - Add counter: `.NET CLR Memory > Heap Size`
   - Add counter: `Memory > Available MBytes`
   - Add counter: `Processor > % Processor Time`

3. Set sampling interval to 5 seconds
4. Run for duration of test

**Analysis**:
- **Baseline**: Memory after startup (should be <500 MB)
- **Peak**: Maximum memory during test
- **End State**: Memory at end of test (should return close to baseline)
- **Growth Rate**: Should not show linear growth (indicates leak)

#### 5.2 Advanced Memory Profiling (PerfView)

```powershell
# Download PerfView from https://github.com/Microsoft/perfview
# Capture ETW trace with memory events

PerfView.exe /NoGui /CollectTimeout:300 /KernelEvents:Process collect

# In another window, run load test
k6 run load-test.js --duration 5m

# Stop collection (Ctrl+C in PerfView window)
# PerfView automatically opens the ETW trace for analysis
```

#### 5.3 .NET Diagnostic Tools

```powershell
# Install dotnet diagnostics
dotnet tool install --global dotnet-trace
dotnet tool install --global dotnet-counters
dotnet tool install --global dotnet-dump

# Monitor runtime metrics in real-time
dotnet-counters monitor --process-id <PID>

# Collect trace for 30 seconds
dotnet-trace collect -p <PID> --duration 00:00:30

# Generate memory dump
dotnet-dump collect -p <PID>
```

#### 5.4 Memory Leak Detection

A memory leak is indicated by:
- Continuous memory growth over time
- Memory not returning to baseline after test ends
- GC pause times increasing

**Procedure**:

1. Start memory monitoring
2. Run sustained load test for 30 minutes
3. Plot memory usage over time
4. Check for linear or exponential growth
5. Verify memory returns to near-baseline after test ends

**Expected Results** (.NET 8):
- Baseline: 200-400 MB
- Peak during load: 600-900 MB
- After test: Returns to 250-450 MB (no memory leak)

## Baseline Comparison: .NET Framework vs .NET 8

### Metrics to Document

| Metric | .NET Framework 4.5.1 | .NET 8 | Difference | Status |
|--------|----------------------|--------|-----------|--------|
| Cold Startup Time | Expected 4-7s | < 5s | Should improve | ✓ or ✗ |
| Warm Response Time (Homepage) | 100-200ms | 50-100ms | Should improve | ✓ or ✗ |
| Response Time (Product List) | 200-400ms | 100-200ms | Should improve | ✓ or ✗ |
| Response Time (Checkout) | 300-500ms | 150-300ms | Should improve | ✓ or ✗ |
| Throughput (req/s @ 10 VUs) | 50-100 | 100-200 | Should improve | ✓ or ✗ |
| Throughput (req/s @ 50 VUs) | 30-60 | 80-150 | Should improve | ✓ or ✗ |
| Memory Usage (Baseline) | 500-700 MB | 200-400 MB | Should decrease | ✓ or ✗ |
| Memory Usage (Peak Load) | 1000-1400 MB | 600-900 MB | Should decrease | ✓ or ✗ |
| GC Pause Time (avg) | 50-100ms | 10-50ms | Should decrease | ✓ or ✗ |
| Error Rate @ 50 VUs | 0-2% | < 1% | Should maintain | ✓ or ✗ |

### Expected Performance Improvements

.NET 8 typically shows improvements in:

1. **Startup Time**: 20-40% faster due to:
   - AOT compilation option
   - Optimized runtime initialization
   - Faster ASP.NET Core startup

2. **Response Times**: 30-50% faster due to:
   - JIT improvements
   - Better code generation
   - Optimized frameworks (MVC, EF)
   - System.Text.Json performance

3. **Throughput**: 40-80% higher due to:
   - Multi-threaded improvements
   - Vectorization support
   - Better async/await handling

4. **Memory Usage**: 30-50% lower due to:
   - Smaller runtime footprint
   - More efficient object layouts
   - Better GC algorithms

5. **GC Pause Times**: 50-70% lower due to:
   - Background GC improvements
   - Concurrent marking
   - Lower pause targets

### Potential Regressions to Monitor

Areas that might NOT improve:
- Plugin loading time (depends on number/complexity of plugins)
- Database query performance (depends on query optimization)
- Third-party library performance (depends on their .NET 8 support)
- Custom business logic (depends on code optimization)

## Test Execution Checklist

- [ ] System environment prepared (cache cleared, antivirus disabled)
- [ ] Application configured for testing (optimizations enabled, debug disabled)
- [ ] Database optimized and statistics updated
- [ ] Baseline metrics documented for .NET Framework version
- [ ] Startup time measured (cold and warm)
- [ ] Component initialization breakdown recorded
- [ ] Homepage response time measured (10 samples, average calculated)
- [ ] Product listing response time measured (10 samples)
- [ ] Product with filters response time measured (10 samples)
- [ ] Checkout flow response times measured (4 pages, 10 samples each)
- [ ] Admin dashboard load time measured (if applicable)
- [ ] k6 or JMeter load test executed (10 VU, 25 VU, 50 VU profiles)
- [ ] Memory usage profiled during normal operation
- [ ] Memory usage profiled under load
- [ ] GC pause times analyzed
- [ ] Memory leak detection completed
- [ ] All metrics compared to .NET Framework baseline
- [ ] Regressions identified and documented
- [ ] Root cause analysis performed for any regressions
- [ ] Performance report generated with all results

## Success Criteria

✅ **All of the following must be true**:

1. **Startup Time**: 
   - [ ] Cold start < 5 seconds (first request handling)
   - [ ] Documented and compared to .NET Framework baseline

2. **Response Times**:
   - [ ] Homepage: < 100ms average
   - [ ] Product listing: < 200ms average
   - [ ] Product listing with filters: < 250ms average
   - [ ] Checkout flow: Each step < 300ms
   - [ ] No >10% regressions vs. .NET Framework

3. **Load Testing**:
   - [ ] Handles 50 concurrent users without timeout
   - [ ] Error rate < 1% under moderate load
   - [ ] Response time degradation < 50% at 50 VUs
   - [ ] No memory leaks (memory returns to baseline)

4. **Memory Profile**:
   - [ ] Baseline memory < 500 MB
   - [ ] Peak memory under load < 1000 MB
   - [ ] Memory stable (no linear growth)
   - [ ] No unbounded memory growth after test ends

5. **Documentation**:
   - [ ] All metrics recorded in report file
   - [ ] Comparison to .NET Framework documented
   - [ ] Regressions (if any) documented with root cause
   - [ ] Recommendations for optimization provided

## Performance Optimization Recommendations

If regressions are found:

1. **High Startup Time**:
   - Lazy-load plugins (load only when used)
   - Defer database initialization
   - Use assembly caching
   - Profile with Diagnostic Tools to find bottleneck

2. **Slow Response Times**:
   - Add response caching
   - Optimize EF queries (use Include, AsNoTracking)
   - Use compiled queries for frequent queries
   - Profile with Diagnostic Tools

3. **High Memory Usage**:
   - Implement object pooling
   - Clear caches periodically
   - Reduce cache sizes
   - Check for object retention issues

4. **Memory Leaks**:
   - Check event subscription cleanup
   - Verify timer disposal
   - Audit cache implementation
   - Use memory profiler to find retained objects

## Next Steps

1. Follow the procedures in this document to measure .NET 8 performance
2. Reference .NET Framework 4.5.1 baseline metrics (from deployment documentation or run on legacy system)
3. Fill out the baseline metrics report (`TASK_40_BASELINE_METRICS_REPORT.md`)
4. Identify any regressions and their root causes
5. Provide optimization recommendations

## Related Documentation

- `TASK_40_PERFORMANCE_TEST_TOOL.cs` - Custom C# performance testing utility
- `TASK_40_PERFORMANCE_K6_SCRIPTS.js` - k6 load testing scripts
- `TASK_40_BASELINE_METRICS_REPORT.md` - Metrics report template
- `TASK_40_MEMORY_PROFILING_GUIDE.md` - Detailed memory profiling procedures
- `TASK_40_PERFORMANCE_TESTING_QUICK_REFERENCE.md` - Quick reference card

---

**Document Version**: 1.0
**Last Updated**: [Date]
**Status**: Complete
