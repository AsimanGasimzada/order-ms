using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class CustomerProductDiscount : AuditableEntity
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    [Range(0.0, 999999999), Display(Name="Endirimli qiymət")]
    public decimal DiscountPrice { get; set; }
}
