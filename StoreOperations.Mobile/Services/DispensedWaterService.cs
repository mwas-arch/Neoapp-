using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Mobile.Models.Submissions;

namespace StoreOperations.Mobile.Services;

public class DispensedWaterService
{
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public DispensedWaterService(AuthService authService)
    {
        _authService = authService;
    }

    public async Task<DispensedWaterLatestResponse> GetLatestAsync(
        Guid shopId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/dispensed-water/latest/{shopId}");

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
                $"Could not load Dispensed Water information. " +
                $"Server returned {(int)response.StatusCode} " +
                $"({response.StatusCode}). {responseBody}");
        }

        return JsonSerializer.Deserialize<DispensedWaterLatestResponse>(
                   responseBody,
                   JsonOptions)
               ?? throw new InvalidOperationException(
                   "The server returned an invalid Dispensed Water response.");
    }

    public async Task SubmitAsync(DispensedWaterRequest submission)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/dispensed-water")
        {
            Content = JsonContent.Create(
                submission,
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
                $"Dispensed Water submission failed. Server returned " +
                $"{(int)response.StatusCode} ({response.StatusCode}). " +
                responseBody);
        }
    }
}
