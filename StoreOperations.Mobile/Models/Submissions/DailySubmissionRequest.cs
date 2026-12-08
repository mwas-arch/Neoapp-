namespace StoreOperations.Mobile.Models.Submissions;

public class DailySubmissionRequest
{
    public Guid ShopId { get; set; }

    public string ExpenseDescription { get; set; } = string.Empty;

    public decimal ExpenseAmount { get; set; }

    public decimal PaybillSales { get; set; }

    public decimal CashSales { get; set; }
}
