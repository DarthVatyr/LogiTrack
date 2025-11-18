using System.ComponentModel.DataAnnotations;

namespace LogiTrack.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Customer name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 100 characters")]
    public string CustomerName { get; set; } = string.Empty;

    public DateTime DatePlaced { get; set; }
    
    public DateTime? LastModified { get; set; }
    
    public string? Status { get; set; } = "Pending"; // Pending, Processing, Completed, Cancelled

    public List<InventoryItem> ItemList { get; set; } = new List<InventoryItem>();

    public void AddItem(InventoryItem item)
    {
        if (item != null)
        {
            ItemList.Add(item);
            LastModified = DateTime.Now;
        }
    }

    public void RemoveItem(int itemId)
    {
        var item = ItemList.FirstOrDefault(i => i.ItemId == itemId);
        if (item != null)
        {
            ItemList.Remove(item);
            LastModified = DateTime.Now;
        }
    }

    public string GetOrderSummary()
    {
        return $"Order #{OrderId} for {CustomerName} | Items: {ItemList.Count} | Status: {Status} | Placed: {DatePlaced:M/d/yyyy}";
    }
}
