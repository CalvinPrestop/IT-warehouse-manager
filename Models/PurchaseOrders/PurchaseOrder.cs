using System.ComponentModel.DataAnnotations;

namespace IT_Warehouse_stock.Models.PurchaseOrders;

public class PurchaseOrder
{
    public Guid Id { get; set; }

    // ✅ Order number from supplier/internal system
    [Required]
    public string OrderNumber { get; set; } = string.Empty;

    // ✅ Supplier name, for example Dell, Ingram, Tech Data
    [Required]
    public string SupplierName { get; set; } = string.Empty;

    // ✅ Person who ordered it
    public string? OrderedBy { get; set; }

    // ✅ Date the order was placed
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // ✅ Expected arrival date
    public DateTime? ExpectedDeliveryDate { get; set; }

    // ✅ Ordered / Partially Received / Received / Cancelled
    [Required]
    public string Status { get; set; } = "Ordered";

    // ✅ Extra information
    public string? Notes { get; set; }

    // ✅ Date created in this system
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ✅ Items inside this order
    public List<PurchaseOrderItem> Items { get; set; } = new();
}