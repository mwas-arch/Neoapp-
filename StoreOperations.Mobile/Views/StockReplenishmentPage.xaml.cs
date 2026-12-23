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

    private async void OnSubmitClicked(object? sender, EventArgs e)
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

        if (!TryReadQuantity(CapsQuantityEntry.Text, "Caps", out var caps) ||
            !TryReadQuantity(FullBottle500MlQuantityEntry.Text, "Full 500 ml bottles", out var full500) ||
            !TryReadQuantity(EmptyBottle500MlQuantityEntry.Text, "Empty 500 ml bottles", out var empty500) ||
            !TryReadQuantity(FullBottle1LitreQuantityEntry.Text, "Full 1 litre bottles", out var full1) ||
            !TryReadQuantity(EmptyBottle1LitreQuantityEntry.Text, "Empty 1 litre bottles", out var empty1) ||
            !TryReadQuantity(FullBottle5LitresQuantityEntry.Text, "Full 5 litre bottles", out var full5) ||
            !TryReadQuantity(EmptyBottle5LitresQuantityEntry.Text, "Empty 5 litre bottles", out var empty5) ||
            !TryReadQuantity(FullBottle10LitresQuantityEntry.Text, "Full 10 litre bottles", out var full10) ||
            !TryReadQuantity(EmptyBottle10LitresQuantityEntry.Text, "Empty 10 litre bottles", out var empty10) ||
            !TryReadQuantity(FullBottle20LitresQuantityEntry.Text, "Full 20 litre bottles", out var full20) ||
            !TryReadQuantity(EmptyBottle20LitresQuantityEntry.Text, "Empty 20 litre bottles", out var empty20))
            return;

        if (caps == 0 &&
            full500 == 0 && empty500 == 0 &&
            full1 == 0 && empty1 == 0 &&
            full5 == 0 && empty5 == 0 &&
            full10 == 0 && empty10 == 0 &&
            full20 == 0 && empty20 == 0)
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
            CapsQuantity = caps,

            FullBottle500MlQuantity = full500,
            EmptyBottle500MlQuantity = empty500,

            FullBottle1LitreQuantity = full1,
            EmptyBottle1LitreQuantity = empty1,

            FullBottle5LitresQuantity = full5,
            EmptyBottle5LitresQuantity = empty5,

            FullBottle10LitresQuantity = full10,
            EmptyBottle10LitresQuantity = empty10,

            FullBottle20LitresQuantity = full20,
            EmptyBottle20LitresQuantity = empty20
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
            await DisplayAlertAsync("Submission Failed", ex.Message, "OK");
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
