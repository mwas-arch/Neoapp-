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

    public decimal BottledWaterQuantity { get; set; }

    public decimal BottledWaterStockOut { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }

    public decimal EmptyBottlesStockOut { get; set; }
}
