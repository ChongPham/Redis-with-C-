using RedisClone.Core;
using Xunit;

namespace RedisClone.Tests;

public class SetOperationsTests
{
    [Fact]
    public void SAdd_And_SMembers_Works_Correctly()
    {
        var db = new RedisDatabase();
        
        var added = db.SAdd("set:1", "member1", "member2", "member3");
        Assert.Equal(3, added);
        
        var members = db.SMembers("set:1");
        Assert.NotNull(members);
        Assert.Equal(3, members.Count);
        Assert.Contains("member1", members);
        Assert.Contains("member2", members);
        Assert.Contains("member3", members);
    }

    [Fact]
    public void SAdd_Duplicate_Members_Returns_Correct_Count()
    {
        var db = new RedisDatabase();
        
        var added1 = db.SAdd("set:1", "member1", "member2");
        Assert.Equal(2, added1);
        
        var added2 = db.SAdd("set:1", "member1", "member3");
        Assert.Equal(1, added2); // Only member3 is new
    }

    [Fact]
    public void SIsMember_Works_Correctly()
    {
        var db = new RedisDatabase();
        
        db.SAdd("set:1", "member1", "member2");
        
        Assert.True(db.SIsMember("set:1", "member1"));
        Assert.True(db.SIsMember("set:1", "member2"));
        Assert.False(db.SIsMember("set:1", "member3"));
        Assert.False(db.SIsMember("nonexistent", "member1"));
    }

    [Fact]
    public void SRem_Removes_Members()
    {
        var db = new RedisDatabase();
        
        db.SAdd("set:1", "member1", "member2", "member3");
        
        var removed = db.SRem("set:1", "member1", "member3");
        Assert.Equal(2, removed);
        
        var members = db.SMembers("set:1");
        Assert.NotNull(members);
        Assert.Single(members);
        Assert.Contains("member2", members);
    }

    [Fact]
    public void SRem_NonExistent_Members_Returns_Zero()
    {
        var db = new RedisDatabase();
        
        db.SAdd("set:1", "member1");
        
        var removed = db.SRem("set:1", "nonexistent");
        Assert.Equal(0, removed);
        
        var removedFromNonExistentSet = db.SRem("nonexistent", "member");
        Assert.Equal(0, removedFromNonExistentSet);
    }

    [Fact]
    public void Set_Type_Is_Correct()
    {
        var db = new RedisDatabase();
        
        db.SAdd("set:1", "member1");
        
        Assert.Equal("set", db.Type("set:1"));
    }

    [Fact]
    public void SMembers_NonExistent_Set_Returns_Null()
    {
        var db = new RedisDatabase();
        
        var members = db.SMembers("nonexistent");
        
        Assert.Null(members);
    }

    [Fact]
    public void Set_Operations_Are_Thread_Safe()
    {
        var db = new RedisDatabase();
        var tasks = new List<Task>();
        
        for (int i = 0; i < 100; i++)
        {
            int index = i;
            tasks.Add(Task.Run(() => db.SAdd("concurrent_set", $"member{index}")));
        }
        
        Task.WaitAll(tasks.ToArray());
        
        var members = db.SMembers("concurrent_set");
        Assert.NotNull(members);
        Assert.Equal(100, members.Count);
    }

    [Fact]
    public void Set_Union_Operation()
    {
        var set1 = new RedisSet();
        var set2 = new RedisSet();
        
        set1.Add("a", "b", "c");
        set2.Add("c", "d", "e");
        
        var union = set1.Union(set2);
        var members = union.ToList();
        
        Assert.Equal(5, members.Count);
        Assert.Contains("a", members);
        Assert.Contains("b", members);
        Assert.Contains("c", members);
        Assert.Contains("d", members);
        Assert.Contains("e", members);
    }

    [Fact]
    public void Set_Intersection_Operation()
    {
        var set1 = new RedisSet();
        var set2 = new RedisSet();
        
        set1.Add("a", "b", "c");
        set2.Add("b", "c", "d");
        
        var intersection = set1.Intersect(set2);
        var members = intersection.ToList();
        
        Assert.Equal(2, members.Count);
        Assert.Contains("b", members);
        Assert.Contains("c", members);
    }

    [Fact]
    public void Set_Difference_Operation()
    {
        var set1 = new RedisSet();
        var set2 = new RedisSet();
        
        set1.Add("a", "b", "c");
        set2.Add("b", "c", "d");
        
        var difference = set1.Difference(set2);
        var members = difference.ToList();
        
        Assert.Single(members);
        Assert.Contains("a", members);
    }
}