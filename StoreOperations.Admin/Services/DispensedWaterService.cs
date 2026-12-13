using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class DispensedWaterService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public DispensedWaterService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<DispensedWaterPriceDto>> GetPricesAsync()
    {
        using var request = CreateRequest(
            HttpMethod.Get,
            "api/admin/dispensed-water/prices");

        using var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response, "load dispensed-water prices");

        return await response.Content.ReadFromJsonAsync<List<DispensedWaterPriceDto>>(
            JsonOptions) ?? [];
    }

    public async Task<DispensedWaterPriceSaveResult> SavePriceAsync(
        DispensedWaterPriceRequest price)
    {
        using var request = CreateRequest(
            HttpMethod.Post,
            "api/admin/dispensed-water/prices");

        request.Content = JsonContent.Create(price, options: JsonOptions);

        using var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response, "save dispensed-water prices");

        return await response.Content.ReadFromJsonAsync<DispensedWaterPriceSaveResult>(
                   JsonOptions)
               ?? new DispensedWaterPriceSaveResult
               {
                   Message = "Prices saved successfully."
               };
    }

    public async Task<DispensedWaterFinancialReportDto> GetFinancialReportAsync(
        DateOnly? fromDate,
        DateOnly? toDate,
        Guid? shopId)
    {
        var query = new List<string>();

        if (fromDate.HasValue)
            query.Add($"fromDate={Uri.EscapeDataString(fromDate.Value.ToString("yyyy-MM-dd"))}");

        if (toDate.HasValue)
            query.Add($"toDate={Uri.EscapeDataString(toDate.Value.ToString("yyyy-MM-dd"))}");

        if (shopId.HasValue)
            query.Add($"shopId={Uri.EscapeDataString(shopId.Value.ToString())}");

        var url = "api/admin/dispensed-water/financial-records";

        if (query.Count > 0)
            url += "?" + string.Join("&", query);

        using var request = CreateRequest(HttpMethod.Get, url);
        using var response = await _httpClient.SendAsync(request);

        await EnsureSuccessAsync(response, "load dispensed-water financial report");

        return await response.Content.ReadFromJsonAsync<DispensedWaterFinancialReportDto>(
                   JsonOptions)
               ?? new DispensedWaterFinancialReportDto();
    }

    private HttpRequestMessage CreateRequest(
        HttpMethod method,
        string url)
    {
        if (string.IsNullOrWhiteSpace(_authService.AccessToken))
        {
            throw new InvalidOperationException(
                "You are not logged in. Please log in again.");
        }

        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _authService.AccessToken);

        return request;
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        string operation)
    {
        if (response.IsSuccessStatusCode)
            return;

        var errorBody = await response.Content.ReadAsStringAsync();
        var message = $"Unable to {operation}. HTTP {(int)response.StatusCode}.";

        try
        {
            using var document = JsonDocument.Parse(errorBody);

            if (document.RootElement.TryGetProperty("message", out var messageElement))
                message = messageElement.GetString() ?? message;
            else if (document.RootElement.TryGetProperty("detail", out var detailElement))
                message = detailElement.GetString() ?? message;
        }
        catch (JsonException)
        {
            // Keep the default error message.
        }

        throw new InvalidOperationException(message);
    }
}
