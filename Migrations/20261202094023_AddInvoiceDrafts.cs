using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace order_management_system.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceDrafts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDraft",
                table: "Invoices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "InvoiceLines",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDraft",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "InvoiceLines");
        }
    }
}
