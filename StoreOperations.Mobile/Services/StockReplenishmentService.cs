using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Mobile.Models.Submissions;

namespace StoreOperations.Mobile.Services;

public class StockReplenishmentService
{
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public StockReplenishmentService(AuthService authService)
    {
        _authService = authService;
    }

    public async Task SubmitAsync(
        StockReplenishmentRequest replenishment)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/stock-replenishments")
        {
            Content = JsonContent.Create(
                replenishment,
                options: JsonOptions)
        };

        using var response =
            await _authService.SendAuthenticatedAsync(request);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "Your session has expired. Please sign in again.");
        }

        var responseBody =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Stock replenishment failed. Server returned " +
                $"{(int)response.StatusCode} ({response.StatusCode}). " +
                responseBody);
        }
    }
}
