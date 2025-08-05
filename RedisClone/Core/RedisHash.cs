using System.Collections.Concurrent;

namespace RedisClone.Core;

public class RedisHash : IRedisValue
{
    private readonly ConcurrentDictionary<string, string> _fields;
    
    public string Type => "hash";
    public DateTime? ExpiresAt { get; set; }
    public IEnumerable<string> Keys => _fields.Keys;
    public IEnumerable<string> Values => _fields.Values;
    public int Count => _fields.Count;

    public RedisHash()
    {
        _fields = new ConcurrentDictionary<string, string>();
    }

    public bool Set(string field, string value)
    {
        _fields[field] = value;
        return true;
    }

    public string? Get(string field)
    {
        return _fields.TryGetValue(field, out var value) ? value : null;
    }

    public bool Delete(string field)
    {
        return _fields.TryRemove(field, out _);
    }

    public bool Exists(string field)
    {
        return _fields.ContainsKey(field);
    }

    public Dictionary<string, string> GetAll()
    {
        return new Dictionary<string, string>(_fields);
    }
}