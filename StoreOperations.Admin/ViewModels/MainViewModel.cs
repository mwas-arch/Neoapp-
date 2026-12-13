
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;
using StoreOperations.Admin.ViewModels.Dashboard;
namespace StoreOperations.Admin.ViewModels;

public partial class MainViewModel : ViewModelBase
{public AdminShellViewModel AdminShell { get; }
    private readonly AuthService _authService;

    public MainViewModel(
        AuthService authService,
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
        _authService = authService;
        AdminShell = new AdminShellViewModel(
            employeeService,
            shopService,
            stockReplenishmentService,
            stockCountService,
            inventorySummaryService,
            stockMovementService,
            productSalesVsCashPaybillService,
           graphicalSalesService,
           dispensedWaterService);
        _ = InitializeSetupStatusAsync();
    }

    private async Task InitializeSetupStatusAsync()
    {
        try
        {
            StatusMessage = "Checking administrator setup...";

            IsSetupRequired = await _authService.CheckSetupStatusAsync();

            IsRegistrationVisible = false;

            StatusMessage = IsSetupRequired
                ? "Initial administrator setup is required."
                : "Administrator setup is complete. Please sign in.";
        }
        catch (Exception ex)
        {
            IsSetupRequired = false;
            IsRegistrationVisible = false;

            StatusMessage =
                $"Administrator setup check failed: {ex.GetBaseException().Message}";
        }
    }
    // Login fields
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    // Registration fields
    [ObservableProperty]
    public partial string FullName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string RegistrationEmail { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PhoneNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string RegistrationPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ConfirmPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SetupCode { get; set; } = string.Empty;

    // Interface state
    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WelcomeMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial bool IsAuthenticated { get; set; }

    [ObservableProperty]
    public partial bool IsRegistrationVisible { get; set; }

    [ObservableProperty]
    public partial bool IsSetupRequired { get; set; }

    // logout

    [RelayCommand]
    private void Logout()
    {
        _authService.ClearAccessToken();

        IsAuthenticated = false;
        IsRegistrationVisible = false;

        Email = string.Empty;
        Password = string.Empty;
        WelcomeMessage = string.Empty;

        StatusMessage = "You have been signed out.";
    }

    // Login
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "Enter your email and password.";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Signing in...";

            var request = new LoginRequest
            {
                Email = Email.Trim(),
                Password = Password
            };

            var result = await _authService.LoginAsync(request);

            WelcomeMessage = $"Welcome, {result.User.FullName}";
            IsAuthenticated = true;
            StatusMessage = "Login successful.";
            Password = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Show registration screen
    [RelayCommand]
    private void ShowRegistration()
    {
        if (!IsSetupRequired)
        {
            StatusMessage =
                "Administrator registration is not available.";
            return;
        }

        IsRegistrationVisible = true;
        StatusMessage = string.Empty;
    }

    // Return to login
    [RelayCommand]
    private void ShowLogin()
    {
        IsRegistrationVisible = false;
        StatusMessage = string.Empty;
    }

    // Register first administrator
    [RelayCommand]
    private async Task RegisterFirstAdminAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(FullName) ||
            string.IsNullOrWhiteSpace(RegistrationEmail) ||
            string.IsNullOrWhiteSpace(RegistrationPassword) ||
            string.IsNullOrWhiteSpace(SetupCode))
        {
            StatusMessage = "Please complete all required fields.";
            return;
        }

        if (RegistrationPassword != ConfirmPassword)
        {
            StatusMessage = "Passwords do not match.";
            return;
        }

        if (RegistrationPassword.Length < 8)
        {
            StatusMessage = "Password must contain at least 8 characters.";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Creating administrator account...";

            var request = new FirstAdminRegistrationRequest
            {
                FullName = FullName.Trim(),
                Email = RegistrationEmail.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber)
                    ? null
                    : PhoneNumber.Trim(),
                Password = RegistrationPassword,
                SetupCode = SetupCode
            };

            var result = await _authService.RegisterFirstAdminAsync(request);

            Email = RegistrationEmail.Trim();

            RegistrationPassword = string.Empty;
            ConfirmPassword = string.Empty;
            SetupCode = string.Empty;
            Password = string.Empty;

            IsRegistrationVisible = false;
            IsSetupRequired = false;

            StatusMessage = result.Message;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
