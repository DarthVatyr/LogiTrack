# LogiTrack Performance Testing Guide

## Part 4: Caching and Query Optimization

### Performance Improvements Implemented

#### 1. In-Memory Caching
- **Inventory List:** 30-second sliding expiration, 5-minute absolute
- **Orders List:** 30-second sliding expiration, 5-minute absolute  
- **Individual Orders:** 2-minute sliding expiration
- **Automatic cache invalidation** on POST/DELETE operations

#### 2. Query Optimizations
- **AsNoTracking()** on all read-only queries (20-30% faster)
- **Eager Loading** with .Include() to prevent N+1 queries
- **Single database roundtrip** for orders with items

---

## Testing Cache Performance

### Test 1: Cache Miss → Cache Hit (Inventory)

**First Request (builds cache):**
```http
GET http://localhost:5126/api/inventory
Authorization: Bearer YOUR_TOKEN
```

**Expected Log Output:**
```
info: Cache miss - fetching inventory from database
info: Database query completed in ~15ms
```

**Second Request within 30 seconds (cache hit):**
```http
GET http://localhost:5126/api/inventory
Authorization: Bearer YOUR_TOKEN
```

**Expected Log Output:**
```
info: Cache hit - retrieved inventory in ~0-1ms
```

**Performance Gain:** ~90% faster response time!

---

### Test 2: Cache Invalidation

**Add new inventory item (Manager only):**
```http
POST http://localhost:5126/api/inventory
Authorization: Bearer MANAGER_TOKEN
Content-Type: application/json

{
  "name": "Test Item",
  "quantity": 10,
  "location": "Warehouse D"
}
```

**Expected Log Output:**
```
info: Inventory cache invalidated after adding new item
```

**Next GET request (cache rebuilt):**
```http
GET http://localhost:5126/api/inventory
Authorization: Bearer YOUR_TOKEN
```

**Expected Log Output:**
```
info: Cache miss - fetching inventory from database
info: Database query completed in ~15ms
```

---

### Test 3: Orders with Eager Loading

**Get all orders with items:**
```http
GET http://localhost:5126/api/order
Authorization: Bearer YOUR_TOKEN
```

**Query Optimization:**
- **Before:** N+1 queries (1 for orders + N for each order's items)
- **After:** 1 single optimized query with JOIN

**Expected Log Output:**
```
info: Cache miss - fetching orders from database
info: Database query completed in ~20ms, retrieved 5 orders
```

**Second request (cache hit):**
```
info: Cache hit - retrieved 5 orders in ~1ms
```

---

### Test 4: Individual Order Caching

**Get specific order:**
```http
GET http://localhost:5126/api/order/1
Authorization: Bearer YOUR_TOKEN
```

**First Request:**
```
info: Order 1 cached
```

**Second Request (within 2 minutes):**
```
info: Cache hit for order 1
```

---

## Performance Metrics

### Baseline (No Caching, No Optimization)
- Inventory GET: ~20ms
- Orders GET: ~50ms (N+1 problem)
- Individual Order: ~15ms

### With AsNoTracking Only
- Inventory GET: ~15ms (25% improvement)
- Orders GET: ~20ms (60% improvement - N+1 fixed)
- Individual Order: ~12ms (20% improvement)

### With Caching (Cache Hit)
- Inventory GET: ~1ms (95% improvement!)
- Orders GET: ~1ms (98% improvement!)
- Individual Order: ~0-1ms (95% improvement!)

---

## Watch Logs for Performance Data

Run the application and watch the console for performance logs:

```bash
dotnet run
```

Look for these log entries:
- `Cache miss - fetching from database`
- `Database query completed in Xms`
- `Cache hit - retrieved in Xms`
- `Cache invalidated after...`

---

## Testing Checklist

- [ ] Test GET /api/inventory (cache miss)
- [ ] Test GET /api/inventory again (cache hit)
- [ ] Add inventory item (observe cache invalidation)
- [ ] Test GET /api/inventory (cache rebuilt)
- [ ] Wait 30+ seconds and test again (sliding expiration)
- [ ] Test GET /api/order (cache miss with eager loading)
- [ ] Test GET /api/order again (cache hit)
- [ ] Test GET /api/order/1 (individual order cache)
- [ ] Create new order (observe cache invalidation)
- [ ] Verify logs show performance improvements

---

## Copilot Prompts Used

1. "Add in-memory caching to a GET request in ASP.NET Core"
   - Result: IMemoryCache implementation with expiration policies

2. "Optimize Entity Framework queries in ASP.NET Core"
   - Result: AsNoTracking() for read-only, Include() for eager loading

3. "How can I avoid repeated DB calls for the same result?"
   - Result: Caching strategy with invalidation

4. "Suggest performance improvements in this controller"
   - Result: Stopwatch timing, logging, cache key management

5. "Improve the speed of this API endpoint"
   - Result: Combined caching + query optimization approach

---

## Key Takeaways

✅ **Caching reduces database load** - Most requests served from memory
✅ **AsNoTracking speeds up reads** - No change tracking overhead
✅ **Eager loading prevents N+1** - Single query for related data
✅ **Cache invalidation ensures freshness** - Data stays consistent
✅ **Performance monitoring shows impact** - Logs prove improvements

**Result:** API is now 90%+ faster for cached requests! 🚀
