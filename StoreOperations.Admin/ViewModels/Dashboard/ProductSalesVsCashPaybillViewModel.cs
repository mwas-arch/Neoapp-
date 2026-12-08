using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class ProductSalesVsCashPaybillViewModel : ObservableObject
{
    private readonly ProductSalesVsCashPaybillService _reportService;
    private readonly ShopService _shopService;
    private bool _shopsLoaded;

    public ObservableCollection<ProductSalesShopDto> Records { get; } = new();
    public ObservableCollection<ShopFilterOption> Shops { get; } = new();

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
    private string reportNote = string.Empty;

    public ProductSalesVsCashPaybillViewModel(
        ProductSalesVsCashPaybillService reportService,
        ShopService shopService)
    {
        _reportService = reportService;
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
    private async Task LoadRecordsAsync()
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
            StatusMessage = "Loading product sales report...";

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

            var report = await _reportService.GetReportAsync(
                start,
                end,
                SelectedShop?.Id);

            Records.Clear();

            foreach (var record in report.Shops)
                Records.Add(record);

            ReportNote = report.Note;

            var incomplete = Records.Count(r => !r.IsValuationComplete);
            var reconstructed = Records.Count(
                r => r.ReconstructedStockOutQuantity > 0);

            StatusMessage = Records.Count == 0
                ? "No shops were found for the selected filter."
                : incomplete == 0 && reconstructed == 0
                    ? $"{Records.Count} shop(s) loaded. All product valuations are complete."
                    : $"{Records.Count} shop(s) loaded. " +
                      $"{incomplete} shop(s) have incomplete valuations; " +
                      $"{reconstructed} shop(s) include reconstructed historical stock-out.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load product sales report: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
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
