using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using StoreOperations.Admin.Configuration;
using StoreOperations.Admin.Services;
using StoreOperations.Admin.ViewModels;
using StoreOperations.Admin.Views;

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
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfiguration.BaseUrl)
            };

            var authService = new AuthService(httpClient);
            var employeeService = new EmployeeService(httpClient, authService);
            var shopService = new ShopService(httpClient, authService);
            var stockReplenishmentService =
                new StockReplenishmentService(httpClient, authService);
            var stockCountService =
                new StockCountService(httpClient, authService);
            var inventorySummaryService =
                new InventorySummaryService(httpClient, authService);
            var stockMovementService =
                new StockMovementService(httpClient, authService);
            var productSalesVsCashPaybillService =
                new ProductSalesVsCashPaybillService(httpClient, authService);
           var graphicalSalesService =
               new GraphicalSalesService(httpClient, authService);
           var dispensedWaterService =
               new DispensedWaterService(httpClient, authService);

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(
                    authService,
                    employeeService,
                    shopService,
                    stockReplenishmentService,
                    stockCountService,
                    inventorySummaryService,
                    stockMovementService,
                    productSalesVsCashPaybillService,
                   graphicalSalesService,
                   dispensedWaterService)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
