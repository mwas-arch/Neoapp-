using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Services;
using StoreOperations.Admin.Views.Dashboard;
using StoreOperations.Admin.Views.Employees;
using StoreOperations.Admin.Views.Shops;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class AdminShellViewModel : ObservableObject
{
    private readonly EmployeeService _employeeService;
    private readonly ShopService _shopService;
    private readonly StockReplenishmentService _stockReplenishmentService;
    private readonly StockCountService _stockCountService;
    private readonly InventorySummaryService _inventorySummaryService;
    private readonly StockMovementService _stockMovementService;
    private readonly ProductSalesVsCashPaybillService _productSalesVsCashPaybillService;
    private readonly GraphicalSalesService _graphicalSalesService;
    private readonly DispensedWaterService _dispensedWaterService;

    [ObservableProperty]
    private string pageTitle = "Dashboard";

    [ObservableProperty]
    private UserControl currentPage = null!;

    [ObservableProperty]
    private bool isVisible;

    public AdminShellViewModel(
        EmployeeService employeeService,
        ShopService shopService,
        StockReplenishmentService stockReplenishmentService,
        StockCountService stockCountService,
        InventorySummaryService inventorySummaryService,
        StockMovementService stockMovementService,
        ProductSalesVsCashPaybillService productSalesVsCashPaybillService,
       GraphicalSalesService graphicalSalesService,
       DispensedWaterService dispensedWaterService)
    {
        _employeeService = employeeService;
        _shopService = shopService;
        _stockReplenishmentService = stockReplenishmentService;
        _stockCountService = stockCountService;
        _inventorySummaryService = inventorySummaryService;
        _stockMovementService = stockMovementService;
        _productSalesVsCashPaybillService = productSalesVsCashPaybillService;
       _graphicalSalesService = graphicalSalesService;
       _dispensedWaterService = dispensedWaterService;

        CurrentPage = new DashboardView(_employeeService);
    }

    [RelayCommand]
    private void ShowDashboard()
    {
        PageTitle = "Dashboard";
        CurrentPage = new DashboardView(_employeeService);
    }

    [RelayCommand]
    private void ShowEmployees()
    {
        PageTitle = "Employee Management";

        CurrentPage = new EmployeeManagementView
        {
            DataContext = new EmployeeManagementViewModel(_employeeService)
        };
    }

    [RelayCommand]
    private void ShowShops()
    {
        PageTitle = "Shop Management";

        CurrentPage = new ShopManagementView
        {
            DataContext = new ShopManagementViewModel(_shopService)
        };
    }

    [RelayCommand]
    private void ShowStockReplenishments()
    {
        PageTitle = "Stock Replenishments";

        var viewModel = new StockReplenishmentViewModel(
            _stockReplenishmentService);

        CurrentPage = new StockReplenishmentsView
        {
            DataContext = viewModel
        };

        viewModel.LoadRecordsCommand.Execute(null);
    }

    [RelayCommand]
    private void ShowStockCounts()
    {
        PageTitle = "Stock Counts";

        var viewModel = new StockCountViewModel(_stockCountService);

        CurrentPage = new StockCountsView
        {
            DataContext = viewModel
        };

        viewModel.LoadRecordsCommand.Execute(null);
    }

    [RelayCommand]
    private void ShowInventorySummary()
    {
        PageTitle = "Shop Inventory Summary";

        var viewModel = new InventorySummaryViewModel(
            _inventorySummaryService);

        CurrentPage = new InventorySummaryView
        {
            DataContext = viewModel
        };

        viewModel.LoadRecordsCommand.Execute(null);
    }


    [RelayCommand]
    private void ShowStockMovement()
    {
        PageTitle = "Stock Movement Report";

        var viewModel = new StockMovementViewModel(
            _stockMovementService,
            _shopService);

        CurrentPage = new StockMovementView
        {
            DataContext = viewModel
        };

        viewModel.LoadRecordsCommand.Execute(null);
    }


    [RelayCommand]
    private void ShowProductSalesVsCashPaybill()
    {
        PageTitle = "Product Sales vs Cash and Paybill";

        var viewModel = new ProductSalesVsCashPaybillViewModel(
            _productSalesVsCashPaybillService,
            _shopService);

        CurrentPage = new ProductSalesVsCashPaybillView
        {
            DataContext = viewModel
        };

        viewModel.LoadRecordsCommand.Execute(null);
    }


    [RelayCommand]
    private void ShowGraphicalSales()
    {
        PageTitle = "Graphical Sales Report";

        var viewModel = new GraphicalSalesViewModel(
            _graphicalSalesService,
            _productSalesVsCashPaybillService,
            _shopService);

        CurrentPage = new GraphicalSalesView
        {
            DataContext = viewModel
        };

        viewModel.LoadReportCommand.Execute(null);
    }


    [RelayCommand]
    private void ShowDispensedWater()
    {
        PageTitle = "Dispensed Water Pricing & Profitability";

        var viewModel = new DispensedWaterViewModel(
            _dispensedWaterService,
            _shopService);

        CurrentPage = new DispensedWaterView
        {
            DataContext = viewModel
        };

        viewModel.LoadPricesCommand.Execute(null);
    }

}
