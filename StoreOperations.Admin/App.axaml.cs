using Avalonia.Controls;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using StoreOperations.Admin.Configuration;
using StoreOperations.Admin.Services;
using StoreOperations.Admin.ViewModels;
using StoreOperations.Admin.Views;
using System;

namespace StoreOperations.Admin;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var gtk = WebViewAdapterInfo.GetAdapterInfo(
                WebViewAdapterType.WebKitGtk);

            var wpe = WebViewAdapterInfo.GetAdapterInfo(
                WebViewAdapterType.WpeWebKit);

            Console.WriteLine($"WebKitGTK installed: {gtk.IsInstalled}");
            Console.WriteLine($"WebKitGTK reason: {gtk.UnavailableReason}");

            Console.WriteLine($"WPE WebKit installed: {wpe.IsInstalled}");
            Console.WriteLine($"WPE WebKit reason: {wpe.UnavailableReason}");
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfiguration.BaseUrl)
            };

            var authService = new AuthService(httpClient);
            var employeeService = new EmployeeService(httpClient, authService);
            var shopService = new ShopService(httpClient, authService);

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(
                    authService,
                    employeeService,
                    shopService)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
