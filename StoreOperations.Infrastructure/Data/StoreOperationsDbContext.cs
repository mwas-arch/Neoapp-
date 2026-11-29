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
            .Property(record => record.BulkWaterQuantity)
            .HasPrecision(18, 3);

        builder.Entity<DailyShopRecord>()
            .Property(record => record.MeterReading)
            .HasPrecision(18, 3);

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
    }
}