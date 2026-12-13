using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOperations.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDispensedWaterPricingAndFinancialRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DispensedWaterFinancialRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DispensedWaterRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LitresSold = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BuyingPricePerLitre = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SellingPricePerLitre = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalRevenue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GrossProfit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CalculatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DispensedWaterFinancialRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DispensedWaterFinancialRecords_DispensedWaterRecords_DispensedWaterRecordId",
                        column: x => x.DispensedWaterRecordId,
                        principalTable: "DispensedWaterRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DispensedWaterPriceSchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BuyingPricePerLitre = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SellingPricePerLitre = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DispensedWaterPriceSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DispensedWaterPriceSchedules_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DispensedWaterFinancialRecords_DispensedWaterRecordId",
                table: "DispensedWaterFinancialRecords",
                column: "DispensedWaterRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DispensedWaterPriceSchedules_CreatedByUserId",
                table: "DispensedWaterPriceSchedules",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensedWaterPriceSchedules_EffectiveFrom",
                table: "DispensedWaterPriceSchedules",
                column: "EffectiveFrom",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DispensedWaterFinancialRecords");

            migrationBuilder.DropTable(
                name: "DispensedWaterPriceSchedules");
        }
    }
}
