using RedisClone.Core;
using Xunit;

namespace RedisClone.Tests;

public class ListOperationsTests
{
    [Fact]
    public void LPush_And_LPop_Works_Correctly()
    {
        var db = new RedisDatabase();
        
        var count = db.LPush("list:1", "first", "second", "third");
        Assert.Equal(3, count);
        
        Assert.Equal("third", db.LPop("list:1"));
        Assert.Equal("second", db.LPop("list:1"));
        Assert.Equal("first", db.LPop("list:1"));
        Assert.Null(db.LPop("list:1"));
    }

    [Fact]
    public void RPush_And_RPop_Works_Correctly()
    {
        var db = new RedisDatabase();
        
        var count = db.RPush("list:1", "first", "second", "third");
        Assert.Equal(3, count);
        
        Assert.Equal("third", db.RPop("list:1"));
        Assert.Equal("second", db.RPop("list:1"));
        Assert.Equal("first", db.RPop("list:1"));
        Assert.Null(db.RPop("list:1"));
    }

    [Fact]
    public void LRange_Returns_Correct_Range()
    {
        var db = new RedisDatabase();
        
        db.RPush("list:1", "a", "b", "c", "d", "e");
        
        var range = db.LRange("list:1", 0, 2);
        Assert.NotNull(range);
        Assert.Equal(3, range.Count);
        Assert.Equal("a", range[0]);
        Assert.Equal("b", range[1]);
        Assert.Equal("c", range[2]);
    }

    [Fact]
    public void LRange_With_Negative_Indices()
    {
        var db = new RedisDatabase();
        
        db.RPush("list:1", "a", "b", "c", "d", "e");
        
        var range = db.LRange("list:1", -3, -1);
        Assert.NotNull(range);
        Assert.Equal(3, range.Count);
        Assert.Equal("c", range[0]);
        Assert.Equal("d", range[1]);
        Assert.Equal("e", range[2]);
    }

    [Fact]
    public void LRange_NonExistent_List_Returns_Null()
    {
        var db = new RedisDatabase();
        
        var range = db.LRange("nonexistent", 0, -1);
        Assert.Null(range);
    }

    [Fact]
    public void List_Type_Is_Correct()
    {
        var db = new RedisDatabase();
        
        db.LPush("list:1", "item");
        
        Assert.Equal("list", db.Type("list:1"));
    }

    [Fact]
    public void Mixed_Push_Operations()
    {
        var db = new RedisDatabase();
        
        db.LPush("list:1", "left1");
        db.RPush("list:1", "right1");
        db.LPush("list:1", "left2");
        db.RPush("list:1", "right2");
        
        var range = db.LRange("list:1", 0, -1);
        Assert.NotNull(range);
        Assert.Equal(4, range.Count);
        Assert.Equal("left2", range[0]);
        Assert.Equal("left1", range[1]);
        Assert.Equal("right1", range[2]);
        Assert.Equal("right2", range[3]);
    }

    [Fact]
    public void List_Operations_Are_Thread_Safe()
    {
        var db = new RedisDatabase();
        var tasks = new List<Task>();
        
        for (int i = 0; i < 50; i++)
        {
            int index = i;
            tasks.Add(Task.Run(() => db.LPush("concurrent_list", $"left{index}")));
            tasks.Add(Task.Run(() => db.RPush("concurrent_list", $"right{index}")));
        }
        
        Task.WaitAll(tasks.ToArray());
        
        var range = db.LRange("concurrent_list", 0, -1);
        Assert.NotNull(range);
        Assert.Equal(100, range.Count);
    }
}