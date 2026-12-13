namespace StoreOperations.Admin.Models;

public class GraphicalSalesResponse
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public decimal TotalCashSales { get; set; }
    public decimal TotalPaybillSales { get; set; }
    public decimal TotalSales { get; set; }

    public int FinancialSubmissionCount { get; set; }

    public List<GraphicalDailySalesDto> DailySales { get; set; } = [];
    public List<GraphicalShopSalesDto> ShopSales { get; set; } = [];

    public decimal TotalWaterLitresSold { get; set; }
    public List<GraphicalDailyWaterSalesDto> WaterDailySales { get; set; } = [];
}

public class GraphicalDailySalesDto
{
    public DateOnly BusinessDate { get; set; }
    public decimal CashSales { get; set; }
    public decimal PaybillSales { get; set; }
    public decimal TotalSales { get; set; }
}

public class GraphicalDailyWaterSalesDto
{
    public DateOnly BusinessDate { get; set; }
    public decimal LitresSold { get; set; }
}

public class GraphicalShopSalesDto
{
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public decimal CashSales { get; set; }
    public decimal PaybillSales { get; set; }
    public decimal TotalSales { get; set; }

    public int SubmissionCount { get; set; }
}
