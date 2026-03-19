using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Nop.Tests
{
    /// <summary>
    /// Performance testing tool for measuring application startup time, response times, and memory usage.
    /// This tool provides automated benchmarking capabilities for the nopCommerce application.
    /// 
    /// Usage Example:
    /// var tester = new PerformanceTester("http://localhost:5000");
    /// var results = await tester.MeasureResponseTimeAsync("/", iterations: 10);
    /// Console.WriteLine($"Average: {results.AverageMilliseconds}ms");
    /// </summary>
    public class PerformanceTester
    {
        private readonly string _baseUrl;
        private readonly HttpClient _httpClient;
        private readonly ILogger<PerformanceTester> _logger;

        public PerformanceTester(string baseUrl, HttpClient httpClient = null)
        {
            _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
            _httpClient = httpClient ?? new HttpClient(new HttpClientHandler 
            { 
                AllowAutoRedirect = true,
                UseCookies = true 
            });
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /// <summary>
        /// Measures response time for a given URL across multiple iterations.
        /// </summary>
        /// <param name="url">Relative URL to test (e.g., "/" or "/search")</param>
        /// <param name="iterations">Number of requests to make</param>
        /// <param name="warmupIterations">Number of warm-up requests (not counted in results)</param>
        /// <returns>Response time statistics</returns>
        public async Task<ResponseTimeResult> MeasureResponseTimeAsync(
            string url,
            int iterations = 10,
            int warmupIterations = 2)
        {
            var fullUrl = new Uri(new Uri(_baseUrl), url).ToString();
            var responseTimes = new List<long>();

            // Perform warm-up iterations
            for (int i = 0; i < warmupIterations; i++)
            {
                try
                {
                    await _httpClient.GetAsync(fullUrl);
                }
                catch { /* Ignore warm-up errors */ }
            }

            // Perform actual test iterations
            for (int i = 0; i < iterations; i++)
            {
                try
                {
                    var stopwatch = Stopwatch.StartNew();
                    var response = await _httpClient.GetAsync(fullUrl);
                    stopwatch.Stop();

                    if (response.IsSuccessStatusCode)
                    {
                        responseTimes.Add(stopwatch.ElapsedMilliseconds);
                    }
                }
                catch (Exception ex)
                {
                    throw new PerformanceTestException(
                        $"Request to {fullUrl} failed on iteration {i + 1}", ex);
                }
            }

            return new ResponseTimeResult(responseTimes, url);
        }

        /// <summary>
        /// Measures application startup time by polling for first successful response.
        /// </summary>
        /// <param name="maxWaitSeconds">Maximum time to wait for application to start</param>
        /// <param name="pollIntervalMs">Interval between polling attempts</param>
        /// <returns>Startup time in milliseconds, or null if timeout</returns>
        public async Task<long?> MeasureStartupTimeAsync(int maxWaitSeconds = 30, int pollIntervalMs = 100)
        {
            var fullUrl = new Uri(new Uri(_baseUrl), "/").ToString();
            var startTime = DateTime.UtcNow;
            var timeout = TimeSpan.FromSeconds(maxWaitSeconds);

            while (DateTime.UtcNow - startTime < timeout)
            {
                try
                {
                    var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(5));
                    var response = await _httpClient.GetAsync(fullUrl, 
                        System.Net.HttpCompletionOption.ResponseContentRead, 
                        cts.Token);

                    if (response.IsSuccessStatusCode)
                    {
                        var elapsed = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
                        return elapsed;
                    }
                }
                catch (Exception ex) when (!(ex is OperationCanceledException))
                {
                    // Not yet ready, continue polling
                }

                await Task.Delay(pollIntervalMs);
            }

            return null; // Timeout
        }

        /// <summary>
        /// Measures concurrent request performance under load.
        /// </summary>
        /// <param name="url">URL to test</param>
        /// <param name="concurrentRequests">Number of concurrent requests</param>
        /// <param name="requestsPerClient">Number of requests each client makes</param>
        /// <returns>Load test results</returns>
        public async Task<LoadTestResult> MeasureLoadAsync(
            string url,
            int concurrentRequests = 10,
            int requestsPerClient = 10)
        {
            var fullUrl = new Uri(new Uri(_baseUrl), url).ToString();
            var startTime = DateTime.UtcNow;
            var successCount = 0;
            var errorCount = 0;
            var responseTimes = new List<long>();
            var tasks = new List<Task>();

            // Create concurrent tasks
            for (int i = 0; i < concurrentRequests; i++)
            {
                var task = Task.Run(async () =>
                {
                    for (int j = 0; j < requestsPerClient; j++)
                    {
                        try
                        {
                            var stopwatch = Stopwatch.StartNew();
                            var response = await _httpClient.GetAsync(fullUrl);
                            stopwatch.Stop();

                            if (response.IsSuccessStatusCode)
                            {
                                lock (responseTimes)
                                {
                                    responseTimes.Add(stopwatch.ElapsedMilliseconds);
                                    successCount++;
                                }
                            }
                            else
                            {
                                errorCount++;
                            }
                        }
                        catch
                        {
                            errorCount++;
                        }
                    }
                });

                tasks.Add(task);
            }

            // Wait for all tasks to complete
            await Task.WhenAll(tasks);

            var totalTime = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
            var totalRequests = successCount + errorCount;
            var throughput = totalRequests > 0 ? (totalRequests * 1000.0) / totalTime : 0;

            return new LoadTestResult(
                url,
                concurrentRequests,
                requestsPerClient,
                successCount,
                errorCount,
                responseTimes,
                totalTime,
                throughput);
        }

        /// <summary>
        /// Measures memory usage of the application process.
        /// </summary>
        /// <param name="processName">Process name (e.g., "dotnet", "Kestrel", "w3wp")</param>
        /// <returns>Memory usage in MB</returns>
        public double GetMemoryUsage(string processName = "dotnet")
        {
            try
            {
                var process = Process.GetProcessesByName(processName).FirstOrDefault();
                if (process == null)
                    return 0;

                return process.WorkingSet64 / (1024.0 * 1024.0); // Convert to MB
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Profiles memory usage over time during a test.
        /// </summary>
        /// <param name="testAsync">Async test function to execute</param>
        /// <param name="processName">Process name to monitor</param>
        /// <param name="samplingIntervalMs">Memory sampling interval in milliseconds</param>
        /// <returns>Memory profile data</returns>
        public async Task<MemoryProfile> ProfileMemoryAsync(
            Func<Task> testAsync,
            string processName = "dotnet",
            int samplingIntervalMs = 500)
        {
            var profile = new MemoryProfile { ProcessName = processName };
            var samplingTask = Task.Run(async () =>
            {
                while (!profile.IsComplete)
                {
                    var memory = GetMemoryUsage(processName);
                    if (memory > 0)
                    {
                        profile.MemorySamples.Add(new MemorySample
                        {
                            Timestamp = DateTime.UtcNow,
                            MemoryMb = memory
                        });
                    }
                    await Task.Delay(samplingIntervalMs);
                }
            });

            var startMemory = GetMemoryUsage(processName);
            var testStartTime = DateTime.UtcNow;

            try
            {
                await testAsync();
            }
            finally
            {
                profile.IsComplete = true;
                await samplingTask;
            }

            var endMemory = GetMemoryUsage(processName);

            profile.StartMemoryMb = startMemory;
            profile.EndMemoryMb = endMemory;
            profile.DurationMs = (long)(DateTime.UtcNow - testStartTime).TotalMilliseconds;

            return profile;
        }
    }

    /// <summary>
    /// Represents response time statistics for a single URL test.
    /// </summary>
    public class ResponseTimeResult
    {
        private readonly List<long> _responseTimes;

        public string Url { get; }
        public int SampleSize { get; }
        public long MinMilliseconds { get; }
        public long MaxMilliseconds { get; }
        public double AverageMilliseconds { get; }
        public long MedianMilliseconds { get; }
        public long P95Milliseconds { get; }
        public long P99Milliseconds { get; }
        public double StandardDeviationMilliseconds { get; }

        public ResponseTimeResult(List<long> responseTimes, string url)
        {
            _responseTimes = responseTimes ?? throw new ArgumentNullException(nameof(responseTimes));
            Url = url;
            SampleSize = responseTimes.Count;

            if (responseTimes.Count == 0)
            {
                throw new InvalidOperationException("No response times collected");
            }

            var sorted = responseTimes.OrderBy(x => x).ToList();

            MinMilliseconds = sorted.First();
            MaxMilliseconds = sorted.Last();
            AverageMilliseconds = responseTimes.Average();
            MedianMilliseconds = sorted[sorted.Count / 2];
            P95Milliseconds = sorted[(int)(sorted.Count * 0.95)];
            P99Milliseconds = sorted[(int)(sorted.Count * 0.99)];

            var mean = responseTimes.Average();
            StandardDeviationMilliseconds = Math.Sqrt(
                responseTimes.Sum(x => Math.Pow(x - mean, 2)) / responseTimes.Count);
        }

        public override string ToString()
        {
            return $@"Response Time Results for {Url}
Samples: {SampleSize}
Min: {MinMilliseconds}ms
Max: {MaxMilliseconds}ms
Average: {AverageMilliseconds:F2}ms
Median: {MedianMilliseconds}ms
P95: {P95Milliseconds}ms
P99: {P99Milliseconds}ms
StdDev: {StandardDeviationMilliseconds:F2}ms";
        }
    }

    /// <summary>
    /// Represents load testing results with concurrency.
    /// </summary>
    public class LoadTestResult
    {
        private readonly List<long> _responseTimes;

        public string Url { get; }
        public int ConcurrentRequests { get; }
        public int RequestsPerClient { get; }
        public int SuccessCount { get; }
        public int ErrorCount { get; }
        public int TotalRequests { get; }
        public long DurationMs { get; }
        public double ThroughputReqPerSec { get; }
        public double ErrorRate { get; }
        public double AverageResponseTimeMs { get; }
        public long P95ResponseTimeMs { get; }
        public long P99ResponseTimeMs { get; }

        public LoadTestResult(
            string url,
            int concurrentRequests,
            int requestsPerClient,
            int successCount,
            int errorCount,
            List<long> responseTimes,
            long durationMs,
            double throughputReqPerSec)
        {
            Url = url;
            ConcurrentRequests = concurrentRequests;
            RequestsPerClient = requestsPerClient;
            SuccessCount = successCount;
            ErrorCount = errorCount;
            TotalRequests = successCount + errorCount;
            DurationMs = durationMs;
            ThroughputReqPerSec = throughputReqPerSec;
            ErrorRate = TotalRequests > 0 ? (double)errorCount / TotalRequests * 100 : 0;
            _responseTimes = responseTimes;

            if (responseTimes.Count > 0)
            {
                var sorted = responseTimes.OrderBy(x => x).ToList();
                AverageResponseTimeMs = responseTimes.Average();
                P95ResponseTimeMs = sorted[(int)(sorted.Count * 0.95)];
                P99ResponseTimeMs = sorted[(int)(sorted.Count * 0.99)];
            }
            else
            {
                AverageResponseTimeMs = 0;
                P95ResponseTimeMs = 0;
                P99ResponseTimeMs = 0;
            }
        }

        public override string ToString()
        {
            return $@"Load Test Results for {Url}
Concurrent Users: {ConcurrentRequests}
Requests per Client: {RequestsPerClient}
Total Requests: {TotalRequests}
Successful: {SuccessCount}
Errors: {ErrorCount}
Error Rate: {ErrorRate:F2}%
Duration: {DurationMs}ms
Throughput: {ThroughputReqPerSec:F2} req/sec
Avg Response Time: {AverageResponseTimeMs:F2}ms
P95 Response Time: {P95ResponseTimeMs}ms
P99 Response Time: {P99ResponseTimeMs}ms";
        }
    }

    /// <summary>
    /// Represents memory usage profile over time.
    /// </summary>
    public class MemoryProfile
    {
        public string ProcessName { get; set; }
        public double StartMemoryMb { get; set; }
        public double EndMemoryMb { get; set; }
        public long DurationMs { get; set; }
        public bool IsComplete { get; set; }
        public List<MemorySample> MemorySamples { get; } = new List<MemorySample>();

        public double PeakMemoryMb => MemorySamples.Any() ? MemorySamples.Max(x => x.MemoryMb) : 0;
        public double AverageMemoryMb => MemorySamples.Any() ? MemorySamples.Average(x => x.MemoryMb) : 0;
        public double MemoryGrowthMb => EndMemoryMb - StartMemoryMb;

        public override string ToString()
        {
            return $@"Memory Profile for {ProcessName}
Start Memory: {StartMemoryMb:F2}MB
End Memory: {EndMemoryMb:F2}MB
Peak Memory: {PeakMemoryMb:F2}MB
Average Memory: {AverageMemoryMb:F2}MB
Growth: {MemoryGrowthMb:F2}MB
Duration: {DurationMs}ms
Samples: {MemorySamples.Count}";
        }
    }

    /// <summary>
    /// Represents a single memory usage sample.
    /// </summary>
    public class MemorySample
    {
        public DateTime Timestamp { get; set; }
        public double MemoryMb { get; set; }
    }

    /// <summary>
    /// Exception thrown during performance testing.
    /// </summary>
    public class PerformanceTestException : Exception
    {
        public PerformanceTestException(string message) : base(message) { }
        public PerformanceTestException(string message, Exception innerException) 
            : base(message, innerException) { }
    }

    /// <summary>
    /// Placeholder logger interface for compatibility.
    /// </summary>
    public interface ILogger<T> { }
}
