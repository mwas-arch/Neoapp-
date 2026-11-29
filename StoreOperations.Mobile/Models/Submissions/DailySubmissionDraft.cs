namespace StoreOperations.Mobile.Models.Submissions;

public class DailySubmissionDraft
{
    // Selected shop
    public Guid? ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;

    // Stock count
    public decimal BulkWaterQuantity { get; set; }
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

    public decimal TotalSales => PaybillSales + CashSales;

    public decimal NetSales => TotalSales - ExpenseAmount;

    public void Reset()
    {
        ShopId = null;
        ShopName = string.Empty;

        BulkWaterQuantity = 0;
        MeterReading = 0;
        CapsQuantity = 0;
        BottledWaterQuantity = 0;
        EmptyBottlesQuantity = 0;

        ExpenseDescription = string.Empty;
        ExpenseAmount = 0;

        PaybillSales = 0;
        CashSales = 0;
    }
}
