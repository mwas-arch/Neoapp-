namespace StoreOperations.Domain.Entities;

public class DispensedWaterRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public DateOnly BusinessDate { get; set; }

    public string SubmittedByUserId { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    public decimal? PreviousMeterReadingLitres { get; set; }

    public decimal CurrentMeterReadingLitres { get; set; }

    public decimal DispensedWaterLitres { get; set; }

    public bool IsNewMeter { get; set; }
}
