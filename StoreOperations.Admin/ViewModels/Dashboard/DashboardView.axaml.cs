using Avalonia.Controls;
using StoreOperations.Admin.Services;
using StoreOperations.Admin.ViewModels.Dashboard;

namespace StoreOperations.Admin.Views.Dashboard;

public partial class DashboardView : UserControl
{
    // Required by Avalonia's XAML runtime loader.
    public DashboardView()
    {
        InitializeComponent();
    }

    // Used when opening the Dashboard with API access.
    public DashboardView(EmployeeService employeeService)
        : this()
    {
        DataContext = new DashboardViewModel(employeeService);
    }
}
