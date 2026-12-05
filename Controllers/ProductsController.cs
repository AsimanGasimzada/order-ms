using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;
using order_management_system.Search;

namespace order_management_system.Controllers;

public class ProductsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, bool? isActive, decimal? minPrice, decimal? maxPrice, int page = 1, int pageSize = 20)
    {
        page = Math.Max(page, 1); pageSize = Math.Clamp(pageSize, 10, 100);
        var query = db.Products.Include(p => p.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) { var pattern=AzerbaijaniSearch.ToLikePattern(search.Trim()); query = query.Where(p => EF.Functions.Like(p.Name, pattern) || (p.Code != null && EF.Functions.Like(p.Code, pattern)) || p.Aliases.Any(a=>EF.Functions.Like(a.Name, pattern))); }
        if (categoryId.HasValue) query=query.Where(p=>p.CategoryId==categoryId);
        if (isActive.HasValue) query=query.Where(p=>p.IsActive==isActive.Value);
        if (minPrice.HasValue) query=query.Where(p=>p.Price>=minPrice.Value);
        if (maxPrice.HasValue) query=query.Where(p=>p.Price<=maxPrice.Value);
        var count=await query.CountAsync();
        var products=await query.OrderBy(p=>p.Name).ThenBy(p=>p.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        ViewBag.Categories=await db.Categories.OrderBy(c=>c.Name).Select(c=>new {c.Id,c.Name,c.ParentCategoryId}).ToListAsync();
        return View(new ProductIndexViewModel{Products=products,Search=search,CategoryId=categoryId,IsActive=isActive,MinPrice=minPrice,MaxPrice=maxPrice,Page=page,PageSize=pageSize,TotalCount=count});
    }
    public async Task<IActionResult> Create() { await LoadCategories(); return View(new Product()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid) { await LoadCategories(product.CategoryId); return View(product); }
        db.Products.Add(product); await db.SaveChangesAsync(); TempData["Success"] = "Məhsul əlavə edildi."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.Include(p=>p.CustomerDiscounts).FirstOrDefaultAsync(p=>p.Id==id); if (product is null) return NotFound();
        ViewBag.DiscountRows = await db.CustomerProductDiscounts.Include(x=>x.Customer).Where(x=>x.ProductId==id).ToListAsync();
        ViewBag.AvailableCustomers = await db.Customers.OrderBy(c=>c.LastName).ThenBy(c=>c.FirstName).ToListAsync();
        await LoadCategories(product.CategoryId); return View(product);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return NotFound();
        if (!ModelState.IsValid) { ViewBag.DiscountRows=await db.CustomerProductDiscounts.Include(x=>x.Customer).Where(x=>x.ProductId==id).ToListAsync(); ViewBag.AvailableCustomers=await db.Customers.OrderBy(c=>c.LastName).ToListAsync(); await LoadCategories(product.CategoryId); return View(product); }
        var existing=await db.Products.Include(p=>p.CustomerDiscounts).FirstOrDefaultAsync(p=>p.Id==id); if(existing is null)return NotFound();
        existing.Name=product.Name;existing.Code=product.Code;existing.Price=product.Price;existing.Unit=product.Unit;existing.CategoryId=product.CategoryId;existing.Description=product.Description;existing.IsActive=product.IsActive;existing.ExtraFeature1=product.ExtraFeature1;existing.ExtraFeature2=product.ExtraFeature2;
        foreach(var current in existing.CustomerDiscounts.ToList()){var raw=Request.Form[$"Discounts[{current.CustomerId}]"].ToString();if(decimal.TryParse(raw,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out var amount)&&amount>0)current.DiscountPrice=amount;else db.CustomerProductDiscounts.Remove(current);}
        foreach(var item in Request.Form.Where(x=>x.Key.StartsWith("Discounts["))){if(!int.TryParse(item.Key[10..].TrimEnd(']'),out var customerId)||existing.CustomerDiscounts.Any(x=>x.CustomerId==customerId)||!await db.Customers.AnyAsync(x=>x.Id==customerId))continue;if(decimal.TryParse(item.Value,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out var amount)&&amount>0)db.CustomerProductDiscounts.Add(new CustomerProductDiscount{ProductId=id,CustomerId=customerId,DiscountPrice=amount});}
        await db.SaveChangesAsync(); TempData["Success"] = "Məhsul yeniləndi."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        return product is null ? NotFound() : View(product);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is not null) { product.IsDeleted=true; await db.SaveChangesAsync(); TempData["Success"] = "Məhsul silindi."; }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadCategories(int? selected = null) { ViewBag.Categories = await db.Categories.Select(c=>new {c.Id,c.Name}).ToListAsync(); ViewBag.SelectedCategoryId=selected; }
}
