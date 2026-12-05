
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOperations.Infrastructure.Data.Migrations
{
    public partial class AddStockReplenishmentRecords : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The table already exists. Preserve its existing records.
            // Restrict the batch number columns to 100 characters.

            migrationBuilder.AlterColumn<string>(
                name: "BulkWaterBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CapsBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BottledWaterBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmptyBottlesBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            // Replace the existing ShopId-only index with the composite index.
            migrationBuilder.DropIndex(
                name: "IX_StockReplenishmentRecords_ShopId",
                table: "StockReplenishmentRecords");

            migrationBuilder.CreateIndex(
                name: "IX_StockReplenishmentRecords_ShopId_SubmittedAtUtc",
                table: "StockReplenishmentRecords",
                columns: new[] { "ShopId", "SubmittedAtUtc" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StockReplenishmentRecords_ShopId_SubmittedAtUtc",
                table: "StockReplenishmentRecords");

            migrationBuilder.CreateIndex(
                name: "IX_StockReplenishmentRecords_ShopId",
                table: "StockReplenishmentRecords",
                column: "ShopId");

            migrationBuilder.AlterColumn<string>(
                name: "BulkWaterBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CapsBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BottledWaterBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmptyBottlesBatchNumber",
                table: "StockReplenishmentRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
