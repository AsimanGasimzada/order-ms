using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class InvoiceForm
{
    public int? InvoiceId { get; set; }
    public bool IsSavedInvoiceEdit { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? Notes { get; set; }
    public bool SavePriceChanges { get; set; }
    public List<InvoiceFormLine> Lines { get; set; } = new() { new() };
}
public class InvoiceFormLine
{
    public int? ProductId { get; set; }
    [Required, StringLength(160)] public string ProductName { get; set; } = "";
    public string Unit { get; set; } = "ədəd";
    [Range(0.001, 999999999)] public decimal Quantity { get; set; } = 1;
    [Range(0.0, 999999999)] public decimal UnitPrice { get; set; }
}
