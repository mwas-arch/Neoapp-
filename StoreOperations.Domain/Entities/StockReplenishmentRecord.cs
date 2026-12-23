namespace StoreOperations.Domain.Entities;

public class StockReplenishmentRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public string SubmittedByUserId { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    public decimal CapsQuantity { get; set; }
    public string? CapsBatchNumber { get; set; }
    public decimal? CapsBuyingPrice { get; set; }
    public decimal? CapsSellingPrice { get; set; }

    public decimal FullBottle500MlQuantity { get; set; }
    public string? FullBottle500MlBatchNumber { get; set; }
    public decimal? FullBottle500MlBuyingPrice { get; set; }
    public decimal? FullBottle500MlSellingPrice { get; set; }

    public decimal EmptyBottle500MlQuantity { get; set; }
    public string? EmptyBottle500MlBatchNumber { get; set; }
    public decimal? EmptyBottle500MlBuyingPrice { get; set; }
    public decimal? EmptyBottle500MlSellingPrice { get; set; }

    public decimal FullBottle1LitreQuantity { get; set; }
    public string? FullBottle1LitreBatchNumber { get; set; }
    public decimal? FullBottle1LitreBuyingPrice { get; set; }
    public decimal? FullBottle1LitreSellingPrice { get; set; }

    public decimal EmptyBottle1LitreQuantity { get; set; }
    public string? EmptyBottle1LitreBatchNumber { get; set; }
    public decimal? EmptyBottle1LitreBuyingPrice { get; set; }
    public decimal? EmptyBottle1LitreSellingPrice { get; set; }

    public decimal FullBottle5LitresQuantity { get; set; }
    public string? FullBottle5LitresBatchNumber { get; set; }
    public decimal? FullBottle5LitresBuyingPrice { get; set; }
    public decimal? FullBottle5LitresSellingPrice { get; set; }

    public decimal EmptyBottle5LitresQuantity { get; set; }
    public string? EmptyBottle5LitresBatchNumber { get; set; }
    public decimal? EmptyBottle5LitresBuyingPrice { get; set; }
    public decimal? EmptyBottle5LitresSellingPrice { get; set; }

    public decimal FullBottle10LitresQuantity { get; set; }
    public string? FullBottle10LitresBatchNumber { get; set; }
    public decimal? FullBottle10LitresBuyingPrice { get; set; }
    public decimal? FullBottle10LitresSellingPrice { get; set; }

    public decimal EmptyBottle10LitresQuantity { get; set; }
    public string? EmptyBottle10LitresBatchNumber { get; set; }
    public decimal? EmptyBottle10LitresBuyingPrice { get; set; }
    public decimal? EmptyBottle10LitresSellingPrice { get; set; }

    public decimal FullBottle20LitresQuantity { get; set; }
    public string? FullBottle20LitresBatchNumber { get; set; }
    public decimal? FullBottle20LitresBuyingPrice { get; set; }
    public decimal? FullBottle20LitresSellingPrice { get; set; }

    public decimal EmptyBottle20LitresQuantity { get; set; }
    public string? EmptyBottle20LitresBatchNumber { get; set; }
    public decimal? EmptyBottle20LitresBuyingPrice { get; set; }
    public decimal? EmptyBottle20LitresSellingPrice { get; set; }
}
