using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;

namespace order_management_system.Controllers;

public class CustomersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search) { var q=db.Customers.AsQueryable(); if(!string.IsNullOrWhiteSpace(search)) q=q.Where(x=>x.FirstName.Contains(search)||x.LastName.Contains(search)||(x.Phone!=null&&x.Phone.Contains(search))); ViewBag.Search=search; return View(await q.OrderBy(x=>x.LastName).ToListAsync()); }
    public IActionResult Create()=>View(new Customer());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Customer c){if(!ModelState.IsValid)return View(c);db.Add(c);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var c=await db.Customers.FindAsync(id);return c is null?NotFound():View(c);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,Customer c){if(id!=c.Id)return NotFound();if(!ModelState.IsValid)return View(c);var dbC=await db.Customers.FindAsync(id);if(dbC is null)return NotFound();dbC.FirstName=c.FirstName;dbC.LastName=c.LastName;dbC.Phone=c.Phone;dbC.Notes=c.Notes;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var c=await db.Customers.FindAsync(id);if(c!=null){c.IsDeleted=true;await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
