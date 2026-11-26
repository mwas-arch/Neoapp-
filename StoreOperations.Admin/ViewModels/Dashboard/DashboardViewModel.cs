using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class DashboardViewModel : ObservableObject
{
    private readonly EmployeeService _employeeService;

    [ObservableProperty]
    private int totalEmployees;

    [ObservableProperty]
    private int activeEmployees;

    [ObservableProperty]
    private int pendingApprovals;

    [ObservableProperty]
    private string statusMessage = "Loading dashboard data...";

    [ObservableProperty]
    private bool isBusy;

    public DashboardViewModel(EmployeeService employeeService)
    {
        _employeeService = employeeService;
        _ = LoadDashboardAsync();
    }

    [RelayCommand]
    private async Task LoadDashboardAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading dashboard data...";

            var employees = await _employeeService.GetEmployeesAsync();

            TotalEmployees = employees.Count;

            ActiveEmployees = employees.Count(e =>
                string.Equals(
                    e.ApprovalStatus,
                    "Approved",
                    StringComparison.OrdinalIgnoreCase));

            PendingApprovals = employees.Count(e =>
                string.Equals(
                    e.ApprovalStatus,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase));

            StatusMessage = "Dashboard data updated successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load dashboard data: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
