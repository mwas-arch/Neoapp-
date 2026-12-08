namespace StoreOperations.Domain.Entities;

public class StockCountRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    // One stock count per shop per business date.
    public DateOnly BusinessDate { get; set; }

    public string SubmittedByUserId { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    // Physical quantities recorded by the employee.
    public decimal CapsQuantity { get; set; }

    public decimal BottledWaterQuantity { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }

    // Stock out calculated during physical stock reconciliation.
    public decimal CapsStockOut { get; set; }

    public decimal BottledWaterStockOut { get; set; }

    public decimal EmptyBottlesStockOut { get; set; }
}
