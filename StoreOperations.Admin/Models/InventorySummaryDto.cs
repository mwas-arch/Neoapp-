namespace StoreOperations.Admin.Models;

public class InventorySummaryDto
{
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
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
    public decimal TotalUnits { get; set; }
}
