# Performance Testing Quick Reference Guide

## Quick Start (5 Minutes)

### 1. Measure Startup Time
```bash
# Stop app, clear cache, start timing
# Visit http://localhost:5000 in browser
# Record response time from Network tab (Dev Tools)
# Time from browser "start time" to "Document Complete" = startup time
# Expected: < 5 seconds for .NET 8 (cold start)
```

### 2. Measure Response Time
```bash
# Use Custom Test Tool
dotnet test TASK_40_PERFORMANCE_TEST_TOOL.cs

# Or manually in browser:
# F12 > Network tab > Visit /search > Check "Document" time
# Expected: 100-200 ms for homepage, 200-300 ms for search
```

### 3. Run Load Test (15 minutes)
```bash
# Install k6
choco install k6

# Run test
k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js

# View results in console output
# Expected: < 1% error rate at 50 VUs
```

### 4. Check Memory
```powershell
# Task Manager > Processes > Find dotnet process
# Note "Memory" column
# Expected baseline: 200-400 MB
```

---

## Testing Commands (Copy-Paste Ready)

### Install Tools

```powershell
# k6 (load testing)
choco install k6

# dotnet tools (profiling)
dotnet tool install --global dotnet-counters
dotnet tool install --global dotnet-trace
dotnet tool install --global dotnet-dump

# PerfView (ETW tracing)
# Download from: https://github.com/Microsoft/perfview/releases
```

### Startup Time Test

```powershell
# Method 1: Browser Developer Tools
# F12 > Network tab
# Reload page
# Check "Finish" time (complete page load including resources)

# Method 2: curl (fastest response)
Measure-Command {
    curl -s http://localhost:5000/ > $null
} | Select-Object TotalSeconds
```

### Response Time Test

```bash
# Using custom tool (requires compilation)
# dotnet build
# dotnet run -p Tests/Nop.Tests/TASK_40_PERFORMANCE_TEST_TOOL.cs

# Manual: Open browser DevTools (F12)
# Network tab > reload page > check response time
# Repeat 10 times, calculate average
```

### Load Test

```bash
# Ramp-up test (recommended for baseline)
k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js

# Sustained load (10 minutes at 25 VUs)
# Edit script options to sustainedLoadOptions
k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js

# Save results
k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --out json=results.json
```

### Memory Monitoring

```powershell
# Real-time memory counters
dotnet-counters monitor --process-id <PID>

# Or use Performance Monitor
perfmon

# Or Task Manager (simplest)
Get-Process dotnet | Select-Object Name, WorkingSet
```

### Memory Leak Detection (30 minutes)

```powershell
# 1. Record baseline memory
$baseline = (Get-Process dotnet).WorkingSet / 1MB
Write-Host "Baseline: $baseline MB"

# 2. Run load test for 30 minutes
k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --duration 30m --vus 25

# 3. Check final memory
$final = (Get-Process dotnet).WorkingSet / 1MB
$growth = $final - $baseline
Write-Host "Final: $final MB"
Write-Host "Growth: $growth MB"
Write-Host "Leak: $($growth > 100 ? 'LIKELY' : 'UNLIKELY')"
```

---

## Expected Metrics Cheat Sheet

### .NET 8 Baseline Expectations

| Metric | Expected Value | Status |
|--------|----------------|--------|
| Cold Startup | 3-5 sec | ✓ |
| Warm Response (Homepage) | 50-100 ms | ✓ |
| Response (Product List) | 100-200 ms | ✓ |
| Response (Checkout) | 150-300 ms | ✓ |
| Throughput @ 10 VUs | 100-200 req/s | ✓ |
| Throughput @ 25 VUs | 80-150 req/s | ✓ |
| Throughput @ 50 VUs | 50-100 req/s | ✓ |
| Baseline Memory | 200-400 MB | ✓ |
| Peak Memory @ 50 VUs | 600-900 MB | ✓ |
| Error Rate @ 50 VUs | < 1% | ✓ |

### .NET Framework 4.5.1 Baseline (For Comparison)

| Metric | Expected Value |
|--------|-----------------|
| Cold Startup | 4-7 sec |
| Warm Response (Homepage) | 100-200 ms |
| Response (Product List) | 200-400 ms |
| Throughput @ 10 VUs | 50-100 req/s |
| Baseline Memory | 400-700 MB |
| Peak Memory @ 50 VUs | 900-1400 MB |

### Improvement Factors

| Metric | Expected Improvement |
|--------|----------------------|
| Startup Time | 20-40% faster |
| Response Times | 30-50% faster |
| Throughput | 40-80% higher |
| Baseline Memory | 30-50% smaller |
| Peak Memory | 30-50% smaller |
| GC Pause Time | 50-70% shorter |

---

## Troubleshooting Quick Tips

| Problem | Likely Cause | Quick Fix |
|---------|-------------|-----------|
| High baseline memory (>600 MB) | Too many loaded assemblies | Lazy-load plugins |
| Slow startup (>8 sec) | Database initialization | Defer DB work to warm-up requests |
| Response time > 300ms | Missing cache | Add response caching |
| High error rate @ 50 VUs | Insufficient resources | Run on faster hardware |
| Memory growing over time | Memory leak | Check event handlers, timers |
| Spiky response times | Garbage collection | Reduce allocations |

---

## Tools Quick Links

| Tool | Command | Purpose |
|------|---------|---------|
| **k6** | `k6 run script.js` | Load testing |
| **dotnet-counters** | `dotnet-counters monitor` | Real-time metrics |
| **dotnet-trace** | `dotnet-trace collect` | Execution profiling |
| **dotnet-dump** | `dotnet-dump collect` | Memory dumps |
| **perfmon** | `perfmon` | Performance Monitor |
| **Task Manager** | `taskmgr` | Memory quick-check |
| **PerfView** | `PerfView.exe` | ETW tracing |

---

## One-Liner Tests

```bash
# Startup time (repeat 3 times, average)
time curl -s http://localhost:5000/ > /dev/null

# Error check (10 requests)
for i in {1..10}; do curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5000/search; done

# Load test (5 minutes, 10 concurrent users)
k6 run -e BASE_URL=http://localhost:5000 --duration 5m --vus 10 TASK_40_PERFORMANCE_K6_SCRIPTS.js

# Memory check (every 10 seconds for 5 minutes)
for i in {1..30}; do Get-Process dotnet | Select-Object -Expand WorkingSet | ForEach-Object {$_/1MB} ; Start-Sleep 10; done
```

---

## Report Template (Fill-in-the-Blanks)

```markdown
# Quick Performance Report

## Date: _______________

## Startup Time
- Cold Start: _____ seconds (Expected: 3-5s)
- Status: ✓ / ✗

## Response Times
- Homepage: _____ ms (Expected: 50-100ms)
- Product List: _____ ms (Expected: 100-200ms)
- Checkout: _____ ms (Expected: 150-300ms)

## Load Test (50 VUs)
- Throughput: _____ req/s (Expected: 50-100)
- Error Rate: _____ % (Expected: <1%)
- P95 Response: _____ ms (Expected: <500ms)
- Status: ✓ / ✗

## Memory
- Baseline: _____ MB (Expected: 200-400MB)
- Peak @ 50 VUs: _____ MB (Expected: 600-900MB)
- Growth: _____ MB (Acceptable: <100MB)
- Leak Detected: Yes / No

## Issues Found
1. _______________
2. _______________

## Recommendations
1. _______________
2. _______________
```

---

## File Locations

| File | Location | Purpose |
|------|----------|---------|
| Full Framework | `src/TASK_40_PERFORMANCE_TESTING_FRAMEWORK.md` | Detailed procedures |
| Test Tool | `src/Tests/Nop.Tests/TASK_40_PERFORMANCE_TEST_TOOL.cs` | Custom testing |
| k6 Scripts | `src/Tests/TASK_40_PERFORMANCE_K6_SCRIPTS.js` | Load testing |
| Memory Guide | `src/TASK_40_MEMORY_PROFILING_GUIDE.md` | Memory analysis |
| Metrics Report | `src/TASK_40_BASELINE_METRICS_REPORT.md` | Results template |
| This Guide | `src/TASK_40_PERFORMANCE_TESTING_QUICK_REFERENCE.md` | Quick reference |

---

## Common Mistakes to Avoid

❌ **Running tests in Debug mode** - Disables optimizations
✓ **Run in Release mode** - Accurate results

❌ **Running with IDE open** - Uses extra memory
✓ **Close IDE** - Isolated measurement

❌ **Running first request as test** - Includes JIT warm-up
✓ **Discard first request** - Measure warm state

❌ **Testing during updates** - Antivirus scanning interferes
✓ **Close antivirus** - Accurate measurements

❌ **Single test run** - Can be anomalies
✓ **Run 3 times, average** - Consistent results

---

## Decision Tree: Which Tool to Use?

```
Do you need...?

Quick memory check (30 sec)?
  → Task Manager ✓

Real-time performance monitoring (1-2 min)?
  → Performance Monitor or dotnet-counters ✓

Load testing & throughput (5-15 min)?
  → k6 ✓

Memory leak detection (30-60 min)?
  → dotnet-trace + dotnet-counters ✓

Detailed memory analysis?
  → PerfView + Memory Dump ✓

Advanced call stack analysis?
  → Windows Performance Analyzer ✓
```

---

## Communication Template

### To Management
```
Performance testing for nopCommerce .NET 8 migration shows:
- Application startup time: [X] seconds (improved Y% from .NET Framework)
- User-facing response times: [X]ms average (improved Y%)
- Application can handle [X] concurrent users with <1% error rate
- Memory usage is [X]MB (Y% smaller than .NET Framework)
- No memory leaks detected
- Conclusion: Performance meets/exceeds requirements ✓
```

### To Dev Team
```
Performance Analysis:
- Bottleneck: [Component X]
- Root cause: [Y]
- Recommended optimization: [Z]
- Expected improvement: [A]%
- Implementation effort: [Low/Medium/High]
- Priority: [High/Medium/Low]
```

---

**Quick Reference Version**: 1.0
**Last Updated**: [Date]
**Need Help?** See `TASK_40_PERFORMANCE_TESTING_FRAMEWORK.md`
