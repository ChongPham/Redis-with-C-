using System.Net.Sockets;
using System.Text;
using RedisClone.Protocol;
using RedisClone.Server;
using Xunit;

namespace RedisClone.Tests;

public class IntegrationTests : IDisposable
{
    private readonly RedisServer _server;
    private readonly Task _serverTask;
    private readonly CancellationTokenSource _cancellationTokenSource;

    public IntegrationTests()
    {
        _server = new RedisServer(6380); // Use different port to avoid conflicts
        _cancellationTokenSource = new CancellationTokenSource();
        _serverTask = Task.Run(async () =>
        {
            try
            {
                await _server.StartAsync();
            }
            catch (OperationCanceledException)
            {
                // Expected when shutting down
            }
        });
        
        // Give server time to start
        Thread.Sleep(500);
    }

    [Fact]
    public async Task PING_Command_Returns_PONG()
    {
        using var client = new TcpClient();
        await client.ConnectAsync("localhost", 6380);
        using var stream = client.GetStream();

        var command = "*1\r\n$4\r\nPING\r\n";
        var commandBytes = Encoding.UTF8.GetBytes(command);
        await stream.WriteAsync(commandBytes, 0, commandBytes.Length);

        var buffer = new byte[1024];
        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        Assert.Equal("+PONG\r\n", response);
    }

    [Fact]
    public async Task SET_GET_Commands_Work_Correctly()
    {
        using var client = new TcpClient();
        await client.ConnectAsync("localhost", 6380);
        using var stream = client.GetStream();

        // SET command
        var setCommand = "*3\r\n$3\r\nSET\r\n$4\r\ntest\r\n$5\r\nvalue\r\n";
        var setBytes = Encoding.UTF8.GetBytes(setCommand);
        await stream.WriteAsync(setBytes, 0, setBytes.Length);

        var buffer = new byte[1024];
        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var setResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal("+OK\r\n", setResponse);

        // GET command
        var getCommand = "*2\r\n$3\r\nGET\r\n$4\r\ntest\r\n";
        var getBytes = Encoding.UTF8.GetBytes(getCommand);
        await stream.WriteAsync(getBytes, 0, getBytes.Length);

        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var getResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal("$5\r\nvalue\r\n", getResponse);
    }

    [Fact]
    public async Task HSET_HGET_Commands_Work_Correctly()
    {
        using var client = new TcpClient();
        await client.ConnectAsync("localhost", 6380);
        using var stream = client.GetStream();

        // HSET command
        var hsetCommand = "*4\r\n$4\r\nHSET\r\n$4\r\nuser\r\n$4\r\nname\r\n$4\r\nJohn\r\n";
        var hsetBytes = Encoding.UTF8.GetBytes(hsetCommand);
        await stream.WriteAsync(hsetBytes, 0, hsetBytes.Length);

        var buffer = new byte[1024];
        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var hsetResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal(":1\r\n", hsetResponse);

        // HGET command
        var hgetCommand = "*3\r\n$4\r\nHGET\r\n$4\r\nuser\r\n$4\r\nname\r\n";
        var hgetBytes = Encoding.UTF8.GetBytes(hgetCommand);
        await stream.WriteAsync(hgetBytes, 0, hgetBytes.Length);

        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var hgetResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal("$4\r\nJohn\r\n", hgetResponse);
    }

    [Fact]
    public async Task LPUSH_LRANGE_Commands_Work_Correctly()
    {
        using var client = new TcpClient();
        await client.ConnectAsync("localhost", 6380);
        using var stream = client.GetStream();

        // LPUSH command
        var lpushCommand = "*4\r\n$5\r\nLPUSH\r\n$4\r\nlist\r\n$1\r\na\r\n$1\r\nb\r\n";
        var lpushBytes = Encoding.UTF8.GetBytes(lpushCommand);
        await stream.WriteAsync(lpushBytes, 0, lpushBytes.Length);

        var buffer = new byte[1024];
        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var lpushResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal(":2\r\n", lpushResponse);

        // LRANGE command
        var lrangeCommand = "*4\r\n$6\r\nLRANGE\r\n$4\r\nlist\r\n$1\r\n0\r\n$2\r\n-1\r\n";
        var lrangeBytes = Encoding.UTF8.GetBytes(lrangeCommand);
        await stream.WriteAsync(lrangeBytes, 0, lrangeBytes.Length);

        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var lrangeResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal("*2\r\n$1\r\nb\r\n$1\r\na\r\n", lrangeResponse);
    }

    [Fact]
    public async Task Multiple_Clients_Can_Connect_Simultaneously()
    {
        var tasks = new List<Task>();
        
        for (int i = 0; i < 10; i++)
        {
            int clientId = i;
            tasks.Add(Task.Run(async () =>
            {
                using var client = new TcpClient();
                await client.ConnectAsync("localhost", 6380);
                using var stream = client.GetStream();

                // Each client sets a different key
                var setCommand = $"*3\r\n$3\r\nSET\r\n$7\r\nclient{clientId}\r\n$5\r\nvalue\r\n";
                var setBytes = Encoding.UTF8.GetBytes(setCommand);
                await stream.WriteAsync(setBytes, 0, setBytes.Length);

                var buffer = new byte[1024];
                var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                var response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Assert.Equal("+OK\r\n", response);
            }));
        }

        await Task.WhenAll(tasks);
    }

    [Fact]
    public async Task TTL_And_Expiration_Work_Correctly()
    {
        using var client = new TcpClient();
        await client.ConnectAsync("localhost", 6380);
        using var stream = client.GetStream();

        // SET with expiration
        var setCommand = "*5\r\n$3\r\nSET\r\n$7\r\ntempkey\r\n$5\r\nvalue\r\n$2\r\nEX\r\n$1\r\n1\r\n";
        var setBytes = Encoding.UTF8.GetBytes(setCommand);
        await stream.WriteAsync(setBytes, 0, setBytes.Length);

        var buffer = new byte[1024];
        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var setResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal("+OK\r\n", setResponse);

        // Check TTL
        var ttlCommand = "*2\r\n$3\r\nTTL\r\n$7\r\ntempkey\r\n";
        var ttlBytes = Encoding.UTF8.GetBytes(ttlCommand);
        await stream.WriteAsync(ttlBytes, 0, ttlBytes.Length);

        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var ttlResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.True(ttlResponse.StartsWith(":1") || ttlResponse.StartsWith(":0"), $"Expected TTL to be 1 or 0, got: {ttlResponse}"); // Should be 1 or 0

        // Wait for expiration
        await Task.Delay(1100);

        // GET should return null
        var getCommand = "*2\r\n$3\r\nGET\r\n$7\r\ntempkey\r\n";
        var getBytes = Encoding.UTF8.GetBytes(getCommand);
        await stream.WriteAsync(getBytes, 0, getBytes.Length);

        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        var getResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Assert.Equal("$-1\r\n", getResponse);
    }

    public void Dispose()
    {
        _server.Stop();
        _cancellationTokenSource.Cancel();
        try
        {
            _serverTask.Wait(1000);
        }
        catch (AggregateException)
        {
            // Expected during shutdown
        }
        _cancellationTokenSource.Dispose();
    }
}