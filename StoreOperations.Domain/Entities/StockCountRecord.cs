namespace StoreOperations.Domain.Entities;

public class StockCountRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    // One stock count per shop per business date.
    public DateOnly BusinessDate { get; set; }

    public string SubmittedByUserId { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    // Physical quantities recorded by the employee.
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

    // Stock out calculated during physical stock reconciliation.
    public decimal CapsStockOut { get; set; }

    public decimal FullBottle500MlStockOut { get; set; }
    public decimal EmptyBottle500MlStockOut { get; set; }

    public decimal FullBottle1LitreStockOut { get; set; }
    public decimal EmptyBottle1LitreStockOut { get; set; }

    public decimal FullBottle5LitresStockOut { get; set; }
    public decimal EmptyBottle5LitresStockOut { get; set; }

    public decimal FullBottle10LitresStockOut { get; set; }
    public decimal EmptyBottle10LitresStockOut { get; set; }

    public decimal FullBottle20LitresStockOut { get; set; }
    public decimal EmptyBottle20LitresStockOut { get; set; }
}
