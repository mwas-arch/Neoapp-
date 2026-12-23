namespace StoreOperations.Admin.Models;

public class ProductSalesVsCashPaybillResponse
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Note { get; set; } = string.Empty;
    public List<ProductSalesShopDto> Shops { get; set; } = [];
}

public class ProductSalesShopDto
{
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public decimal CashReceived { get; set; }
    public decimal PaybillReceived { get; set; }
    public decimal TotalReceived { get; set; }

    public int FinancialSubmissionCount { get; set; }
    public string FinancialSubmissionStatus { get; set; } = "Not Submitted";

    public decimal? ExpectedProductSales { get; set; }
    public decimal? Difference { get; set; }

    public bool IsValuationComplete { get; set; }

    public decimal MissingPriceQuantity { get; set; }
    public decimal UnallocatedStockOutQuantity { get; set; }
    public decimal ReconstructedStockOutQuantity { get; set; }

    public ProductSalesBreakdownDto Products { get; set; } = new();
}

public class ProductSalesBreakdownDto
{
    public ProductSalesProductDto Caps { get; set; } = new();
    public ProductSalesProductDto FullBottle500Ml { get; set; } = new();
    public ProductSalesProductDto EmptyBottle500Ml { get; set; } = new();
    public ProductSalesProductDto FullBottle1Litre { get; set; } = new();
    public ProductSalesProductDto EmptyBottle1Litre { get; set; } = new();
    public ProductSalesProductDto FullBottle5Litres { get; set; } = new();
    public ProductSalesProductDto EmptyBottle5Litres { get; set; } = new();
    public ProductSalesProductDto FullBottle10Litres { get; set; } = new();
    public ProductSalesProductDto EmptyBottle10Litres { get; set; } = new();
    public ProductSalesProductDto FullBottle20Litres { get; set; } = new();
    public ProductSalesProductDto EmptyBottle20Litres { get; set; } = new();
}

public class ProductSalesProductDto
{
    public decimal StockOutQuantity { get; set; }
    public decimal ValuedSalesAmount { get; set; }
    public decimal? ExpectedSalesValue { get; set; }

    public decimal MissingPriceQuantity { get; set; }
    public decimal UnallocatedStockOutQuantity { get; set; }
    public decimal ReconstructedStockOutQuantity { get; set; }

    public bool IsValuationComplete { get; set; }
}
