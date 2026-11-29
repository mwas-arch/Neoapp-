using System.ComponentModel.DataAnnotations;

namespace StoreOperations.Api.Contracts.Submissions;

public class DailySubmissionRequest
{
    [Required]
    public Guid ShopId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal MeterReading { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CapsQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal BottledWaterQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal EmptyBottlesQuantity { get; set; }

    [Required]
    [MaxLength(250)]
    public string ExpenseDescription { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal ExpenseAmount { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PaybillSales { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CashSales { get; set; }
}