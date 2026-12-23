namespace StoreOperations.Admin.Models;

public class StockMovementDto
{
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool HasInventoryBaseline { get; set; }

    public decimal CapsOpeningStock { get; set; }
    public decimal CapsReceived { get; set; }
    public decimal CapsStockOut { get; set; }
    public decimal CapsClosingStock { get; set; }

    public decimal FullBottle500MlOpeningStock { get; set; }
    public decimal FullBottle500MlReceived { get; set; }
    public decimal FullBottle500MlStockOut { get; set; }
    public decimal FullBottle500MlClosingStock { get; set; }

    public decimal EmptyBottle500MlOpeningStock { get; set; }
    public decimal EmptyBottle500MlReceived { get; set; }
    public decimal EmptyBottle500MlStockOut { get; set; }
    public decimal EmptyBottle500MlClosingStock { get; set; }

    public decimal FullBottle1LitreOpeningStock { get; set; }
    public decimal FullBottle1LitreReceived { get; set; }
    public decimal FullBottle1LitreStockOut { get; set; }
    public decimal FullBottle1LitreClosingStock { get; set; }

    public decimal EmptyBottle1LitreOpeningStock { get; set; }
    public decimal EmptyBottle1LitreReceived { get; set; }
    public decimal EmptyBottle1LitreStockOut { get; set; }
    public decimal EmptyBottle1LitreClosingStock { get; set; }

    public decimal FullBottle5LitresOpeningStock { get; set; }
    public decimal FullBottle5LitresReceived { get; set; }
    public decimal FullBottle5LitresStockOut { get; set; }
    public decimal FullBottle5LitresClosingStock { get; set; }

    public decimal EmptyBottle5LitresOpeningStock { get; set; }
    public decimal EmptyBottle5LitresReceived { get; set; }
    public decimal EmptyBottle5LitresStockOut { get; set; }
    public decimal EmptyBottle5LitresClosingStock { get; set; }

    public decimal FullBottle10LitresOpeningStock { get; set; }
    public decimal FullBottle10LitresReceived { get; set; }
    public decimal FullBottle10LitresStockOut { get; set; }
    public decimal FullBottle10LitresClosingStock { get; set; }

    public decimal EmptyBottle10LitresOpeningStock { get; set; }
    public decimal EmptyBottle10LitresReceived { get; set; }
    public decimal EmptyBottle10LitresStockOut { get; set; }
    public decimal EmptyBottle10LitresClosingStock { get; set; }

    public decimal FullBottle20LitresOpeningStock { get; set; }
    public decimal FullBottle20LitresReceived { get; set; }
    public decimal FullBottle20LitresStockOut { get; set; }
    public decimal FullBottle20LitresClosingStock { get; set; }

    public decimal EmptyBottle20LitresOpeningStock { get; set; }
    public decimal EmptyBottle20LitresReceived { get; set; }
    public decimal EmptyBottle20LitresStockOut { get; set; }
    public decimal EmptyBottle20LitresClosingStock { get; set; }

}
