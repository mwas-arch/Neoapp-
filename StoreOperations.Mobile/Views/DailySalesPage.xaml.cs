
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Submissions;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class DailySalesPage : ContentPage
{
    private readonly DailySubmissionDraft _draft;
    private readonly DailySubmissionService _submissionService;

    private bool _isSubmitting;

    public DailySalesPage()
    {
        InitializeComponent();

        var services = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            ?? throw new InvalidOperationException(
                "Application services are not available.");

        _draft = services.GetRequiredService<DailySubmissionDraft>();

        _submissionService =
            services.GetRequiredService<DailySubmissionService>();

        UpdateTotals();
    }

    private void OnSalesAmountChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        decimal paybill = decimal.TryParse(
            PaybillSalesEntry.Text, out var p) ? p : 0;

        decimal cash = decimal.TryParse(
            CashSalesEntry.Text, out var c) ? c : 0;

        decimal totalSales = paybill + cash;
        decimal netSales = totalSales - _draft.ExpenseAmount;

        TotalSalesLabel.Text =
            $"Total Sales: KES {totalSales:N2}\n" +
            $"Expense: KES {_draft.ExpenseAmount:N2}\n" +
            $"Net After Expense: KES {netSales:N2}";
    }

    private async void OnSubmitClicked(
        object? sender,
        EventArgs e)
    {
        if (_isSubmitting)
            return;

        if (_draft.ShopId is null || _draft.ShopId == Guid.Empty)
        {
            await DisplayAlertAsync(
                "Shop not selected",
                "Please select and verify a shop before submitting.",
                "OK");
            return;
        }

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

        _draft.PaybillSales = paybill;
        _draft.CashSales = cash;

        var request = new DailySubmissionRequest
        {
            ShopId = _draft.ShopId.Value,

            MeterReading = _draft.MeterReading,
            CapsQuantity = _draft.CapsQuantity,
            BottledWaterQuantity = _draft.BottledWaterQuantity,
            EmptyBottlesQuantity = _draft.EmptyBottlesQuantity,

            ExpenseDescription = _draft.ExpenseDescription,
            ExpenseAmount = _draft.ExpenseAmount,

            PaybillSales = _draft.PaybillSales,
            CashSales = _draft.CashSales
        };

        _isSubmitting = true;
        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Submitting...";

        try
        {
            await _submissionService.SubmitAsync(request);

            await DisplayAlertAsync(
                "Submission successful",
                $"Daily report for {_draft.ShopName} has been saved successfully.",
                "OK");

            _draft.Reset();

            await Shell.Current.GoToAsync(
                nameof(EmployeeDashboardPage));
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Submission failed",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Connection error",
                "Unable to connect to the server. Please check your connection and try again.",
                "OK");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Unexpected error",
                "An unexpected error occurred while submitting your report.",
                "OK");
        }
        finally
        {
            _isSubmitting = false;
            SubmitButton.IsEnabled = true;
            SubmitButton.Text = "Submit Daily Report";
        }
    }
}
