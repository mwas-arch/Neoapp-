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

    public decimal BottledWaterOpeningStock { get; set; }
    public decimal BottledWaterReceived { get; set; }
    public decimal BottledWaterStockOut { get; set; }
    public decimal BottledWaterClosingStock { get; set; }

    public decimal EmptyBottlesOpeningStock { get; set; }
    public decimal EmptyBottlesReceived { get; set; }
    public decimal EmptyBottlesStockOut { get; set; }
    public decimal EmptyBottlesClosingStock { get; set; }
}
