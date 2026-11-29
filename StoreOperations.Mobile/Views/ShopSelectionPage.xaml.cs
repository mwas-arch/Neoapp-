using StoreOperations.Mobile.Models.Submissions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Devices.Sensors;
using StoreOperations.Mobile.Models.Shops;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class ShopSelectionPage : ContentPage
{       private readonly DailySubmissionDraft _submissionDraft;
    private readonly ShopService _shopService;
    private readonly ShopLocationService _locationService;

    private bool _isLoading;
    private bool _isVerifying;

    public ShopSelectionPage()
    {
        InitializeComponent();

        var services = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            ?? throw new InvalidOperationException(
                "Application services are not available.");

        _shopService = services.GetRequiredService<ShopService>();
        _locationService = services.GetRequiredService<ShopLocationService>();
        _submissionDraft = services.GetRequiredService<DailySubmissionDraft>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_isLoading)
            await LoadShopsAsync();
    }

    private async Task LoadShopsAsync()
    {
        _isLoading = true;

        try
        {
            ShopsCollection.IsEnabled = false;

            var shops = await _shopService.GetActiveShopsAsync();

            ShopsCollection.ItemsSource = shops;

            if (shops.Count == 0)
            {
                await DisplayAlertAsync(
                    "No shops available",
                    "There are currently no active shops. Please contact your administrator.",
                    "OK");
            }
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Unable to load shops",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Connection error",
                "Unable to connect to the server. Please try again.",
                "OK");
        }
        finally
        {
            ShopsCollection.IsEnabled = true;
            _isLoading = false;
        }
    }

    private async void OnShopSelected(object? sender, EventArgs e)
    {
        if (_isVerifying ||
            sender is not Button button ||
            button.BindingContext is not Shop selectedShop)
        {
            return;
        }

        _isVerifying = true;
        ShopsCollection.IsEnabled = false;

        try
        {
            await DisplayAlertAsync(
                "Location verification",
                "We need to verify that you are within 100 metres of " +
                selectedShop.Name + ".",
                "Continue");

            var currentLocation =
                await _locationService.GetCurrentLocationAsync();

            var distance = ShopDistanceCalculator.CalculateDistance(
                currentLocation.Latitude,
                currentLocation.Longitude,
                selectedShop.Latitude,
                selectedShop.Longitude);

            if (distance > 100)
            {
                await DisplayAlertAsync(
                    "Shop verification failed",
                    $"You are approximately {distance:F0} metres away. " +
                    "You must be within 100 metres of this shop.",
                    "OK");

                return;
            }

            await DisplayAlertAsync(
                "Location verified",
                $"You are approximately {distance:F0} metres from " +
                selectedShop.Name + ".",
                "Continue");
            
            _submissionDraft.Reset();
            _submissionDraft.ShopId = selectedShop.Id;
            _submissionDraft.ShopName = selectedShop.Name;

            await Shell.Current.GoToAsync(
                nameof(EmployeeDashboardPage));
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlertAsync(
                "Location services disabled",
                "Please enable location services on your device and try again.",
                "OK");
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlertAsync(
                "Location unavailable",
                "This device does not support the required location feature.",
                "OK");
        }
        catch (TimeoutException)
        {
            await DisplayAlertAsync(
                "Location timeout",
                "Unable to get your location in time. Please try again.",
                "OK");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Location verification failed",
                ex.Message,
                "OK");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Verification error",
                "An unexpected error occurred while checking your location.",
                "OK");
        }
        finally
        {
            ShopsCollection.IsEnabled = true;
            _isVerifying = false;
        }
    }
}
