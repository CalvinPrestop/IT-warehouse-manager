using System.ComponentModel.DataAnnotations;

namespace IT_Warehouse_stock.Models.PurchaseOrders;

public class PurchaseOrderItem
{
    public Guid Id { get; set; }

    // ✅ Links this item to the main purchase order
    public Guid PurchaseOrderId { get; set; }

    public PurchaseOrder? PurchaseOrder { get; set; }

    // ✅ Product name, for example Dell OptiPlex PC
    [Required]
    public string ProductName { get; set; } = string.Empty;

    // ✅ Category, for example PC, Scanner, Printer
    public string? CategoryName { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    // ✅ How many were ordered
    public int QuantityOrdered { get; set; }

    // ✅ How many already arrived
    public int QuantityReceived { get; set; }

    public string? Notes { get; set; }
}