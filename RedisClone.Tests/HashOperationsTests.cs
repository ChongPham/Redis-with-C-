using RedisClone.Core;
using Xunit;

namespace RedisClone.Tests;

public class HashOperationsTests
{
    [Fact]
    public void HSet_And_HGet_Works_Correctly()
    {
        var db = new RedisDatabase();
        
        db.HSet("user:1", "name", "John");
        db.HSet("user:1", "age", "30");
        
        Assert.Equal("John", db.HGet("user:1", "name"));
        Assert.Equal("30", db.HGet("user:1", "age"));
    }

    [Fact]
    public void HGet_NonExistent_Field_Returns_Null()
    {
        var db = new RedisDatabase();
        
        db.HSet("user:1", "name", "John");
        
        Assert.Null(db.HGet("user:1", "email"));
        Assert.Null(db.HGet("nonexistent", "field"));
    }

    [Fact]
    public void HDel_Removes_Field()
    {
        var db = new RedisDatabase();
        
        db.HSet("user:1", "name", "John");
        db.HSet("user:1", "age", "30");
        
        Assert.True(db.HDel("user:1", "age"));
        Assert.Null(db.HGet("user:1", "age"));
        Assert.Equal("John", db.HGet("user:1", "name"));
    }

    [Fact]
    public void HDel_NonExistent_Field_Returns_False()
    {
        var db = new RedisDatabase();
        
        db.HSet("user:1", "name", "John");
        
        Assert.False(db.HDel("user:1", "email"));
        Assert.False(db.HDel("nonexistent", "field"));
    }

    [Fact]
    public void HGetAll_Returns_All_Fields()
    {
        var db = new RedisDatabase();
        
        db.HSet("user:1", "name", "John");
        db.HSet("user:1", "age", "30");
        db.HSet("user:1", "city", "New York");
        
        var hash = db.HGetAll("user:1");
        
        Assert.NotNull(hash);
        Assert.Equal(3, hash.Count);
        Assert.Equal("John", hash["name"]);
        Assert.Equal("30", hash["age"]);
        Assert.Equal("New York", hash["city"]);
    }

    [Fact]
    public void HGetAll_NonExistent_Key_Returns_Null()
    {
        var db = new RedisDatabase();
        
        var hash = db.HGetAll("nonexistent");
        
        Assert.Null(hash);
    }

    [Fact]
    public void Hash_Type_Is_Correct()
    {
        var db = new RedisDatabase();
        
        db.HSet("user:1", "name", "John");
        
        Assert.Equal("hash", db.Type("user:1"));
    }

    [Fact]
    public void Hash_Operations_Are_Thread_Safe()
    {
        var db = new RedisDatabase();
        var tasks = new List<Task>();
        
        for (int i = 0; i < 100; i++)
        {
            int index = i;
            tasks.Add(Task.Run(() =>
            {
                db.HSet("concurrent_hash", $"field{index}", $"value{index}");
            }));
        }
        
        Task.WaitAll(tasks.ToArray());
        
        var hash = db.HGetAll("concurrent_hash");
        Assert.NotNull(hash);
        Assert.Equal(100, hash.Count);
    }
}