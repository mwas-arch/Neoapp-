namespace StoreOperations.Admin.Models;

public class EmployeeDto
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string ApprovalStatus { get; set; } = string.Empty;

    public bool EmailConfirmed { get; set; }

    public bool CanApprove =>
        !string.Equals(
            ApprovalStatus,
            "Approved",
            StringComparison.OrdinalIgnoreCase);
}
