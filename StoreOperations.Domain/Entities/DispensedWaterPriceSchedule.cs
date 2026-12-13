namespace StoreOperations.Domain.Entities;

public class DispensedWaterPriceSchedule
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public decimal BuyingPricePerLitre { get; set; }

    public decimal SellingPricePerLitre { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    // Exclusive end date. Null means this is the current schedule.
    public DateOnly? EffectiveTo { get; set; }

    public string CreatedByUserId { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
