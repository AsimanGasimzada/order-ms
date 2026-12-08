using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace order_management_system.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerDebtTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerDebtTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    InvoiceId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerDebtTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerDebtTransactions_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerDebtTransactions_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerDebtTransactions_CustomerId",
                table: "CustomerDebtTransactions",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerDebtTransactions_InvoiceId",
                table: "CustomerDebtTransactions",
                column: "InvoiceId");

            migrationBuilder.Sql(@"
INSERT INTO [CustomerDebtTransactions] ([CustomerId], [InvoiceId], [Amount], [Description], [CreatedAt], [CreatedBy], [IsDeleted])
SELECT i.[CustomerId], i.[Id], SUM(l.[Quantity] * l.[UnitPrice]), CONCAT(i.[Number], N' fakturası (ilkin borc)'), i.[IssuedAt], i.[CreatedBy], 0
FROM [Invoices] i
INNER JOIN [InvoiceLines] l ON l.[InvoiceId] = i.[Id] AND l.[IsDeleted] = 0
WHERE i.[CustomerId] IS NOT NULL AND i.[IsDraft] = 0 AND i.[IsDeleted] = 0
GROUP BY i.[CustomerId], i.[Id], i.[Number], i.[IssuedAt], i.[CreatedBy]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerDebtTransactions");
        }
    }
}
