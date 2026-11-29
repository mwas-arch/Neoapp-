namespace StoreOperations.Mobile.Views;

public partial class StockCountPage : ContentPage
{
    public StockCountPage()
    {
        InitializeComponent();
        ShowTab("BulkWater");
    }

    private void ShowTab(string category)
    {
        BulkWaterForm.IsVisible = category == "BulkWater";
        CapsForm.IsVisible = category == "Caps";
        BottledWaterForm.IsVisible = category == "BottledWater";
        EmptyBottlesForm.IsVisible = category == "EmptyBottles";

        SetTabStyle(BulkWaterTab, category == "BulkWater");
        SetTabStyle(CapsTab, category == "Caps");
        SetTabStyle(BottledWaterTab, category == "BottledWater");
        SetTabStyle(EmptyBottlesTab, category == "EmptyBottles");

        UpdateNextButton();
    }

    private static void SetTabStyle(Button button, bool selected)
    {
        button.BackgroundColor = selected
            ? Color.FromArgb("#2457C5")
            : Color.FromArgb("#E0E4EC");

        button.TextColor = selected
            ? Colors.White
            : Color.FromArgb("#172033");
    }

    private void OnBulkWaterTabClicked(object? sender, EventArgs e)
        => ShowTab("BulkWater");

    private void OnCapsTabClicked(object? sender, EventArgs e)
        => ShowTab("Caps");

    private void OnBottledWaterTabClicked(object? sender, EventArgs e)
        => ShowTab("BottledWater");

    private void OnEmptyBottlesTabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottles");

    private bool IsValidQuantity(string? value)
        => decimal.TryParse(value, out decimal quantity) && quantity >= 0;

    private bool IsAllStockCompleted()
    {
        return 
             IsValidQuantity(MeterReadingEntry.Text)
            && IsValidQuantity(CapsQuantityEntry.Text)
            && IsValidQuantity(BottledWaterQuantityEntry.Text)
            && IsValidQuantity(EmptyBottlesQuantityEntry.Text);
    }

    private void UpdateNextButton()
    {
        NextButton.IsVisible = IsAllStockCompleted();
    }

    private async void OnNextClicked(object? sender, EventArgs e)
    {
        if (!IsAllStockCompleted())
        {
            await DisplayAlertAsync(
                "Incomplete stock count",
                "Please complete all four stock categories and the bulk water meter reading.",
                "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(ExpenseRecordingPage));
    }
    private void OnStockInputChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateNextButton();
    }
}