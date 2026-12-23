namespace StoreOperations.Domain.Entities;

public class DailyShopRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public DateOnly BusinessDate { get; set; }

    public string SubmittedByUserId { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    // Stock count
    public decimal CapsQuantity { get; set; }

    public decimal FullBottle500MlQuantity { get; set; }
    public decimal EmptyBottle500MlQuantity { get; set; }

    public decimal FullBottle1LitreQuantity { get; set; }
    public decimal EmptyBottle1LitreQuantity { get; set; }

    public decimal FullBottle5LitresQuantity { get; set; }
    public decimal EmptyBottle5LitresQuantity { get; set; }

    public decimal FullBottle10LitresQuantity { get; set; }
    public decimal EmptyBottle10LitresQuantity { get; set; }

    public decimal FullBottle20LitresQuantity { get; set; }
    public decimal EmptyBottle20LitresQuantity { get; set; }

    // Expense
    public string ExpenseDescription { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }

    // Daily sales
    public decimal PaybillSales { get; set; }
    public decimal CashSales { get; set; }

    public decimal TotalSales => PaybillSales + CashSales;
    public decimal NetSales => TotalSales - ExpenseAmount;
}
