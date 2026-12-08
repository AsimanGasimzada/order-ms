using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;
using order_management_system.Search;

namespace order_management_system.Controllers;

public class CustomersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var q = db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = AzerbaijaniSearch.ToLikePattern(search.Trim());
            q = q.Where(x => EF.Functions.Like(x.FirstName, pattern) || EF.Functions.Like(x.LastName, pattern) || (x.Phone != null && EF.Functions.Like(x.Phone, pattern)));
        }
        ViewBag.Search = search;
        return View(await q.OrderBy(x => x.LastName).ToListAsync());
    }

    public async Task<IActionResult> Details(int id, int page = 1, int pageSize = 20)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (customer is null) return NotFound();
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 10, 100);
        var transactions = db.CustomerDebtTransactions.Where(x => x.CustomerId == id);
        var count = await transactions.CountAsync();
        var model = new CustomerDetailsViewModel
        {
            Customer = customer,
            CurrentDebt = await transactions.SumAsync(x => (decimal?)x.Amount) ?? 0m,
            Transactions = await transactions.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).Include(x => x.Invoice).ToListAsync(),
            Page = page, PageSize = pageSize, TotalCount = count
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDebt(int id, decimal amount, string? description)
    {
        if (!await db.Customers.AnyAsync(x => x.Id == id)) return NotFound();
        if (amount <= 0 || string.IsNullOrWhiteSpace(description))
        {
            TempData["Error"] = "Məbləğ sıfırdan böyük, açıqlama isə boş olmamalıdır.";
            return RedirectToAction(nameof(Details), new { id });
        }
        db.CustomerDebtTransactions.Add(new CustomerDebtTransaction { CustomerId = id, Amount = amount, Description = description.Trim() });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReduceDebt(int id, decimal amount, string? description)
    {
        if (!await db.Customers.AnyAsync(x => x.Id == id)) return NotFound();
        if (amount <= 0 || string.IsNullOrWhiteSpace(description))
        {
            TempData["Error"] = "Məbləğ sıfırdan böyük, açıqlama isə boş olmamalıdır.";
            return RedirectToAction(nameof(Details), new { id });
        }
        db.CustomerDebtTransactions.Add(new CustomerDebtTransaction { CustomerId = id, Amount = -amount, Description = description.Trim() });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Create() => View(new Customer());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Customer c) { if (!ModelState.IsValid) return View(c); db.Add(c); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var c = await db.Customers.FindAsync(id); return c is null ? NotFound() : View(c); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Customer c) { if (id != c.Id) return NotFound(); if (!ModelState.IsValid) return View(c); var dbC = await db.Customers.FindAsync(id); if (dbC is null) return NotFound(); dbC.FirstName = c.FirstName; dbC.LastName = c.LastName; dbC.Phone = c.Phone; dbC.Notes = c.Notes; await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id) { var c = await db.Customers.FindAsync(id); if (c != null) { c.IsDeleted = true; await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
