// ========================================
// Asset Create Page
// Creates new warehouse stock
// ========================================

using IT_Warehouse_stock.Data;
using IT_Warehouse_stock.Models.Assets;
using IT_Warehouse_stock.Models.Categories;
using IT_Warehouse_stock.Models.Locations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace IT_Warehouse_stock.Pages.Assets;

public class CreateModel : PageModel
{
    // ========================================
    // Database connection
    // ========================================
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db)
    {
        _db = db;
    }

    // ========================================
    // Asset being created
    // ========================================
    [BindProperty]
    public Asset Asset { get; set; } = new();

    // ========================================
    // Category dropdown
    // ========================================
    public List<Category> Categories { get; set; } = new();

    // ========================================
    // Location dropdown
    // ========================================
    public List<Location> Locations { get; set; } = new();

    // ========================================
    // Load page
    // ========================================
    public async Task OnGetAsync()
    {
        Categories = await _db.Categories
            .OrderBy(x => x.Name)
            .ToListAsync();

        Locations = await _db.Locations
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    // ========================================
    // Save Asset
    // ========================================
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Categories = await _db.Categories.ToListAsync();
            Locations = await _db.Locations.ToListAsync();

            return Page();
        }

        Asset.Id = Guid.NewGuid();

        _db.Assets.Add(Asset);

        await _db.SaveChangesAsync();

        return RedirectToPage("/Assets/Index");
    }
}