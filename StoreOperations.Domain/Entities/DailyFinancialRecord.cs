namespace StoreOperations.Domain.Entities;

public class DailyFinancialRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    // One financial submission per shop per business date.
    public DateOnly BusinessDate { get; set; }

    public string SubmittedByUserId { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    public string ExpenseDescription { get; set; } = string.Empty;

    public decimal ExpenseAmount { get; set; }

    public decimal PaybillSales { get; set; }

    public decimal CashSales { get; set; }

    public decimal TotalSales => PaybillSales + CashSales;

    public decimal NetSales => TotalSales - ExpenseAmount;
}
