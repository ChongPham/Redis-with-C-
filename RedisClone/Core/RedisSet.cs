using System.Collections.Concurrent;

namespace RedisClone.Core;

public class RedisSet : IRedisValue
{
    private readonly ConcurrentDictionary<string, byte> _members;
    
    public string Type => "set";
    public DateTime? ExpiresAt { get; set; }
    public int Count => _members.Count;
    public IEnumerable<string> Members => _members.Keys;

    public RedisSet()
    {
        _members = new ConcurrentDictionary<string, byte>();
    }

    public bool Add(string member)
    {
        return _members.TryAdd(member, 0);
    }

    public int Add(params string[] members)
    {
        int added = 0;
        foreach (var member in members)
        {
            if (Add(member)) added++;
        }
        return added;
    }

    public bool Remove(string member)
    {
        return _members.TryRemove(member, out _);
    }

    public int Remove(params string[] members)
    {
        int removed = 0;
        foreach (var member in members)
        {
            if (Remove(member)) removed++;
        }
        return removed;
    }

    public bool Contains(string member)
    {
        return _members.ContainsKey(member);
    }

    public List<string> ToList()
    {
        return new List<string>(_members.Keys);
    }

    public RedisSet Union(RedisSet other)
    {
        var result = new RedisSet();
        foreach (var member in _members.Keys)
        {
            result.Add(member);
        }
        foreach (var member in other._members.Keys)
        {
            result.Add(member);
        }
        return result;
    }

    public RedisSet Intersect(RedisSet other)
    {
        var result = new RedisSet();
        foreach (var member in _members.Keys)
        {
            if (other.Contains(member))
            {
                result.Add(member);
            }
        }
        return result;
    }

    public RedisSet Difference(RedisSet other)
    {
        var result = new RedisSet();
        foreach (var member in _members.Keys)
        {
            if (!other.Contains(member))
            {
                result.Add(member);
            }
        }
        return result;
    }
}