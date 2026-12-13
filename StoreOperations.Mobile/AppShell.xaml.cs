using StoreOperations.Mobile.Views;

namespace StoreOperations.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(RegisterPage),
            typeof(RegisterPage));

        Routing.RegisterRoute(
            nameof(ForgotPasswordPage),
            typeof(ForgotPasswordPage));

        Routing.RegisterRoute(
            nameof(ResetPasswordPage),
            typeof(ResetPasswordPage));

        Routing.RegisterRoute(
            nameof(ShopSelectionPage),
            typeof(ShopSelectionPage));

        Routing.RegisterRoute(
            nameof(EmployeeDashboardPage),
            typeof(EmployeeDashboardPage));
        Routing.RegisterRoute(
            nameof(StockCountPage),
            typeof(StockCountPage));
        Routing.RegisterRoute(
            nameof(StockReplenishmentPage),
            typeof(StockReplenishmentPage));
        Routing.RegisterRoute(
            nameof(DispensedWaterPage),
            typeof(DispensedWaterPage));
        Routing.RegisterRoute(
            nameof(ExpenseRecordingPage),
            typeof(ExpenseRecordingPage));
        Routing.RegisterRoute(
            nameof(DailySalesPage),
            typeof(DailySalesPage));
    }
}
