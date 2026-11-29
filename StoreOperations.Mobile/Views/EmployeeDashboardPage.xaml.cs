namespace StoreOperations.Mobile.Views;

public partial class EmployeeDashboardPage : ContentPage
{
    public EmployeeDashboardPage()
    {
        InitializeComponent();
    }

    private async void OnStockCountClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(StockCountPage));
    }

    private async void OnStockReplenishmentClicked(
        object? sender,
        EventArgs e)
    {
        await DisplayAlertAsync(
            "Stock Replenishment",
            "Stock Replenishment functionality will be implemented next.",
            "OK");
    }
}
