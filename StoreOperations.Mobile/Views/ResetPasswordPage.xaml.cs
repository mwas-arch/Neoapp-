
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Auth;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class ResetPasswordPage : ContentPage, IQueryAttributable
{
    private readonly AuthService _authService;
    private bool _isResetting;

    private string _email = string.Empty;
    private string _token = string.Empty;

    public ResetPasswordPage()
    {
        InitializeComponent();

        _authService = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            .GetRequiredService<AuthService>()
            ?? throw new InvalidOperationException(
                "Authentication service is not available.");
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        _email = query.TryGetValue("Email", out var email)
            ? email?.ToString() ?? string.Empty
            : string.Empty;

        _token = query.TryGetValue("Token", out var token)
            ? token?.ToString() ?? string.Empty
            : string.Empty;
    }

    private async void OnResetPasswordClicked(
        object? sender, EventArgs e)
    {
        if (_isResetting)
            return;

        string password = PasswordEntry.Text ?? string.Empty;
        string confirmPassword =
            ConfirmPasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(_email) ||
            string.IsNullOrWhiteSpace(_token))
        {
            await DisplayAlertAsync(
                "Invalid reset link",
                "Your reset link is missing information. Please request another password reset email.",
                "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            await DisplayAlertAsync(
                "Missing information",
                "Please enter and confirm your new password.",
                "OK");
            return;
        }

        if (password.Length < 12 || password.Length > 128)
        {
            await DisplayAlertAsync(
                "Invalid password",
                "Your password must contain between 12 and 128 characters.",
                "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlertAsync(
                "Password mismatch",
                "Your passwords do not match.",
                "OK");
            return;
        }

        _isResetting = true;
        ResetButton.IsEnabled = false;
        ResetButton.Text = "Resetting...";

        try
        {
            var request = new ResetPasswordRequest
            {
                Email = _email,
                Token = _token,
                NewPassword = password,
                ConfirmPassword = confirmPassword
            };

            string message =
                await _authService.ResetPasswordAsync(request);

            await DisplayAlertAsync(
                "Password reset",
                message,
                "OK");

            await Shell.Current.GoToAsync("//LoginPage");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Reset failed",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Connection error",
                "Unable to connect to the server. Please try again.",
                "OK");
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync(
                "Request timeout",
                "The server took too long to respond.",
                "OK");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Unexpected error",
                "Something went wrong. Please try again.",
                "OK");
        }
        finally
        {
            _isResetting = false;
            ResetButton.IsEnabled = true;
            ResetButton.Text = "Reset Password";
        }
    }

    private async void OnBackToLoginTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
