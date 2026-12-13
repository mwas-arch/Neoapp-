using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Submissions;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class DispensedWaterPage : ContentPage
{
    private readonly DailySubmissionDraft _draft;
    private readonly DispensedWaterService _dispensedWaterService;

    private bool _isLoading;
    private bool _isSubmitting;
    private bool _hasLoaded;

    private decimal? _previousReading;

    public DispensedWaterPage()
    {
        InitializeComponent();

        var services = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            ?? throw new InvalidOperationException(
                "Application services are not available.");

        _draft = services.GetRequiredService<DailySubmissionDraft>();

        _dispensedWaterService =
            services.GetRequiredService<DispensedWaterService>();

        ShopNameLabel.Text = $"Shop: {_draft.ShopName}";

        SubmitButton.IsEnabled = false;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_hasLoaded)
            return;

        await LoadLatestAsync();
    }

    private async Task LoadLatestAsync()
    {
        if (!_draft.ShopId.HasValue ||
            _draft.ShopId.Value == Guid.Empty)
        {
            await DisplayAlertAsync(
                "Shop Required",
                "No shop has been selected. Please select a shop first.",
                "OK");

            await Shell.Current.GoToAsync("..");
            return;
        }

        try
        {
            _isLoading = true;

            SubmitButton.IsEnabled = false;
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            PreviousReadingLabel.Text = "Loading...";
            PreviousDateLabel.Text = string.Empty;

            var result = await _dispensedWaterService.GetLatestAsync(
                _draft.ShopId.Value);

            _previousReading = result.PreviousMeterReadingLitres;

            if (_previousReading.HasValue)
            {
                PreviousReadingLabel.Text =
                    $"{_previousReading.Value:N3} litres";

                PreviousDateLabel.Text =
                    result.PreviousBusinessDate.HasValue
                        ? $"Last saved: {result.PreviousBusinessDate.Value:dd MMM yyyy}"
                        : string.Empty;
            }
            else
            {
                PreviousReadingLabel.Text = "Not known";
                PreviousDateLabel.Text =
                    "This is the first recorded meter reading.";
            }

            if (result.TodayRecord is not null)
            {
                var today = result.TodayRecord;

                CurrentReadingEntry.Text =
                    today.CurrentMeterReadingLitres.ToString(
                        CultureInfo.CurrentCulture);

                NewMeterCheckBox.IsChecked = today.IsNewMeter;

                if (today.IsNewMeter)
                {
                    DispensedWaterEntry.Text =
                        today.DispensedWaterLitres.ToString(
                            CultureInfo.CurrentCulture);
                }
                else
                {
                    CalculateDispensedWater();
                }

                CalculationInfoLabel.Text =
                    "Today's existing submission has been loaded. " +
                    "You can correct it and submit again.";
            }
            else if (!_previousReading.HasValue)
            {
                NewMeterCheckBox.IsChecked = true;

                CalculationInfoLabel.Text =
                    "No previous reading is available. Enter the " +
                    "dispensed quantity manually.";
            }
            else
            {
                NewMeterCheckBox.IsChecked = false;

                CalculationInfoLabel.Text =
                    "Dispensed water will be calculated using the " +
                    "previous saved meter reading.";
            }

            UpdateDispensedWaterInput();

            _hasLoaded = true;
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Could Not Load Data",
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
            _isLoading = false;

            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;

            SubmitButton.IsEnabled = _hasLoaded;
        }
    }

    private void OnNewMeterCheckedChanged(
        object? sender,
        CheckedChangedEventArgs e)
    {
        if (_isLoading)
            return;

        UpdateDispensedWaterInput();

        if (e.Value)
        {
            CalculationInfoLabel.Text =
                "Enter the dispensed quantity manually because " +
                "the previous meter reading is not being used.";
        }
        else if (_previousReading.HasValue)
        {
            CalculationInfoLabel.Text =
                "Dispensed water will be calculated automatically.";
        }
        else
        {
            CalculationInfoLabel.Text =
                "No previous reading exists. Select manual mode " +
                "to submit the first reading.";
        }

        CalculateDispensedWater();
    }

    private void UpdateDispensedWaterInput()
    {
        var manualMode = NewMeterCheckBox.IsChecked;

        DispensedWaterEntry.IsReadOnly = !manualMode;

        DispensedWaterEntry.Placeholder = manualMode
            ? "Enter dispensed litres manually"
            : "Calculated automatically";
    }

    private void OnMeterInputChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        if (_isLoading)
            return;

        CalculateDispensedWater();
    }

    private void CalculateDispensedWater()
    {
        if (NewMeterCheckBox.IsChecked)
            return;

        if (!_previousReading.HasValue)
        {
            DispensedWaterEntry.Text = string.Empty;
            return;
        }

        if (!TryParseLitres(
                CurrentReadingEntry.Text,
                out var currentReading))
        {
            DispensedWaterEntry.Text = string.Empty;
            return;
        }

        if (currentReading < _previousReading.Value)
        {
            DispensedWaterEntry.Text = string.Empty;

            CalculationInfoLabel.Text =
                "Current reading is below the previous reading. " +
                "If the meter was replaced or reset, select manual mode.";

            return;
        }

        var dispensed =
            currentReading - _previousReading.Value;

        DispensedWaterEntry.Text =
            dispensed.ToString("0.###", CultureInfo.CurrentCulture);
    }

    private async void OnSubmitClicked(
        object? sender,
        EventArgs e)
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

        if (!TryReadLitres(
                CurrentReadingEntry.Text,
                "Current meter reading",
                out var currentReading))
        {
            return;
        }

        var isNewMeter = NewMeterCheckBox.IsChecked;

        decimal dispensedWater;

        if (isNewMeter)
        {
            if (!TryReadLitres(
                    DispensedWaterEntry.Text,
                    "Dispensed water",
                    out dispensedWater))
            {
                return;
            }
        }
        else
        {
            if (!_previousReading.HasValue)
            {
                await DisplayAlertAsync(
                    "Previous Reading Required",
                    "No previous reading exists. Select manual mode and enter the dispensed quantity.",
                    "OK");

                return;
            }

            if (currentReading < _previousReading.Value)
            {
                await DisplayAlertAsync(
                    "Invalid Meter Reading",
                    "The current reading cannot be lower than the previous reading. If the meter was replaced or reset, select manual mode.",
                    "OK");

                return;
            }

            dispensedWater =
                currentReading - _previousReading.Value;
        }

        var submission = new DispensedWaterRequest
        {
            ShopId = _draft.ShopId.Value,
            CurrentMeterReadingLitres = currentReading,
            DispensedWaterLitres = dispensedWater,
            IsNewMeter = isNewMeter
        };

        try
        {
            _isSubmitting = true;

            SubmitButton.IsEnabled = false;
            SubmitButton.Text = "Submitting...";

            await _dispensedWaterService.SubmitAsync(submission);

            await DisplayAlertAsync(
                "Submission Successful",
                "Today's Dispensed Water record has been saved successfully.",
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
            SubmitButton.Text = "Submit Dispensed Water";
        }
    }

    private bool TryReadLitres(
        string? input,
        string fieldName,
        out decimal litres)
    {
        litres = 0;

        if (!TryParseLitres(input, out litres) ||
            litres < 0 ||
            decimal.Round(litres, 3) != litres)
        {
            _ = DisplayAlertAsync(
                "Invalid Quantity",
                $"{fieldName} must be a valid, non-negative number with at most three decimal places.",
                "OK");

            return false;
        }

        return true;
    }

    private static bool TryParseLitres(
        string? input,
        out decimal litres)
    {
        return decimal.TryParse(
            input?.Trim(),
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out litres);
    }
}
