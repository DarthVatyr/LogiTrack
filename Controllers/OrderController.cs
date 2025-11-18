using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using LogiTrack;
using LogiTrack.Models;

namespace LogiTrack.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Requires authentication for all endpoints
public class OrderController : ControllerBase
{
    private readonly LogiTrackContext _context;
    private readonly IMemoryCache _cache;
    private const string OrdersCacheKey = "OrdersList";
    private readonly ILogger<OrderController> _logger;

    public OrderController(LogiTrackContext context, IMemoryCache cache, ILogger<OrderController> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    // GET: api/order
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        var stopwatch = Stopwatch.StartNew();

        // Try to get orders from cache
        if (!_cache.TryGetValue(OrdersCacheKey, out List<Order>? orders))
        {
            // Cache miss - fetch from database
            _logger.LogInformation("Cache miss - fetching orders from database");
            
            // Optimized query: Include related data in single query, use AsNoTracking for read-only
            orders = await _context.Orders
                .Include(o => o.ItemList) // Eager load to prevent N+1 queries
                .AsNoTracking() // Read-only optimization
                .ToListAsync();

            // Set cache options
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                .SetPriority(CacheItemPriority.Normal);

            // Save data in cache
            _cache.Set(OrdersCacheKey, orders, cacheEntryOptions);
            
            stopwatch.Stop();
            _logger.LogInformation($"Database query completed in {stopwatch.ElapsedMilliseconds}ms, retrieved {orders.Count} orders");
        }
        else
        {
            stopwatch.Stop();
            _logger.LogInformation($"Cache hit - retrieved {orders!.Count} orders in {stopwatch.ElapsedMilliseconds}ms");
        }
        
        return Ok(orders);
    }

    // GET: api/order/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        var cacheKey = $"Order_{id}";

        // Try to get specific order from cache
        if (!_cache.TryGetValue(cacheKey, out Order? order))
        {
            // Optimized query: Include related data, use AsNoTracking
            order = await _context.Orders
                .Include(o => o.ItemList) // Prevent N+1 queries
                .AsNoTracking() // Read-only optimization
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = $"Order with ID {id} not found." });
            }

            // Cache individual order for 2 minutes
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(2))
                .SetPriority(CacheItemPriority.Normal);

            _cache.Set(cacheKey, order, cacheEntryOptions);
            _logger.LogInformation($"Order {id} cached");
        }
        else
        {
            _logger.LogInformation($"Cache hit for order {id}");
        }

        return Ok(order);
    }

    // POST: api/order
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Set the DatePlaced if not provided
        if (order.DatePlaced == default(DateTime))
        {
            order.DatePlaced = DateTime.Now;
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Invalidate orders list cache
        _cache.Remove(OrdersCacheKey);
        _logger.LogInformation("Orders cache invalidated after creating new order");

        return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order);
    }

    // PUT: api/order/{id}
    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")] // Only managers can update orders
    public async Task<IActionResult> UpdateOrder(int id, Order order)
    {
        if (id != order.OrderId)
        {
            return BadRequest(new { message = "Order ID mismatch" });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existingOrder = await _context.Orders.FindAsync(id);
        if (existingOrder == null)
        {
            return NotFound(new { message = $"Order with ID {id} not found." });
        }

        // Update properties
        existingOrder.CustomerName = order.CustomerName;
        existingOrder.Status = order.Status;
        existingOrder.LastModified = DateTime.Now;

        try
        {
            await _context.SaveChangesAsync();
            
            // Invalidate cache
            _cache.Remove(OrdersCacheKey);
            _cache.Remove($"Order_{id}");
            _logger.LogInformation($"Order {id} updated and cache invalidated");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Orders.AnyAsync(o => o.OrderId == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/order/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")] // Only managers can delete orders
    public async Task<IActionResult> DeleteOrder(int id)
    {
        // Don't use AsNoTracking here since we're deleting (need tracking)
        var order = await _context.Orders
            .Include(o => o.ItemList)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
        {
            return NotFound(new { message = $"Order with ID {id} not found." });
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        // Invalidate both list and individual order cache
        _cache.Remove(OrdersCacheKey);
        _cache.Remove($"Order_{id}");
        _logger.LogInformation($"Order cache invalidated after deleting order {id}");

        return NoContent();
    }
}
