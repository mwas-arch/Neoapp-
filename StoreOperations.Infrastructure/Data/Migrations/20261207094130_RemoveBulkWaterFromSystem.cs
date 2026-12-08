using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOperations.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBulkWaterFromSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BulkWaterBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "BulkWaterBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "BulkWaterLitres",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "BulkWaterQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "MeterReading",
                table: "DailyShopRecords");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BulkWaterBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BulkWaterBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BulkWaterLitres",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BulkWaterQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MeterReading",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
