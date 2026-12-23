using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class StockReplenishmentService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public StockReplenishmentService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<StockReplenishmentDto>> GetRecordsAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(
            HttpMethod.Get,
            "api/admin/stock-replenishments");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        var records =
            await response.Content.ReadFromJsonAsync<List<StockReplenishmentDto>>(
                JsonOptions,
                cancellationToken);

        return records ?? new List<StockReplenishmentDto>();
    }

    public async Task SavePricesAsync(
        Guid recordId,
        UpdateStockReplenishmentPricesRequest request,
        CancellationToken cancellationToken = default)
    {
        using var httpRequest = CreateAuthorizedRequest(
            HttpMethod.Put,
            $"api/admin/stock-replenishments/{recordId}/prices");

        httpRequest.Content = JsonContent.Create(
            request,
            options: JsonOptions);

        using var response = await _httpClient.SendAsync(
            httpRequest,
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

        var message =
            $"Stock replenishment API request failed: {(int)response.StatusCode}.";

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
                else if (document.RootElement.TryGetProperty(
                             "detail",
                             out var detailElement))
                {
                    message = detailElement.GetString() ?? message;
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

public record UpdateStockReplenishmentPricesRequest(
    decimal? CapsBuyingPrice,
    decimal? CapsSellingPrice,
    decimal? FullBottle500MlBuyingPrice,
    decimal? FullBottle500MlSellingPrice,
    decimal? EmptyBottle500MlBuyingPrice,
    decimal? EmptyBottle500MlSellingPrice,
    decimal? FullBottle1LitreBuyingPrice,
    decimal? FullBottle1LitreSellingPrice,
    decimal? EmptyBottle1LitreBuyingPrice,
    decimal? EmptyBottle1LitreSellingPrice,
    decimal? FullBottle5LitresBuyingPrice,
    decimal? FullBottle5LitresSellingPrice,
    decimal? EmptyBottle5LitresBuyingPrice,
    decimal? EmptyBottle5LitresSellingPrice,
    decimal? FullBottle10LitresBuyingPrice,
    decimal? FullBottle10LitresSellingPrice,
    decimal? EmptyBottle10LitresBuyingPrice,
    decimal? EmptyBottle10LitresSellingPrice,
    decimal? FullBottle20LitresBuyingPrice,
    decimal? FullBottle20LitresSellingPrice,
    decimal? EmptyBottle20LitresBuyingPrice,
    decimal? EmptyBottle20LitresSellingPrice
);
