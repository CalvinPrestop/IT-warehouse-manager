using System.ComponentModel.DataAnnotations;

namespace IT_Warehouse_stock.Models.Assets;

public class Asset
{
    // =======================================
    // ✅ Primary Key
    // =======================================
    public Guid Id { get; set; }

    // =======================================
    // ✅ Internal Asset Tag
    // Example:
    // PC0001
    // SC0001
    // PR0001
    // =======================================
    [Required]
    public string AssetTag { get; set; } = string.Empty;

    // =======================================
    // ✅ Manufacturer Serial Number
    // =======================================
    [Required]
    public string SerialNumber { get; set; } = string.Empty;

    // =======================================
    // ✅ Category Reference
    // =======================================
    public Guid CategoryId { get; set; }

    // =======================================
    // ✅ Location Reference
    // =======================================
    public Guid LocationId { get; set; }

    // =======================================
    // ✅ Manufacturer
    // Example:
    // Dell
    // Zebra
    // Epson
    // Elo
    // =======================================
    [Required]
    public string Brand { get; set; } = string.Empty;

    // =======================================
    // ✅ Model Number
    // =======================================
    [Required]
    public string Model { get; set; } = string.Empty;

    // =======================================
    // ✅ Asset Status
    //
    // Available
    // Reserved
    // Assigned
    // Repair
    // Defective
    // Disposed
    // =======================================
    [Required]
    public string Status { get; set; } = "Available";

    // =======================================
    // ✅ Assigned Person / Customer
    // =======================================
    public string? AssignedTo { get; set; }

    // =======================================
    // ✅ Job / Order Number
    //
    // Example:
    // 26001
    // 26002
    // =======================================
    public string? JobNumber { get; set; }

    // =======================================
    // ✅ Date Reserved For Job
    // =======================================
    public DateTime? ReservedAt { get; set; }

    // =======================================
    // ✅ Purchase Date
    // =======================================
    public DateTime? PurchaseDate { get; set; }

    // =======================================
    // ✅ Warranty Expiration
    // =======================================
    public DateTime? WarrantyUntil { get; set; }

    // =======================================
    // ✅ Notes
    // =======================================
    public string? Notes { get; set; }

    // =======================================
    // ✅ Asset Created Date
    // =======================================
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}