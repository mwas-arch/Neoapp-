using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class EmployeeManagementViewModel : ObservableObject
{
    private readonly EmployeeService _employeeService;

    public ObservableCollection<EmployeeDto> Employees { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "Loading employees...";

    public int TotalEmployees => Employees.Count;

    public int ActiveEmployees =>
        Employees.Count(e => e.ApprovalStatus == "Approved");

    public int InactiveEmployees =>
        Employees.Count(e => e.ApprovalStatus != "Approved");

    public EmployeeManagementViewModel(EmployeeService employeeService)
    {
        _employeeService = employeeService;

        _ = LoadEmployeesAsync();
    }

    [RelayCommand]
    private async Task LoadEmployeesAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading employees...";

            var employees = await _employeeService.GetEmployeesAsync();

            Employees.Clear();

            foreach (var employee in employees)
                Employees.Add(employee);

            OnPropertyChanged(nameof(TotalEmployees));
            OnPropertyChanged(nameof(ActiveEmployees));
            OnPropertyChanged(nameof(InactiveEmployees));

            StatusMessage = Employees.Count == 0
                ? "No employees have registered yet."
                : $"{Employees.Count} employee(s) loaded successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load employees: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ApproveEmployeeAsync(EmployeeDto? employee)
    {
        if (employee is null || IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = $"Approving {employee.FullName}...";

            await _employeeService.ApproveEmployeeAsync(employee.Id);

            StatusMessage = $"{employee.FullName} approved successfully.";

            await RefreshEmployeesAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Approval failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RejectEmployeeAsync(EmployeeDto? employee)
    {
        if (employee is null || IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = $"Rejecting {employee.FullName}...";

            await _employeeService.RejectEmployeeAsync(employee.Id);

            StatusMessage = $"{employee.FullName} rejected successfully.";

            await RefreshEmployeesAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Rejection failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RefreshEmployeesAsync()
    {
        var employees = await _employeeService.GetEmployeesAsync();

        Employees.Clear();

        foreach (var employee in employees)
            Employees.Add(employee);

        OnPropertyChanged(nameof(TotalEmployees));
        OnPropertyChanged(nameof(ActiveEmployees));
        OnPropertyChanged(nameof(InactiveEmployees));
    }
}
