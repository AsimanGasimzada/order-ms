using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using order_management_system.Data;

#nullable disable

namespace order_management_system.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261206090000_NormalizeInvoiceTimesToUtc")]
public partial class NormalizeInvoiceTimesToUtc : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE [Invoices] SET [IssuedAt] = DATEADD(hour, -4, [IssuedAt])");
        migrationBuilder.Sql(@"
UPDATE [CustomerDebtTransactions]
SET [CreatedAt] = DATEADD(hour, -4, [CreatedAt])
WHERE [Description] LIKE N'%(ilkin borc)'");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE [Invoices] SET [IssuedAt] = DATEADD(hour, 4, [IssuedAt])");
        migrationBuilder.Sql(@"
UPDATE [CustomerDebtTransactions]
SET [CreatedAt] = DATEADD(hour, 4, [CreatedAt])
WHERE [Description] LIKE N'%(ilkin borc)'");
    }
}
