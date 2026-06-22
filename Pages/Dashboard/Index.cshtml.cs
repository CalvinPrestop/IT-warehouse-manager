using IT_Warehouse_stock.Data;
using IT_Warehouse_stock.Models.Assets;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace IT_Warehouse_stock.Pages.Dashboard;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // =======================================
    // ✅ Dashboard Counter Cards
    // =======================================
    public int TotalAssets { get; set; }
    public int AvailableAssets { get; set; }
    public int AssignedAssets { get; set; }
    public int TotalLocations { get; set; }
    public int TotalCategories { get; set; }

    // =======================================
    // ✅ Latest assets shown on dashboard
    // =======================================
    public List<Asset> RecentAssets { get; set; } = new();

    public async Task OnGetAsync()
    {
        // ✅ Count all assets
        TotalAssets = await _db.Assets.CountAsync();

        // ✅ Count assets still available in warehouse
        AvailableAssets = await _db.Assets
            .CountAsync(x => x.Status == "Available");

        // ✅ Count assets assigned to someone/project/customer
        AssignedAssets = await _db.Assets
            .CountAsync(x => x.Status == "Assigned");

        // ✅ Count warehouse locations
        TotalLocations = await _db.Locations.CountAsync();

        // ✅ Count asset categories
        TotalCategories = await _db.Categories.CountAsync();

        // ✅ Load newest 10 assets
        RecentAssets = await _db.Assets
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(10)
            .ToListAsync();
    }
}