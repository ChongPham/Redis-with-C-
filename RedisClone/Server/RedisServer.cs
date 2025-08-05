using System.Net;
using System.Net.Sockets;
using System.Text;
using RedisClone.Core;
using RedisClone.Protocol;

namespace RedisClone.Server;

public class RedisServer
{
    private readonly RedisDatabase _database;
    private readonly TcpListener _listener;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private bool _isRunning;

    public RedisServer(int port = 6379)
    {
        _database = new RedisDatabase();
        _listener = new TcpListener(IPAddress.Any, port);
        _cancellationTokenSource = new CancellationTokenSource();
    }

    public async Task StartAsync()
    {
        _listener.Start();
        _isRunning = true;
        
        Console.WriteLine($"Redis server started on port {((IPEndPoint)_listener.LocalEndpoint).Port}");
        
        _ = Task.Run(AcceptClientsAsync);
        
        // Keep the server running
        await Task.Delay(Timeout.Infinite, _cancellationTokenSource.Token);
    }

    private async Task AcceptClientsAsync()
    {
        while (_isRunning && !_cancellationTokenSource.Token.IsCancellationRequested)
        {
            try
            {
                var tcpClient = await _listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(tcpClient));
            }
            catch (ObjectDisposedException)
            {
                break;
            }
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        Console.WriteLine($"Client connected: {client.Client.RemoteEndPoint}");
        
        using (client)
        using (var stream = client.GetStream())
        {
            var buffer = new byte[4096];
            
            while (client.Connected && !_cancellationTokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;
                    
                    string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string response = ProcessCommand(request);
                    
                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling client: {ex.Message}");
                    break;
                }
            }
        }
        
        Console.WriteLine($"Client disconnected: {client.Client.RemoteEndPoint}");
    }

    private string ProcessCommand(string request)
    {
        try
        {
            var args = RespParser.ParseCommand(request.Trim());
            if (args.Length == 0)
            {
                return RespParser.SerializeError("ERR unknown command");
            }

            var command = args[0].ToUpper();
            
            return command switch
            {
                "PING" => RespParser.SerializeSimpleString("PONG"),
                "ECHO" => args.Length > 1 ? RespParser.SerializeBulkString(args[1]) : RespParser.SerializeError("ERR wrong number of arguments"),
                "SET" => HandleSet(args),
                "GET" => HandleGet(args),
                "DEL" => HandleDel(args),
                "EXISTS" => HandleExists(args),
                "EXPIRE" => HandleExpire(args),
                "TTL" => HandleTTL(args),
                "TYPE" => HandleType(args),
                "KEYS" => HandleKeys(args),
                "FLUSHALL" => HandleFlushAll(),
                
                // Hash commands
                "HSET" => HandleHSet(args),
                "HGET" => HandleHGet(args),
                "HDEL" => HandleHDel(args),
                "HGETALL" => HandleHGetAll(args),
                
                // List commands
                "LPUSH" => HandleLPush(args),
                "RPUSH" => HandleRPush(args),
                "LPOP" => HandleLPop(args),
                "RPOP" => HandleRPop(args),
                "LRANGE" => HandleLRange(args),
                
                // Set commands
                "SADD" => HandleSAdd(args),
                "SREM" => HandleSRem(args),
                "SISMEMBER" => HandleSIsMember(args),
                "SMEMBERS" => HandleSMembers(args),
                
                // Sorted Set commands
                "ZADD" => HandleZAdd(args),
                "ZREM" => HandleZRem(args),
                "ZSCORE" => HandleZScore(args),
                "ZRANGE" => HandleZRange(args),
                
                _ => RespParser.SerializeError($"ERR unknown command '{command}'")
            };
        }
        catch (Exception ex)
        {
            return RespParser.SerializeError($"ERR {ex.Message}");
        }
    }

    // String command handlers
    private string HandleSet(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'set' command");
        
        TimeSpan? expireIn = null;
        if (args.Length >= 5 && args[3].ToUpper() == "EX")
        {
            if (int.TryParse(args[4], out int seconds))
            {
                expireIn = TimeSpan.FromSeconds(seconds);
            }
        }
        
        _database.Set(args[1], args[2], expireIn);
        return RespParser.SerializeSimpleString("OK");
    }

    private string HandleGet(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'get' command");
        
        var value = _database.Get(args[1]);
        return RespParser.SerializeBulkString(value);
    }

    private string HandleDel(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'del' command");
        
        int deleted = 0;
        for (int i = 1; i < args.Length; i++)
        {
            if (_database.Del(args[i]))
                deleted++;
        }
        
        return RespParser.SerializeInteger(deleted);
    }

    private string HandleExists(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'exists' command");
        
        return RespParser.SerializeInteger(_database.Exists(args[1]) ? 1 : 0);
    }

    private string HandleExpire(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'expire' command");
        
        if (!int.TryParse(args[2], out int seconds))
            return RespParser.SerializeError("ERR invalid expire time");
        
        return RespParser.SerializeInteger(_database.Expire(args[1], TimeSpan.FromSeconds(seconds)) ? 1 : 0);
    }

    private string HandleTTL(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'ttl' command");
        
        return RespParser.SerializeInteger(_database.TTL(args[1]));
    }

    private string HandleType(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'type' command");
        
        var type = _database.Type(args[1]) ?? "none";
        return RespParser.SerializeSimpleString(type);
    }

    private string HandleKeys(string[] args)
    {
        var pattern = args.Length > 1 ? args[1] : "*";
        var keys = _database.Keys(pattern);
        return RespParser.SerializeArray(keys);
    }

    private string HandleFlushAll()
    {
        _database.FlushAll();
        return RespParser.SerializeSimpleString("OK");
    }

    // Hash command handlers
    private string HandleHSet(string[] args)
    {
        if (args.Length < 4)
            return RespParser.SerializeError("ERR wrong number of arguments for 'hset' command");
        
        _database.HSet(args[1], args[2], args[3]);
        return RespParser.SerializeInteger(1);
    }

    private string HandleHGet(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'hget' command");
        
        var value = _database.HGet(args[1], args[2]);
        return RespParser.SerializeBulkString(value);
    }

    private string HandleHDel(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'hdel' command");
        
        return RespParser.SerializeInteger(_database.HDel(args[1], args[2]) ? 1 : 0);
    }

    private string HandleHGetAll(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'hgetall' command");
        
        var hash = _database.HGetAll(args[1]);
        if (hash == null)
            return RespParser.SerializeArray(Array.Empty<string>());
        
        var result = new List<string>();
        foreach (var kvp in hash)
        {
            result.Add(kvp.Key);
            result.Add(kvp.Value);
        }
        
        return RespParser.SerializeArray(result);
    }

    // List command handlers
    private string HandleLPush(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'lpush' command");
        
        var values = args[2..];
        var count = _database.LPush(args[1], values);
        return RespParser.SerializeInteger(count);
    }

    private string HandleRPush(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'rpush' command");
        
        var values = args[2..];
        var count = _database.RPush(args[1], values);
        return RespParser.SerializeInteger(count);
    }

    private string HandleLPop(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'lpop' command");
        
        var value = _database.LPop(args[1]);
        return RespParser.SerializeBulkString(value);
    }

    private string HandleRPop(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'rpop' command");
        
        var value = _database.RPop(args[1]);
        return RespParser.SerializeBulkString(value);
    }

    private string HandleLRange(string[] args)
    {
        if (args.Length < 4)
            return RespParser.SerializeError("ERR wrong number of arguments for 'lrange' command");
        
        if (!int.TryParse(args[2], out int start) || !int.TryParse(args[3], out int stop))
            return RespParser.SerializeError("ERR invalid range");
        
        var values = _database.LRange(args[1], start, stop);
        return RespParser.SerializeArray(values);
    }

    // Set command handlers
    private string HandleSAdd(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'sadd' command");
        
        var members = args[2..];
        var count = _database.SAdd(args[1], members);
        return RespParser.SerializeInteger(count);
    }

    private string HandleSRem(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'srem' command");
        
        var members = args[2..];
        var count = _database.SRem(args[1], members);
        return RespParser.SerializeInteger(count);
    }

    private string HandleSIsMember(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'sismember' command");
        
        return RespParser.SerializeInteger(_database.SIsMember(args[1], args[2]) ? 1 : 0);
    }

    private string HandleSMembers(string[] args)
    {
        if (args.Length < 2)
            return RespParser.SerializeError("ERR wrong number of arguments for 'smembers' command");
        
        var members = _database.SMembers(args[1]);
        return RespParser.SerializeArray(members);
    }

    // Sorted Set command handlers
    private string HandleZAdd(string[] args)
    {
        if (args.Length < 4)
            return RespParser.SerializeError("ERR wrong number of arguments for 'zadd' command");
        
        if (!double.TryParse(args[2], out double score))
            return RespParser.SerializeError("ERR invalid score");
        
        _database.ZAdd(args[1], score, args[3]);
        return RespParser.SerializeInteger(1);
    }

    private string HandleZRem(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'zrem' command");
        
        return RespParser.SerializeInteger(_database.ZRem(args[1], args[2]) ? 1 : 0);
    }

    private string HandleZScore(string[] args)
    {
        if (args.Length < 3)
            return RespParser.SerializeError("ERR wrong number of arguments for 'zscore' command");
        
        var score = _database.ZScore(args[1], args[2]);
        return score.HasValue ? RespParser.SerializeBulkString(score.Value.ToString()) : RespParser.SerializeBulkString(null);
    }

    private string HandleZRange(string[] args)
    {
        if (args.Length < 4)
            return RespParser.SerializeError("ERR wrong number of arguments for 'zrange' command");
        
        if (!int.TryParse(args[2], out int start) || !int.TryParse(args[3], out int stop))
            return RespParser.SerializeError("ERR invalid range");
        
        var members = _database.ZRange(args[1], start, stop);
        return RespParser.SerializeArray(members);
    }

    public void Stop()
    {
        _isRunning = false;
        _cancellationTokenSource.Cancel();
        _listener?.Stop();
        _database?.Dispose();
    }
}