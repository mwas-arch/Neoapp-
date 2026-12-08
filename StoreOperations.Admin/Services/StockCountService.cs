using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class StockCountService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public StockCountService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<StockCountDto>> GetRecordsAsync(
        CancellationToken cancellationToken = default)
    {
        var token = _authService.AccessToken;

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException(
                "Please sign in again. Administrator authentication is missing.");
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/admin/stock-counts");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            var message =
                $"Stock count API request failed: {(int)response.StatusCode}.";

            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    using var document = JsonDocument.Parse(content);

                    if (document.RootElement.TryGetProperty(
                            "message", out var messageElement))
                    {
                        message = messageElement.GetString() ?? message;
                    }
                    else if (document.RootElement.TryGetProperty(
                                 "detail", out var detailElement))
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

        var records =
            await response.Content.ReadFromJsonAsync<List<StockCountDto>>(
                JsonOptions,
                cancellationToken);

        return records ?? new List<StockCountDto>();
    }
}
