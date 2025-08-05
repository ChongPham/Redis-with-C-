using System.Collections.Concurrent;

namespace RedisClone.Core;

public class RedisSortedSet : IRedisValue
{
    private readonly SortedDictionary<double, HashSet<string>> _scoreToMembers;
    private readonly ConcurrentDictionary<string, double> _memberToScore;
    
    public string Type => "zset";
    public DateTime? ExpiresAt { get; set; }
    public int Count => _memberToScore.Count;

    public RedisSortedSet()
    {
        _scoreToMembers = new SortedDictionary<double, HashSet<string>>();
        _memberToScore = new ConcurrentDictionary<string, double>();
    }

    public bool Add(double score, string member)
    {
        lock (_scoreToMembers)
        {
            if (_memberToScore.ContainsKey(member))
            {
                Remove(member);
            }

            _memberToScore[member] = score;
            
            if (!_scoreToMembers.ContainsKey(score))
            {
                _scoreToMembers[score] = new HashSet<string>();
            }
            
            _scoreToMembers[score].Add(member);
            return true;
        }
    }

    public bool Remove(string member)
    {
        lock (_scoreToMembers)
        {
            if (!_memberToScore.TryRemove(member, out var score))
            {
                return false;
            }

            if (_scoreToMembers.ContainsKey(score))
            {
                _scoreToMembers[score].Remove(member);
                if (_scoreToMembers[score].Count == 0)
                {
                    _scoreToMembers.Remove(score);
                }
            }
            
            return true;
        }
    }

    public double? Score(string member)
    {
        return _memberToScore.TryGetValue(member, out var score) ? score : null;
    }

    public int Rank(string member)
    {
        lock (_scoreToMembers)
        {
            if (!_memberToScore.TryGetValue(member, out var memberScore))
            {
                return -1;
            }

            int rank = 0;
            foreach (var kvp in _scoreToMembers)
            {
                if (kvp.Key < memberScore)
                {
                    rank += kvp.Value.Count;
                }
                else if (kvp.Key == memberScore)
                {
                    var sortedMembers = kvp.Value.OrderBy(x => x).ToList();
                    rank += sortedMembers.IndexOf(member);
                    break;
                }
            }
            
            return rank;
        }
    }

    public List<string> Range(int start, int stop)
    {
        lock (_scoreToMembers)
        {
            var allMembers = new List<string>();
            
            foreach (var kvp in _scoreToMembers)
            {
                allMembers.AddRange(kvp.Value.OrderBy(x => x));
            }

            if (start < 0) start = allMembers.Count + start;
            if (stop < 0) stop = allMembers.Count + stop;
            
            start = Math.Max(0, start);
            stop = Math.Min(allMembers.Count - 1, stop);
            
            if (start > stop || start >= allMembers.Count) return new List<string>();
            
            return allMembers.GetRange(start, stop - start + 1);
        }
    }

    public List<(string member, double score)> RangeWithScores(int start, int stop)
    {
        lock (_scoreToMembers)
        {
            var allMembers = new List<(string member, double score)>();
            
            foreach (var kvp in _scoreToMembers)
            {
                foreach (var member in kvp.Value.OrderBy(x => x))
                {
                    allMembers.Add((member, kvp.Key));
                }
            }

            if (start < 0) start = allMembers.Count + start;
            if (stop < 0) stop = allMembers.Count + stop;
            
            start = Math.Max(0, start);
            stop = Math.Min(allMembers.Count - 1, stop);
            
            if (start > stop || start >= allMembers.Count) return new List<(string, double)>();
            
            return allMembers.GetRange(start, stop - start + 1);
        }
    }
}