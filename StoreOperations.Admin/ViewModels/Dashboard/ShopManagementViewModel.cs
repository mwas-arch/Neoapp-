
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class ShopManagementViewModel : ObservableObject
{
    private readonly ShopService _shopService;

    public ObservableCollection<ShopDto> Shops { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "Loading shops...";

    [ObservableProperty]
    private ShopDto? selectedShop;

    [ObservableProperty]
    private string shopName = string.Empty;

    [ObservableProperty]
    private string shopCode = string.Empty;

    [ObservableProperty]
    private string physicalAddress = string.Empty;

    [ObservableProperty]
    private string county = string.Empty;

    [ObservableProperty]
    private string town = string.Empty;

    [ObservableProperty]
    private string latitude = string.Empty;

    [ObservableProperty]
    private string longitude = string.Empty;

    [ObservableProperty]
    private string managerName = string.Empty;

    [ObservableProperty]
    private bool isActive = true;

    public bool IsEditing => SelectedShop is not null;

    public int TotalShops => Shops.Count;

    public int ActiveShops => Shops.Count(shop => shop.IsActive);

    public int InactiveShops => Shops.Count(shop => !shop.IsActive);

    public ShopManagementViewModel(ShopService shopService)
    {
        _shopService = shopService;

        _ = LoadShopsAsync();
    }

    [RelayCommand]
    private async Task LoadShopsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading shops...";

            var shops = await _shopService.GetShopsAsync();

            Shops.Clear();

            foreach (var shop in shops)
                Shops.Add(shop);

            RefreshStatistics();

            StatusMessage = Shops.Count == 0
                ? "No shops have been registered yet."
                : $"{Shops.Count} shop(s) loaded successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load shops: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void NewShop()
    {
        SelectedShop = null;

        ShopName = string.Empty;
        ShopCode = string.Empty;
        PhysicalAddress = string.Empty;
        County = string.Empty;
        Town = string.Empty;
        Latitude = string.Empty;
        Longitude = string.Empty;
        ManagerName = string.Empty;
        IsActive = true;

        OnPropertyChanged(nameof(IsEditing));

        StatusMessage = "Enter the details for the new shop.";
    }

    [RelayCommand]
    private void EditShop(ShopDto? shop)
    {
        if (shop is null)
            return;

        SelectedShop = shop;

        ShopName = shop.Name;
        ShopCode = shop.Code;
        PhysicalAddress = shop.PhysicalAddress;
        County = shop.County;
        Town = shop.Town;
        Latitude = shop.Latitude.ToString(
            System.Globalization.CultureInfo.InvariantCulture);
        Longitude = shop.Longitude.ToString(
            System.Globalization.CultureInfo.InvariantCulture);
        ManagerName = shop.ManagerName ?? string.Empty;
        IsActive = shop.IsActive;

        OnPropertyChanged(nameof(IsEditing));

        StatusMessage = $"Editing {shop.Name}.";
    }

    [RelayCommand]
    private async Task SaveShopAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(ShopName) ||
            string.IsNullOrWhiteSpace(ShopCode) ||
            string.IsNullOrWhiteSpace(PhysicalAddress) ||
            string.IsNullOrWhiteSpace(County) ||
            string.IsNullOrWhiteSpace(Town))
        {
            StatusMessage = "Please complete all required shop fields.";
            return;
        }

        if (!decimal.TryParse(
                Latitude,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out var parsedLatitude) ||
            parsedLatitude < -90 ||
            parsedLatitude > 90)
        {
            StatusMessage = "Enter a valid latitude between -90 and 90.";
            return;
        }

        if (!decimal.TryParse(
                Longitude,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out var parsedLongitude) ||
            parsedLongitude < -180 ||
            parsedLongitude > 180)
        {
            StatusMessage = "Enter a valid longitude between -180 and 180.";
            return;
        }

        try
        {
            IsBusy = true;

            var shop = new ShopDto
            {
                Id = SelectedShop?.Id ?? Guid.Empty,
                Name = ShopName.Trim(),
                Code = ShopCode.Trim(),
                PhysicalAddress = PhysicalAddress.Trim(),
                County = County.Trim(),
                Town = Town.Trim(),
                Latitude = parsedLatitude,
                Longitude = parsedLongitude,
                ManagerName = string.IsNullOrWhiteSpace(ManagerName)
                    ? null
                    : ManagerName.Trim(),
                IsActive = IsActive
            };

            if (SelectedShop is null)
            {
                StatusMessage = "Creating shop...";

                await _shopService.CreateShopAsync(shop);

                StatusMessage = "Shop created successfully.";
            }
            else
            {
                StatusMessage = "Updating shop...";

                await _shopService.UpdateShopAsync(shop);

                StatusMessage = "Shop updated successfully.";
            }

            await RefreshShopsAsync();

            NewShop();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to save shop: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeactivateShopAsync(ShopDto? shop)
    {
        if (shop is null || IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = $"Deactivating {shop.Name}...";

            await _shopService.DeactivateShopAsync(shop.Id);

            StatusMessage = $"{shop.Name} deactivated successfully.";

            if (SelectedShop?.Id == shop.Id)
                NewShop();

            await RefreshShopsAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to deactivate shop: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RefreshShopsAsync()
    {
        var shops = await _shopService.GetShopsAsync();

        Shops.Clear();

        foreach (var shop in shops)
            Shops.Add(shop);

        RefreshStatistics();
    }

    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(TotalShops));
        OnPropertyChanged(nameof(ActiveShops));
        OnPropertyChanged(nameof(InactiveShops));
    }
}
