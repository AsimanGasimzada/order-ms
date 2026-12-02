namespace order_management_system.Models;

public class InvoiceIndexViewModel
{
    public IReadOnlyList<Invoice> Invoices { get; set; } = Array.Empty<Invoice>();
    public string? Customer { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
