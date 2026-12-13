namespace StoreOperations.Admin.Models;

public class DispensedWaterPriceDto
{
    public Guid Id { get; set; }
    public decimal BuyingPricePerLitre { get; set; }
    public decimal SellingPricePerLitre { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class DispensedWaterPriceRequest
{
    public decimal BuyingPricePerLitre { get; set; }
    public decimal SellingPricePerLitre { get; set; }
    public DateOnly EffectiveFrom { get; set; }
}

public class DispensedWaterPriceSaveResult
{
    public string Message { get; set; } = string.Empty;
    public int BackfilledCount { get; set; }
}
