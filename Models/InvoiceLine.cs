using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class InvoiceLine : AuditableEntity
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [Required, StringLength(160)] public string ProductName { get; set; } = "";
    [StringLength(30)] public string Unit { get; set; } = "ədəd";
    [Range(0.001, 999999999)] public decimal Quantity { get; set; } = 1;
    [Range(0.0, 999999999)] public decimal UnitPrice { get; set; }
}
