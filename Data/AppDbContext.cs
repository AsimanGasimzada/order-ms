using Microsoft.EntityFrameworkCore;
using order_management_system.Models;
using Microsoft.AspNetCore.Http;

namespace order_management_system.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor? http = null) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerProductDiscount> CustomerProductDiscounts => Set<CustomerProductDiscount>();
    public DbSet<ProductAlias> ProductAliases => Set<ProductAlias>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<CustomerDebtTransaction> CustomerDebtTransactions => Set<CustomerDebtTransaction>();
    public override int SaveChanges(bool acceptAllChangesOnSuccess) { StampChanges(); return base.SaveChanges(acceptAllChangesOnSuccess); }
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) { StampChanges(); return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken); }
    private void StampChanges()
    {
        var user = http?.HttpContext?.User?.Identity?.Name ?? "system";
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added) { entry.Entity.CreatedAt = DateTime.UtcNow; entry.Entity.CreatedBy = user; }
            if (entry.State == EntityState.Modified && entry.Entity.IsDeleted && Equals(entry.Property(nameof(AuditableEntity.IsDeleted)).OriginalValue, false))
            { entry.Entity.DeletedAt = DateTime.UtcNow; entry.Entity.DeletedBy = user; }
            else if (entry.State == EntityState.Modified) { entry.Entity.UpdatedAt = DateTime.UtcNow; entry.Entity.UpdatedBy = user; }
            if (entry.State == EntityState.Deleted) { entry.State = EntityState.Modified; entry.Entity.IsDeleted = true; entry.Entity.DeletedAt = DateTime.UtcNow; entry.Entity.DeletedBy = user; }
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var type in modelBuilder.Model.GetEntityTypes().Where(t => typeof(AuditableEntity).IsAssignableFrom(t.ClrType)))
        {
            typeof(AppDbContext).GetMethod(nameof(ApplySoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.MakeGenericMethod(type.ClrType).Invoke(null, new object[] { modelBuilder });
        }
        modelBuilder.Entity<Category>().HasOne(c => c.ParentCategory).WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<CustomerProductDiscount>().HasIndex(x => new { x.CustomerId, x.ProductId }).IsUnique();
        modelBuilder.Entity<ProductAlias>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Invoice>().HasIndex(x => x.Number).IsUnique();
        modelBuilder.Entity<CustomerDebtTransaction>().Property(x => x.Amount).HasPrecision(18, 3);
        modelBuilder.Entity<CustomerDebtTransaction>().HasOne(x => x.Customer).WithMany(x => x.DebtTransactions).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomerDebtTransaction>().HasOne(x => x.Invoice).WithMany(x => x.DebtTransactions).HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomerProductDiscount>().Property(x => x.DiscountPrice).HasPrecision(18, 3);
        modelBuilder.Entity<InvoiceLine>().Property(x => x.Quantity).HasPrecision(18, 3);
        modelBuilder.Entity<InvoiceLine>().Property(x => x.UnitPrice).HasPrecision(18, 3);
    }
    private static void ApplySoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : AuditableEntity => modelBuilder.Entity<TEntity>().HasQueryFilter(x => !x.IsDeleted);
}
