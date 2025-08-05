using System.Diagnostics;
using RedisClone.Core;
using Xunit;
using Xunit.Abstractions;

namespace RedisClone.Tests;

public class PerformanceTests
{
    private readonly ITestOutputHelper _output;

    public PerformanceTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void String_Operations_Performance_Test()
    {
        var db = new RedisDatabase();
        var stopwatch = new Stopwatch();
        const int iterations = 100000;

        // SET performance
        stopwatch.Start();
        for (int i = 0; i < iterations; i++)
        {
            db.Set($"key:{i}", $"value:{i}");
        }
        stopwatch.Stop();
        
        var setOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"SET Operations: {setOpsPerSecond:F0} ops/sec");
        
        // GET performance
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            db.Get($"key:{i}");
        }
        stopwatch.Stop();
        
        var getOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"GET Operations: {getOpsPerSecond:F0} ops/sec");
        
        // Performance assertions
        Assert.True(setOpsPerSecond > 10000, $"SET performance too low: {setOpsPerSecond:F0} ops/sec");
        Assert.True(getOpsPerSecond > 10000, $"GET performance too low: {getOpsPerSecond:F0} ops/sec");
    }

    [Fact]
    public void Hash_Operations_Performance_Test()
    {
        var db = new RedisDatabase();
        var stopwatch = new Stopwatch();
        const int iterations = 50000;

        // HSET performance
        stopwatch.Start();
        for (int i = 0; i < iterations; i++)
        {
            db.HSet($"hash:{i % 1000}", $"field:{i}", $"value:{i}");
        }
        stopwatch.Stop();
        
        var hsetOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"HSET Operations: {hsetOpsPerSecond:F0} ops/sec");
        
        // HGET performance
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            db.HGet($"hash:{i % 1000}", $"field:{i}");
        }
        stopwatch.Stop();
        
        var hgetOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"HGET Operations: {hgetOpsPerSecond:F0} ops/sec");
        
        Assert.True(hsetOpsPerSecond > 5000, $"HSET performance too low: {hsetOpsPerSecond:F0} ops/sec");
        Assert.True(hgetOpsPerSecond > 5000, $"HGET performance too low: {hgetOpsPerSecond:F0} ops/sec");
    }

    [Fact]
    public void List_Operations_Performance_Test()
    {
        var db = new RedisDatabase();
        var stopwatch = new Stopwatch();
        const int iterations = 50000;

        // LPUSH performance
        stopwatch.Start();
        for (int i = 0; i < iterations; i++)
        {
            db.LPush($"list:{i % 100}", $"item:{i}");
        }
        stopwatch.Stop();
        
        var lpushOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"LPUSH Operations: {lpushOpsPerSecond:F0} ops/sec");
        
        // LPOP performance
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            db.LPop($"list:{i % 100}");
        }
        stopwatch.Stop();
        
        var lpopOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"LPOP Operations: {lpopOpsPerSecond:F0} ops/sec");
        
        Assert.True(lpushOpsPerSecond > 5000, $"LPUSH performance too low: {lpushOpsPerSecond:F0} ops/sec");
        Assert.True(lpopOpsPerSecond > 5000, $"LPOP performance too low: {lpopOpsPerSecond:F0} ops/sec");
    }

    [Fact]
    public void Set_Operations_Performance_Test()
    {
        var db = new RedisDatabase();
        var stopwatch = new Stopwatch();
        const int iterations = 50000;

        // SADD performance
        stopwatch.Start();
        for (int i = 0; i < iterations; i++)
        {
            db.SAdd($"set:{i % 100}", $"member:{i}");
        }
        stopwatch.Stop();
        
        var saddOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"SADD Operations: {saddOpsPerSecond:F0} ops/sec");
        
        // SISMEMBER performance
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            db.SIsMember($"set:{i % 100}", $"member:{i}");
        }
        stopwatch.Stop();
        
        var sismemberOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"SISMEMBER Operations: {sismemberOpsPerSecond:F0} ops/sec");
        
        Assert.True(saddOpsPerSecond > 5000, $"SADD performance too low: {saddOpsPerSecond:F0} ops/sec");
        Assert.True(sismemberOpsPerSecond > 5000, $"SISMEMBER performance too low: {sismemberOpsPerSecond:F0} ops/sec");
    }

    [Fact]
    public void SortedSet_Operations_Performance_Test()
    {
        var db = new RedisDatabase();
        var stopwatch = new Stopwatch();
        const int iterations = 25000;
        var random = new Random(42); // Fixed seed for reproducible results

        // ZADD performance
        stopwatch.Start();
        for (int i = 0; i < iterations; i++)
        {
            db.ZAdd($"zset:{i % 50}", random.NextDouble() * 1000, $"member:{i}");
        }
        stopwatch.Stop();
        
        var zaddOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"ZADD Operations: {zaddOpsPerSecond:F0} ops/sec");
        
        // ZSCORE performance
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            db.ZScore($"zset:{i % 50}", $"member:{i}");
        }
        stopwatch.Stop();
        
        var zscoreOpsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"ZSCORE Operations: {zscoreOpsPerSecond:F0} ops/sec");
        
        Assert.True(zaddOpsPerSecond > 2000, $"ZADD performance too low: {zaddOpsPerSecond:F0} ops/sec");
        Assert.True(zscoreOpsPerSecond > 2000, $"ZSCORE performance too low: {zscoreOpsPerSecond:F0} ops/sec");
    }

    [Fact]
    public void Concurrent_Operations_Performance_Test()
    {
        var db = new RedisDatabase();
        const int threadsCount = 10;
        const int operationsPerThread = 10000;
        var stopwatch = new Stopwatch();

        stopwatch.Start();
        
        var tasks = new Task[threadsCount];
        for (int t = 0; t < threadsCount; t++)
        {
            int threadId = t;
            tasks[t] = Task.Run(() =>
            {
                for (int i = 0; i < operationsPerThread; i++)
                {
                    var key = $"thread:{threadId}:key:{i}";
                    var value = $"value:{i}";
                    
                    db.Set(key, value);
                    db.Get(key);
                }
            });
        }
        
        Task.WaitAll(tasks);
        stopwatch.Stop();
        
        var totalOperations = threadsCount * operationsPerThread * 2; // SET + GET
        var opsPerSecond = totalOperations / stopwatch.Elapsed.TotalSeconds;
        
        _output.WriteLine($"Concurrent Operations: {opsPerSecond:F0} ops/sec across {threadsCount} threads");
        _output.WriteLine($"Total operations: {totalOperations:N0} in {stopwatch.ElapsedMilliseconds:N0}ms");
        
        Assert.True(opsPerSecond > 10000, $"Concurrent performance too low: {opsPerSecond:F0} ops/sec");
    }

    [Fact]
    public void Memory_Usage_Test()
    {
        var db = new RedisDatabase();
        const int itemsCount = 100000;
        
        // Measure initial memory
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var initialMemory = GC.GetTotalMemory(false);
        
        // Add data
        for (int i = 0; i < itemsCount; i++)
        {
            db.Set($"memory_test:{i}", $"value_with_some_content_to_measure_memory_usage_{i}");
        }
        
        // Measure memory after adding data
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var memoryAfterAdd = GC.GetTotalMemory(false);
        
        var memoryUsed = memoryAfterAdd - initialMemory;
        var memoryPerItem = memoryUsed / (double)itemsCount;
        
        _output.WriteLine($"Memory used for {itemsCount:N0} items: {memoryUsed / 1024 / 1024:F2} MB");
        _output.WriteLine($"Memory per item: {memoryPerItem:F2} bytes");
        
        // Clean up
        db.FlushAll();
        
        // Measure memory after cleanup
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var memoryAfterCleanup = GC.GetTotalMemory(false);
        
        _output.WriteLine($"Memory after cleanup: {(memoryAfterCleanup - initialMemory) / 1024 / 1024:F2} MB");
        
        // Memory per item should be reasonable (less than 500 bytes per item for this test)
        Assert.True(memoryPerItem < 500, $"Memory usage too high: {memoryPerItem:F2} bytes per item");
    }

    [Fact]
    public void Expiration_Performance_Test()
    {
        var db = new RedisDatabase();
        const int itemsCount = 10000;
        var stopwatch = new Stopwatch();
        
        // Set items with short expiration
        stopwatch.Start();
        for (int i = 0; i < itemsCount; i++)
        {
            db.Set($"expire_test:{i}", $"value:{i}", TimeSpan.FromMilliseconds(100));
        }
        stopwatch.Stop();
        
        var setWithExpirationOps = itemsCount / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"SET with expiration: {setWithExpirationOps:F0} ops/sec");
        
        // Wait for expiration
        Thread.Sleep(200);
        
        // Verify items are expired
        stopwatch.Restart();
        int expiredCount = 0;
        for (int i = 0; i < itemsCount; i++)
        {
            if (db.Get($"expire_test:{i}") == null)
            {
                expiredCount++;
            }
        }
        stopwatch.Stop();
        
        var checkExpirationOps = itemsCount / stopwatch.Elapsed.TotalSeconds;
        _output.WriteLine($"Check expiration: {checkExpirationOps:F0} ops/sec");
        _output.WriteLine($"Expired items: {expiredCount}/{itemsCount}");
        
        Assert.True(setWithExpirationOps > 5000, $"SET with expiration performance too low: {setWithExpirationOps:F0} ops/sec");
        Assert.True(expiredCount >= itemsCount * 0.9, $"Not enough items expired: {expiredCount}/{itemsCount}");
    }
}