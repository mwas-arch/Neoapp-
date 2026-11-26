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
    }
}
