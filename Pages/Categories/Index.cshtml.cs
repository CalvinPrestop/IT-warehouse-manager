// ========================================
// Categories List Page
// Shows all asset categories
// ========================================

using IT_Warehouse_stock.Data;
using IT_Warehouse_stock.Models.Categories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace IT_Warehouse_stock.Pages.Categories;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // ========================================
    // ✅ List of categories from Azure SQL
    // ========================================
    public List<Category> Categories { get; set; } = new();

    public async Task OnGetAsync()
    {
        // ========================================
        // ✅ Load all categories alphabetically
        // ========================================
        Categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}