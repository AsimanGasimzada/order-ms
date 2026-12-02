using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;
namespace order_management_system.Controllers;
public class AliasesController(AppDbContext db) : Controller
{
 public async Task<IActionResult> Index(int productId){var p=await db.Products.Include(x=>x.Aliases).FirstOrDefaultAsync(x=>x.Id==productId);return p is null?NotFound():View(p);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Add(int productId,string name){name=name.Trim();if(name.Length>0&&!await db.ProductAliases.AnyAsync(x=>x.Name==name))db.ProductAliases.Add(new ProductAlias{ProductId=productId,Name=name});await db.SaveChangesAsync();return RedirectToAction(nameof(Index),new{productId});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id,int productId){var a=await db.ProductAliases.FindAsync(id);if(a!=null)db.ProductAliases.Remove(a);await db.SaveChangesAsync();return RedirectToAction(nameof(Index),new{productId});}
}
