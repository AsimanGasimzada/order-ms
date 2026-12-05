using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using order_management_system.Data;

#nullable disable

namespace order_management_system.Migrations;

public partial class PricePrecisionThreeDecimals : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(name: "Price", table: "Products", type: "decimal(18,3)", precision: 18, scale: 3, nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,2)");
        migrationBuilder.AlterColumn<decimal>(name: "DiscountPrice", table: "CustomerProductDiscounts", type: "decimal(18,3)", precision: 18, scale: 3, nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,2)", oldPrecision: 18, oldScale: 2);
        migrationBuilder.AlterColumn<decimal>(name: "UnitPrice", table: "InvoiceLines", type: "decimal(18,3)", precision: 18, scale: 3, nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,2)", oldPrecision: 18, oldScale: 2);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(name: "Price", table: "Products", type: "decimal(18,2)", nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<decimal>(name: "DiscountPrice", table: "CustomerProductDiscounts", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
        migrationBuilder.AlterColumn<decimal>(name: "UnitPrice", table: "InvoiceLines", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,3)", oldPrecision: 18, oldScale: 3);
    }
}
