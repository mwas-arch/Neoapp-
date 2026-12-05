using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Submissions;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class StockReplenishmentPage : ContentPage
{
    private readonly DailySubmissionDraft _draft;
    private readonly StockReplenishmentService _replenishmentService;

    private bool _isSubmitting;

    public StockReplenishmentPage()
    {
        InitializeComponent();

        var services = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            ?? throw new InvalidOperationException(
                "Application services are not available.");

        _draft = services.GetRequiredService<DailySubmissionDraft>();

        _replenishmentService =
            services.GetRequiredService<StockReplenishmentService>();

        ShopNameLabel.Text = $"Shop: {_draft.ShopName}";
    }

    private async void OnSubmitClicked(
        object? sender,
        EventArgs e)
    {
        if (_isSubmitting)
            return;

        if (!_draft.ShopId.HasValue || _draft.ShopId.Value == Guid.Empty)
        {
            await DisplayAlertAsync(
                "Shop Required",
                "No shop has been selected. Please select a shop first.",
                "OK");

            return;
        }

        if (!TryReadQuantity(
                BulkWaterQuantityEntry.Text,
                "Bulk Water",
                out var bulkWaterLitres))
            return;

        if (!TryReadQuantity(
                CapsQuantityEntry.Text,
                "Caps",
                out var capsQuantity))
            return;

        if (!TryReadQuantity(
                BottledWaterQuantityEntry.Text,
                "Bottled Water",
                out var bottledWaterQuantity))
            return;

        if (!TryReadQuantity(
                EmptyBottlesQuantityEntry.Text,
                "Empty Bottles",
                out var emptyBottlesQuantity))
            return;

        if (bulkWaterLitres == 0 &&
            capsQuantity == 0 &&
            bottledWaterQuantity == 0 &&
            emptyBottlesQuantity == 0)
        {
            await DisplayAlertAsync(
                "Quantity Required",
                "Enter a positive quantity for at least one product.",
                "OK");

            return;
        }

        var replenishment = new StockReplenishmentRequest
        {
            ShopId = _draft.ShopId.Value,

            BulkWaterLitres = bulkWaterLitres,

            CapsQuantity = capsQuantity,

            BottledWaterQuantity = bottledWaterQuantity,

            EmptyBottlesQuantity = emptyBottlesQuantity
        };

        try
        {
            _isSubmitting = true;
            SubmitButton.IsEnabled = false;
            SubmitButton.Text = "Submitting...";

            await _replenishmentService.SubmitAsync(replenishment);

            await DisplayAlertAsync(
                "Submission Successful",
                "The stock replenishment has been recorded successfully.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Submission Failed",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Connection Error",
                "Could not connect to the server. Check your connection and try again.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"An unexpected error occurred: {ex.Message}",
                "OK");
        }
        finally
        {
            _isSubmitting = false;
            SubmitButton.IsEnabled = true;
            SubmitButton.Text = "Submit Stock Replenishment";
        }
    }

    private bool TryReadQuantity(
        string? input,
        string productName,
        out decimal quantity)
    {
        quantity = 0;

        if (string.IsNullOrWhiteSpace(input))
            return true;

        if (!decimal.TryParse(
                input.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out quantity) ||
            quantity < 0 ||
            decimal.Round(quantity, 3) != quantity)
        {
            _ = DisplayAlertAsync(
                "Invalid Quantity",
                $"{productName} quantity must be a valid, non-negative number with at most three decimal places.",
                "OK");

            return false;
        }

        return true;
    }

}
