using System.ComponentModel.DataAnnotations;

namespace StoreOperations.Api.Contracts.Submissions;

public class DispensedWaterSubmissionRequest
{
    [Required]
    public Guid ShopId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CurrentMeterReadingLitres { get; set; }

    [Range(0, double.MaxValue)]
    public decimal DispensedWaterLitres { get; set; }

    public bool IsNewMeter { get; set; }
}
