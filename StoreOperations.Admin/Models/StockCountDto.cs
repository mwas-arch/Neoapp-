namespace StoreOperations.Admin.Models;

public class StockCountDto
{
    public Guid Id { get; set; }
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public DateOnly BusinessDate { get; set; }
    public string SubmittedBy { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; }

    public decimal CapsQuantity { get; set; }
    public decimal CapsStockOut { get; set; }

    public decimal FullBottle500MlQuantity { get; set; }
    public decimal FullBottle500MlStockOut { get; set; }

    public decimal EmptyBottle500MlQuantity { get; set; }
    public decimal EmptyBottle500MlStockOut { get; set; }

    public decimal FullBottle1LitreQuantity { get; set; }
    public decimal FullBottle1LitreStockOut { get; set; }

    public decimal EmptyBottle1LitreQuantity { get; set; }
    public decimal EmptyBottle1LitreStockOut { get; set; }

    public decimal FullBottle5LitresQuantity { get; set; }
    public decimal FullBottle5LitresStockOut { get; set; }

    public decimal EmptyBottle5LitresQuantity { get; set; }
    public decimal EmptyBottle5LitresStockOut { get; set; }

    public decimal FullBottle10LitresQuantity { get; set; }
    public decimal FullBottle10LitresStockOut { get; set; }

    public decimal EmptyBottle10LitresQuantity { get; set; }
    public decimal EmptyBottle10LitresStockOut { get; set; }

    public decimal FullBottle20LitresQuantity { get; set; }
    public decimal FullBottle20LitresStockOut { get; set; }

    public decimal EmptyBottle20LitresQuantity { get; set; }
    public decimal EmptyBottle20LitresStockOut { get; set; }

}
