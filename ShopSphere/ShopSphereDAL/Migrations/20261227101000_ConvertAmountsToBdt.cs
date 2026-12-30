using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ShopSphereDAL.Data;

#nullable disable

namespace ShopSphereDAL.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261227101000_ConvertAmountsToBdt")]
public partial class ConvertAmountsToBdt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE [Products] SET [Price] = ROUND([Price] * 124.91, 0); " +
            "UPDATE [Orders] SET [Subtotal] = ROUND([Subtotal] * 124.91, 0), [DeliveryFee] = ROUND([DeliveryFee] * 124.91, 0), [Total] = ROUND([Total] * 124.91, 0); " +
            "UPDATE [OrderItems] SET [UnitPrice] = ROUND([UnitPrice] * 124.91, 0), [LineTotal] = ROUND([LineTotal] * 124.91, 0); " +
            "UPDATE [Payments] SET [Amount] = ROUND([Amount] * 124.91, 0); " +
            "UPDATE [Sales] SET [Amount] = ROUND([Amount] * 124.91, 0);");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE [Products] SET [Price] = ROUND([Price] / 124.91, 2); " +
            "UPDATE [Orders] SET [Subtotal] = ROUND([Subtotal] / 124.91, 2), [DeliveryFee] = ROUND([DeliveryFee] / 124.91, 2), [Total] = ROUND([Total] / 124.91, 2); " +
            "UPDATE [OrderItems] SET [UnitPrice] = ROUND([UnitPrice] / 124.91, 2), [LineTotal] = ROUND([LineTotal] / 124.91, 2); " +
            "UPDATE [Payments] SET [Amount] = ROUND([Amount] / 124.91, 2); " +
            "UPDATE [Sales] SET [Amount] = ROUND([Amount] / 124.91, 2);");
    }
}
