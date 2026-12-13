using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class DispensedWaterViewModel : ObservableObject
{
    private readonly DispensedWaterService _dispensedWaterService;
    private readonly ShopService _shopService;
    private bool _shopsLoaded;

    public ObservableCollection<DispensedWaterPriceDto> Prices { get; } = new();
    public ObservableCollection<DispensedWaterFinancialDto> Records { get; } = new();
    public ObservableCollection<ShopFilterOption> Shops { get; } = new();

    [ObservableProperty]
    private decimal buyingPricePerLitre;

    [ObservableProperty]
    private decimal sellingPricePerLitre;

    [ObservableProperty]
    private DateTimeOffset? effectiveFrom;

    [ObservableProperty]
    private DateTimeOffset? startDate;

    [ObservableProperty]
    private DateTimeOffset? endDate;

    [ObservableProperty]
    private ShopFilterOption? selectedShop;

    [ObservableProperty]
    private decimal totalLitresSold;

    [ObservableProperty]
    private decimal totalCost;

    [ObservableProperty]
    private decimal totalRevenue;

    [ObservableProperty]
    private decimal grossProfit;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public DispensedWaterViewModel(
        DispensedWaterService dispensedWaterService,
        ShopService shopService)
    {
        _dispensedWaterService = dispensedWaterService;
        _shopService = shopService;

        var today = GetKenyaToday();

        EffectiveFrom = today;
        StartDate = today;
        EndDate = today;

        Shops.Add(new ShopFilterOption(null, "All Shops"));
        SelectedShop = Shops[0];
    }

    [RelayCommand]
    private async Task LoadPricesAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading dispensed-water price history...";

            var prices = await _dispensedWaterService.GetPricesAsync();

            Prices.Clear();

            foreach (var price in prices.OrderByDescending(p => p.EffectiveFrom))
                Prices.Add(price);

            StatusMessage = Prices.Count == 0
                ? "No dispensed-water prices have been configured yet."
                : $"{Prices.Count} price schedule(s) loaded.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load price history: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SavePriceAsync()
    {
        if (IsBusy)
            return;

        if (BuyingPricePerLitre <= 0 || SellingPricePerLitre <= 0)
        {
            StatusMessage = "Buying and selling prices must both be greater than zero.";
            return;
        }

        if (SellingPricePerLitre < BuyingPricePerLitre)
        {
            StatusMessage = "Selling price cannot be lower than buying price.";
            return;
        }

        if (EffectiveFrom is null)
        {
            StatusMessage = "Select the price effective date.";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Saving price schedule and checking historical records...";

            var request = new DispensedWaterPriceRequest
            {
                BuyingPricePerLitre = BuyingPricePerLitre,
                SellingPricePerLitre = SellingPricePerLitre,
                EffectiveFrom = DateOnly.FromDateTime(EffectiveFrom.Value.Date)
            };

            var result = await _dispensedWaterService.SavePriceAsync(request);

            StatusMessage = $"{result.Message} " +
                $"{result.BackfilledCount} historical record(s) backfilled.";

            await LoadPricesWithoutBusyAsync();
            await LoadReportWithoutBusyAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to save price schedule: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LoadReportAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading dispensed-water profitability report...";

            await LoadShopsAsync();
            await LoadReportWithoutBusyAsync();

            StatusMessage = Records.Count == 0
                ? "No calculated dispensed-water financial records were found for this filter."
                : $"{Records.Count} financial record(s) loaded.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load financial report: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadShopsAsync()
    {
        if (_shopsLoaded)
            return;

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

    private async Task LoadPricesWithoutBusyAsync()
    {
        var prices = await _dispensedWaterService.GetPricesAsync();

        Prices.Clear();

        foreach (var price in prices.OrderByDescending(p => p.EffectiveFrom))
            Prices.Add(price);
    }

    private async Task LoadReportWithoutBusyAsync()
    {
        if (StartDate is null || EndDate is null)
            throw new InvalidOperationException("Select both report dates.");

        var start = DateOnly.FromDateTime(StartDate.Value.Date);
        var end = DateOnly.FromDateTime(EndDate.Value.Date);

        if (start > end)
            throw new InvalidOperationException(
                "Start date cannot be later than end date.");

        var report = await _dispensedWaterService.GetFinancialReportAsync(
            start,
            end,
            SelectedShop?.Id);

        Records.Clear();

        foreach (var record in report.Records)
            Records.Add(record);

        TotalLitresSold = report.Totals.TotalLitresSold;
        TotalCost = report.Totals.TotalCost;
        TotalRevenue = report.Totals.TotalRevenue;
        GrossProfit = report.Totals.GrossProfit;
    }

    private static DateTimeOffset GetKenyaToday()
    {
        TimeZoneInfo timeZone;

        try
        {
            timeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
        }
        catch (TimeZoneNotFoundException)
        {
            timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                "E. Africa Standard Time");
        }

        var now = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, timeZone);

        return new DateTimeOffset(
            now.Year, now.Month, now.Day,
            0, 0, 0, now.Offset);
    }
}
