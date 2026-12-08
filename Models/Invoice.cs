using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class Invoice : AuditableEntity
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Number { get; set; } = "";
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public bool IsDraft { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    [StringLength(120)] public string? CustomerName { get; set; }
    [StringLength(40)] public string? CustomerPhone { get; set; }
    [StringLength(500)] public string? Notes { get; set; }
    public ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    public ICollection<CustomerDebtTransaction> DebtTransactions { get; set; } = new List<CustomerDebtTransaction>();
    public decimal Total => Lines.Sum(x => x.Quantity * x.UnitPrice);
}
