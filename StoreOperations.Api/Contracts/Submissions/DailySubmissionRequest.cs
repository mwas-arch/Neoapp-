using System.ComponentModel.DataAnnotations;

namespace StoreOperations.Api.Contracts.Submissions;

public class DailySubmissionRequest
{
    [Required]
    public Guid ShopId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CapsQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal FullBottle500MlQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal EmptyBottle500MlQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal FullBottle1LitreQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal EmptyBottle1LitreQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal FullBottle5LitresQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal EmptyBottle5LitresQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal FullBottle10LitresQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal EmptyBottle10LitresQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal FullBottle20LitresQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal EmptyBottle20LitresQuantity { get; set; }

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
