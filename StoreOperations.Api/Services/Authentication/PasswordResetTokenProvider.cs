using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using StoreOperations.Infrastructure.Identity;

namespace StoreOperations.Api.Services.Authentication;

public class PasswordResetTokenProvider
    : DataProtectorTokenProvider<ApplicationUser>
{
    public PasswordResetTokenProvider(
        IDataProtectionProvider dataProtectionProvider,
        IOptions<PasswordResetTokenProviderOptions> options,
        ILogger<DataProtectorTokenProvider<ApplicationUser>> logger)
        : base(
            dataProtectionProvider,
            new OptionsWrapper<DataProtectionTokenProviderOptions>(options.Value),
            logger)
    {
    }
}
