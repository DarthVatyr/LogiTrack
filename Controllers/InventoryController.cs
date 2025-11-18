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
public class InventoryController : ControllerBase
{
    private readonly LogiTrackContext _context;
    private readonly IMemoryCache _cache;
    private const string InventoryCacheKey = "InventoryList";
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(LogiTrackContext context, IMemoryCache cache, ILogger<InventoryController> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    // GET: api/inventory
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryItem>>> GetInventoryItems()
    {
        var stopwatch = Stopwatch.StartNew();

        // Try to get items from cache
        if (!_cache.TryGetValue(InventoryCacheKey, out List<InventoryItem>? items))
        {
            // Cache miss - fetch from database
            _logger.LogInformation("Cache miss - fetching inventory from database");
            
            items = await _context.InventoryItems
                .AsNoTracking() // Optimize read-only query
                .ToListAsync();

            // Set cache options
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                .SetPriority(CacheItemPriority.Normal);

            // Save data in cache
            _cache.Set(InventoryCacheKey, items, cacheEntryOptions);
            
            stopwatch.Stop();
            _logger.LogInformation($"Database query completed in {stopwatch.ElapsedMilliseconds}ms");
        }
        else
        {
            stopwatch.Stop();
            _logger.LogInformation($"Cache hit - retrieved inventory in {stopwatch.ElapsedMilliseconds}ms");
        }

        return Ok(items);
    }

    // GET: api/inventory/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<InventoryItem>> GetInventoryItem(int id)
    {
        // Use AsNoTracking for read-only queries
        var item = await _context.InventoryItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.ItemId == id);

        if (item == null)
        {
            return NotFound(new { message = $"Inventory item with ID {id} not found." });
        }

        return Ok(item);
    }

    // POST: api/inventory
    [HttpPost]
    [Authorize(Roles = "Manager")] // Only managers can add inventory
    public async Task<ActionResult<InventoryItem>> AddInventoryItem(InventoryItem item)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();

        // Invalidate cache when data changes
        _cache.Remove(InventoryCacheKey);
        _logger.LogInformation("Inventory cache invalidated after adding new item");

        return CreatedAtAction(nameof(GetInventoryItem), new { id = item.ItemId }, item);
    }

    // PUT: api/inventory/{id}
    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")] // Only managers can update inventory
    public async Task<IActionResult> UpdateInventoryItem(int id, InventoryItem item)
    {
        if (id != item.ItemId)
        {
            return BadRequest(new { message = "Item ID mismatch" });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existingItem = await _context.InventoryItems.FindAsync(id);
        if (existingItem == null)
        {
            return NotFound(new { message = $"Inventory item with ID {id} not found." });
        }

        // Update properties
        existingItem.Name = item.Name;
        existingItem.Quantity = item.Quantity;
        existingItem.Location = item.Location;
        existingItem.LastUpdated = DateTime.Now;

        try
        {
            await _context.SaveChangesAsync();
            
            // Invalidate cache when data changes
            _cache.Remove(InventoryCacheKey);
            _logger.LogInformation($"Inventory item {id} updated and cache invalidated");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.InventoryItems.AnyAsync(i => i.ItemId == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/inventory/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")] // Only managers can delete inventory
    public async Task<IActionResult> DeleteInventoryItem(int id)
    {
        var item = await _context.InventoryItems.FindAsync(id);

        if (item == null)
        {
            return NotFound(new { message = $"Inventory item with ID {id} not found." });
        }

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();

        // Invalidate cache when data changes
        _cache.Remove(InventoryCacheKey);
        _logger.LogInformation("Inventory cache invalidated after deleting item");

        return NoContent();
    }
}
