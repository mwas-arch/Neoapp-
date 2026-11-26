
using System.Net.Mail;
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Auth;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _authService;
    private bool _isRegistering;

    public RegisterPage()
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

    private async void OnRegisterClicked(
        object? sender, EventArgs e)
    {
        if (_isRegistering)
            return;

        string fullName = FullNameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string phone = PhoneEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        string confirmPassword = ConfirmPasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            await DisplayAlertAsync(
                "Missing information",
                "Please complete all registration fields.",
                "OK");
            return;
        }

        try
        {
            var address = new MailAddress(email);

            if (address.Address != email)
                throw new FormatException();
        }
        catch (FormatException)
        {
            await DisplayAlertAsync(
                "Invalid email",
                "Please enter a valid email address.",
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

        if (password.Length < 12)
        {
            await DisplayAlertAsync(
                "Weak password",
                "Your password must contain at least 12 characters.",
                "OK");
            return;
        }

        _isRegistering = true;

        try
        {
            var request = new RegisterRequest
            {
                FullName = fullName,
                Email = email,
                PhoneNumber = phone,
                Password = password,
                ConfirmPassword = confirmPassword
            };

            await _authService.RegisterAsync(request);

            await DisplayAlertAsync(
                "Registration successful",
                "Your account has been created. Please check your email and confirm your email address. Your account will then await administrator approval.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Registration failed",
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
            _isRegistering = false;
        }
    }

    private async void OnLoginTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
