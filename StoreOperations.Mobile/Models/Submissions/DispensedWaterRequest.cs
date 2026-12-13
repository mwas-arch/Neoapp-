namespace StoreOperations.Mobile.Models.Submissions;

public class DispensedWaterRequest
{
    public Guid ShopId { get; set; }

    public decimal CurrentMeterReadingLitres { get; set; }

    public decimal DispensedWaterLitres { get; set; }

    public bool IsNewMeter { get; set; }
}
