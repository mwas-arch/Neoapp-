using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOperations.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SplitInventoryIntoElevenCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
                        migrationBuilder.DropColumn(
                name: "EmptyBottlesSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<string>(
                name: "FullBottle5LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

                        migrationBuilder.DropColumn(
                name: "BottledWaterSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

                        migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "BottledWaterBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

                        migrationBuilder.DropColumn(
                name: "BottledWaterBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.AddColumn<string>(
                name: "FullBottle500MlBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "StockOutEvents");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "StockOutEvents");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesStockOut",
                table: "StockCountRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "StockCountRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "BottledWaterStockOut",
                table: "StockCountRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "StockCountRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "DailyShopRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

                        migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "DailyShopRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "EmptyBottle10LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmptyBottle1LitreBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmptyBottle20LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmptyBottle500MlBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmptyBottle5LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullBottle10LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullBottle1LitreBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullBottle20LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle10LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle1LitreQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle20LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle500MlQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EmptyBottle5LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle10LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle1LitreQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FullBottle20LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);
            migrationBuilder.Sql(
                "DELETE FROM [ShopInventoryBalances] "
                + "WHERE [Product] IN ('BottledWater', 'EmptyBottles');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresBatchNumber",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresBuyingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresQuantity",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresSellingPrice",
                table: "StockReplenishmentRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresQuantity",
                table: "StockOutEvents");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresQuantity",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresStockOut",
                table: "StockCountRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle10LitresQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle1LitreQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle20LitresQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle500MlQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "EmptyBottle5LitresQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle10LitresQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle1LitreQuantity",
                table: "DailyShopRecords");

            migrationBuilder.DropColumn(
                name: "FullBottle20LitresQuantity",
                table: "DailyShopRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesSellingPrice",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesBuyingPrice",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<string>(
                name: "FullBottle5LitresBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesBatchNumber",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlSellingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.DropColumn(
                name: "BottledWaterSellingPrice",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "StockReplenishmentRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlBuyingPrice",
                table: "StockReplenishmentRecords",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.DropColumn(
                name: "BottledWaterBuyingPrice",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<string>(
                name: "FullBottle500MlBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.DropColumn(
                name: "BottledWaterBatchNumber",
                table: "StockReplenishmentRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "StockOutEvents");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "StockOutEvents",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "StockOutEvents");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesStockOut",
                table: "StockCountRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "StockCountRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlStockOut",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "BottledWaterStockOut",
                table: "StockCountRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "StockCountRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "StockCountRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle5LitresQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "EmptyBottlesQuantity",
                table: "DailyShopRecords");

                        migrationBuilder.AddColumn<decimal>(
                name: "FullBottle500MlQuantity",
                table: "DailyShopRecords",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.DropColumn(
                name: "BottledWaterQuantity",
                table: "DailyShopRecords");
        }
    }
}
