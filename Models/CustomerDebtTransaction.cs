using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class CustomerDebtTransaction : AuditableEntity
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int? InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }
    // Positive amounts increase debt; negative amounts reduce it.
    public decimal Amount { get; set; }
    [Required, StringLength(300)] public string Description { get; set; } = "";
}
