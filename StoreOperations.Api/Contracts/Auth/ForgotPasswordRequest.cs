using System.ComponentModel.DataAnnotations;

namespace StoreOperations.Api.Contracts.Auth;

public class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;
}
