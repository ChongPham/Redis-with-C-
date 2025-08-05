using System.Collections.Concurrent;
using System.Timers;

namespace RedisClone.Core;

public class RedisDatabase
{
    private readonly ConcurrentDictionary<string, IRedisValue> _data;
    private readonly System.Timers.Timer _expirationTimer;
    private readonly object _lockObject = new object();

    public RedisDatabase()
    {
        _data = new ConcurrentDictionary<string, IRedisValue>();
        _expirationTimer = new System.Timers.Timer(1000); // Check every second
        _expirationTimer.Elapsed += CleanupExpiredKeys;
        _expirationTimer.Start();
    }

    private void CleanupExpiredKeys(object? sender, ElapsedEventArgs e)
    {
        var expiredKeys = new List<string>();
        
        foreach (var kvp in _data)
        {
            if (kvp.Value.IsExpired)
            {
                expiredKeys.Add(kvp.Key);
            }
        }
        
        foreach (var key in expiredKeys)
        {
            _data.TryRemove(key, out _);
        }
    }

    // String operations
    public bool Set(string key, string value, TimeSpan? expireIn = null)
    {
        var redisString = new RedisString(value);
        if (expireIn.HasValue)
        {
            redisString.ExpiresAt = DateTime.UtcNow.Add(expireIn.Value);
        }
        
        _data[key] = redisString;
        return true;
    }

    public string? Get(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired)
        {
            if (value is RedisString str)
            {
                return str.Value;
            }
        }
        return null;
    }

    // Hash operations
    public bool HSet(string key, string field, string value)
    {
        var hash = GetOrCreateHash(key);
        return hash.Set(field, value);
    }

    public string? HGet(string key, string field)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisHash hash)
        {
            return hash.Get(field);
        }
        return null;
    }

    public bool HDel(string key, string field)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisHash hash)
        {
            return hash.Delete(field);
        }
        return false;
    }

    public Dictionary<string, string>? HGetAll(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisHash hash)
        {
            return hash.GetAll();
        }
        return null;
    }

    // List operations
    public int LPush(string key, params string[] values)
    {
        var list = GetOrCreateList(key);
        return list.LeftPush(values);
    }

    public int RPush(string key, params string[] values)
    {
        var list = GetOrCreateList(key);
        return list.RightPush(values);
    }

    public string? LPop(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisList list)
        {
            return list.LeftPop();
        }
        return null;
    }

    public string? RPop(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisList list)
        {
            return list.RightPop();
        }
        return null;
    }

    public List<string>? LRange(string key, int start, int stop)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisList list)
        {
            return list.Range(start, stop);
        }
        return null;
    }

    // Set operations
    public int SAdd(string key, params string[] members)
    {
        var set = GetOrCreateSet(key);
        return set.Add(members);
    }

    public int SRem(string key, params string[] members)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisSet set)
        {
            return set.Remove(members);
        }
        return 0;
    }

    public bool SIsMember(string key, string member)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisSet set)
        {
            return set.Contains(member);
        }
        return false;
    }

    public List<string>? SMembers(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisSet set)
        {
            return set.ToList();
        }
        return null;
    }

    // Sorted Set operations
    public bool ZAdd(string key, double score, string member)
    {
        var sortedSet = GetOrCreateSortedSet(key);
        return sortedSet.Add(score, member);
    }

    public bool ZRem(string key, string member)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisSortedSet sortedSet)
        {
            return sortedSet.Remove(member);
        }
        return false;
    }

    public double? ZScore(string key, string member)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisSortedSet sortedSet)
        {
            return sortedSet.Score(member);
        }
        return null;
    }

    public List<string>? ZRange(string key, int start, int stop)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired && value is RedisSortedSet sortedSet)
        {
            return sortedSet.Range(start, stop);
        }
        return null;
    }

    // Generic operations
    public bool Del(string key)
    {
        return _data.TryRemove(key, out _);
    }

    public bool Exists(string key)
    {
        return _data.TryGetValue(key, out var value) && !value.IsExpired;
    }

    public bool Expire(string key, TimeSpan expireIn)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired)
        {
            value.ExpiresAt = DateTime.UtcNow.Add(expireIn);
            return true;
        }
        return false;
    }

    public long TTL(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired)
        {
            if (value.ExpiresAt.HasValue)
            {
                var remaining = value.ExpiresAt.Value - DateTime.UtcNow;
                return remaining.TotalSeconds > 0 ? (long)remaining.TotalSeconds : -2;
            }
            return -1; // No expiration
        }
        return -2; // Key doesn't exist
    }

    public string? Type(string key)
    {
        if (_data.TryGetValue(key, out var value) && !value.IsExpired)
        {
            return value.Type;
        }
        return null;
    }

    public List<string> Keys(string pattern = "*")
    {
        var keys = new List<string>();
        foreach (var kvp in _data)
        {
            if (!kvp.Value.IsExpired)
            {
                if (pattern == "*" || kvp.Key.Contains(pattern.Replace("*", "")))
                {
                    keys.Add(kvp.Key);
                }
            }
        }
        return keys;
    }

    public void FlushAll()
    {
        _data.Clear();
    }

    // Helper methods
    private RedisHash GetOrCreateHash(string key)
    {
        return (RedisHash)_data.GetOrAdd(key, _ => new RedisHash());
    }

    private RedisList GetOrCreateList(string key)
    {
        return (RedisList)_data.GetOrAdd(key, _ => new RedisList());
    }

    private RedisSet GetOrCreateSet(string key)
    {
        return (RedisSet)_data.GetOrAdd(key, _ => new RedisSet());
    }

    private RedisSortedSet GetOrCreateSortedSet(string key)
    {
        return (RedisSortedSet)_data.GetOrAdd(key, _ => new RedisSortedSet());
    }

    public void Dispose()
    {
        _expirationTimer?.Stop();
        _expirationTimer?.Dispose();
    }
}