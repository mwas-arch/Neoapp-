using System.Net.Http.Headers;    
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Mobile.Models.Auth;

namespace StoreOperations.Mobile.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    private const string TokenKey = "storeoperations_access_token";

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponse> LoginAsync(
        string email,
        string password)
    {
        var request = new LoginRequest
        {
            Email = email.Trim(),
            Password = password
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            request,
            JsonOptions);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "The email address or password is incorrect.");
        }

        var responseBody = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            var error = JsonSerializer.Deserialize<ApiError>(
                responseBody, JsonOptions);

            throw new InvalidOperationException(
                error?.Message ??
                "Your account is not yet permitted to sign in.");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                "Unable to sign in. Please try again later.");
        }

        var result = JsonSerializer.Deserialize<LoginResponse>(
            responseBody, JsonOptions);

        if (result is null ||
            string.IsNullOrWhiteSpace(result.AccessToken))
        {
            throw new InvalidOperationException(
                "The server returned an invalid login response.");
        }

        await SecureStorage.Default.SetAsync(
            TokenKey, result.AccessToken);

        return result;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/register", request, JsonOptions);

        var responseBody = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
            return;

        var error = JsonSerializer.Deserialize<ApiError>(
            responseBody, JsonOptions);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new InvalidOperationException(
                error?.Message ??
                "Please check your registration details.");
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new InvalidOperationException(
                error?.Message ??
                "An account with these details may already exist.");
        }

        throw new InvalidOperationException(
            error?.Message ??
            "Registration failed. Please try again later.");
    }

    public async Task<string> ForgotPasswordAsync(string email)
    {
        var request = new ForgotPasswordRequest
        {
            Email = email.Trim()
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/forgot-password",
            request,
            JsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                "Unable to process your request. Please try again later.");
        }

        var result = await response.Content.ReadFromJsonAsync<ApiMessage>(
            JsonOptions);

        return result?.Message ??
            "If an account exists with that email, password reset instructions will be sent.";
    }

    public async Task<string> ResetPasswordAsync(
        ResetPasswordRequest request)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/reset-password/mobile",
            request,
            JsonOptions);

        var result = await response.Content.ReadFromJsonAsync<ApiMessage>(
            JsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                result?.Message ??
                "Password reset failed. Please try again.");
        }

        return result?.Message ??
               "Password reset successfully. You can now sign in.";
    }
    public async Task<HttpResponseMessage> SendAuthenticatedAsync(
        HttpRequestMessage request)
    {
        var token = await GetAccessTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException(
                "You must sign in before accessing this feature.");
        }

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return await _httpClient.SendAsync(request);
    }
    public async Task<string?> GetAccessTokenAsync()
    {
        return await SecureStorage.Default.GetAsync(TokenKey);
    }

    public void Logout()
    {
        SecureStorage.Default.Remove(TokenKey);
    }

    private class ApiError
    {
        public string? Message { get; set; }
    }

    private class ApiMessage
    {
        public string? Message { get; set; }
    }
}
