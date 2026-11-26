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

    [ObservableProperty]
    private string pageTitle = "Dashboard";

    [ObservableProperty]
    private UserControl currentPage = null!;

    [ObservableProperty]
    private bool isVisible;

    public AdminShellViewModel(
        EmployeeService employeeService,
        ShopService shopService)
    {
        _employeeService = employeeService;
        _shopService = shopService;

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

}
