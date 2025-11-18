using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using LogiTrack.Models;

namespace LogiTrack;

public class LogiTrackContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Order> Orders { get; set; }

    public LogiTrackContext(DbContextOptions<LogiTrackContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Required for Identity

        // Configure one-to-many relationship between Order and InventoryItem
        // Each InventoryItem can belong to one Order, and each Order can have many InventoryItems
        modelBuilder.Entity<InventoryItem>()
            .HasOne<Order>()
            .WithMany(o => o.ItemList)
            .IsRequired(false);
    }
}
