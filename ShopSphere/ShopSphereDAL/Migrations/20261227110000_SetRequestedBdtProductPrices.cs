using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ShopSphereDAL.Data;

#nullable disable

namespace ShopSphereDAL.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261227110000_SetRequestedBdtProductPrices")]
public partial class SetRequestedBdtProductPrices : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE [Products] SET [Price] = 4000 WHERE [Sku] = 'SKU-LMP-509'; " +
            "UPDATE [Products] SET [Price] = 5000 WHERE [Sku] IN ('SKU-MOU-114', 'SKU-AUD-402', 'SKU-KEY-108'); " +
            "UPDATE [Products] SET [Price] = 120000 WHERE [Sku] = 'SKU-MON-201'; " +
            "UPDATE [Products] SET [Price] = 3000 WHERE [Sku] = 'SKU-DOC-315';");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE [Products] SET [Price] = 14864 WHERE [Sku] = 'SKU-LMP-509'; " +
            "UPDATE [Products] SET [Price] = 9868 WHERE [Sku] = 'SKU-MOU-114'; " +
            "UPDATE [Products] SET [Price] = 23608 WHERE [Sku] = 'SKU-AUD-402'; " +
            "UPDATE [Products] SET [Price] = 18112 WHERE [Sku] = 'SKU-KEY-108'; " +
            "UPDATE [Products] SET [Price] = 53586 WHERE [Sku] = 'SKU-MON-201'; " +
            "UPDATE [Products] SET [Price] = 7994 WHERE [Sku] = 'SKU-DOC-315';");
    }
}
