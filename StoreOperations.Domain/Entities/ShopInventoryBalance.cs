namespace StoreOperations.Domain.Entities;

public class ShopInventoryBalance
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public string Product { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
