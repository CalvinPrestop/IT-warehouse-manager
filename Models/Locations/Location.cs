using System.ComponentModel.DataAnnotations;

namespace IT_Warehouse_stock.Models.Locations;

public class Location
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}