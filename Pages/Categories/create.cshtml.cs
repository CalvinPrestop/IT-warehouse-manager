// ========================================
// ✅ Category Create Page
// Creates new asset categories
// ========================================

using IT_Warehouse_stock.Data;
using IT_Warehouse_stock.Models.Categories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IT_Warehouse_stock.Pages.Categories;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db)
    {
        _db = db;
    }

    // ✅ Category being created
    [BindProperty]
    public Category Category { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // ✅ If form has errors, stay on page
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // ✅ Generate new ID
        Category.Id = Guid.NewGuid();

        // ✅ Save to Azure SQL
        _db.Categories.Add(Category);
        await _db.SaveChangesAsync();

        // ✅ Return to category list
        return RedirectToPage("/Categories/Index");
    }
}