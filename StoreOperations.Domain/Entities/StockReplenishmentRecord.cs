namespace StoreOperations.Domain.Entities;

public class StockReplenishmentRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public string SubmittedByUserId { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    public decimal BulkWaterLitres { get; set; }
    public string? BulkWaterBatchNumber { get; set; }
    public decimal? BulkWaterBuyingPrice { get; set; }

    public decimal CapsQuantity { get; set; }
    public string? CapsBatchNumber { get; set; }
    public decimal? CapsBuyingPrice { get; set; }

    public decimal BottledWaterQuantity { get; set; }
    public string? BottledWaterBatchNumber { get; set; }
    public decimal? BottledWaterBuyingPrice { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }
    public string? EmptyBottlesBatchNumber { get; set; }
    public decimal? EmptyBottlesBuyingPrice { get; set; }
}
