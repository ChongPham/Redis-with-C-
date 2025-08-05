namespace RedisClone.Core;

public interface IRedisValue
{
    string Type { get; }
    DateTime? ExpiresAt { get; set; }
    bool IsExpired => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
}

public enum RedisValueType
{
    String,
    Hash,
    List,
    Set,
    SortedSet
}