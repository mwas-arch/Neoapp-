namespace StoreOperations.Mobile.Models.Submissions;

public class DailySubmissionDraft
{
    // Selected shop
    public Guid? ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;

    // Expense
    public string ExpenseDescription { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }

    // Daily sales
    public decimal PaybillSales { get; set; }
    public decimal CashSales { get; set; }

    public decimal TotalSales => PaybillSales + CashSales;

    public decimal NetSales => TotalSales - ExpenseAmount;

    public void Reset()
    {
        ShopId = null;
        ShopName = string.Empty;

        ExpenseDescription = string.Empty;
        ExpenseAmount = 0;

        PaybillSales = 0;
        CashSales = 0;
    }
}
