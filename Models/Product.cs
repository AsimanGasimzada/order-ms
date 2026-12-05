using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace order_management_system.Models;

public class Product : AuditableEntity
{
    public int Id { get; set; }
    [Required, StringLength(160)]
    [Display(Name = "Məhsulun adı")]
    public string Name { get; set; } = string.Empty;
    [Range(0.001, 999999999)]
    [Column(TypeName = "decimal(18,3)")]
    [Display(Name = "Qiymət")]
    public decimal Price { get; set; }
    [Required, StringLength(30)]
    [Display(Name = "Vahid")]
    public string Unit { get; set; } = "ədəd";
    [StringLength(50)]
    [Display(Name = "Kod")]
    public string? Code { get; set; }
    [StringLength(1000)]
    [Display(Name = "Təsvir")]
    public string? Description { get; set; }
    [Display(Name = "Aktiv")]
    public bool IsActive { get; set; } = true;
    [Display(Name = "Kateqoriya")]
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    [StringLength(300), Display(Name = "Əlavə xüsusiyyət 1")]
    public string? ExtraFeature1 { get; set; }
    [StringLength(300), Display(Name = "Əlavə xüsusiyyət 2")]
    public string? ExtraFeature2 { get; set; }
    public ICollection<ProductAlias> Aliases { get; set; } = new List<ProductAlias>();
    public ICollection<CustomerProductDiscount> CustomerDiscounts { get; set; } = new List<CustomerProductDiscount>();
}
