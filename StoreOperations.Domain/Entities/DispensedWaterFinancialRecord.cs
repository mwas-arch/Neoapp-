namespace StoreOperations.Domain.Entities;

public class DispensedWaterFinancialRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid DispensedWaterRecordId { get; set; }

    public DispensedWaterRecord DispensedWaterRecord { get; set; } = null!;

    public decimal LitresSold { get; set; }

    // Historical price snapshots.
    public decimal BuyingPricePerLitre { get; set; }

    public decimal SellingPricePerLitre { get; set; }

    public decimal TotalCost { get; set; }

    public decimal TotalRevenue { get; set; }

    public decimal GrossProfit { get; set; }

    public DateTime CalculatedAtUtc { get; set; } = DateTime.UtcNow;
}
