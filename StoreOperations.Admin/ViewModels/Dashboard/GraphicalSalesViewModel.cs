using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class GraphicalSalesViewModel : ObservableObject
{
    private readonly GraphicalSalesService _graphicalSalesService;
    private readonly ProductSalesVsCashPaybillService _productSalesService;
    private readonly ShopService _shopService;
    private bool _shopsLoaded;

    public ObservableCollection<ShopFilterOption> Shops { get; } = new();

    public ObservableCollection<ISeries> DailySalesSeries { get; } = new();
    public ObservableCollection<ISeries> WaterSalesSeries { get; } = new();
    public ObservableCollection<ISeries> ShopSalesSeries { get; } = new();
    public ObservableCollection<ISeries> PaymentMethodSeries { get; } = new();
    public ObservableCollection<ISeries> ProductSalesSeries { get; } = new();

    [ObservableProperty]
    private Axis[] dailyXAxes = [];

    [ObservableProperty]
    private Axis[] dailyYAxes = [];

    [ObservableProperty]
    private Axis[] waterXAxes = [];

    [ObservableProperty]
    private Axis[] waterYAxes = [];

    [ObservableProperty]
    private Axis[] shopXAxes = [];

    [ObservableProperty]
    private Axis[] shopYAxes = [];

    [ObservableProperty]
    private Axis[] productSalesXAxes = [];

    [ObservableProperty]
    private DateTimeOffset? startDate;

    [ObservableProperty]
    private DateTimeOffset? endDate;

    [ObservableProperty]
    private ShopFilterOption? selectedShop;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private string valuationWarning = string.Empty;

    [ObservableProperty]
    private decimal totalCashSales;

    [ObservableProperty]
    private decimal totalPaybillSales;

    [ObservableProperty]
    private decimal totalSales;

    [ObservableProperty]
    private int financialSubmissionCount;

    [ObservableProperty]
    private decimal fifoValuedProductSales;

    [ObservableProperty]
    private decimal totalWaterLitresSold;

    public GraphicalSalesViewModel(
        GraphicalSalesService graphicalSalesService,
        ProductSalesVsCashPaybillService productSalesService,
        ShopService shopService)
    {
        _graphicalSalesService = graphicalSalesService;
        _productSalesService = productSalesService;
        _shopService = shopService;

        var kenyaTimeZone = GetKenyaTimeZone();
        var kenyaToday = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow,
            kenyaTimeZone);

        var today = new DateTimeOffset(
            kenyaToday.Year,
            kenyaToday.Month,
            kenyaToday.Day,
            0, 0, 0,
            kenyaToday.Offset);

        StartDate = today;
        EndDate = today;

        Shops.Add(new ShopFilterOption(null, "All Shops"));
        SelectedShop = Shops[0];
    }

    [RelayCommand]
    private async Task LoadReportAsync()
    {
        if (IsBusy)
            return;

        if (StartDate is null || EndDate is null)
        {
            StatusMessage = "Select both a start date and an end date.";
            return;
        }

        var start = DateOnly.FromDateTime(StartDate.Value.Date);
        var end = DateOnly.FromDateTime(EndDate.Value.Date);

        if (start > end)
        {
            StatusMessage = "Start date cannot be later than end date.";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Loading graphical sales report...";
            ValuationWarning = string.Empty;

            if (!_shopsLoaded)
            {
                var shops = await _shopService.GetShopsAsync();

                foreach (var shop in shops.OrderBy(s => s.Name))
                {
                    var displayName = shop.IsActive
                        ? shop.Name
                        : $"{shop.Name} (Inactive)";

                    Shops.Add(new ShopFilterOption(shop.Id, displayName));
                }

                _shopsLoaded = true;
            }

            var shopId = SelectedShop?.Id;

            var financialTask = _graphicalSalesService.GetReportAsync(
                start, end, shopId);

            var valuationTask = _productSalesService.GetReportAsync(
                start, end, shopId);

            await Task.WhenAll(financialTask, valuationTask);

            var financialReport = await financialTask;
            var valuationReport = await valuationTask;

            TotalCashSales = financialReport.TotalCashSales;
            TotalPaybillSales = financialReport.TotalPaybillSales;
            TotalSales = financialReport.TotalSales;
            FinancialSubmissionCount = financialReport.FinancialSubmissionCount;

            BuildDailySalesChart(financialReport.DailySales);

            TotalWaterLitresSold = financialReport.TotalWaterLitresSold;
            BuildWaterSalesChart(financialReport.WaterDailySales);

            BuildShopSalesChart(financialReport.ShopSales);
            BuildPaymentMethodChart(
                financialReport.TotalCashSales,
                financialReport.TotalPaybillSales);

            BuildProductSalesChart(valuationReport.Shops);

            StatusMessage =
                $"{financialReport.FinancialSubmissionCount} financial submission(s) loaded. " +
                $"Report period: {start:dd MMM yyyy} to {end:dd MMM yyyy}.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load graphical sales report: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void BuildDailySalesChart(
        IReadOnlyCollection<GraphicalDailySalesDto> records)
    {
        DailySalesSeries.Clear();

        var ordered = records.OrderBy(r => r.BusinessDate).ToList();
        var labels = ordered
            .Select(r => r.BusinessDate.ToString("dd MMM"))
            .ToArray();

        DailySalesSeries.Add(new LineSeries<double>
        {
            Name = "Cash",
            Values = ordered.Select(r => (double)r.CashSales).ToArray()
        });

        DailySalesSeries.Add(new LineSeries<double>
        {
            Name = "Paybill",
            Values = ordered.Select(r => (double)r.PaybillSales).ToArray()
        });

        DailySalesSeries.Add(new LineSeries<double>
        {
            Name = "Total Sales",
            Values = ordered.Select(r => (double)r.TotalSales).ToArray()
        });

        DailyXAxes =
        [
            new Axis { Labels = labels, Name = "Business Date" }
        ];

        DailyYAxes =
        [
            new Axis { Name = "Sales (KES)" }
        ];
    }

    private void BuildWaterSalesChart(
        IReadOnlyCollection<GraphicalDailyWaterSalesDto> records)
    {
        WaterSalesSeries.Clear();

        var ordered = records.OrderBy(r => r.BusinessDate).ToList();

        WaterSalesSeries.Add(new LineSeries<double>
        {
            Name = "Water Sold (Litres)",
            Values = ordered.Select(r => (double)r.LitresSold).ToArray()
        });

        WaterXAxes =
        [
            new Axis
            {
                Labels = ordered
                    .Select(r => r.BusinessDate.ToString("dd MMM"))
                    .ToArray(),
                Name = "Business Date"
            }
        ];

        WaterYAxes =
        [
            new Axis { Name = "Water Sold (Litres)" }
        ];
    }

    private void BuildShopSalesChart(
        IReadOnlyCollection<GraphicalShopSalesDto> records)
    {
        ShopSalesSeries.Clear();

        var ordered = records
            .OrderByDescending(r => r.TotalSales)
            .ToList();

        ShopSalesSeries.Add(new ColumnSeries<double>
        {
            Name = "Total Sales",
            Values = ordered.Select(r => (double)r.TotalSales).ToArray()
        });

        ShopXAxes =
        [
            new Axis
            {
                Labels = ordered
                    .Select(r => r.IsActive
                        ? r.ShopName
                        : $"{r.ShopName} (Inactive)")
                    .ToArray(),
                Name = "Shop"
            }
        ];

        ShopYAxes =
        [
            new Axis { Name = "Sales (KES)" }
        ];
    }

    private void BuildPaymentMethodChart(decimal cash, decimal paybill)
    {
        PaymentMethodSeries.Clear();

        PaymentMethodSeries.Add(new PieSeries<double>
        {
            Name = "Cash",
            Values = new[] { (double)cash }
        });

        PaymentMethodSeries.Add(new PieSeries<double>
        {
            Name = "Paybill",
            Values = new[] { (double)paybill }
        });
    }

    private void BuildProductSalesChart(
        IReadOnlyCollection<ProductSalesShopDto> shops)
    {
        ProductSalesSeries.Clear();

        ProductSalesXAxes =
        [
            new Axis
            {
                Labels =
                [
                    "Caps", "Full 500ml", "Empty 500ml",
                    "Full 1 litre", "Empty 1 litre",
                    "Full 5 litres", "Empty 5 litres",
                    "Full 10 litres", "Empty 10 litres",
                    "Full 20 litres", "Empty 20 litres"
                ],
                Name = "Product Category"
            }
        ];

        var caps = shops.Sum(s => s.Products.Caps.ValuedSalesAmount);
        var fullBottle500Ml = shops.Sum(s => s.Products.FullBottle500Ml.ValuedSalesAmount);
        var emptyBottle500Ml = shops.Sum(s => s.Products.EmptyBottle500Ml.ValuedSalesAmount);
        var fullBottle1Litre = shops.Sum(s => s.Products.FullBottle1Litre.ValuedSalesAmount);
        var emptyBottle1Litre = shops.Sum(s => s.Products.EmptyBottle1Litre.ValuedSalesAmount);
        var fullBottle5Litres = shops.Sum(s => s.Products.FullBottle5Litres.ValuedSalesAmount);
        var emptyBottle5Litres = shops.Sum(s => s.Products.EmptyBottle5Litres.ValuedSalesAmount);
        var fullBottle10Litres = shops.Sum(s => s.Products.FullBottle10Litres.ValuedSalesAmount);
        var emptyBottle10Litres = shops.Sum(s => s.Products.EmptyBottle10Litres.ValuedSalesAmount);
        var fullBottle20Litres = shops.Sum(s => s.Products.FullBottle20Litres.ValuedSalesAmount);
        var emptyBottle20Litres = shops.Sum(s => s.Products.EmptyBottle20Litres.ValuedSalesAmount);

        FifoValuedProductSales = caps + fullBottle500Ml + emptyBottle500Ml + fullBottle1Litre + emptyBottle1Litre + fullBottle5Litres + emptyBottle5Litres + fullBottle10Litres + emptyBottle10Litres + fullBottle20Litres + emptyBottle20Litres;

        ProductSalesSeries.Add(new ColumnSeries<double>
        {
            Name = "FIFO-valued stock-outs",
            Values =
            [
                (double)caps,
                (double)fullBottle500Ml,
                (double)emptyBottle500Ml,
                (double)fullBottle1Litre,
                (double)emptyBottle1Litre,
                (double)fullBottle5Litres,
                (double)emptyBottle5Litres,
                (double)fullBottle10Litres,
                (double)emptyBottle10Litres,
                (double)fullBottle20Litres,
                (double)emptyBottle20Litres
            ]
        });

        var incompleteShops = shops.Count(s => !s.IsValuationComplete);
        var reconstructedShops = shops.Count(
            s => s.ReconstructedStockOutQuantity > 0);

        var missingPriceQuantity = shops.Sum(s => s.MissingPriceQuantity);
        var unallocatedQuantity = shops.Sum(s => s.UnallocatedStockOutQuantity);
        var reconstructedQuantity = shops.Sum(
            s => s.ReconstructedStockOutQuantity);

        ProductSalesSeries.Add(new ColumnSeries<double>
        {
            Name = " ",
            Values = []
        });

        if (incompleteShops == 0 && reconstructedShops == 0)
        {
            ValuationWarning =
                "Product values are based on complete FIFO valuation for this report period.";
        }
        else
        {
            ValuationWarning =
                $"FIFO valuation warning: {incompleteShops} shop(s) have incomplete valuations; " +
                $"{reconstructedShops} shop(s) include reconstructed historical stock-outs. " +
                $"Missing-price quantity: {missingPriceQuantity:N2}; " +
                $"unallocated stock-out quantity: {unallocatedQuantity:N2}; " +
                $"reconstructed quantity: {reconstructedQuantity:N2}. " +
                "Product amounts may be partial and must not be treated as fully verified sales.";
        }
    }

    private static TimeZoneInfo GetKenyaTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(
                "E. Africa Standard Time");
        }
    }
}
