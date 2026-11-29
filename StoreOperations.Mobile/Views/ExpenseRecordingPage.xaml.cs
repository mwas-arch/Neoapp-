namespace StoreOperations.Mobile.Views;

public partial class ExpenseRecordingPage : ContentPage
{
    public ExpenseRecordingPage()
    {
        InitializeComponent();
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ExpenseDescriptionEntry.Text))
        {
            await DisplayAlertAsync(
                "Missing expense",
                "Please enter what the expense was for.",
                "OK");
            return;
        }

        if (!decimal.TryParse(ExpenseAmountEntry.Text, out var amount)
            || amount <= 0)
        {
            await DisplayAlertAsync(
                "Invalid amount",
                "Please enter a valid expense amount greater than zero.",
                "OK");
            return;
        }

        await Shell.Current.GoToAsync(
            $"{nameof(DailySalesPage)}?expenseAmount={amount}");
    }
}
