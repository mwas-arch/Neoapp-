using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class StockCountViewModel : ObservableObject
{
    private readonly StockCountService _stockCountService;

    public ObservableCollection<StockCountDto> Records { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public StockCountViewModel(StockCountService stockCountService)
    {
        _stockCountService = stockCountService;
    }

    [RelayCommand]
    private async Task LoadRecordsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading stock counts...";

            var records = await _stockCountService.GetRecordsAsync();

            Records.Clear();

            foreach (var record in records)
                Records.Add(record);

            StatusMessage = Records.Count == 0
                ? "No stock count records have been submitted."
                : $"{Records.Count} stock count record(s) loaded.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load stock counts: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
