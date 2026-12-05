using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;
using order_management_system.Search;

namespace order_management_system.Controllers;

public class CategoriesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.Include(c => c.Products).OrderBy(c => c.Name).ToListAsync());
    [HttpGet] public async Task<IActionResult> Search(string? term) { var pattern=string.IsNullOrWhiteSpace(term)?null:AzerbaijaniSearch.ToLikePattern(term.Trim()); return Json(await db.Categories.Where(c => pattern == null || EF.Functions.Like(c.Name, pattern)).OrderBy(c => c.Name).Select(c => new { id=c.Id, name=c.Name, parent=c.ParentCategory != null ? c.ParentCategory.Name : null }).Take(30).ToListAsync()); }
    public async Task<IActionResult> Create() { await LoadParents(); return View(new Category()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (category.ParentCategoryId.HasValue && !await db.Categories.AnyAsync(c => c.Id == category.ParentCategoryId))
            ModelState.AddModelError(nameof(category.ParentCategoryId), "Seçilmiş üst kateqoriya tapılmadı.");
        if (!ModelState.IsValid) { await LoadParents(category.ParentCategoryId); return View(category); }
        db.Add(category); await db.SaveChangesAsync(); TempData["Success"] = "Kateqoriya əlavə edildi."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id); if (category is null) return NotFound();
        await LoadParents(category.ParentCategoryId, id); return View(category);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return NotFound();
        if (category.ParentCategoryId == id) ModelState.AddModelError(nameof(category.ParentCategoryId), "Kateqoriya özü özünün üst kateqoriyası ola bilməz.");
        if (category.ParentCategoryId.HasValue && (!await db.Categories.AnyAsync(c => c.Id == category.ParentCategoryId) || await IsDescendant(category.ParentCategoryId.Value, id)))
            ModelState.AddModelError(nameof(category.ParentCategoryId), "Kateqoriya öz alt kateqoriyasına bağlana bilməz.");
        if (!ModelState.IsValid) { await LoadParents(category.ParentCategoryId, id); return View(category); }
        db.Update(category); await db.SaveChangesAsync(); TempData["Success"] = "Kateqoriya yeniləndi."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.Include(c => c.ParentCategory).Include(c => c.Children).Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        return category is null ? NotFound() : View(category);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await db.Categories.Include(c => c.Children).Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return RedirectToAction(nameof(Index));
        if (category.Children.Count > 0) { TempData["Error"] = "Əvvəlcə alt kateqoriyaları başqa yerə köçürün və ya silin."; return RedirectToAction(nameof(Index)); }
        foreach (var product in category.Products) product.CategoryId = null;
        category.IsDeleted=true; await db.SaveChangesAsync(); TempData["Success"] = "Kateqoriya silindi."; return RedirectToAction(nameof(Index));
    }
    private async Task LoadParents(int? selected = null, int? excludeId = null)
    {
        var cats = await db.Categories.Where(c => excludeId == null || c.Id != excludeId).OrderBy(c => c.Name).ToListAsync();
        ViewBag.Parents = new SelectList(cats, "Id", "Name", selected);
    }
    private async Task<bool> IsDescendant(int candidateId, int categoryId)
    {
        var current = await db.Categories.Where(c => c.Id == candidateId).Select(c => c.ParentCategoryId).FirstOrDefaultAsync();
        while (current.HasValue)
        {
            if (current.Value == categoryId) return true;
            current = await db.Categories.Where(c => c.Id == current.Value).Select(c => c.ParentCategoryId).FirstOrDefaultAsync();
        }
        return false;
    }
}
