namespace StoreOperations.Mobile.Models.Submissions;

public class DailySubmissionRequest
{
    public Guid ShopId { get; set; }

    // Stock count
    public decimal MeterReading { get; set; }
    public decimal CapsQuantity { get; set; }
    public decimal BottledWaterQuantity { get; set; }
    public decimal EmptyBottlesQuantity { get; set; }

    // Expense
    public string ExpenseDescription { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }

    // Daily sales
    public decimal PaybillSales { get; set; }
    public decimal CashSales { get; set; }
}