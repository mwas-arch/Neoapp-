using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class InventorySummaryViewModel : ObservableObject
{
    private readonly InventorySummaryService _inventorySummaryService;

    public ObservableCollection<InventorySummaryDto> Records { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public InventorySummaryViewModel(
        InventorySummaryService inventorySummaryService)
    {
        _inventorySummaryService = inventorySummaryService;
    }

    [RelayCommand]
    private async Task LoadRecordsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading shop inventory balances...";

            var records = await _inventorySummaryService.GetSummaryAsync();

            Records.Clear();

            foreach (var record in records)
                Records.Add(record);

            StatusMessage = Records.Count == 0
                ? "No shops were found."
                : $"{Records.Count} shop inventory record(s) loaded.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load inventory summary: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
