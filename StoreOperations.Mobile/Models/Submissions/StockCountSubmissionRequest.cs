namespace StoreOperations.Mobile.Models.Submissions;

public class StockCountSubmissionRequest
{
    public Guid ShopId { get; set; }

    public decimal CapsQuantity { get; set; }

    public decimal BottledWaterQuantity { get; set; }

    public decimal EmptyBottlesQuantity { get; set; }
}
