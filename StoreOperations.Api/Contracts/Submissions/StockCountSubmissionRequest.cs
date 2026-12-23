namespace StoreOperations.Api.Contracts.Submissions;

public class StockCountSubmissionRequest
{
    public Guid ShopId { get; set; }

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
}
