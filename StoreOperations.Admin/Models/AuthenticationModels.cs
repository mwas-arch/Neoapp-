using System;

namespace StoreOperations.Admin.Models;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class FirstAdminRegistrationRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Password { get; set; } = string.Empty;
    public string SetupCode { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public AuthenticatedUser User { get; set; } = new();
}

public class AuthenticatedUser
{public List<string> Roles { get; set; } = new();
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = string.Empty;
}

public class ApiMessageResponse
{
    public string Message { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class SetupStatusResponse
{
    public bool IsSetupRequired { get; set; }
}
