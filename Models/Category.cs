using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class Category : AuditableEntity
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    [Display(Name = "Kateqoriya adı")]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "Üst kateqoriya")]
    public int? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
