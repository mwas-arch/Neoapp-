namespace StoreOperations.Admin.Models;

public class InventorySummaryDto
{
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public decimal CapsQuantity { get; set; }
    public decimal BottledWaterQuantity { get; set; }
    public decimal EmptyBottlesQuantity { get; set; }
    public decimal TotalUnits { get; set; }
}
