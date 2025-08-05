# Redis Clone Test Scenarios

This document outlines comprehensive test scenarios for the Redis clone implementation, covering all major functionalities with real-world use cases.

## 1. String Operations Test Scenarios

### Use Case: Session Management
```bash
# Set user session with expiration
SET user:session:12345 "user_data_json" EX 3600

# Get user session
GET user:session:12345

# Check if session exists
EXISTS user:session:12345

# Get remaining TTL
TTL user:session:12345

# Delete session
DEL user:session:12345
```

### Use Case: Configuration Storage
```bash
# Store application configuration
SET config:database:host "localhost"
SET config:database:port "5432"
SET config:api:rate_limit "1000"

# Retrieve all config keys
KEYS config:*

# Get specific configuration
GET config:database:host
```

## 2. Hash Operations Test Scenarios

### Use Case: User Profile Management
```bash
# Create user profile
HSET user:1001 name "John Doe"
HSET user:1001 email "john@example.com"
HSET user:1001 age "30"
HSET user:1001 city "New York"

# Get specific field
HGET user:1001 name
HGET user:1001 email

# Get all user data
HGETALL user:1001

# Update user data
HSET user:1001 age "31"
HSET user:1001 last_login "2024-01-15"

# Remove field
HDEL user:1001 city

# Check final state
HGETALL user:1001
```

### Use Case: Product Catalog
```bash
# Store product information
HSET product:SKU123 name "Wireless Headphones"
HSET product:SKU123 price "99.99"
HSET product:SKU123 category "Electronics"
HSET product:SKU123 stock "50"
HSET product:SKU123 description "High-quality wireless headphones"

# Get product details
HGETALL product:SKU123

# Update stock
HSET product:SKU123 stock "45"

# Get specific fields
HGET product:SKU123 price
HGET product:SKU123 stock
```

## 3. List Operations Test Scenarios

### Use Case: Task Queue Implementation
```bash
# Add tasks to queue (FIFO)
RPUSH task_queue "process_order_1001"
RPUSH task_queue "send_email_john@example.com"
RPUSH task_queue "generate_report_daily"
RPUSH task_queue "backup_database"

# Process tasks from queue
LPOP task_queue  # Returns: "process_order_1001"
LPOP task_queue  # Returns: "send_email_john@example.com"

# Check remaining tasks
LRANGE task_queue 0 -1
```

### Use Case: Recent Activity Log
```bash
# Add recent activities (newest first)
LPUSH user:1001:activity "logged_in"
LPUSH user:1001:activity "updated_profile"
LPUSH user:1001:activity "made_purchase"
LPUSH user:1001:activity "viewed_product_SKU123"

# Get last 3 activities
LRANGE user:1001:activity 0 2

# Get all activities
LRANGE user:1001:activity 0 -1
```

### Use Case: Chat Message History
```bash
# Add messages to chat room
RPUSH chat:room123 "Alice: Hello everyone!"
RPUSH chat:room123 "Bob: Hey Alice!"
RPUSH chat:room123 "Charlie: How's everyone doing?"
RPUSH chat:room123 "Alice: Great! Working on a new project"

# Get latest 10 messages
LRANGE chat:room123 -10 -1

# Get all messages
LRANGE chat:room123 0 -1
```

## 4. Set Operations Test Scenarios

### Use Case: User Followers/Following System
```bash
# User 1001 follows users
SADD user:1001:following "user:1002"
SADD user:1001:following "user:1003"
SADD user:1001:following "user:1004"

# User 1002's followers
SADD user:1002:followers "user:1001"
SADD user:1002:followers "user:1005"
SADD user:1002:followers "user:1006"

# Check if user follows another
SISMEMBER user:1001:following "user:1002"  # Returns 1 (true)
SISMEMBER user:1001:following "user:1007"  # Returns 0 (false)

# Get all followers
SMEMBERS user:1002:followers

# Unfollow user
SREM user:1001:following "user:1004"

# Get updated following list
SMEMBERS user:1001:following
```

### Use Case: Tag System
```bash
# Add tags to articles
SADD article:101:tags "technology"
SADD article:101:tags "programming"
SADD article:101:tags "web-development"

SADD article:102:tags "technology"
SADD article:102:tags "ai"
SADD article:102:tags "machine-learning"

# Check if article has specific tag
SISMEMBER article:101:tags "programming"

# Get all tags for article
SMEMBERS article:101:tags

# Remove tag
SREM article:101:tags "web-development"
```

### Use Case: Online Users Tracking
```bash
# Track online users
SADD online_users "user:1001"
SADD online_users "user:1002"
SADD online_users "user:1003"

# Check if user is online
SISMEMBER online_users "user:1001"

# User goes offline
SREM online_users "user:1002"

# Get all online users
SMEMBERS online_users
```

## 5. Sorted Set Operations Test Scenarios

### Use Case: Leaderboard System
```bash
# Add player scores to leaderboard
ZADD game:leaderboard 1500 "player:alice"
ZADD game:leaderboard 1200 "player:bob"
ZADD game:leaderboard 1800 "player:charlie"
ZADD game:leaderboard 1350 "player:david"
ZADD game:leaderboard 1650 "player:eve"

# Get top 3 players
ZRANGE game:leaderboard 0 2

# Get all players (sorted by score)
ZRANGE game:leaderboard 0 -1

# Get player's score
ZSCORE game:leaderboard "player:alice"

# Update player's score
ZADD game:leaderboard 1750 "player:alice"

# Remove player from leaderboard
ZREM game:leaderboard "player:bob"

# Get updated leaderboard
ZRANGE game:leaderboard 0 -1
```

### Use Case: Priority Task Queue
```bash
# Add tasks with priorities (higher number = higher priority)
ZADD priority_tasks 1 "backup_logs"
ZADD priority_tasks 5 "process_payments"
ZADD priority_tasks 3 "send_notifications"
ZADD priority_tasks 8 "security_scan"
ZADD priority_tasks 2 "cleanup_temp_files"

# Get highest priority tasks first (reverse order)
ZRANGE priority_tasks 0 -1

# Get top 2 priority tasks
ZRANGE priority_tasks 0 1

# Update task priority
ZADD priority_tasks 9 "process_payments"

# Process highest priority task (remove it)
ZREM priority_tasks "security_scan"
```

### Use Case: Trending Content
```bash
# Track article views (score = view count)
ZADD trending:articles 150 "article:tech-trends-2024"
ZADD trending:articles 89 "article:ai-revolution"
ZADD trending:articles 234 "article:remote-work-tips"
ZADD trending:articles 67 "article:healthy-coding"
ZADD trending:articles 198 "article:startup-guide"

# Get trending articles (most viewed first)
ZRANGE trending:articles 0 -1

# Get top 3 trending
ZRANGE trending:articles 0 2

# Increment view count
ZADD trending:articles 235 "article:remote-work-tips"

# Get article view count
ZSCORE trending:articles "article:remote-work-tips"
```

## 6. Advanced Test Scenarios

### Use Case: E-commerce Shopping Cart
```bash
# User session
SET user:1001:session "active" EX 1800

# Shopping cart (hash for cart details)
HSET cart:1001 total_items "0"
HSET cart:1001 total_amount "0.00"

# Add items to cart (sorted set for quantity tracking)
ZADD cart:1001:items 2 "product:SKU123"  # 2 wireless headphones
ZADD cart:1001:items 1 "product:SKU456"  # 1 laptop

# Update cart totals
HSET cart:1001 total_items "3"
HSET cart:1001 total_amount "1599.98"

# Get cart items
ZRANGE cart:1001:items 0 -1

# Get cart summary
HGETALL cart:1001

# Update item quantity
ZADD cart:1001:items 3 "product:SKU123"  # Update to 3 headphones

# Remove item from cart
ZREM cart:1001:items "product:SKU456"

# Check final cart
ZRANGE cart:1001:items 0 -1
HGETALL cart:1001
```

### Use Case: Real-time Analytics
```bash
# Page view tracking
ZADD analytics:page_views:2024-01-15 1 "/home"
ZADD analytics:page_views:2024-01-15 1 "/products"
ZADD analytics:page_views:2024-01-15 1 "/home"  # Increment
ZADD analytics:page_views:2024-01-15 1 "/about"
ZADD analytics:page_views:2024-01-15 1 "/products"  # Increment

# Active users tracking
SADD analytics:active_users:2024-01-15 "user:1001"
SADD analytics:active_users:2024-01-15 "user:1002"
SADD analytics:active_users:2024-01-15 "user:1003"

# Error tracking
LPUSH analytics:errors:2024-01-15 "500:database_connection_timeout"
LPUSH analytics:errors:2024-01-15 "404:page_not_found:/invalid-url"
LPUSH analytics:errors:2024-01-15 "503:service_unavailable"

# Get analytics data
ZRANGE analytics:page_views:2024-01-15 0 -1  # Most viewed pages
SMEMBERS analytics:active_users:2024-01-15   # Active users
LRANGE analytics:errors:2024-01-15 0 -1      # Recent errors
```

### Use Case: Cache Management with TTL
```bash
# Cache API responses with different TTLs
SET cache:weather:newyork "{\"temp\":\"72F\",\"condition\":\"sunny\"}" EX 1800
SET cache:news:headlines "[{\"title\":\"Breaking News\"}]" EX 900
SET cache:user:1001:profile "{\"name\":\"John\",\"avatar\":\"url\"}" EX 3600

# Check cache status
TTL cache:weather:newyork
TTL cache:news:headlines
TTL cache:user:1001:profile

# Verify cache hits
GET cache:weather:newyork
GET cache:news:headlines

# Set longer TTL for important data
EXPIRE cache:user:1001:profile 7200

# Check updated TTL
TTL cache:user:1001:profile
```

## 7. Performance and Stress Test Scenarios

### Concurrent Operations Test
```bash
# Multiple clients performing operations simultaneously:
# Client 1: String operations
SET stress:string:1 "value1"
GET stress:string:1
DEL stress:string:1

# Client 2: Hash operations
HSET stress:hash:1 field1 "value1"
HGET stress:hash:1 field1
HDEL stress:hash:1 field1

# Client 3: List operations
LPUSH stress:list:1 "item1"
LPOP stress:list:1

# Client 4: Set operations
SADD stress:set:1 "member1"
SREM stress:set:1 "member1"

# Client 5: Sorted set operations
ZADD stress:zset:1 1.0 "member1"
ZREM stress:zset:1 "member1"
```

### Memory Management Test
```bash
# Create large dataset
# 1000 strings
SET large:string:1 "large_value_content_here..."
SET large:string:2 "large_value_content_here..."
# ... continue to 1000

# 100 hashes with 50 fields each
HSET large:hash:1 field1 "value1"
HSET large:hash:1 field2 "value2"
# ... continue

# Monitor with KEYS command
KEYS large:*

# Cleanup
FLUSHALL
```

## 8. Error Handling Test Scenarios

### Invalid Commands
```bash
# Test error responses
INVALID_COMMAND  # Should return error
GET  # Missing key parameter
SET key  # Missing value parameter
HGET key  # Missing field parameter
ZADD key  # Missing score and member
```

### Type Mismatches
```bash
# Set a string key
SET mykey "string_value"

# Try to use it as other types (should return errors or handle gracefully)
HGET mykey field
LPUSH mykey item
SADD mykey member
ZADD mykey 1.0 member
```

These test scenarios cover all major Redis functionalities and demonstrate real-world use cases for each data type and operation.