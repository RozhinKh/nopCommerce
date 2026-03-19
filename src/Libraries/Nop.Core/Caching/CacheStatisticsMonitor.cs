using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Nop.Core.Caching
{
    /// <summary>
    /// Cache statistics data class
    /// </summary>
    public class CacheStatistics
    {
        /// <summary>
        /// Total number of cache hits
        /// </summary>
        public long CacheHits { get; set; }

        /// <summary>
        /// Total number of cache misses
        /// </summary>
        public long CacheMisses { get; set; }

        /// <summary>
        /// Total number of cache sets
        /// </summary>
        public long CacheSets { get; set; }

        /// <summary>
        /// Total number of cache removes
        /// </summary>
        public long CacheRemoves { get; set; }

        /// <summary>
        /// Total cache size in bytes (approximate)
        /// </summary>
        public long EstimatedCacheSize { get; set; }

        /// <summary>
        /// Number of items currently in cache
        /// </summary>
        public int ItemCount { get; set; }

        /// <summary>
        /// Cache hit ratio (0.0 to 1.0)
        /// </summary>
        public double HitRatio
        {
            get
            {
                long total = CacheHits + CacheMisses;
                if (total == 0) return 0.0;
                return (double)CacheHits / total;
            }
        }

        /// <summary>
        /// Cache miss ratio (0.0 to 1.0)
        /// </summary>
        public double MissRatio
        {
            get
            {
                return 1.0 - HitRatio;
            }
        }

        /// <summary>
        /// Average cache item size in bytes
        /// </summary>
        public long AverageItemSize
        {
            get
            {
                if (ItemCount == 0) return 0;
                return EstimatedCacheSize / ItemCount;
            }
        }
    }

    /// <summary>
    /// Cache statistics per key
    /// </summary>
    public class KeyStatistics
    {
        /// <summary>
        /// Cache key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Number of hits for this key
        /// </summary>
        public long Hits { get; set; }

        /// <summary>
        /// Number of misses for this key
        /// </summary>
        public long Misses { get; set; }

        /// <summary>
        /// Hit ratio for this key
        /// </summary>
        public double HitRatio
        {
            get
            {
                long total = Hits + Misses;
                if (total == 0) return 0.0;
                return (double)Hits / total;
            }
        }

        /// <summary>
        /// Last access time
        /// </summary>
        public DateTime LastAccessTime { get; set; }

        /// <summary>
        /// Estimated size in bytes
        /// </summary>
        public long EstimatedSize { get; set; }
    }

    /// <summary>
    /// Cache statistics monitoring utility
    /// Tracks cache hit/miss rates and performance metrics
    /// </summary>
    public class CacheStatisticsMonitor
    {
        private long _hits = 0;
        private long _misses = 0;
        private long _sets = 0;
        private long _removes = 0;
        private long _estimatedSize = 0;

        private readonly ConcurrentDictionary<string, KeyStatistics> _keyStats = 
            new ConcurrentDictionary<string, KeyStatistics>();

        private readonly object _lockObject = new object();

        /// <summary>
        /// Record a cache hit
        /// </summary>
        public void RecordHit(string key)
        {
            lock (_lockObject)
            {
                _hits++;
            }

            UpdateKeyStatistics(key, isHit: true);
        }

        /// <summary>
        /// Record a cache miss
        /// </summary>
        public void RecordMiss(string key)
        {
            lock (_lockObject)
            {
                _misses++;
            }

            UpdateKeyStatistics(key, isHit: false);
        }

        /// <summary>
        /// Record a cache set operation
        /// </summary>
        public void RecordSet(string key, long estimatedSize)
        {
            lock (_lockObject)
            {
                _sets++;
                _estimatedSize += estimatedSize;
            }

            _keyStats.AddOrUpdate(key, 
                new KeyStatistics { Key = key, EstimatedSize = estimatedSize, LastAccessTime = DateTime.UtcNow },
                (k, existing) => 
                {
                    existing.LastAccessTime = DateTime.UtcNow;
                    existing.EstimatedSize = estimatedSize;
                    return existing;
                });
        }

        /// <summary>
        /// Record a cache remove operation
        /// </summary>
        public void RecordRemove(string key)
        {
            lock (_lockObject)
            {
                _removes++;
                if (_keyStats.TryGetValue(key, out var stats))
                {
                    _estimatedSize -= stats.EstimatedSize;
                }
            }

            _keyStats.TryRemove(key, out _);
        }

        /// <summary>
        /// Get overall cache statistics
        /// </summary>
        public CacheStatistics GetStatistics()
        {
            lock (_lockObject)
            {
                return new CacheStatistics
                {
                    CacheHits = _hits,
                    CacheMisses = _misses,
                    CacheSets = _sets,
                    CacheRemoves = _removes,
                    EstimatedCacheSize = _estimatedSize,
                    ItemCount = _keyStats.Count
                };
            }
        }

        /// <summary>
        /// Get statistics for a specific key
        /// </summary>
        public KeyStatistics GetKeyStatistics(string key)
        {
            return _keyStats.TryGetValue(key, out var stats) ? stats : null;
        }

        /// <summary>
        /// Get statistics for all keys
        /// </summary>
        public IEnumerable<KeyStatistics> GetAllKeyStatistics()
        {
            return _keyStats.Values.ToList();
        }

        /// <summary>
        /// Get top N keys by hit count
        /// </summary>
        public IEnumerable<KeyStatistics> GetTopKeysByHits(int count = 10)
        {
            return _keyStats.Values
                .OrderByDescending(s => s.Hits)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Get top N keys by size
        /// </summary>
        public IEnumerable<KeyStatistics> GetTopKeysBySize(int count = 10)
        {
            return _keyStats.Values
                .OrderByDescending(s => s.EstimatedSize)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Get statistics summary for reporting
        /// </summary>
        public string GetStatisticsSummary()
        {
            var stats = GetStatistics();
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("=== Cache Statistics Summary ===");
            sb.AppendLine($"Cache Hits: {stats.CacheHits}");
            sb.AppendLine($"Cache Misses: {stats.CacheMisses}");
            sb.AppendLine($"Hit Ratio: {stats.HitRatio:P2}");
            sb.AppendLine($"Cache Sets: {stats.CacheSets}");
            sb.AppendLine($"Cache Removes: {stats.CacheRemoves}");
            sb.AppendLine($"Items in Cache: {stats.ItemCount}");
            sb.AppendLine($"Estimated Cache Size: {FormatBytes(stats.EstimatedCacheSize)}");
            sb.AppendLine($"Average Item Size: {FormatBytes(stats.AverageItemSize)}");

            return sb.ToString();
        }

        /// <summary>
        /// Reset all statistics
        /// </summary>
        public void Reset()
        {
            lock (_lockObject)
            {
                _hits = 0;
                _misses = 0;
                _sets = 0;
                _removes = 0;
                _estimatedSize = 0;
            }

            _keyStats.Clear();
        }

        /// <summary>
        /// Clear statistics for a specific key
        /// </summary>
        public void ClearKeyStatistics(string key)
        {
            _keyStats.TryRemove(key, out _);
        }

        /// <summary>
        /// Helper method to update key-level statistics
        /// </summary>
        private void UpdateKeyStatistics(string key, bool isHit)
        {
            _keyStats.AddOrUpdate(key,
                new KeyStatistics { Key = key, Hits = isHit ? 1 : 0, Misses = isHit ? 0 : 1, LastAccessTime = DateTime.UtcNow },
                (k, existing) =>
                {
                    if (isHit)
                        existing.Hits++;
                    else
                        existing.Misses++;
                    existing.LastAccessTime = DateTime.UtcNow;
                    return existing;
                });
        }

        /// <summary>
        /// Format bytes to human-readable format
        /// </summary>
        private string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }

    /// <summary>
    /// Decorator for ICacheManager that tracks statistics
    /// </summary>
    public class CacheStatisticsDecorator : ICacheManager
    {
        private readonly ICacheManager _innerCacheManager;
        private readonly CacheStatisticsMonitor _monitor;

        public CacheStatisticsDecorator(ICacheManager cacheManager, CacheStatisticsMonitor monitor = null)
        {
            _innerCacheManager = cacheManager ?? throw new ArgumentNullException(nameof(cacheManager));
            _monitor = monitor ?? new CacheStatisticsMonitor();
        }

        public CacheStatisticsMonitor Monitor => _monitor;

        public T Get<T>(string key)
        {
            var result = _innerCacheManager.Get<T>(key);
            
            if (result != null && !Equals(result, default(T)))
            {
                _monitor.RecordHit(key);
            }
            else
            {
                _monitor.RecordMiss(key);
            }

            return result;
        }

        public void Set(string key, object data, int cacheTime)
        {
            var estimatedSize = EstimateObjectSize(data);
            _monitor.RecordSet(key, estimatedSize);
            _innerCacheManager.Set(key, data, cacheTime);
        }

        public bool IsSet(string key)
        {
            return _innerCacheManager.IsSet(key);
        }

        public void Remove(string key)
        {
            _monitor.RecordRemove(key);
            _innerCacheManager.Remove(key);
        }

        public void RemoveByPattern(string pattern)
        {
            _innerCacheManager.RemoveByPattern(pattern);
        }

        public void Clear()
        {
            _monitor.Reset();
            _innerCacheManager.Clear();
        }

        public void Dispose()
        {
            _innerCacheManager?.Dispose();
        }

        private long EstimateObjectSize(object obj)
        {
            if (obj == null) return 0;
            
            try
            {
                // Simple estimation based on type
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
                return System.Text.Encoding.UTF8.GetByteCount(json);
            }
            catch
            {
                return 0;
            }
        }
    }
}
