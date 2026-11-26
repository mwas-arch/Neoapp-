
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class ShopService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public ShopService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<ShopDto>> GetShopsAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(
            HttpMethod.Get,
            "api/admin/shops");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        var shops = await response.Content.ReadFromJsonAsync<List<ShopDto>>(
            JsonOptions,
            cancellationToken);

        return shops ?? new List<ShopDto>();
    }

    public async Task CreateShopAsync(
        ShopDto shop,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            shop.Name,
            shop.Code,
            shop.PhysicalAddress,
            shop.County,
            shop.Town,
            shop.Latitude,
            shop.Longitude,
            shop.ManagerName
        };

        await SendJsonRequestAsync(
            HttpMethod.Post,
            "api/admin/shops",
            payload,
            cancellationToken);
    }

    public async Task UpdateShopAsync(
        ShopDto shop,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            shop.Name,
            shop.Code,
            shop.PhysicalAddress,
            shop.County,
            shop.Town,
            shop.Latitude,
            shop.Longitude,
            shop.ManagerName,
            shop.IsActive
        };

        await SendJsonRequestAsync(
            HttpMethod.Put,
            $"api/admin/shops/{shop.Id}",
            payload,
            cancellationToken);
    }

    public async Task DeactivateShopAsync(
        Guid shopId,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(
            HttpMethod.Delete,
            $"api/admin/shops/{shopId}");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task SendJsonRequestAsync(
        HttpMethod method,
        string endpoint,
        object payload,
        CancellationToken cancellationToken)
    {
        using var request = CreateAuthorizedRequest(method, endpoint);

        request.Content = new StringContent(
            JsonSerializer.Serialize(payload, JsonOptions),
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private HttpRequestMessage CreateAuthorizedRequest(
        HttpMethod method,
        string endpoint)
    {
        var token = _authService.AccessToken;

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException(
                "Please sign in again. Administrator authentication is missing.");
        }

        var request = new HttpRequestMessage(method, endpoint);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return request;
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        var content = await response.Content.ReadAsStringAsync(
            cancellationToken);

        var message = $"Shop API request failed: {(int)response.StatusCode}.";

        if (!string.IsNullOrWhiteSpace(content))
        {
            try
            {
                using var document = JsonDocument.Parse(content);

                if (document.RootElement.TryGetProperty(
                        "message",
                        out var messageElement))
                {
                    message = messageElement.GetString() ?? message;
                }
            }
            catch (JsonException)
            {
                // Keep the default error message.
            }
        }

        throw new InvalidOperationException(message);
    }
}
