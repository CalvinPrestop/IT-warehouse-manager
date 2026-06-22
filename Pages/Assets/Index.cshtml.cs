using IT_Warehouse_stock.Data;
using IT_Warehouse_stock.Models.Assets;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace IT_Warehouse_stock.Pages.Assets;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // =======================================
    // ✅ List of all assets from Azure SQL
    // =======================================
    public List<Asset> Assets { get; set; } = new();

    public async Task OnGetAsync()
    {
        // =======================================
        // ✅ Load newest assets first
        // =======================================
        Assets = await _db.Assets
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}