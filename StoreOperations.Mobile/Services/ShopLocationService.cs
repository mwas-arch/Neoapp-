using Microsoft.Maui.Devices.Sensors;

namespace StoreOperations.Mobile.Services;

public class ShopLocationService
{
    public async Task<Location> GetCurrentLocationAsync()
    {
        var permission = await Permissions.CheckStatusAsync<
            Permissions.LocationWhenInUse>();

        if (permission != PermissionStatus.Granted)
        {
            permission = await Permissions.RequestAsync<
                Permissions.LocationWhenInUse>();
        }

        if (permission != PermissionStatus.Granted)
        {
            throw new InvalidOperationException(
                "Location permission is required to verify your shop.");
        }

        var request = new GeolocationRequest(
            GeolocationAccuracy.Best,
            TimeSpan.FromSeconds(20));

        var location = await Geolocation.GetLocationAsync(request);

        if (location is null)
        {
            throw new InvalidOperationException(
                "Unable to determine your current location. Please try again.");
        }

        if (location.Accuracy is null || location.Accuracy > 50)
        {
            throw new InvalidOperationException(
                "GPS accuracy is insufficient. Move to an area with a clearer GPS signal and try again.");
        }

        return location;
    }
}
