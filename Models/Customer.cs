using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class Customer : AuditableEntity
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name="Ad")]
    public string FirstName { get; set; } = "";
    [Required, StringLength(100), Display(Name="Soyad")]
    public string LastName { get; set; } = "";
    [StringLength(40), Display(Name="Telefon")]
    public string? Phone { get; set; }
    [StringLength(250), Display(Name="Qeyd")]
    public string? Notes { get; set; }
    public ICollection<CustomerProductDiscount> Discounts { get; set; } = new List<CustomerProductDiscount>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<CustomerDebtTransaction> DebtTransactions { get; set; } = new List<CustomerDebtTransaction>();
}
