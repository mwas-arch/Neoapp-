using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StoreOperations.Mobile.Models.Submissions;

namespace StoreOperations.Mobile.Services;

public class DailySubmissionService
{
    private readonly AuthService _authService;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public DailySubmissionService(AuthService authService)
    {
        _authService = authService;
    }

    public async Task SubmitAsync(DailySubmissionRequest submission)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/daily-financial-records")
        {
            Content = JsonContent.Create(submission, options: JsonOptions)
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
                $"Daily submission failed. Server returned " +
                $"{(int)response.StatusCode} ({response.StatusCode}). " +
                responseBody);
        }
    }
}