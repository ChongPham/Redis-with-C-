using RedisClone.Core;
using Xunit;

namespace RedisClone.Tests;

public class StringOperationsTests
{
    [Fact]
    public void Set_And_Get_String_Value()
    {
        var db = new RedisDatabase();
        
        db.Set("key1", "value1");
        var result = db.Get("key1");
        
        Assert.Equal("value1", result);
    }

    [Fact]
    public void Get_NonExistent_Key_Returns_Null()
    {
        var db = new RedisDatabase();
        
        var result = db.Get("nonexistent");
        
        Assert.Null(result);
    }

    [Fact]
    public void Set_With_Expiration_Expires_Correctly()
    {
        var db = new RedisDatabase();
        
        db.Set("temp_key", "temp_value", TimeSpan.FromMilliseconds(100));
        
        Assert.Equal("temp_value", db.Get("temp_key"));
        
        Thread.Sleep(150);
        
        Assert.Null(db.Get("temp_key"));
    }

    [Fact]
    public void Del_Removes_Key()
    {
        var db = new RedisDatabase();
        
        db.Set("key1", "value1");
        Assert.True(db.Del("key1"));
        Assert.Null(db.Get("key1"));
    }

    [Fact]
    public void Del_NonExistent_Key_Returns_False()
    {
        var db = new RedisDatabase();
        
        Assert.False(db.Del("nonexistent"));
    }

    [Fact]
    public void Exists_Returns_True_For_Existing_Key()
    {
        var db = new RedisDatabase();
        
        db.Set("key1", "value1");
        Assert.True(db.Exists("key1"));
    }

    [Fact]
    public void Exists_Returns_False_For_NonExistent_Key()
    {
        var db = new RedisDatabase();
        
        Assert.False(db.Exists("nonexistent"));
    }

    [Fact]
    public void TTL_Returns_Correct_Values()
    {
        var db = new RedisDatabase();
        
        // Key without expiration
        db.Set("permanent", "value");
        Assert.Equal(-1, db.TTL("permanent"));
        
        // Key with expiration
        db.Set("temporary", "value", TimeSpan.FromSeconds(10));
        var ttl = db.TTL("temporary");
        Assert.True(ttl > 0 && ttl <= 10);
        
        // Non-existent key
        Assert.Equal(-2, db.TTL("nonexistent"));
    }

    [Fact]
    public void Type_Returns_Correct_Type()
    {
        var db = new RedisDatabase();
        
        db.Set("string_key", "value");
        Assert.Equal("string", db.Type("string_key"));
        Assert.Null(db.Type("nonexistent"));
    }

    [Fact]
    public void Keys_Returns_All_Keys()
    {
        var db = new RedisDatabase();
        
        db.Set("key1", "value1");
        db.Set("key2", "value2");
        db.Set("another", "value3");
        
        var allKeys = db.Keys("*");
        Assert.Contains("key1", allKeys);
        Assert.Contains("key2", allKeys);
        Assert.Contains("another", allKeys);
        Assert.Equal(3, allKeys.Count);
    }

    [Fact]
    public void FlushAll_Clears_All_Data()
    {
        var db = new RedisDatabase();
        
        db.Set("key1", "value1");
        db.Set("key2", "value2");
        
        db.FlushAll();
        
        Assert.Empty(db.Keys("*"));
    }
}