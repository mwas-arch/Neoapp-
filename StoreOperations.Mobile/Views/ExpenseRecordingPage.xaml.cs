using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Submissions;

namespace StoreOperations.Mobile.Views;

public partial class ExpenseRecordingPage : ContentPage
{
    private readonly DailySubmissionDraft _draft;

    public ExpenseRecordingPage()
    {
        InitializeComponent();

        var services = Application.Current?
                           .Handler?
                           .MauiContext?
                           .Services
                       ?? throw new InvalidOperationException(
                           "Application services are not available.");

        _draft = services.GetRequiredService<DailySubmissionDraft>();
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

        _draft.ExpenseDescription =
            ExpenseDescriptionEntry.Text.Trim();

        _draft.ExpenseAmount = amount;

        await Shell.Current.GoToAsync(
            nameof(DailySalesPage));
    }
}