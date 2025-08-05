using RedisClone.Core;
using Xunit;

namespace RedisClone.Tests;

public class SortedSetOperationsTests
{
    [Fact]
    public void ZAdd_And_ZRange_Works_Correctly()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 1.0, "member1");
        db.ZAdd("zset:1", 3.0, "member3");
        db.ZAdd("zset:1", 2.0, "member2");
        
        var range = db.ZRange("zset:1", 0, -1);
        Assert.NotNull(range);
        Assert.Equal(3, range.Count);
        Assert.Equal("member1", range[0]);
        Assert.Equal("member2", range[1]);
        Assert.Equal("member3", range[2]);
    }

    [Fact]
    public void ZScore_Returns_Correct_Score()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 42.5, "member1");
        db.ZAdd("zset:1", 100.0, "member2");
        
        Assert.Equal(42.5, db.ZScore("zset:1", "member1"));
        Assert.Equal(100.0, db.ZScore("zset:1", "member2"));
        Assert.Null(db.ZScore("zset:1", "nonexistent"));
        Assert.Null(db.ZScore("nonexistent", "member"));
    }

    [Fact]
    public void ZRem_Removes_Member()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 1.0, "member1");
        db.ZAdd("zset:1", 2.0, "member2");
        
        Assert.True(db.ZRem("zset:1", "member1"));
        Assert.Null(db.ZScore("zset:1", "member1"));
        Assert.Equal(2.0, db.ZScore("zset:1", "member2"));
    }

    [Fact]
    public void ZRem_NonExistent_Member_Returns_False()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 1.0, "member1");
        
        Assert.False(db.ZRem("zset:1", "nonexistent"));
        Assert.False(db.ZRem("nonexistent", "member"));
    }

    [Fact]
    public void ZAdd_Updates_Existing_Member_Score()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 1.0, "member1");
        db.ZAdd("zset:1", 5.0, "member1"); // Update score
        
        Assert.Equal(5.0, db.ZScore("zset:1", "member1"));
    }

    [Fact]
    public void ZRange_With_Limited_Range()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 1.0, "a");
        db.ZAdd("zset:1", 2.0, "b");
        db.ZAdd("zset:1", 3.0, "c");
        db.ZAdd("zset:1", 4.0, "d");
        
        var range = db.ZRange("zset:1", 1, 2);
        Assert.NotNull(range);
        Assert.Equal(2, range.Count);
        Assert.Equal("b", range[0]);
        Assert.Equal("c", range[1]);
    }

    [Fact]
    public void ZRange_NonExistent_Set_Returns_Null()
    {
        var db = new RedisDatabase();
        
        var range = db.ZRange("nonexistent", 0, -1);
        
        Assert.Null(range);
    }

    [Fact]
    public void SortedSet_Type_Is_Correct()
    {
        var db = new RedisDatabase();
        
        db.ZAdd("zset:1", 1.0, "member1");
        
        Assert.Equal("zset", db.Type("zset:1"));
    }

    [Fact]
    public void SortedSet_Rank_Calculation()
    {
        var sortedSet = new RedisSortedSet();
        
        sortedSet.Add(1.0, "first");
        sortedSet.Add(3.0, "third");
        sortedSet.Add(2.0, "second");
        sortedSet.Add(2.0, "another_second");
        
        Assert.Equal(0, sortedSet.Rank("first"));
        Assert.Equal(1, sortedSet.Rank("another_second"));
        Assert.Equal(2, sortedSet.Rank("second"));
        Assert.Equal(3, sortedSet.Rank("third"));
        Assert.Equal(-1, sortedSet.Rank("nonexistent"));
    }

    [Fact]
    public void SortedSet_RangeWithScores()
    {
        var sortedSet = new RedisSortedSet();
        
        sortedSet.Add(1.5, "member1");
        sortedSet.Add(2.5, "member2");
        sortedSet.Add(3.5, "member3");
        
        var rangeWithScores = sortedSet.RangeWithScores(0, -1);
        
        Assert.Equal(3, rangeWithScores.Count);
        Assert.Equal("member1", rangeWithScores[0].member);
        Assert.Equal(1.5, rangeWithScores[0].score);
        Assert.Equal("member2", rangeWithScores[1].member);
        Assert.Equal(2.5, rangeWithScores[1].score);
        Assert.Equal("member3", rangeWithScores[2].member);
        Assert.Equal(3.5, rangeWithScores[2].score);
    }

    [Fact]
    public void SortedSet_Same_Score_Ordering()
    {
        var sortedSet = new RedisSortedSet();
        
        sortedSet.Add(1.0, "zebra");
        sortedSet.Add(1.0, "apple");
        sortedSet.Add(1.0, "banana");
        
        var range = sortedSet.Range(0, -1);
        
        Assert.Equal(3, range.Count);
        // Members with same score should be ordered lexicographically
        Assert.Equal("apple", range[0]);
        Assert.Equal("banana", range[1]);
        Assert.Equal("zebra", range[2]);
    }
}