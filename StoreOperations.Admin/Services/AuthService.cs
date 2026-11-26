
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using StoreOperations.Admin.Models;

namespace StoreOperations.Admin.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public string? AccessToken { get; private set; }



    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<bool> CheckSetupStatusAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            "api/admin/setup-status",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await GetErrorMessageAsync(response, cancellationToken));
        }

        var result = await response.Content.ReadFromJsonAsync<SetupStatusResponse>(
            JsonOptions,
            cancellationToken);

        if (result is null)
        {
            throw new InvalidOperationException(
                "The API returned an invalid setup status response.");
        }

        return result.IsSetupRequired;
    }
    public async Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            request,
            JsonOptions,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await GetErrorMessageAsync(response, cancellationToken));
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(
            JsonOptions,
            cancellationToken);

        if (result is null ||
            string.IsNullOrWhiteSpace(result.AccessToken))
        {
            throw new InvalidOperationException(
                "The API returned an invalid login response.");
        }

        result.User.Roles = ReadRolesFromToken(result.AccessToken);

        if (!result.User.Roles.Any(
                role => string.Equals(
                    role,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase)))
        {
            throw new UnauthorizedAccessException(
                "This account does not have administrator access.");
        }
        AccessToken = result.AccessToken;

        return result;
    }

    public async Task<ApiMessageResponse> RegisterFirstAdminAsync(
        FirstAdminRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/admin/first-admin",
            request,
            JsonOptions,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await GetErrorMessageAsync(response, cancellationToken));
        }

        var result =
            await response.Content.ReadFromJsonAsync<ApiMessageResponse>(
                JsonOptions,
                cancellationToken);

        return result ?? new ApiMessageResponse
        {
            Message = "Registration completed. Check your email."
        };
    }

    private static List<string> ReadRolesFromToken(string token)
    {
        var parts = token.Split('.');

        if (parts.Length != 3)
            throw new InvalidOperationException("Invalid access token.");

        var payload = parts[1]
            .Replace('-', '+')
            .Replace('_', '/');

        payload = payload.PadRight(
            payload.Length + (4 - payload.Length % 4) % 4,
            '=');

        var json = Encoding.UTF8.GetString(
            Convert.FromBase64String(payload));

        using var document = JsonDocument.Parse(json);

        var roles = new List<string>();

        string[] roleClaimNames =
        [
            "role",
            "roles",
            "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        ];

        foreach (var claimName in roleClaimNames)
        {
            if (!document.RootElement.TryGetProperty(
                    claimName,
                    out var value))
                continue;

            if (value.ValueKind == JsonValueKind.String)
            {
                var role = value.GetString();

                if (!string.IsNullOrWhiteSpace(role))
                    roles.Add(role);
            }
            else if (value.ValueKind == JsonValueKind.Array)
            {
                roles.AddRange(
                    value.EnumerateArray()
                        .Where(item => item.ValueKind == JsonValueKind.String)
                        .Select(item => item.GetString()!)
                );
            }
        }

        return roles.Distinct(
            StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static async Task<string> GetErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var content = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(content))
        {
            try
            {
                using var document = JsonDocument.Parse(content);
                var root = document.RootElement;

                if (root.TryGetProperty("message", out var message))
                    return message.GetString() ?? "Request failed.";

                if (root.TryGetProperty("detail", out var detail))
                    return detail.GetString() ?? "Request failed.";

                if (root.TryGetProperty("title", out var title))
                    return title.GetString() ?? "Request failed.";
            }
            catch (JsonException)
            {
                // The API returned a response that was not JSON.
            }
        }

        return response.StatusCode switch
        {
            System.Net.HttpStatusCode.Unauthorized =>
                "Email or password is incorrect, or access was denied.",

            System.Net.HttpStatusCode.Forbidden =>
                "Your account is not permitted to perform this action.",

            System.Net.HttpStatusCode.Conflict =>
                "This account has already been registered.",

            System.Net.HttpStatusCode.ServiceUnavailable =>
                "The service is temporarily unavailable.",

            _ => $"API request failed: {(int)response.StatusCode}."
        };
    }
    public void ClearAccessToken()
    {
        AccessToken = null;
    }
}
