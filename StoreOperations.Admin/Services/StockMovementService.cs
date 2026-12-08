using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class StockMovementService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public StockMovementService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<StockMovementDto>> GetReportAsync(
        DateOnly startDate,
        DateOnly endDate,
        Guid? shopId = null)
    {
        if (string.IsNullOrWhiteSpace(_authService.AccessToken))
        {
            throw new InvalidOperationException(
                "You are not logged in. Please log in again.");
        }

        var query = new List<string>
        {
            $"startDate={Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"))}",
            $"endDate={Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"))}"
        };

        if (shopId.HasValue)
        {
            query.Add($"shopId={shopId.Value}");
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/admin/reports/stock-movement?{string.Join("&", query)}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                _authService.AccessToken);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            var message = $"Failed to load stock movement report. " +
                          $"HTTP {(int)response.StatusCode}.";

            try
            {
                using var document = JsonDocument.Parse(errorBody);

                if (document.RootElement.TryGetProperty("message", out var messageElement))
                {
                    message = messageElement.GetString() ?? message;
                }
                else if (document.RootElement.TryGetProperty("detail", out var detailElement))
                {
                    message = detailElement.GetString() ?? message;
                }
            }
            catch (JsonException)
            {
                // Keep the default error message.
            }

            throw new InvalidOperationException(message);
        }

        return await response.Content.ReadFromJsonAsync<List<StockMovementDto>>(
                   new JsonSerializerOptions(JsonSerializerDefaults.Web))
               ?? [];
    }
}
