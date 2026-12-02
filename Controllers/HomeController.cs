using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;

namespace order_management_system.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = db.Products.Include(p => p.Category).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => p.Name.Contains(search) || (p.Code != null && p.Code.Contains(search)));
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId);
        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Search = search; ViewBag.CategoryId = categoryId;
        ViewBag.ProductCount = await db.Products.CountAsync(); ViewBag.CategoryCount = await db.Categories.CountAsync();
        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }
}
