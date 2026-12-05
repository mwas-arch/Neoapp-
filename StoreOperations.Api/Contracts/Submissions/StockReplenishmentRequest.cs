namespace StoreOperations.Api.Contracts.Submissions;

public class StockReplenishmentRequest
{
    public Guid ShopId { get; set; }

    public decimal BulkWaterLitres { get; set; }

    public decimal CapsQuantity { get; set; }

    public decimal BottledWaterQuantity { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }
}
