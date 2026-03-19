# Memory Profiling Guide for nopCommerce .NET 8 Migration

## Overview

This guide provides detailed procedures for profiling memory usage and detecting memory leaks in the migrated nopCommerce application. It covers multiple profiling techniques ranging from basic Windows Performance Monitor to advanced ETW tracing and managed heap analysis.

## Table of Contents

1. [Basic Memory Monitoring](#basic-memory-monitoring)
2. [Advanced Profiling with PerfView](#advanced-profiling-with-perfview)
3. [Managed Memory Analysis](#managed-memory-analysis)
4. [Memory Leak Detection](#memory-leak-detection)
5. [GC Pause Analysis](#gc-pause-analysis)
6. [Profiling Results Interpretation](#profiling-results-interpretation)
7. [Comparison Between .NET Framework and .NET 8](#comparison-between-net-framework-and-net-8)

---

## 1. Basic Memory Monitoring

### 1.1 Windows Performance Monitor

The simplest way to monitor real-time memory usage.

#### Setup Steps

1. **Open Performance Monitor**
   ```
   Windows Key + R
   Type: perfmon
   Press Enter
   ```

2. **Create Custom Data Collector Set**
   - Right-click on "Data Collector Sets" > "User Defined" > "New" > "Data Collector Set"
   - Name: "nopCommerce Memory Profile"
   - Choose "Create from Template" or "Create Manually"

3. **Add Performance Counters**
   - Click "Add" > "Add Counters..."
   - Add the following counters:

   **For Process-level monitoring** (select dotnet.exe or Kestrel process):
   ```
   Process > Private Bytes                    (Memory allocated to process)
   Process > Working Set                      (Physical RAM in use)
   Process > Virtual Bytes                    (Virtual memory allocated)
   Process > Handle Count                     (Open handles - leak indicator)
   Process > Thread Count                     (Thread count)
   ```

   **For System-level monitoring**:
   ```
   Memory > Available MBytes
   Memory > Pages/sec
   Memory > % Committed Bytes In Use
   Processor > % Processor Time
   ```

   **For .NET Garbage Collection**:
   ```
   .NET CLR Memory > Gen 0 Collections/sec
   .NET CLR Memory > Gen 1 Collections/sec
   .NET CLR Memory > Gen 2 Collections/sec
   .NET CLR Memory > % Time in GC
   .NET CLR Memory > Private Bytes
   .NET CLR Memory > Heap Size
   ```

4. **Set Sampling Interval**
   - For normal operation: 5 seconds
   - For detailed analysis: 1 second
   - Note: More frequent sampling uses more resources

5. **Start Collection**
   - Select the data collector set
   - Click "Start" or right-click > "Start"

#### Recording Results

The results are saved to a binary file that can be viewed in Performance Monitor graph view.

**Export to CSV for Analysis**:
1. Right-click on collected data > "Latest Report"
2. Click the "Export Data..." button
3. Save as CSV or TSV format
4. Open in Excel for analysis

#### Interpretation

**Private Bytes** (Key metric for memory leak detection):
- Baseline (after startup): Note this value
- Normal operation: Should fluctuate slightly
- Under load: Increases but should stabilize
- After load: Should return close to baseline

**Growing trend** (linear increase over time):
```
If Private Bytes grows continuously at ~10 MB/minute:
Potential leak rate = 10 MB/minute × 60 minutes = 600 MB/hour
This would indicate a memory leak requiring investigation
```

### 1.2 Task Manager (Quick Check)

For quick memory checks without setup:

1. Right-click taskbar > "Task Manager"
2. Find application process (dotnet.exe, w3wp.exe, etc.)
3. Note columns:
   - **Memory**: Physical RAM in use (MB)
   - **Working Set**: RAM committed to process
   - **Commit Size**: Total virtual memory allocated

**Limitations**: Less precise, no historical data, no GC metrics

### 1.3 Resource Monitor

More detailed than Task Manager:

1. Open Resource Monitor: `Win + R` > `resmon` > Enter
2. Switch to "Memory" tab
3. Track:
   - In Use: Current memory in use by process
   - Peak: Maximum memory used (resets on process restart)
   - Page Faults: Memory access errors (high = performance issue)

---

## 2. Advanced Profiling with PerfView

PerfView captures Event Tracing for Windows (ETW) data with superior analysis capabilities.

### 2.1 Installation

```powershell
# Download PerfView
# https://github.com/Microsoft/perfview/releases
# Extract to C:\PerfView\

# Or use Windows Package Manager:
winget install Microsoft.PerfView
```

### 2.2 Basic ETW Trace Capture

```powershell
# Set process name or ID to monitor
$processName = "dotnet"  # or specific dotnet app

# Capture 60-second trace with memory events
# PerfView automatically manages symbols and creates viewable ETW files
PerfView.exe /NoGui /CollectTimeout:60 /KernelEvents:Process /Handles /GCCollectOnly collect
```

**What this captures**:
- Process creation/termination
- Memory allocation patterns
- GC events (collections, heap size changes)
- Handle creation/closure
- Thread creation

### 2.3 Analyze Memory Allocation

```powershell
# Capture trace focused on memory
PerfView.exe /NoGui /CollectTimeout:300 /KernelEvents:Memory collect

# PerfView opens after capture to view:
# - Memory allocation stack traces
# - Virtual memory regions
# - Page faults
# - Memory pressure events
```

### 2.4 Interpreting PerfView Results

**Main views in PerfView**:

1. **Events**: Raw ETW events with timing
2. **Stacks**: Call stacks aggregated by event type
3. **Flame Graph**: Visual representation of call times
4. **Memory Allocations**: Which code is allocating memory

**Key metrics to examine**:

```
For each memory allocation:
- Address: Memory location
- Size: Bytes allocated
- Call Stack: Which code allocated it
- Process: Which process
- Timestamp: When allocated
```

---

## 3. Managed Memory Analysis

### 3.1 Using dotnet-counters

Real-time monitoring of managed runtime metrics.

```powershell
# Install global tool
dotnet tool install --global dotnet-counters

# Monitor in real-time
dotnet-counters monitor --process-id <PID>

# Or by name
dotnet-counters monitor --name dotnet
```

**Counters displayed**:
```
Runtime
  GC % Time in GC        - Percentage of CPU time spent in GC
  GC Heap Size           - Total managed heap (bytes)
  Gen 0 Collections      - Full GC collections of generation 0
  Gen 1 Collections      - Collections of generation 1
  Gen 2 Collections      - Collections of generation 2
  Gen 0 Size             - Bytes in generation 0
  Gen 1 Size             - Bytes in generation 1
  Gen 2 Size             - Bytes in generation 2
  Threadpool Threads     - Count of thread pool threads
  Assembly Count         - Number of loaded assemblies
  Exception Count        - Exceptions thrown (per second)
  % CPU Usage            - CPU usage percentage
  Allocated Bytes/sec    - Bytes allocated per second
```

**Example output interpretation**:
```
GC Heap Size: 450,000,000 bytes (450 MB)
GC % Time in GC: 5%
Gen 2 Collections: 3

This indicates:
- Heap is 450 MB
- GC is consuming 5% of CPU time
- 3 full collections have occurred (relatively low)
```

### 3.2 Using dotnet-trace

Capture execution trace including GC events.

```powershell
# Install
dotnet tool install --global dotnet-trace

# Collect 30-second trace
dotnet-trace collect --process-id <PID> --duration 00:00:30

# Analyzes:
# - Method execution times
# - GC pauses
# - Memory allocation
# - Thread behavior
```

### 3.3 Using dotnet-dump (Memory Snapshots)

Capture complete memory snapshot for analysis.

```powershell
# Install
dotnet tool install --global dotnet-dump

# Collect memory dump
dotnet-dump collect --process-id <PID>

# Analyzes in VS or with debugger:
# - Object allocations
# - Retained objects (leak candidates)
# - Memory segments
# - Pinned objects
```

---

## 4. Memory Leak Detection

### 4.1 Leak Indicators

**Leak symptoms**:
1. **Linear memory growth** over time without recovery
2. **Memory not returning to baseline** after load ends
3. **Continuous GC collections** without freeing memory
4. **"Handle leak"** - handle count continuously increases

### 4.2 Leak Detection Procedure

#### Step 1: Establish Baseline

```powershell
# Stop the application
# Clear system cache
# Restart application
# Wait 2 minutes for stabilization

# Record baseline memory (MB)
baseline = [Current Private Bytes in Performance Monitor]
```

#### Step 2: Generate Load

```powershell
# Run sustained load test
k6 run load-test.js --duration 30m --vus 25 --out json=results.json

# Monitor memory in Performance Monitor during test
```

#### Step 3: Analyze Memory Growth

```powershell
# Export Performance Monitor data to CSV
# Open in Excel
# Create scatter plot: Time vs Private Bytes

# Analyze trend:
# - If linear: Memory Leak Likely
# - If logarithmic (curve flattens): Normal GC behavior
# - If flat: No leak
```

#### Step 4: Memory Recovery Test

```powershell
# Stop load test
# Wait 5 minutes
# Check if memory returns to baseline ±10%

# Healthy behavior:
# Memory should drop 70-80% after load stops
# Should stabilize near baseline within 2-3 minutes

# Leak behavior:
# Memory remains elevated
# Does not return to baseline
```

### 4.3 Diagnosing Leak Sources

If leak is detected:

#### Using Memory Profiler (JetBrains dotMemory)

```powershell
# Profile only if advanced analysis needed
# Expensive tool but excellent for leak diagnosis
# Can identify exact object allocations causing growth

# Alternative: Use Windows Task Manager/Resource Monitor
# Identify which DLL/assembly is consuming extra memory
```

#### Using ETW + WPA (Windows Performance Analyzer)

```powershell
# Capture memory allocation trace
PerfView.exe /NoGui /CollectTimeout:600 /KernelEvents:Memory /HeapSnapshot:Clr collect

# Open in Windows Performance Analyzer:
# 1. Memory > Virtual Allocs
# 2. Group by: Stack > Module > Function
# 3. Identify which code is allocating leaking memory
# 4. Look for:
#    - Event handlers not unsubscribed
#    - Caches that grow unbounded
#    - Static collections that accumulate
#    - Timers not disposed
```

### 4.4 Common Leak Patterns in .NET

**Pattern 1: Event Subscription Leak**
```csharp
// BAD - Event never unsubscribed (leak)
public void SubscribeToEvent()
{
    _service.OnValueChanged += HandleValueChanged;
    // HandleValueChanged is never unsubscribed
    // If service lives longer than this object, leak occurs
}

// GOOD - Event properly unsubscribed
public void SubscribeToEvent()
{
    _service.OnValueChanged += HandleValueChanged;
}

public void Cleanup()
{
    _service.OnValueChanged -= HandleValueChanged;
}
```

**Pattern 2: Static Cache Leak**
```csharp
// BAD - Unbounded static cache (leak)
private static Dictionary<string, object> _cache = new();

public void CacheValue(string key, object value)
{
    _cache[key] = value;  // Never removed, grows forever
}

// GOOD - Bounded cache with eviction
private static MemoryCache _cache = new(new MemoryCacheOptions 
{ 
    SizeLimit = 100 * 1024 * 1024  // 100 MB limit
});
```

**Pattern 3: Timer Not Disposed**
```csharp
// BAD - Timer leak
private Timer _timer;

public void StartTimer()
{
    _timer = new Timer(TimerCallback, null, 1000, 1000);
    // Timer never disposed, keeps references alive
}

// GOOD - Timer properly disposed
public void Cleanup()
{
    _timer?.Dispose();
}
```

**Pattern 4: Registrar Leak**
```csharp
// BAD - Autofac component leak
builder.Register<IMyService>(x => 
    new MyService(anotherDependency)
).SingleInstance();  // If anotherDependency holds references, leak

// GOOD - Proper lifecycle
builder.Register<IMyService>(x => 
    new MyService(x.Resolve<IAnotherDependency>())
).InstancePerLifetimeScope();  // Released with scope
```

---

## 5. GC Pause Analysis

### 5.1 Understanding GC Pauses

**What are GC pauses?**
- Stop-the-world events where all threads pause
- Runtime collects unreachable objects
- .NET 8 uses Background GC (reduces pause time)

**Measuring pauses**:

```powershell
# View GC events in Performance Monitor
# Counter: .NET CLR Memory > % Time in GC

# Healthy behavior:
# < 5% time in GC (most application time spent in user code)

# If > 20% time in GC:
# - Consider reducing allocations
# - Check for memory pressure
# - Verify caches not too large
```

### 5.2 GC Configuration for .NET 8

```csharp
// In Program.cs or appsettings.json
// Optimize GC for different scenarios

// For server application (nopCommerce):
{
  "System.GC.Server": true,           // Server GC (default for ASP.NET)
  "System.GC.Concurrent": true,       // Concurrent GC (default)
  "System.GC.RetainVM": true,         // Retain freed memory (prevent fragmentation)
  "System.GC.HeapCount": 0,           // Use 1 heap per processor
  "System.GC.HeapAffinitizeMask": 0   // Affinitize heaps to processors
}
```

### 5.3 Reducing GC Pressure

**1. Reduce allocations**:
```csharp
// BAD - Allocates new object each call
public List<Item> GetItems()
{
    return items.Where(x => x.Active).ToList();  // New list allocation
}

// GOOD - Reuse collection
private List<Item> _tempList = new();
public List<Item> GetItems()
{
    _tempList.Clear();
    foreach (var item in items)
        if (item.Active) _tempList.Add(item);
    return _tempList;
}
```

**2. Use object pools**:
```csharp
// For expensive objects (strings, arrays, etc.)
private static ArrayPool<byte> _bufferPool = ArrayPool<byte>.Shared;

public void ProcessData(byte[] input)
{
    byte[] buffer = _bufferPool.Rent(input.Length);
    try
    {
        // Use buffer
    }
    finally
    {
        _bufferPool.Return(buffer);
    }
}
```

**3. Use stack allocation**:
```csharp
// For small data structures
public void ProcessSmall()
{
    Span<byte> buffer = stackalloc byte[256];  // Stack, not heap
    // Use buffer
}
```

---

## 6. Profiling Results Interpretation

### 6.1 Memory Baseline Interpretation

**Healthy baseline (idle application)**:
```
.NET Framework 4.5.1: 400-700 MB
.NET 8: 200-400 MB
(Improvement factor: 1.5-2x smaller footprint)
```

**Components of baseline memory**:
- Runtime: ~50-100 MB (.NET runtime, GC structures)
- Loaded assemblies: ~50-150 MB (all DLLs in bin folder)
- Static data: ~50-100 MB (configuration, cached metadata)
- Framework objects: ~50-100 MB (shared objects)

### 6.2 Memory Under Load Interpretation

**Expected growth pattern**:
```
Baseline: 300 MB
At 10 VUs: 350 MB (+50 MB)
At 25 VUs: 450 MB (+150 MB)
At 50 VUs: 600 MB (+300 MB)
At 100 VUs: 800 MB (+500 MB) - starting to stress

Pattern: Logarithmic growth (each doubling of load = smaller MB increase)
Indicator: System is handling load efficiently
```

**Warning pattern** (indicates potential issue):
```
Baseline: 300 MB
At 10 VUs: 350 MB (+50 MB)
At 25 VUs: 500 MB (+200 MB)   <- Steeper growth
At 50 VUs: 900 MB (+400 MB)   <- Linear growth (concerning)
At 100 VUs: 1400 MB (+500 MB) <- Continues linear (leak indicator)

Pattern: Linear growth instead of logarithmic
Indicator: Possible memory leak or cache issues
```

### 6.3 GC Pause Interpretation

**.NET Framework 4.5.1 typical pauses**:
```
Gen 0 pause: 5-15 ms
Gen 1 pause: 20-50 ms
Gen 2 pause: 50-150 ms
```

**.NET 8 typical pauses** (with background GC):
```
Gen 0 pause: 2-5 ms
Gen 1 pause: 5-20 ms
Gen 2 pause: 10-50 ms
(Improvement: 50-70% shorter pauses)
```

---

## 7. Comparison Between .NET Framework and .NET 8

### 7.1 Expected Differences

| Aspect | .NET Framework 4.5.1 | .NET 8 | Improvement |
|--------|----------------------|--------|-------------|
| **Baseline Memory** | 400-700 MB | 200-400 MB | 50% smaller |
| **GC Gen 0 Pause** | 5-15 ms | 2-5 ms | 60% faster |
| **GC Gen 2 Pause** | 50-150 ms | 10-50 ms | 67% faster |
| **Time in GC** | 3-8% | 1-3% | 60% less |
| **Allocation Speed** | Baseline | 1.5-2x faster | Faster allocation |
| **Memory Efficiency** | Baseline | 20-30% more efficient | Better utilization |

### 7.2 Side-by-Side Comparison

**Test: Sustained load (25 VUs for 10 minutes)**

```
.NET Framework 4.5.1:
- Start: 450 MB
- Peak: 850 MB
- End: 480 MB
- Growth rate: ~40 MB/min (initial), then stabilized
- GC events: Gen 2 collection every 30-45 seconds
- Time in GC: 6%

.NET 8:
- Start: 250 MB
- Peak: 550 MB
- End: 270 MB
- Growth rate: ~20 MB/min (initial), then stabilized
- GC events: Gen 2 collection every 60-90 seconds (less frequent)
- Time in GC: 2%

Comparison:
- .NET 8 starts with 44% less memory
- .NET 8 peaks with 35% less memory
- .NET 8 grows slower (20 MB/min vs 40 MB/min)
- .NET 8 GC is 3-4x less frequent
- .NET 8 spends 66% less time in GC
```

---

## 8. Troubleshooting Memory Issues

### 8.1 High Baseline Memory

**Symptoms**: Application uses 600+ MB even when idle

**Possible causes**:
1. Too many assemblies loaded
2. Large cache at startup
3. Excessive logging
4. Third-party library overhead

**Investigation steps**:
```powershell
# 1. Profile startup
dotnet-trace collect --process-id <PID> --duration 5

# 2. Check assembly count
dotnet-counters monitor --process-id <PID> | grep "Assembly Count"

# 3. Reduce plugins/features
# 4. Review startup code for large cache allocation
```

**Fix options**:
- Lazy-load plugins (load only when used)
- Reduce cache sizes
- Defer expensive operations

### 8.2 Memory Growing Over Time

**Symptoms**: Memory increases continuously during operation

**Possible causes**:
1. Memory leak (most likely)
2. Unbounded cache
3. Accumulating temporary objects
4. Static collection growing

**Investigation steps**:
```powershell
# 1. Run 1-hour sustained load test
# 2. Export memory data to CSV
# 3. Plot memory vs time
# 4. If linear growth: probable leak
# 5. Use memory profiler to identify source
```

**Temporary fix**:
- Restart application periodically
- Reduce cache retention period

**Permanent fix**:
- Implement cache eviction policy
- Fix event subscription leaks
- Dispose timers properly
- Limit static collections

### 8.3 Memory Spike on Requests

**Symptoms**: Memory jumps 100+ MB on large request

**Possible causes**:
1. Large collection allocation
2. Bulk operation memory usage
3. Image/file processing

**Investigation**:
```powershell
# Run request and profile:
dotnet-trace collect --process-id <PID> --events "System.Runtime:EventLevel=Informational:Keywords=0x4800"

# Check if memory is recovered:
# Healthy: Memory returns to baseline after GC
# Unhealthy: Memory retained after GC completes
```

---

## 9. Profiling Checklist

Before and during profiling:

- [ ] Close unnecessary applications
- [ ] Disable antivirus scanning (or whitelist)
- [ ] Set processor affinity (use specific cores)
- [ ] Record baseline metrics (no load)
- [ ] Document test scenario clearly
- [ ] Run test multiple times for consistency
- [ ] Export/save profiling data
- [ ] Analyze trends, not single data points
- [ ] Compare to previous baselines
- [ ] Document findings with supporting data

---

## 10. Tools Summary

| Tool | Best For | Ease of Use | Cost |
|------|----------|------------|------|
| Task Manager | Quick checks | Very Easy | Free |
| Performance Monitor | Real-time monitoring | Easy | Free |
| PerfView | Detailed ETW analysis | Moderate | Free |
| dotnet-counters | Real-time metrics | Easy | Free |
| dotnet-trace | Execution profiling | Moderate | Free |
| dotnet-dump | Memory dumps | Moderate | Free |
| dotMemory | Detailed leak diagnosis | Hard | Paid |
| Windows Performance Analyzer (WPA) | Advanced analysis | Hard | Free |

---

**Document Version**: 1.0
**Last Updated**: [Date]
