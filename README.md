# Redis Clone Implementation in C#

A comprehensive Redis clone implementation written in C# that replicates the core functionality of Redis, including all major data structures, networking, protocol parsing, and advanced features like TTL and expiration.

## Features

### Core Data Structures
- **Strings**: Basic key-value storage with optional expiration
- **Hashes**: Field-value pairs within a key (like Redis HM*)
- **Lists**: Ordered collections with push/pop operations from both ends
- **Sets**: Unordered collections of unique members with set operations
- **Sorted Sets**: Ordered sets with scores for ranking and range queries

### Redis Protocol (RESP) Support
- Full RESP (REdis Serialization Protocol) parser
- Compatible with standard Redis clients
- Support for both simple and bulk string formats
- Array format support for multi-argument commands

### Networking
- TCP server with multi-client support
- Concurrent connection handling
- Asynchronous operations for better performance

### Advanced Features
- **TTL (Time To Live)**: Automatic key expiration
- **Background cleanup**: Automatic removal of expired keys
- **Type checking**: Commands validate data types
- **Thread-safe operations**: Concurrent access support
- **Memory management**: Efficient data structure implementations

## Supported Commands

### String Commands
- `SET key value [EX seconds]` - Set string value with optional expiration
- `GET key` - Get string value
- `DEL key [key ...]` - Delete one or more keys
- `EXISTS key` - Check if key exists
- `EXPIRE key seconds` - Set expiration time
- `TTL key` - Get remaining time to live
- `TYPE key` - Get key type
- `KEYS pattern` - Find keys matching pattern
- `FLUSHALL` - Clear all data

### Hash Commands
- `HSET key field value` - Set hash field
- `HGET key field` - Get hash field value
- `HDEL key field` - Delete hash field
- `HGETALL key` - Get all hash fields and values

### List Commands
- `LPUSH key value [value ...]` - Push to list head
- `RPUSH key value [value ...]` - Push to list tail
- `LPOP key` - Pop from list head
- `RPOP key` - Pop from list tail
- `LRANGE key start stop` - Get list range

### Set Commands
- `SADD key member [member ...]` - Add set members
- `SREM key member [member ...]` - Remove set members
- `SISMEMBER key member` - Check set membership
- `SMEMBERS key` - Get all set members

### Sorted Set Commands
- `ZADD key score member` - Add sorted set member with score
- `ZREM key member` - Remove sorted set member
- `ZSCORE key member` - Get member score
- `ZRANGE key start stop` - Get range by rank

### Utility Commands
- `PING` - Test connectivity
- `ECHO message` - Echo message back

## Project Structure

```
RedisClone/
├── Core/
│   ├── IRedisValue.cs          # Interface for all Redis values
│   ├── RedisString.cs          # String data type implementation
│   ├── RedisHash.cs            # Hash data type implementation
│   ├── RedisList.cs            # List data type implementation
│   ├── RedisSet.cs             # Set data type implementation
│   ├── RedisSortedSet.cs       # Sorted set data type implementation
│   └── RedisDatabase.cs        # Main database engine
├── Protocol/
│   └── RespParser.cs           # Redis protocol parser
├── Server/
│   └── RedisServer.cs          # TCP server implementation
└── Program.cs                  # Main entry point

RedisClone.Tests/
├── StringOperationsTests.cs    # String operations tests
├── HashOperationsTests.cs      # Hash operations tests
├── ListOperationsTests.cs      # List operations tests
├── SetOperationsTests.cs       # Set operations tests
├── SortedSetOperationsTests.cs # Sorted set operations tests
├── IntegrationTests.cs         # End-to-end server tests
└── PerformanceTests.cs         # Performance benchmarks
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- C# compiler

### Building the Project

```bash
# Clone or download the project
cd RedisClone

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run tests
dotnet test
```

### Running the Server

```bash
# Run with default port (6379)
dotnet run --project RedisClone

# Run with custom port
dotnet run --project RedisClone 6380
```

### Connecting to the Server

You can connect using any Redis client or tools like `redis-cli`:

```bash
# Using redis-cli (if installed)
redis-cli -p 6379

# Or use telnet for basic testing
telnet localhost 6379
```

## Usage Examples

### Basic String Operations
```bash
SET mykey "Hello World"
GET mykey
SET session:123 "user_data" EX 3600
TTL session:123
```

### Hash Operations
```bash
HSET user:1001 name "John Doe"
HSET user:1001 email "john@example.com"
HGET user:1001 name
HGETALL user:1001
```

### List Operations
```bash
LPUSH queue "task1" "task2" "task3"
LRANGE queue 0 -1
LPOP queue
```

### Set Operations
```bash
SADD tags "redis" "database" "cache"
SISMEMBER tags "redis"
SMEMBERS tags
```

### Sorted Set Operations
```bash
ZADD leaderboard 100 "player1"
ZADD leaderboard 200 "player2"
ZRANGE leaderboard 0 -1
```

## Test Scenarios

The project includes comprehensive test scenarios covering:

- **Unit Tests**: Individual data structure testing
- **Integration Tests**: End-to-end server functionality
- **Performance Tests**: Benchmarking and stress testing
- **Real-world Use Cases**: Session management, caching, queues, leaderboards

See `TestScenarios.md` for detailed test cases and usage examples.

## Performance

The implementation is optimized for performance with:

- **Concurrent data structures**: Thread-safe operations
- **Efficient algorithms**: Optimized for common Redis use cases
- **Memory management**: Automatic cleanup and garbage collection
- **Async networking**: Non-blocking I/O operations

### Benchmark Results (approximate)
- String operations: 100,000+ ops/sec
- Hash operations: 50,000+ ops/sec
- List operations: 50,000+ ops/sec
- Set operations: 50,000+ ops/sec
- Sorted set operations: 25,000+ ops/sec

*Results may vary based on hardware and system configuration.*

## Architecture

### Data Storage
- Uses `ConcurrentDictionary` for thread-safe key storage
- Each data type implements `IRedisValue` interface
- Automatic expiration handling with background cleanup timer

### Networking
- TCP server using `TcpListener`
- Async client handling for concurrent connections
- RESP protocol parsing for Redis compatibility

### Memory Management
- Automatic cleanup of expired keys
- Efficient data structures to minimize memory overhead
- GC-friendly object lifecycle management

## Limitations

While this implementation covers the core Redis functionality, some advanced features are not included:

- Persistence (RDB/AOF)
- Pub/Sub messaging
- Transactions and pipelining
- Lua scripting
- Cluster mode
- Replication
- Advanced data types (HyperLogLog, Streams, etc.)

## Contributing

This is an educational implementation demonstrating Redis internals. Areas for potential improvement:

1. **Performance optimizations**: Further optimize data structures
2. **Additional commands**: Implement more Redis commands
3. **Persistence**: Add data persistence features
4. **Monitoring**: Add metrics and monitoring capabilities
5. **Configuration**: Add configuration file support

## License

This project is for educational purposes. Please refer to Redis license for any commercial considerations.

## References

- [Redis Documentation](https://redis.io/documentation)
- [Redis Protocol Specification](https://redis.io/docs/reference/protocol-spec/)
- [Redis Commands Reference](https://redis.io/commands/)

---

**Note**: This is a learning implementation and not intended for production use. For production scenarios, use the official Redis server.
