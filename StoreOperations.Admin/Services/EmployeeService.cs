using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class EmployeeService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public EmployeeService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<EmployeeDto>> GetEmployeesAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(
            HttpMethod.Get,
            "api/admin/employees");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        var employees =
            await response.Content.ReadFromJsonAsync<List<EmployeeDto>>(
                JsonOptions,
                cancellationToken);

        return employees ?? new List<EmployeeDto>();
    }

    public async Task ApproveEmployeeAsync(
        string employeeId,
        CancellationToken cancellationToken = default)
    {
        await SendEmployeeActionAsync(
            employeeId,
            "approve",
            cancellationToken);
    }

    public async Task RejectEmployeeAsync(
        string employeeId,
        CancellationToken cancellationToken = default)
    {
        await SendEmployeeActionAsync(
            employeeId,
            "reject",
            cancellationToken);
    }

    private async Task SendEmployeeActionAsync(
        string employeeId,
        string action,
        CancellationToken cancellationToken)
    {
        using var request = CreateAuthorizedRequest(
            HttpMethod.Put,
            $"api/admin/employees/{Uri.EscapeDataString(employeeId)}/{action}");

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

        var message = $"Employee API request failed: {(int)response.StatusCode}.";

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
