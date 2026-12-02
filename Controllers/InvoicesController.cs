using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;
namespace order_management_system.Controllers;
public class InvoicesController(AppDbContext db):Controller
{
 public async Task<IActionResult> Index(string? customer,DateTime? from,DateTime? to,int page=1,int pageSize=20){page=Math.Max(page,1);pageSize=Math.Clamp(pageSize,10,100);var query=db.Invoices.AsQueryable();if(!string.IsNullOrWhiteSpace(customer)){var term=customer.Trim();query=query.Where(x=>(x.CustomerName!=null&&x.CustomerName.Contains(term))||(x.CustomerPhone!=null&&x.CustomerPhone.Contains(term))||x.Number.Contains(term));}if(from.HasValue){var start=from.Value.Date;query=query.Where(x=>x.IssuedAt>=start);}if(to.HasValue){var end=to.Value.Date.AddDays(1);query=query.Where(x=>x.IssuedAt<end);}var count=await query.CountAsync();var rows=await query.OrderByDescending(x=>x.IssuedAt).ThenByDescending(x=>x.Id).Skip((page-1)*pageSize).Take(pageSize).Include(x=>x.Lines).ToListAsync();return View(new InvoiceIndexViewModel{Invoices=rows,Customer=customer,From=from,To=to,Page=page,PageSize=pageSize,TotalCount=count});}
 public async Task<IActionResult> Create(){await Load();return View(new InvoiceForm());}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(InvoiceForm form){form.Lines=form.Lines.Where(x=>!string.IsNullOrWhiteSpace(x.ProductName)).ToList();if(form.Lines.Count==0)ModelState.AddModelError("","Fakturaya ən azı bir məhsul əlavə edin.");if(!ModelState.IsValid){await Load(form.CustomerId);return View(form);}
 var customer=form.CustomerId.HasValue?await db.Customers.FindAsync(form.CustomerId.Value):null;
 var localNow=DateTime.UtcNow.AddHours(4); // Azerbaijan is UTC+04:00.
 var invoice=new Invoice{Number=$"F-{localNow:yyyyMMdd-HHmmss}-{Random.Shared.Next(10,99)}",IssuedAt=localNow,CustomerId=customer?.Id,CustomerName=customer is null?form.CustomerName:$"{customer.FirstName} {customer.LastName}",CustomerPhone=customer?.Phone??form.CustomerPhone,Notes=form.Notes,CreatedBy=User.Identity?.Name};
 var customerDiscounts=customer==null?new Dictionary<int,decimal>():await db.CustomerProductDiscounts.Where(d=>d.CustomerId==customer.Id).ToDictionaryAsync(d=>d.ProductId,d=>d.DiscountPrice);
 foreach(var row in form.Lines){var product=row.ProductId.HasValue?await db.Products.FindAsync(row.ProductId.Value):null;if(product==null){product=await db.Products.Include(x=>x.Aliases).FirstOrDefaultAsync(x=>x.Name.ToLower()==row.ProductName.Trim().ToLower()||x.Aliases.Any(a=>a.Name.ToLower()==row.ProductName.Trim().ToLower()));}
 if(product==null){product=new Product{Name=row.ProductName.Trim(),Unit=row.Unit,Price=row.UnitPrice,CreatedBy=User.Identity?.Name};db.Products.Add(product);await db.SaveChangesAsync();}
 else if(row.ProductId.HasValue){row.UnitPrice=customerDiscounts.TryGetValue(product.Id,out var customerPrice)?customerPrice:product.Price;}
 if(form.SavePriceChanges&&product.Price!=row.UnitPrice){product.Price=row.UnitPrice;product.UpdatedBy=User.Identity?.Name;}
 var finalPrice=customerDiscounts.TryGetValue(product.Id,out var discounted)?discounted:row.UnitPrice;
 if(customerDiscounts.TryGetValue(product.Id,out discounted))row.UnitPrice=discounted;
 invoice.Lines.Add(new InvoiceLine{ProductId=product.Id,ProductName=product.Name,Unit=string.IsNullOrWhiteSpace(row.Unit)?product.Unit:row.Unit,Quantity=row.Quantity,UnitPrice=finalPrice});}
 db.Invoices.Add(invoice);await db.SaveChangesAsync();return RedirectToAction(nameof(Receipt),new{id=invoice.Id});}
 public async Task<IActionResult> Receipt(int id){var inv=await db.Invoices.Include(x=>x.Lines).Include(x=>x.Customer).FirstOrDefaultAsync(x=>x.Id==id);return inv is null?NotFound():View(inv);}
 [HttpGet] public async Task<IActionResult> SearchProducts(string? term,int? customerId){if(string.IsNullOrWhiteSpace(term)||term.Trim().Length<2)return Json(Array.Empty<object>());var key=term.Trim();var products=await db.Products.Include(x=>x.Aliases).Where(x=>x.IsActive&&(x.Name.Contains(key)||(x.Code!=null&&x.Code.Contains(key))||x.Aliases.Any(a=>a.Name.Contains(key)))).OrderBy(x=>x.Name).Take(12).ToListAsync();var discounts=customerId.HasValue?await db.CustomerProductDiscounts.Where(x=>x.CustomerId==customerId).ToDictionaryAsync(x=>x.ProductId,x=>x.DiscountPrice):new Dictionary<int,decimal>();return Json(products.Select(x=>new{id=x.Id,name=x.Name,unit=x.Unit,price=x.Price,discountPrice=discounts.GetValueOrDefault(x.Id),aliases=x.Aliases.Select(a=>a.Name)}));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> QuickCreateProduct([FromBody] QuickProductRequest request){if(string.IsNullOrWhiteSpace(request.Name))return BadRequest(new{error="Məhsul adı tələb olunur."});var name=request.Name.Trim();var existing=await db.Products.FirstOrDefaultAsync(x=>x.Name.ToLower()==name.ToLower());if(existing!=null)return Json(new{id=existing.Id,name=existing.Name,unit=existing.Unit,price=existing.Price,discountPrice=0m});var product=new Product{Name=name,Unit=string.IsNullOrWhiteSpace(request.Unit)?"ədəd":request.Unit.Trim(),Price=request.Price,IsActive=true};db.Products.Add(product);await db.SaveChangesAsync();return Json(new{id=product.Id,name=product.Name,unit=product.Unit,price=product.Price,discountPrice=0m});}
 private async Task Load(int? selected=null){ViewBag.Customers=await db.Customers.OrderBy(x=>x.LastName).Select(x=>new{id=x.Id,name=x.FirstName+" "+x.LastName}).ToListAsync();ViewBag.SelectedCustomer=selected;}
}
public sealed class QuickProductRequest{public string Name{get;set;}="";public string Unit{get;set;}="ədəd";public decimal Price{get;set;}}
