
using Microsoft.AspNetCore.Identity;

namespace StoreOperations.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public EmployeeApprovalStatus ApprovalStatus { get; set; }
        = EmployeeApprovalStatus.Pending;
}

public enum EmployeeApprovalStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}
