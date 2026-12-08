using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOperations.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStockReplenishmentSellingPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BottledWaterSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CapsSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottlesSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BottledWaterSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "CapsSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottlesSellingPrice",
                table: "StockReplenishmentRecords");
        }
    }
}
