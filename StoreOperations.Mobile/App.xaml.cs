using StoreOperations.Mobile.Views;

namespace StoreOperations.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnAppLinkRequestReceived(Uri uri)
    {
        base.OnAppLinkRequestReceived(uri);

        if (!string.Equals(
                uri.Scheme,
                "storeoperations",
                StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(
                uri.Host,
                "reset-password",
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var query = System.Web.HttpUtility.ParseQueryString(
            uri.Query);

        var email = query["email"];
        var token = query["token"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(token))
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Shell.Current.DisplayAlertAsync(
                    "Invalid reset link",
                    "The password reset link is incomplete. Request a new one.",
                    "OK");

            });

            return;
        }

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Shell.Current.GoToAsync(
                nameof(ResetPasswordPage),
                new Dictionary<string, object>
                {
                    ["Email"] = email,
                    ["Token"] = token
                });
        });
    }
}
