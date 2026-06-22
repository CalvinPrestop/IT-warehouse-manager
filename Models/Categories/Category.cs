using System.ComponentModel.DataAnnotations;

namespace IT_Warehouse_stock.Models.Categories;

public class Category
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}