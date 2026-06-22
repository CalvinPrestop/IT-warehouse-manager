namespace IT_Warehouse_stock.Models.Assets;

public class AssetHistory
{
    public Guid Id { get; set; }

    public Guid AssetId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}