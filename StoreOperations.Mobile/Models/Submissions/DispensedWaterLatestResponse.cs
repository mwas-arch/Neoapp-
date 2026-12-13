namespace StoreOperations.Mobile.Models.Submissions;

public class DispensedWaterLatestResponse
{
    public Guid ShopId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public DateOnly BusinessDate { get; set; }

    public decimal? PreviousMeterReadingLitres { get; set; }

    public DateOnly? PreviousBusinessDate { get; set; }

    public DispensedWaterTodayRecord? TodayRecord { get; set; }
}

public class DispensedWaterTodayRecord
{
    public Guid Id { get; set; }

    public decimal? PreviousMeterReadingLitres { get; set; }

    public decimal CurrentMeterReadingLitres { get; set; }

    public decimal DispensedWaterLitres { get; set; }

    public bool IsNewMeter { get; set; }

    public DateTime SubmittedAtUtc { get; set; }
}
