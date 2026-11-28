using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Mobile.Models.Shops;

namespace StoreOperations.Mobile.Services;

public class ShopService
{
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public ShopService(AuthService authService)
    {
        _authService = authService;
    }

    public async Task<List<Shop>> GetActiveShopsAsync()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/shops");

        using var response =
            await _authService.SendAuthenticatedAsync(request);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "Your session has expired. Please sign in again.");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Unable to load shops. Server returned " +
                $"{(int)response.StatusCode} ({response.StatusCode}).");
        }

        var shops = await response.Content
            .ReadFromJsonAsync<List<Shop>>(JsonOptions);

        return shops ?? new List<Shop>();
    }
}
