namespace StoreOperations.Api.Contracts.Submissions;

public class DailyFinancialSubmissionRequest
{
    public Guid ShopId { get; set; }

    public string ExpenseDescription { get; set; } = string.Empty;

    public decimal ExpenseAmount { get; set; }

    public decimal PaybillSales { get; set; }

    public decimal CashSales { get; set; }
}
