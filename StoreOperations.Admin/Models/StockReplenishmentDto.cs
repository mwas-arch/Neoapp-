namespace StoreOperations.Admin.Models;

public class StockReplenishmentDto
{
    public Guid Id { get; set; }

    public Guid ShopId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string SubmittedBy { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; }

    public decimal CapsQuantity { get; set; }

    public string? CapsBatchNumber { get; set; }

    public decimal? CapsBuyingPrice { get; set; }

    public decimal? CapsSellingPrice { get; set; }

    public decimal BottledWaterQuantity { get; set; }

    public string? BottledWaterBatchNumber { get; set; }

    public decimal? BottledWaterBuyingPrice { get; set; }

    public decimal? BottledWaterSellingPrice { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }

    public string? EmptyBottlesBatchNumber { get; set; }

    public decimal? EmptyBottlesBuyingPrice { get; set; }

    public decimal? EmptyBottlesSellingPrice { get; set; }
}
