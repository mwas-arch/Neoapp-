namespace StoreOperations.Domain.Entities;

public class DailyShopRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    // One record per shop per business date.
    public DateOnly BusinessDate { get; set; }

    // Employee who made the latest submission.
    public string SubmittedByUserId { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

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
}
