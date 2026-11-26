
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class ForgotPasswordPage : ContentPage
{
    private readonly AuthService _authService;
    private bool _isSubmitting;

    public ForgotPasswordPage()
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

    private async void OnSendResetClicked(
        object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        string email = EmailEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlertAsync(
                "Email required",
                "Please enter your email address.",
                "OK");
            return;
        }

        _isSubmitting = true;
        ResetButton.IsEnabled = false;
        ResetButton.Text = "Sending...";

        try
        {
            string message =
                await _authService.ForgotPasswordAsync(email);

            await DisplayAlertAsync(
                "Password recovery",
                message,
                "OK");

            EmailEntry.Text = "";
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Request failed",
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
            _isSubmitting = false;
            ResetButton.IsEnabled = true;
            ResetButton.Text = "Send Reset Instructions";
        }
    }

    private async void OnBackToLoginTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
