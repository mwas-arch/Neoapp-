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
        await Shell.Current.GoToAsync(nameof(StockReplenishmentPage));
    }
    private async void OnExpensesSalesClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ExpenseRecordingPage));
    }


    private async void OnDispensedWaterClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DispensedWaterPage));
    }
}
