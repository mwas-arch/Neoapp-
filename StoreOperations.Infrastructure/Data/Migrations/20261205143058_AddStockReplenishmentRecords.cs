using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOperations.Infrastructure.Data.Migrations
{
    public partial class AddStockReplenishmentRecords : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockReplenishmentRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),

                    ShopId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),

                    SubmittedByUserId = table.Column<string>(
                        type: "nvarchar(450)", nullable: false),

                    SubmittedAtUtc = table.Column<DateTime>(
                        type: "datetime2", nullable: false),

                    BulkWaterLitres = table.Column<decimal>(
                        type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),

                    BulkWaterBatchNumber = table.Column<string>(
                        type: "nvarchar(100)", maxLength: 100, nullable: true),

                    BulkWaterBuyingPrice = table.Column<decimal>(
                        type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),

                    CapsQuantity = table.Column<decimal>(
                        type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),

                    CapsBatchNumber = table.Column<string>(
                        type: "nvarchar(100)", maxLength: 100, nullable: true),

                    CapsBuyingPrice = table.Column<decimal>(
                        type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),

                    BottledWaterQuantity = table.Column<decimal>(
                        type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),

                    BottledWaterBatchNumber = table.Column<string>(
                        type: "nvarchar(100)", maxLength: 100, nullable: true),

                    BottledWaterBuyingPrice = table.Column<decimal>(
                        type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),

                    EmptyBottlesQuantity = table.Column<decimal>(
                        type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),

                    EmptyBottlesBatchNumber = table.Column<string>(
                        type: "nvarchar(100)", maxLength: 100, nullable: true),

                    EmptyBottlesBuyingPrice = table.Column<decimal>(
                        type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_StockReplenishmentRecords",
                        x => x.Id);

                    table.ForeignKey(
                        name: "FK_StockReplenishmentRecords_AspNetUsers_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_StockReplenishmentRecords_Shops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockReplenishmentRecords_ShopId_SubmittedAtUtc",
                table: "StockReplenishmentRecords",
                columns: new[] { "ShopId", "SubmittedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_StockReplenishmentRecords_SubmittedByUserId",
                table: "StockReplenishmentRecords",
                column: "SubmittedByUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockReplenishmentRecords");
        }
    }
}
