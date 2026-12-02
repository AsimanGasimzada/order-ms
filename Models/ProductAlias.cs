using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class ProductAlias : AuditableEntity
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    [Required, StringLength(120), Display(Name="Alias")]
    public string Name { get; set; } = "";
}
