using System.ComponentModel.DataAnnotations;

namespace order_management_system.Models;

public class AppUser : AuditableEntity
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Username { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    [StringLength(120)] public string DisplayName { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
