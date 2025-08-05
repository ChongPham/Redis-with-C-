namespace RedisClone.Core;

public class RedisString : IRedisValue
{
    public string Value { get; set; }
    public string Type => "string";
    public DateTime? ExpiresAt { get; set; }

    public RedisString(string value)
    {
        Value = value;
    }

    public override string ToString() => Value;
}