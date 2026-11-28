
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;
    private bool _isSigningIn;

    public LoginPage()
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

    private async void OnSignInClicked(
        object? sender, EventArgs e)
    {
        if (_isSigningIn)
            return;

        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync(
                "Missing information",
                "Enter your email address and password.",
                "OK");

            return;
        }

        _isSigningIn = true;

        try
        {
            var result = await _authService.LoginAsync(
                email,
                password);

            await DisplayAlertAsync(
                "Login successful",
                $"Welcome, {result.User.FullName}!",
                "Continue");

            await Shell.Current.GoToAsync(
                nameof(ShopSelectionPage));
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Sign in failed",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Connection error",
                "Unable to connect to the server. Check your internet connection and try again.",
                "OK");
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync(
                "Request timeout",
                "The server took too long to respond. Please try again.",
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
            _isSigningIn = false;
        }
    }


    private async void OnForgotPasswordTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ForgotPasswordPage));
    }


    private async void OnRegisterTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(RegisterPage));
    }
}
