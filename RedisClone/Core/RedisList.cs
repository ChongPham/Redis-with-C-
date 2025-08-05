using System.Collections.Concurrent;

namespace RedisClone.Core;

public class RedisList : IRedisValue
{
    private readonly List<string> _items;
    private readonly object _lock = new object();
    
    public string Type => "list";
    public DateTime? ExpiresAt { get; set; }
    public int Count 
    { 
        get 
        { 
            lock (_lock) 
            { 
                return _items.Count; 
            } 
        } 
    }

    public RedisList()
    {
        _items = new List<string>();
    }

    public int LeftPush(params string[] values)
    {
        lock (_lock)
        {
            foreach (var value in values)
            {
                _items.Insert(0, value);
            }
            return _items.Count;
        }
    }

    public int RightPush(params string[] values)
    {
        lock (_lock)
        {
            _items.AddRange(values);
            return _items.Count;
        }
    }

    public string? LeftPop()
    {
        lock (_lock)
        {
            if (_items.Count == 0) return null;
            var value = _items[0];
            _items.RemoveAt(0);
            return value;
        }
    }

    public string? RightPop()
    {
        lock (_lock)
        {
            if (_items.Count == 0) return null;
            var value = _items[_items.Count - 1];
            _items.RemoveAt(_items.Count - 1);
            return value;
        }
    }

    public string? Index(int index)
    {
        lock (_lock)
        {
            if (index < 0) index = _items.Count + index;
            if (index < 0 || index >= _items.Count) return null;
            return _items[index];
        }
    }

    public List<string> Range(int start, int stop)
    {
        lock (_lock)
        {
            if (start < 0) start = _items.Count + start;
            if (stop < 0) stop = _items.Count + stop;
            
            start = Math.Max(0, start);
            stop = Math.Min(_items.Count - 1, stop);
            
            if (start > stop || start >= _items.Count) return new List<string>();
            
            return _items.GetRange(start, stop - start + 1);
        }
    }
}