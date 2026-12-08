using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class StockMovementViewModel : ObservableObject
{
    private readonly StockMovementService _stockMovementService;
    private readonly ShopService _shopService;
    private bool _shopsLoaded;

    public ObservableCollection<StockMovementDto> Records { get; } = new();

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

    public StockMovementViewModel(
        StockMovementService stockMovementService,
        ShopService shopService)
    {
        _stockMovementService = stockMovementService;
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
            StatusMessage = "Loading stock movement report...";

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

            var records = await _stockMovementService.GetReportAsync(
                start,
                end,
                SelectedShop?.Id);

            Records.Clear();

            foreach (var record in records)
                Records.Add(record);

            var shopsWithoutBaseline = Records.Count(
                r => !r.HasInventoryBaseline);

            StatusMessage = Records.Count == 0
                ? "No shops were found for the selected filter."
                : shopsWithoutBaseline == 0
                    ? $"{Records.Count} shop(s) loaded."
                    : $"{Records.Count} shop(s) loaded. " +
                      $"{shopsWithoutBaseline} shop(s) have no inventory baseline " +
                      "by the end of this period.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load stock movement report: {ex.Message}";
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

public class ShopFilterOption
{
    public Guid? Id { get; }
    public string Name { get; }

    public ShopFilterOption(Guid? id, string name)
    {
        Id = id;
        Name = name;
    }
}
