namespace StoreOperations.Admin.Models;

public class DispensedWaterFinancialDto
{
    public Guid Id { get; set; }
    public Guid DispensedWaterRecordId { get; set; }
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public DateOnly BusinessDate { get; set; }
    public decimal LitresSold { get; set; }
    public decimal BuyingPricePerLitre { get; set; }
    public decimal SellingPricePerLitre { get; set; }
    public decimal TotalCost { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal GrossProfit { get; set; }
    public DateTime CalculatedAtUtc { get; set; }
}

public class DispensedWaterFinancialTotalsDto
{
    public decimal TotalLitresSold { get; set; }
    public decimal TotalCost { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal GrossProfit { get; set; }
}

public class DispensedWaterFinancialReportDto
{
    public List<DispensedWaterFinancialDto> Records { get; set; } = [];
    public DispensedWaterFinancialTotalsDto Totals { get; set; } = new();
}
