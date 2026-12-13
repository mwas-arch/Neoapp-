using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StoreOperations.Infrastructure.Identity;
using StoreOperations.Domain.Entities;

namespace StoreOperations.Infrastructure.Data;

public class StoreOperationsDbContext
    : IdentityDbContext<ApplicationUser>
{
    public StoreOperationsDbContext(
        DbContextOptions<StoreOperationsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Shop> Shops => Set<Shop>();

    public DbSet<DailyShopRecord> DailyShopRecords
        => Set<DailyShopRecord>();

    public DbSet<DispensedWaterRecord> DispensedWaterRecords
        => Set<DispensedWaterRecord>();

    public DbSet<DispensedWaterPriceSchedule> DispensedWaterPriceSchedules
        => Set<DispensedWaterPriceSchedule>();

    public DbSet<DispensedWaterFinancialRecord> DispensedWaterFinancialRecords
        => Set<DispensedWaterFinancialRecord>();

    public DbSet<StockReplenishmentRecord> StockReplenishmentRecords
        => Set<StockReplenishmentRecord>();

    public DbSet<StockCountRecord> StockCountRecords
        => Set<StockCountRecord>();

    public DbSet<StockOutEvent> StockOutEvents
        => Set<StockOutEvent>();

    public DbSet<DailyFinancialRecord> DailyFinancialRecords
        => Set<DailyFinancialRecord>();

    public DbSet<ShopInventoryBalance> ShopInventoryBalances
        => Set<ShopInventoryBalance>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .HasIndex(user => user.PhoneNumber)
            .IsUnique()
            .HasFilter("[PhoneNumber] IS NOT NULL AND [PhoneNumber] <> ''");

        builder.Entity<Shop>()
            .Property(shop => shop.Latitude)
            .HasPrecision(10, 6);

        builder.Entity<Shop>()
            .Property(shop => shop.Longitude)
            .HasPrecision(10, 6);

        builder.Entity<Shop>()
            .HasIndex(shop => shop.Code)
            .IsUnique();

        builder.Entity<DailyShopRecord>()
            .HasIndex(record => new
            {
                record.ShopId,
                record.BusinessDate
            })
            .IsUnique();

        builder.Entity<DailyShopRecord>()
            .HasOne(record => record.Shop)
            .WithMany()
            .HasForeignKey(record => record.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DailyShopRecord>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(record => record.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.CapsQuantity)
            .HasPrecision(18, 3);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.BottledWaterQuantity)
            .HasPrecision(18, 3);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.EmptyBottlesQuantity)
            .HasPrecision(18, 3);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.ExpenseAmount)
            .HasPrecision(18, 2);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.PaybillSales)
            .HasPrecision(18, 2);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.CashSales)
            .HasPrecision(18, 2);

        builder.Entity<DailyFinancialRecord>()
            .HasIndex(record => new
            {
                record.ShopId,
                record.BusinessDate
            })
            .IsUnique();

        builder.Entity<DailyFinancialRecord>()
            .HasOne(record => record.Shop)
            .WithMany()
            .HasForeignKey(record => record.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DailyFinancialRecord>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(record => record.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DailyFinancialRecord>()
            .Property(record => record.ExpenseDescription)
            .HasMaxLength(250);

        builder.Entity<DailyFinancialRecord>()
            .Property(record => record.ExpenseAmount)
            .HasPrecision(18, 2);

        builder.Entity<DailyFinancialRecord>()
            .Property(record => record.PaybillSales)
            .HasPrecision(18, 2);

        builder.Entity<DailyFinancialRecord>()
            .Property(record => record.CashSales)
            .HasPrecision(18, 2);

        builder.Entity<StockCountRecord>()
            .HasIndex(record => new
            {
                record.ShopId,
                record.BusinessDate
            })
            .IsUnique();

        builder.Entity<StockCountRecord>()
            .HasOne(record => record.Shop)
            .WithMany()
            .HasForeignKey(record => record.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockCountRecord>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(record => record.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockCountRecord>()
            .Property(record => record.CapsQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockCountRecord>()
            .Property(record => record.BottledWaterQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockCountRecord>()
            .Property(record => record.EmptyBottlesQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockCountRecord>()
            .Property(record => record.CapsStockOut)
            .HasPrecision(18, 3);

        builder.Entity<StockCountRecord>()
            .Property(record => record.BottledWaterStockOut)
            .HasPrecision(18, 3);

        builder.Entity<StockCountRecord>()
            .Property(record => record.EmptyBottlesStockOut)
            .HasPrecision(18, 3);

        builder.Entity<StockOutEvent>()
            .HasOne(eventRecord => eventRecord.Shop)
            .WithMany()
            .HasForeignKey(eventRecord => eventRecord.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockOutEvent>()
            .HasOne(eventRecord => eventRecord.StockCountRecord)
            .WithMany()
            .HasForeignKey(eventRecord => eventRecord.StockCountRecordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockOutEvent>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(eventRecord => eventRecord.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockOutEvent>()
            .HasIndex(eventRecord => new
            {
                eventRecord.ShopId,
                eventRecord.SubmittedAtUtc
            });

        builder.Entity<StockOutEvent>()
            .Property(eventRecord => eventRecord.CapsQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockOutEvent>()
            .Property(eventRecord => eventRecord.BottledWaterQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockOutEvent>()
            .Property(eventRecord => eventRecord.EmptyBottlesQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockReplenishmentRecord>()
            .HasOne(record => record.Shop)
            .WithMany()
            .HasForeignKey(record => record.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockReplenishmentRecord>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(record => record.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.CapsQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.BottledWaterQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.EmptyBottlesQuantity)
            .HasPrecision(18, 3);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.CapsBuyingPrice)
            .HasPrecision(18, 2);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.CapsSellingPrice)
            .HasPrecision(18, 2);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.BottledWaterBuyingPrice)
            .HasPrecision(18, 2);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.BottledWaterSellingPrice)
            .HasPrecision(18, 2);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.EmptyBottlesBuyingPrice)
            .HasPrecision(18, 2);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.EmptyBottlesSellingPrice)
            .HasPrecision(18, 2);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.CapsBatchNumber)
            .HasMaxLength(100);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.BottledWaterBatchNumber)
            .HasMaxLength(100);

        builder.Entity<StockReplenishmentRecord>()
            .Property(record => record.EmptyBottlesBatchNumber)
            .HasMaxLength(100);

        builder.Entity<StockReplenishmentRecord>()
            .HasIndex(record => new { record.ShopId, record.SubmittedAtUtc });
    
               builder.Entity<DispensedWaterRecord>()
            .HasIndex(record => new
            {
                record.ShopId,
                record.BusinessDate
            })
            .IsUnique();

        builder.Entity<DispensedWaterRecord>()
            .HasOne(record => record.Shop)
            .WithMany()
            .HasForeignKey(record => record.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DispensedWaterRecord>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(record => record.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DispensedWaterRecord>()
            .Property(record => record.PreviousMeterReadingLitres)
            .HasPrecision(18, 3);

        builder.Entity<DispensedWaterRecord>()
            .Property(record => record.CurrentMeterReadingLitres)
            .HasPrecision(18, 3);

        builder.Entity<DispensedWaterRecord>()
            .Property(record => record.DispensedWaterLitres)
            .HasPrecision(18, 3);

builder.Entity<ShopInventoryBalance>()
           .HasOne(balance => balance.Shop)
           .WithMany()
           .HasForeignKey(balance => balance.ShopId)
           .OnDelete(DeleteBehavior.Restrict);

       builder.Entity<ShopInventoryBalance>()
           .HasIndex(balance => new
           {
               balance.ShopId,
               balance.Product
           })
           .IsUnique();

       builder.Entity<ShopInventoryBalance>()
           .Property(balance => balance.Product)
           .HasMaxLength(50)
           .IsRequired();

       builder.Entity<ShopInventoryBalance>()
           .Property(balance => balance.Quantity)
           .HasPrecision(18, 3);


        // Global, effective-dated Dispensed Water prices.
        builder.Entity<DispensedWaterPriceSchedule>()
            .Property(price => price.BuyingPricePerLitre)
            .HasPrecision(18, 2);

        builder.Entity<DispensedWaterPriceSchedule>()
            .Property(price => price.SellingPricePerLitre)
            .HasPrecision(18, 2);

        builder.Entity<DispensedWaterPriceSchedule>()
            .HasIndex(price => price.EffectiveFrom)
            .IsUnique();

        builder.Entity<DispensedWaterPriceSchedule>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(price => price.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // One financial calculation per meter-reading record.
        builder.Entity<DispensedWaterFinancialRecord>()
            .HasIndex(record => record.DispensedWaterRecordId)
            .IsUnique();

        builder.Entity<DispensedWaterFinancialRecord>()
            .HasOne(record => record.DispensedWaterRecord)
            .WithOne()
            .HasForeignKey<DispensedWaterFinancialRecord>(
                record => record.DispensedWaterRecordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DispensedWaterFinancialRecord>()
            .Property(record => record.LitresSold)
            .HasPrecision(18, 3);

        builder.Entity<DispensedWaterFinancialRecord>()
            .Property(record => record.BuyingPricePerLitre)
            .HasPrecision(18, 2);

        builder.Entity<DispensedWaterFinancialRecord>()
            .Property(record => record.SellingPricePerLitre)
            .HasPrecision(18, 2);

        builder.Entity<DispensedWaterFinancialRecord>()
            .Property(record => record.TotalCost)
            .HasPrecision(18, 2);

        builder.Entity<DispensedWaterFinancialRecord>()
            .Property(record => record.TotalRevenue)
            .HasPrecision(18, 2);

        builder.Entity<DispensedWaterFinancialRecord>()
            .Property(record => record.GrossProfit)
            .HasPrecision(18, 2);

}
}