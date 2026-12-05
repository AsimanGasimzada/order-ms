using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Search;

namespace order_management_system.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = db.Products.Include(p => p.Category).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search)) { var pattern=AzerbaijaniSearch.ToLikePattern(search.Trim()); query = query.Where(p => EF.Functions.Like(p.Name, pattern) || (p.Code != null && EF.Functions.Like(p.Code, pattern))); }
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId);
        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Search = search; ViewBag.CategoryId = categoryId;
        ViewBag.ProductCount = await db.Products.CountAsync(); ViewBag.CategoryCount = await db.Categories.CountAsync();
        ViewBag.ActiveProductCount = await db.Products.CountAsync(p => p.IsActive);
        query = query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id);
        if (string.IsNullOrWhiteSpace(search) && !categoryId.HasValue)
            query = query.Take(20);
        return View(await query.ToListAsync());
    }
}
