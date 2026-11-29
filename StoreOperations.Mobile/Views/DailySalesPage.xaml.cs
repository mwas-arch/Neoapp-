namespace StoreOperations.Mobile.Views;

[QueryProperty(nameof(ExpenseAmount), "expenseAmount")]
public partial class DailySalesPage : ContentPage
{
    private decimal _expenseAmount;

    public string ExpenseAmount
    {
        set
        {
            decimal.TryParse(value, out _expenseAmount);
            UpdateTotals();
        }
    }

    public DailySalesPage()
    {
        InitializeComponent();
    }

    private void OnSalesAmountChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        decimal paybill = decimal.TryParse(PaybillSalesEntry.Text, out var p)
            ? p : 0;

        decimal cash = decimal.TryParse(CashSalesEntry.Text, out var c)
            ? c : 0;

        decimal totalSales = paybill + cash;
        decimal netSales = totalSales - _expenseAmount;

        TotalSalesLabel.Text =
            $"Total Sales: KES {totalSales:N2}\n" +
            $"Expense: KES {_expenseAmount:N2}\n" +
            $"Net After Expense: KES {netSales:N2}";
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(PaybillSalesEntry.Text, out var paybill)
            || paybill < 0)
        {
            await DisplayAlertAsync(
                "Invalid Paybill amount",
                "Please enter a valid Paybill amount.",
                "OK");
            return;
        }

        if (!decimal.TryParse(CashSalesEntry.Text, out var cash)
            || cash < 0)
        {
            await DisplayAlertAsync(
                "Invalid cash amount",
                "Please enter a valid cash amount.",
                "OK");
            return;
        }

        UpdateTotals();

        await DisplayAlertAsync(
            "Sales Summary",
            $"Total Sales: KES {paybill + cash:N2}\n" +
            $"Expense: KES {_expenseAmount:N2}\n" +
            $"Net After Expense: KES {paybill + cash - _expenseAmount:N2}",
            "OK");
    }
}