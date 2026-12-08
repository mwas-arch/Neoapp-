using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Submissions;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class StockCountPage : ContentPage
{
    private readonly DailySubmissionDraft _draft;
    private readonly StockCountSubmissionService _stockCountService;

    private bool _isSubmitting;

    public StockCountPage()
    {
        InitializeComponent();

        var services = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            ?? throw new InvalidOperationException(
                "Application services are not available.");

        _draft = services.GetRequiredService<DailySubmissionDraft>();

        _stockCountService =
            services.GetRequiredService<StockCountSubmissionService>();

        ShowTab("Caps");
    }

    private void ShowTab(string category)
    {
        CapsForm.IsVisible = category == "Caps";
        BottledWaterForm.IsVisible = category == "BottledWater";
        EmptyBottlesForm.IsVisible = category == "EmptyBottles";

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

    private void OnCapsTabClicked(object? sender, EventArgs e)
        => ShowTab("Caps");

    private void OnBottledWaterTabClicked(object? sender, EventArgs e)
        => ShowTab("BottledWater");

    private void OnEmptyBottlesTabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottles");

    private bool IsValidQuantity(string? value)
        => decimal.TryParse(value, out decimal quantity)
           && quantity >= 0;

    private bool IsAllStockCompleted()
    {
        return
            IsValidQuantity(CapsQuantityEntry.Text)
            && IsValidQuantity(BottledWaterQuantityEntry.Text)
            && IsValidQuantity(EmptyBottlesQuantityEntry.Text);
    }

    private void UpdateNextButton()
    {
        NextButton.IsVisible = IsAllStockCompleted();
    }

    private async void OnNextClicked(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        if (!_draft.ShopId.HasValue ||
            _draft.ShopId.Value == Guid.Empty)
        {
            await DisplayAlertAsync(
                "Shop Required",
                "No shop has been selected. Please select a shop first.",
                "OK");

            return;
        }

        if (!IsAllStockCompleted())
        {
            await DisplayAlertAsync(
                "Incomplete Stock Count",
                "Please enter valid quantities for all three stock categories.",
                "OK");

            return;
        }

        var request = new StockCountSubmissionRequest
        {
            ShopId = _draft.ShopId.Value,
            CapsQuantity = decimal.Parse(CapsQuantityEntry.Text!),
            BottledWaterQuantity = decimal.Parse(BottledWaterQuantityEntry.Text!),
            EmptyBottlesQuantity = decimal.Parse(EmptyBottlesQuantityEntry.Text!)
        };

        try
        {
            _isSubmitting = true;
            NextButton.IsEnabled = false;
            NextButton.Text = "Submitting...";

            await _stockCountService.SubmitAsync(request);

            CapsQuantityEntry.Text = string.Empty;
            BottledWaterQuantityEntry.Text = string.Empty;
            EmptyBottlesQuantityEntry.Text = string.Empty;

            await DisplayAlertAsync(
                "Submission Successful",
                "The physical stock count has been recorded successfully.",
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
            NextButton.IsEnabled = true;
            NextButton.Text = "Submit Stock Count";
            UpdateNextButton();
        }
    }

    private void OnStockInputChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        UpdateNextButton();
    }
}
