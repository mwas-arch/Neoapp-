namespace StoreOperations.Domain.Entities;

public class StockOutEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public Guid StockCountRecordId { get; set; }

    public StockCountRecord StockCountRecord { get; set; } = null!;

    public string SubmittedByUserId { get; set; } = string.Empty;

    public DateOnly BusinessDate { get; set; }

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    // Incremental stock out from this particular submission.
    public decimal CapsQuantity { get; set; }

    public decimal BottledWaterQuantity { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }
}
