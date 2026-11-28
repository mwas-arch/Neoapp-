using StoreOperations.Mobile.Models.Shops;

namespace StoreOperations.Mobile.Services;

public static class ShopDistanceCalculator
{
    private const double EarthRadiusMetres = 6371000;

    public static double CalculateDistance(
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2)
    {
        var lat1 = DegreesToRadians(latitude1);
        var lat2 = DegreesToRadians(latitude2);

        var latitudeDifference =
            DegreesToRadians(latitude2 - latitude1);

        var longitudeDifference =
            DegreesToRadians(longitude2 - longitude1);

        var a =
            Math.Pow(Math.Sin(latitudeDifference / 2), 2) +
            Math.Cos(lat1) *
            Math.Cos(lat2) *
            Math.Pow(Math.Sin(longitudeDifference / 2), 2);

        var c = 2 * Math.Atan2(
            Math.Sqrt(a),
            Math.Sqrt(1 - a));

        return EarthRadiusMetres * c;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }

    public static bool IsWithinShopRadius(
        Location currentLocation,
        Shop shop)
    {
        var distance = CalculateDistance(
            currentLocation.Latitude,
            currentLocation.Longitude,
            shop.Latitude,
            shop.Longitude);

        return distance <= 100;
    }
}
