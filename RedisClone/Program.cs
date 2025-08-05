using RedisClone.Server;

namespace RedisClone;

class Program
{
    static async Task Main(string[] args)
    {
        int port = 6379;
        
        if (args.Length > 0 && int.TryParse(args[0], out int customPort))
        {
            port = customPort;
        }

        var server = new RedisServer(port);
        
        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            Console.WriteLine("\nShutting down Redis server...");
            server.Stop();
            Environment.Exit(0);
        };

        try
        {
            await server.StartAsync();
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Redis server stopped.");
        }
    }
}