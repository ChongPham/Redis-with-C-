#!/bin/bash

echo "Redis Clone Demo"
echo "================"
echo ""

# Set PATH for dotnet
export PATH="$PATH:/home/ubuntu/.dotnet"

echo "1. Building the Redis Clone..."
dotnet build --verbosity quiet

echo ""
echo "2. Running tests to verify functionality..."
dotnet test --verbosity quiet

echo ""
echo "3. Starting Redis Clone server in background on port 6379..."
dotnet run --project RedisClone &
SERVER_PID=$!

# Wait for server to start
sleep 2

echo ""
echo "4. Testing basic Redis commands using telnet..."
echo ""

# Test PING command
echo "Testing PING command:"
echo -e "*1\r\n\$4\r\nPING\r\n" | nc localhost 6379
echo ""

# Test SET command
echo "Testing SET command:"
echo -e "*3\r\n\$3\r\nSET\r\n\$7\r\ntestkey\r\n\$9\r\ntestvalue\r\n" | nc localhost 6379
echo ""

# Test GET command
echo "Testing GET command:"
echo -e "*2\r\n\$3\r\nGET\r\n\$7\r\ntestkey\r\n" | nc localhost 6379
echo ""

# Test HSET command
echo "Testing HSET command:"
echo -e "*4\r\n\$4\r\nHSET\r\n\$4\r\nuser\r\n\$4\r\nname\r\n\$4\r\nJohn\r\n" | nc localhost 6379
echo ""

# Test HGET command
echo "Testing HGET command:"
echo -e "*3\r\n\$4\r\nHGET\r\n\$4\r\nuser\r\n\$4\r\nname\r\n" | nc localhost 6379
echo ""

# Test KEYS command
echo "Testing KEYS command:"
echo -e "*2\r\n\$4\r\nKEYS\r\n\$1\r\n*\r\n" | nc localhost 6379
echo ""

echo "5. Stopping Redis Clone server..."
kill $SERVER_PID
wait $SERVER_PID 2>/dev/null

echo ""
echo "Demo completed!"
echo ""
echo "To manually start the server, run:"
echo "  dotnet run --project RedisClone"
echo ""
echo "To connect with redis-cli (if installed):"
echo "  redis-cli -p 6379"
echo ""
echo "Or use telnet for basic testing:"
echo "  telnet localhost 6379"