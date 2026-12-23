using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreOperations.Api.Contracts.Auth;
using StoreOperations.Api.Services;
using StoreOperations.Infrastructure.Data;
using StoreOperations.Infrastructure.Identity;
using System.ComponentModel.DataAnnotations;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using PhoneNumbers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using StoreOperations.Api.Services.Authentication;
using Microsoft.AspNetCore.WebUtilities;
using System.Net;
using System.Data;
using System.Security.Cryptography;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore.Storage;
using StoreOperations.Api.Contracts.Submissions;
using StoreOperations.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT signing key is not configured.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT issuer is not configured.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT audience is not configured.");

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtKey));


// Rate limiting configuration
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("registration", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("first-admin", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("resend-confirmation", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("forgot-password", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// Database connection
var connectionString = builder.Configuration
    .GetConnectionString("StoreOperations")
    ?? throw new InvalidOperationException(
        "The StoreOperations connection string was not configured.");

// Entity Framework Core
builder.Services.AddDbContext<StoreOperationsDbContext>(options =>
    options.UseSqlServer(connectionString));

// Authentication and Data Protection

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole("Admin");
    });
});

builder.Services.AddDataProtection();

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromHours(24);
});
builder.Services.Configure<PasswordResetTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromHours(1);
});

// ASP.NET Core Identity
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {options.Tokens.PasswordResetTokenProvider = "PasswordReset";
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedEmail = true;

        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<StoreOperationsDbContext>()
    .AddDefaultTokenProviders()
    .AddTokenProvider<PasswordResetTokenProvider>("PasswordReset")
    .AddSignInManager();

// OpenAPI
builder.Services.AddOpenApi();

// SMTP configuration
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Email:Smtp"));

// Email service
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

var app = builder.Build();

// OpenAPI development configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS redirection disabled temporarily until SSL is configured.
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// Employee registration
app.MapPost("/api/auth/register", async (
    RegisterRequest request,
    [Microsoft.AspNetCore.Mvc.FromServices]
    UserManager<ApplicationUser> userManager,
    [Microsoft.AspNetCore.Mvc.FromServices]
    IEmailService emailService,
    IConfiguration configuration) =>
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(request);

    var isValid = Validator.TryValidateObject(
        request,
        validationContext,
        validationResults,
        validateAllProperties: true);

    if (!isValid)
    {
        return Results.BadRequest(new
        {
            message = "Registration details are invalid.",
            errors = validationResults
                .Select(error => error.ErrorMessage)
                .ToArray()
        });
    }

    if (string.IsNullOrWhiteSpace(request.FullName) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.PhoneNumber) ||
        string.IsNullOrWhiteSpace(request.Password) ||
        string.IsNullOrWhiteSpace(request.ConfirmPassword))
    {
        return Results.BadRequest(new
        {
            message = "All registration fields are required."
        });
    }

    var email = request.Email.Trim().ToLowerInvariant();

    if (request.Password != request.ConfirmPassword)
    {
        return Results.BadRequest(new
        {
            message = "Passwords do not match."
        });
    }

    if (!System.Net.Mail.MailAddress.TryCreate(email, out var address) ||
        !string.Equals(
            address.Address,
            email,
            StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new
        {
            message = "Please provide a valid email address."
        });
    }

    var existingEmailUser =
        await userManager.FindByEmailAsync(email);

    if (existingEmailUser is not null)
    {
        return Results.Conflict(new
        {
            message = "This email address is already registered."
        });
    }

    var phoneUtil = PhoneNumberUtil.GetInstance();

    var parsedPhone = phoneUtil.Parse(
        request.PhoneNumber,
        null);

    var normalizedPhone = phoneUtil.Format(
        parsedPhone,
        PhoneNumberFormat.E164);

    var existingPhoneUser = await userManager.Users
        .FirstOrDefaultAsync(user =>
            user.PhoneNumber == normalizedPhone);

    if (existingPhoneUser is not null)
    {
        return Results.Conflict(new
        {
            message = "This phone number is already registered."
        });
    }

    var user = new ApplicationUser
    {
        UserName = email,
        Email = email,
        PhoneNumber = normalizedPhone,
        FullName = request.FullName.Trim(),
        ApprovalStatus = EmployeeApprovalStatus.Pending
    };

    var result = await userManager.CreateAsync(
        user,
        request.Password);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Registration could not be completed.",
            errors = result.Errors.Select(error => error.Description)
        });
    }

    var token =
        await userManager.GenerateEmailConfirmationTokenAsync(user);

    var encodedToken =
        Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(
            System.Text.Encoding.UTF8.GetBytes(token));

    var baseUrl = configuration["App:BaseUrl"]
        ?? throw new InvalidOperationException(
            "App:BaseUrl is not configured.");

    var confirmationLink =
        $"{baseUrl}/api/auth/confirm-email" +
        $"?userId={Uri.EscapeDataString(user.Id)}" +
        $"&token={Uri.EscapeDataString(encodedToken)}";

    var safeName =
        System.Net.WebUtility.HtmlEncode(user.FullName);

    var safeLink =
        System.Net.WebUtility.HtmlEncode(confirmationLink);

    var htmlBody = $"""
        <h2>Verify your StoreOperations email</h2>
        <p>Hello {safeName},</p>
        <p>Please click the link below to verify your email address:</p>
        <p><a href="{safeLink}">Verify email address</a></p>
        <p>If you did not create this account, you can ignore this email.</p>
        """;

    await emailService.SendEmailAsync(
        user.Email!,
        "Verify your StoreOperations email",
        htmlBody);

    return Results.Created(
        "/api/auth/register",
        new
        {
            message = "Account created. Email verification is the next step.",
            email = user.Email,
            approvalStatus = user.ApprovalStatus.ToString()
        });
})
.RequireRateLimiting("registration");

// GET: Display the email confirmation page.
// This endpoint does NOT confirm the email.
app.MapGet("/api/auth/confirm-email", async (
    string userId,
    string token,
    [Microsoft.AspNetCore.Mvc.FromServices]
    UserManager<ApplicationUser> userManager) =>
{
    var user = await userManager.FindByIdAsync(userId);

    if (user is null)
    {
        return Results.BadRequest("Invalid confirmation link.");
    }

    if (await userManager.IsEmailConfirmedAsync(user))
    {
        return Results.Content(
            "<h2>Email already confirmed</h2>",
            "text/html; charset=utf-8");
    }

    var safeUserId =
        System.Net.WebUtility.HtmlEncode(userId);

    var safeToken =
        System.Net.WebUtility.HtmlEncode(token);

    var html = $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>Confirm StoreOperations Email</title>
        </head>
        <body>
            <h2>Confirm your email address</h2>
            <p>Click the button below to confirm your email.</p>

            <form method="post" action="/api/auth/confirm-email">
                <input type="hidden" name="userId" value="{safeUserId}">
                <input type="hidden" name="token" value="{safeToken}">
                <button type="submit">Confirm Email</button>
            </form>
        </body>
        </html>
        """;
    return Results.Content(
        html,
        "text/html; charset=utf-8");
});

// POST: Actually confirm the employee's email.
app.MapPost("/api/auth/confirm-email", async (
    HttpRequest request,
    [Microsoft.AspNetCore.Mvc.FromServices]
    UserManager<ApplicationUser> userManager) =>
{
    var form = await request.ReadFormAsync();

    var userId = form["userId"].ToString();
    var token = form["token"].ToString();

    if (string.IsNullOrWhiteSpace(userId) ||
        string.IsNullOrWhiteSpace(token))
    {
        return Results.BadRequest(
            "Confirmation details are missing.");
    }

    var user = await userManager.FindByIdAsync(userId);

    if (user is null)
    {
        return Results.BadRequest("Invalid confirmation link.");
    }

    if (await userManager.IsEmailConfirmedAsync(user))
    {
        return Results.BadRequest(
            "This email address has already been confirmed.");
    }

    string decodedToken;

    try
    {
        decodedToken =
            System.Text.Encoding.UTF8.GetString(
                Microsoft.AspNetCore.WebUtilities.WebEncoders
                    .Base64UrlDecode(token));
    }
    catch (FormatException)
    {
        return Results.BadRequest(
            "The confirmation link is invalid or expired.");
    }

    var result = await userManager.ConfirmEmailAsync(
        user,
        decodedToken);

    if (!result.Succeeded)
    {
        return Results.BadRequest(
            "The confirmation link is invalid or expired.");
    }

    return Results.Content(
        """
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8">
            <title>Email Confirmed</title>
        </head>
        <body>
            <h2>Email confirmed successfully!</h2>
            <p>Your account is awaiting administrator approval.</p>
        </body>
        </html>
        """,
        "text/html; charset=utf-8");
});

// Resend email confirmation
app.MapPost("/api/auth/resend-confirmation", async (
    ResendConfirmationRequest request,
    [Microsoft.AspNetCore.Mvc.FromServices]
    UserManager<ApplicationUser> userManager,
    [Microsoft.AspNetCore.Mvc.FromServices]
    IEmailService emailService,
    IConfiguration configuration) =>
{
    var user = await userManager.FindByEmailAsync(request.Email);

    var response = new
    {
        message = "If the account exists and is not verified, a confirmation email will be sent."
    };

    if (user is null ||
        await userManager.IsEmailConfirmedAsync(user))
    {
        return Results.Ok(response);
    }

    var token =
        await userManager.GenerateEmailConfirmationTokenAsync(user);

    var encodedToken =
        Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(
            System.Text.Encoding.UTF8.GetBytes(token));

    var baseUrl = configuration["App:BaseUrl"]
        ?? throw new InvalidOperationException(
            "App:BaseUrl is not configured.");

    var confirmationLink =
        $"{baseUrl}/api/auth/confirm-email" +
        $"?userId={Uri.EscapeDataString(user.Id)}" +
        $"&token={Uri.EscapeDataString(encodedToken)}";

    var safeName =
        System.Net.WebUtility.HtmlEncode(user.FullName);

    var safeLink =
        System.Net.WebUtility.HtmlEncode(confirmationLink);

    var htmlBody = $"""
        <h2>Verify your StoreOperations email</h2>
        <p>Hello {safeName},</p>
        <p>Please click the link below to verify your email address:</p>
        <p><a href="{safeLink}">Verify email address</a></p>
        <p>If you did not request this email, you can ignore it.</p>
        """;

    await emailService.SendEmailAsync(
        user.Email!,
        "Verify your StoreOperations email",
        htmlBody);
    return Results.Ok(response);
})
.RequireRateLimiting("resend-confirmation");

app.MapPost("/api/auth/forgot-password", async (
    ForgotPasswordRequest request,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IConfiguration configuration) =>
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(request);

    if (!Validator.TryValidateObject(
            request,
            validationContext,
            validationResults,
            validateAllProperties: true))
    {
        return Results.BadRequest(new
        {
            message = "Please provide a valid email address."
        });
    }

    var response = new
    {
        message = "If an account exists with that email, password reset instructions will be sent."
    };

    var email = request.Email.Trim().ToLowerInvariant();
    var user = await userManager.FindByEmailAsync(email);

    if (user is null || !await userManager.IsEmailConfirmedAsync(user))
        return Results.Ok(response);

    var token = await userManager.GenerateUserTokenAsync(
        user,
        "PasswordReset",
        "ResetPassword");

    var encodedToken = WebEncoders.Base64UrlEncode(
        Encoding.UTF8.GetBytes(token));

    var baseUrl = configuration["App:BaseUrl"]
        ?? throw new InvalidOperationException(
            "App:BaseUrl is not configured.");

    var resetLink =
        $"{baseUrl}/api/auth/reset-password" +
        $"?email={Uri.EscapeDataString(user.Email!)}" +
        $"&token={Uri.EscapeDataString(encodedToken)}";

    var mobileResetLink =
        $"storeoperations://reset-password" +
        $"?email={Uri.EscapeDataString(user.Email!)}" +
        $"&token={Uri.EscapeDataString(encodedToken)}";

    var safeName = WebUtility.HtmlEncode(user.FullName);
    var safeLink = WebUtility.HtmlEncode(resetLink);
    var safeMobileLink = WebUtility.HtmlEncode(mobileResetLink);

    var htmlBody = $"""
                    <h2>Reset your StoreOperations password</h2>
                    <p>Hello {safeName},</p>
                    <p>We received a request to reset your password.</p>
                    <p>
                        <a href="{safeMobileLink}">
                            Open in StoreOperations app
                        </a>
                    </p>
                    <p>
                        <a href="{safeLink}">
                            Reset using your browser
                        </a>
                    </p>
                    <p>This link expires in one hour.</p>
                    <p>If you did not request this, you can ignore this email.</p>
                    """;
    await emailService.SendEmailAsync(
        user.Email!,
        "Reset your StoreOperations password",
        htmlBody);

    return Results.Ok(response);
})
.RequireRateLimiting("forgot-password");


// GET: Display the password reset form.
app.MapGet("/api/auth/reset-password", (
    string email,
    string token) =>
{
    var safeEmail = System.Net.WebUtility.HtmlEncode(email);
    var safeToken = System.Net.WebUtility.HtmlEncode(token);

    var html = """
               <!DOCTYPE html>
               <html lang="en">
               <head>
                   <meta charset="utf-8">
                   <meta name="viewport" content="width=device-width, initial-scale=1">
                   <title>Reset StoreOperations Password</title>
                   <style>
                       body {
                           font-family: Arial, sans-serif;
                           max-width: 450px;
                           margin: 40px auto;
                           padding: 20px;
                           line-height: 1.5;
                       }

                       input {
                           box-sizing: border-box;
                           width: 100%;
                           padding: 12px;
                           margin: 8px 0 16px;
                       }

                       button {
                           width: 100%;
                           padding: 12px;
                           cursor: pointer;
                       }

                       .requirements {
                           background: #f3f4f6;
                           padding: 12px 20px;
                           border-radius: 8px;
                           font-size: 14px;
                       }
                   </style>
               </head>
               <body>
                   <h2>Reset your password</h2>

                   <form method="post" action="/api/auth/reset-password">
                       <input type="hidden" name="Email" value="__EMAIL__">
               <input type="hidden" name="Token" value="__TOKEN__">

                       <label for="newPassword">New password</label>
                       <input
                           type="password"
                           id="newPassword"
                           name="NewPassword"
                           minlength="12"
                           maxlength="128"
                           autocomplete="new-password"
                           required>

                       <div class="requirements">
                           <strong>Password requirements:</strong>
                           <ul>
                               <li>At least 12 characters</li>
                               <li>At least one uppercase letter (A-Z)</li>
                               <li>At least one lowercase letter (a-z)</li>
                               <li>At least one number (0-9)</li>
                               <li>At least one special character (e.g. !, @, #, $)</li>
                           </ul>
                       </div>

                       <label for="confirmPassword">Confirm new password</label>
                       <input
                           type="password"
                           id="confirmPassword"
                           name="ConfirmPassword"
                           minlength="12"
                           maxlength="128"
                           autocomplete="new-password"
                           required>

                       <button type="submit">Reset Password</button>
                   </form>
               </body>
               </html>
               """;
    html = html
        .Replace("__EMAIL__", safeEmail)
        .Replace("__TOKEN__", safeToken);


    return Results.Content(html, "text/html; charset=utf-8");
});

// Request password reset
app.MapPost("/api/auth/reset-password", async (
    HttpRequest httpRequest,
    UserManager<ApplicationUser> userManager,
    ILogger<Program> logger) =>
{
    var form = await httpRequest.ReadFormAsync();

    var request = new ResetPasswordRequest
    {
        Email = form["Email"].ToString(),
        Token = form["Token"].ToString(),
        NewPassword = form["NewPassword"].ToString(),
        ConfirmPassword = form["ConfirmPassword"].ToString()
    };

    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(request);

    if (!Validator.TryValidateObject(
            request,
            validationContext,
            validationResults,
            validateAllProperties: true))
    {
        logger.LogWarning(
            "Password reset request validation failed: {Errors}",
            string.Join("; ", validationResults.Select(x => x.ErrorMessage)));

        return Results.Content(
            "<h2>Password reset failed</h2><p>Please check your password details and try again.</p>",
            "text/html; charset=utf-8",
            statusCode: 400);
    }

    var email = request.Email.Trim().ToLowerInvariant();
    var user = await userManager.FindByEmailAsync(email);

    if (user is null || !await userManager.IsEmailConfirmedAsync(user))
    {
        return Results.Content(
            "<h2>Invalid or expired password reset link</h2>",
            "text/html; charset=utf-8",
            statusCode: 400);
    }

    string token;

    try
    {
        token = System.Text.Encoding.UTF8.GetString(
            Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlDecode(
                request.Token));
    }
    catch (FormatException)
    {
        return Results.Content(
            "<h2>Invalid or expired password reset link</h2>",
            "text/html; charset=utf-8",
            statusCode: 400);
    }

    var result = await userManager.ResetPasswordAsync(
        user,
        token,
        request.NewPassword);

    if (!result.Succeeded)
    {
        var errorCodes = string.Join(
            ", ",
            result.Errors.Select(error => error.Code));

        logger.LogWarning(
            "Password reset failed for user {UserId}. Identity error codes: {ErrorCodes}",
            user.Id,
            errorCodes);

        return Results.Content(
            "<h2>Password reset failed</h2><p>Please check your password and try again.</p>",
            "text/html; charset=utf-8",
            statusCode: 400);
    }

    return Results.Content(
        "<h2>Password reset successfully!</h2><p>You can now sign in using your new password.</p>",
        "text/html; charset=utf-8");
});



// Mobile password reset
app.MapPost("/api/auth/reset-password/mobile", async (
    ResetPasswordRequest request,
    UserManager<ApplicationUser> userManager,
    ILogger<Program> logger) =>
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(request);

    if (!Validator.TryValidateObject(
            request,
            validationContext,
            validationResults,
            validateAllProperties: true))
    {
        return Results.BadRequest(new
        {
            message = "Please check your password details and try again."
        });
    }

    var email = request.Email.Trim().ToLowerInvariant();
    var user = await userManager.FindByEmailAsync(email);

    if (user is null ||
        !await userManager.IsEmailConfirmedAsync(user))
    {
        return Results.BadRequest(new
        {
            message = "The password reset request is invalid or expired."
        });
    }

    string token;

    try
    {
        token = System.Text.Encoding.UTF8.GetString(
            Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlDecode(
                request.Token));
    }
    catch (FormatException)
    {
        return Results.BadRequest(new
        {
            message = "The password reset request is invalid or expired."
        });
    }

    var result = await userManager.ResetPasswordAsync(
        user,
        token,
        request.NewPassword);

    if (!result.Succeeded)
    {
        var errorCodes = string.Join(
            ", ",
            result.Errors.Select(error => error.Code));

        logger.LogWarning(
            "Mobile password reset failed for user {UserId}. Identity error codes: {ErrorCodes}",
            user.Id,
            errorCodes);

        return Results.BadRequest(new
        {
            message = "Password reset failed. Please check your password and try again."
        });
    }

    return Results.Ok(new
    {
        message = "Password reset successfully. You can now sign in."
    });
});

// Employee login
app.MapPost("/api/auth/login", async (
    LoginRequest request,
    UserManager<ApplicationUser> userManager,
    ILogger<Program> logger) =>
{
    var stage = "Validating login request";

    try
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(request);

        if (!Validator.TryValidateObject(request, validationContext,
            validationResults, validateAllProperties: true))
        {
            return Results.BadRequest(new
            {
                message = "Login details are invalid.",
                errors = validationResults.Select(
                    error => error.ErrorMessage).ToArray()
            });
        }

        stage = "Finding user";
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Results.Unauthorized();

        stage = "Checking account lockout";
        if (await userManager.IsLockedOutAsync(user))
            return Results.Unauthorized();

        stage = "Checking password";
        var passwordValid = await userManager.CheckPasswordAsync(
            user, request.Password);

        if (!passwordValid)
        {
            await userManager.AccessFailedAsync(user);
            return Results.Unauthorized();
        }

        stage = "Resetting failed login attempts";
        await userManager.ResetAccessFailedCountAsync(user);

        stage = "Checking email confirmation";
        if (!await userManager.IsEmailConfirmedAsync(user))
        {
            return Results.Json(
                new { message = "Please confirm your email before signing in." },
                statusCode: StatusCodes.Status403Forbidden);
        }

        stage = "Checking administrator approval";
        if (user.ApprovalStatus != EmployeeApprovalStatus.Approved)
        {
            var message = user.ApprovalStatus switch
            {
                EmployeeApprovalStatus.Pending =>
                    "Your account is awaiting administrator approval.",
                EmployeeApprovalStatus.Rejected =>
                    "Your account has not been approved.",
                _ => "Your account is not approved."
            };

            return Results.Json(new { message },
                statusCode: StatusCodes.Status403Forbidden);
        }

        stage = "Retrieving user roles";
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName)
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        stage = "Generating access token";
        var expiresAt = DateTime.UtcNow.AddMinutes(30);

        var credentials = new SigningCredentials(
            signingKey, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

        return Results.Ok(new
        {
            accessToken,
            tokenType = "Bearer",
            expiresAt,
            user = new
            {
                id = user.Id,
                fullName = user.FullName,
                email = user.Email,
                approvalStatus = user.ApprovalStatus.ToString()
            }
        });
    }
    catch (Exception exception)
    {
        logger.LogError(exception,
            "Login failed during stage: {LoginStage}", stage);

        try
        {
            var logDirectory = Path.Combine(
                AppContext.BaseDirectory, "logs");

            Directory.CreateDirectory(logDirectory);

            var logFile = Path.Combine(
                logDirectory, "login-errors.log");

            var logEntry =
                $"Time: {DateTime.UtcNow:O}{Environment.NewLine}" +
                $"Stage: {stage}{Environment.NewLine}" +
                $"Exception: {exception}{Environment.NewLine}" +
                "----------------------------------------" +
                Environment.NewLine;

            await File.AppendAllTextAsync(logFile, logEntry);
        }
        catch (Exception loggingException)
        {
            logger.LogError(loggingException,
                "Could not write the login error file.");
        }

        return Results.Problem(
            title: "Login failed",
            detail: "An unexpected server error occurred. Please try again later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
})
.RequireRateLimiting("login");

app.MapGet("/api/admin/setup-status", async (
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) =>
{
    var adminRole = await roleManager.FindByNameAsync("Admin");

    if (adminRole is null)
    {
        return Results.Ok(new { isSetupRequired = true });
    }

    var admins = await userManager.GetUsersInRoleAsync("Admin");

    return Results.Ok(new
    {
        isSetupRequired = admins.Count == 0
    });
});

app.MapPost("/api/admin/first-admin", async (
    FirstAdminRegistrationRequest request,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    StoreOperationsDbContext db,
    IEmailService emailService,
    IConfiguration configuration,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    // 1. Verify the one-time setup secret.
    var configuredCode = configuration["AdminSetup:Secret"];

    if (string.IsNullOrWhiteSpace(configuredCode))
    {
        return Results.Problem(
            "Administrator setup is not configured.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    if (string.IsNullOrWhiteSpace(request.SetupCode))
    {
        return Results.Unauthorized();
    }

    var suppliedBytes = Encoding.UTF8.GetBytes(request.SetupCode);
    var configuredBytes = Encoding.UTF8.GetBytes(configuredCode);

    if (!CryptographicOperations.FixedTimeEquals(
            suppliedBytes, configuredBytes))
    {
        return Results.Unauthorized();
    }

    // 2. Validate required details.
    if (string.IsNullOrWhiteSpace(request.FullName) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest(new
        {
            message = "Full name, email and password are required."
        });
    }

    if (request.FullName.Trim().Length > 150)
    {
        return Results.BadRequest(new
        {
            message = "Full name is too long."
        });
    }

    var email = request.Email.Trim().ToLowerInvariant();

    if (!MailAddress.TryCreate(email, out var address) ||
        !string.Equals(
            address.Address,
            email,
            StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new
        {
            message = "Please provide a valid email address."
        });
    }

    var baseUrl = configuration["App:BaseUrl"];

    if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) ||
        baseUri.Scheme != Uri.UriSchemeHttp)
    {
        return Results.Problem(
            "A valid HTTP App:BaseUrl must be configured.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    // 3. Check whether the email is already registered.
    var existingEmailUser =
        await userManager.FindByEmailAsync(email);

    if (existingEmailUser is not null)
    {
        return Results.Conflict(new
        {
            message = "This email address is already registered."
        });
    }

    // 4. Validate and normalize the optional phone number.
    string? normalizedPhone = null;

    if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
    {
        try
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();

            var parsedPhone = phoneUtil.Parse(
                request.PhoneNumber,
                null);

            if (!phoneUtil.IsValidNumber(parsedPhone))
            {
                return Results.BadRequest(new
                {
                    message = "Please provide a valid phone number with its country code."
                });
            }

            normalizedPhone = phoneUtil.Format(
                parsedPhone,
                PhoneNumberFormat.E164);
        }
        catch (NumberParseException)
        {
            return Results.BadRequest(new
            {
                message = "Please provide a valid phone number with its country code."
            });
        }
    }

    if (normalizedPhone is not null)
    {
        var existingPhoneUser = await userManager.Users
            .FirstOrDefaultAsync(
                user => user.PhoneNumber == normalizedPhone,
                cancellationToken);

        if (existingPhoneUser is not null)
        {
            return Results.Conflict(new
            {
                message = "This phone number is already registered."
            });
        }
    }

    // 5. Start a transaction and acquire a SQL Server application lock.
    await using var transaction =
        await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

    var connection = db.Database.GetDbConnection();

    await using var command = connection.CreateCommand();

    command.Transaction = transaction.GetDbTransaction();

    command.CommandText =
        """
        DECLARE @result int;

        EXEC @result = sys.sp_getapplock
            @Resource = 'StoreOperations_FirstAdmin_Registration',
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = 10000;

        SELECT @result;
        """;

    var lockResultValue = await command.ExecuteScalarAsync(
        cancellationToken);

    var lockResult = Convert.ToInt32(lockResultValue);

    if (lockResult < 0)
    {
        return Results.Problem(
            "Administrator registration is temporarily unavailable. Please try again.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    // 6. Ensure the Admin role exists.
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        var roleResult =
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        if (!roleResult.Succeeded)
        {
            return Results.BadRequest(new
            {
                message = "The administrator role could not be created.",
                errors = roleResult.Errors.Select(
                    error => error.Description)
            });
        }
    }

    // 7. Only allow the first administrator.
    var existingAdmins =
        await userManager.GetUsersInRoleAsync("Admin");

    if (existingAdmins.Count > 0)
    {
        return Results.Conflict(new
        {
            message = "The administrator account has already been created."
        });
    }

    // 8. Create the administrator account.
    var user = new ApplicationUser
    {
        UserName = email,
        Email = email,
        PhoneNumber = normalizedPhone,
        FullName = request.FullName.Trim(),
        ApprovalStatus = EmployeeApprovalStatus.Approved,
        EmailConfirmed = false
    };

    var createResult =
        await userManager.CreateAsync(user, request.Password);

    if (!createResult.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Administrator registration failed.",
            errors = createResult.Errors.Select(
                error => error.Description)
        });
    }

    // 9. Assign the Admin role.
    var roleAssignment =
        await userManager.AddToRoleAsync(user, "Admin");

    if (!roleAssignment.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "The administrator role could not be assigned.",
            errors = roleAssignment.Errors.Select(
                error => error.Description)
        });
    }

    // 10. Generate the email confirmation link.
    var token =
        await userManager.GenerateEmailConfirmationTokenAsync(user);

    var encodedToken = WebEncoders.Base64UrlEncode(
        Encoding.UTF8.GetBytes(token));

    var confirmationLink =
        $"{baseUri.AbsoluteUri.TrimEnd('/')}/api/auth/confirm-email" +
        $"?userId={Uri.EscapeDataString(user.Id)}" +
        $"&token={Uri.EscapeDataString(encodedToken)}";

    // Commit the account before sending email.
    await transaction.CommitAsync(cancellationToken);

    // 11. Send the confirmation email.
    var safeName = WebUtility.HtmlEncode(user.FullName);
    var safeLink = WebUtility.HtmlEncode(confirmationLink);

    var htmlBody = $"""
        <h2>Welcome to StoreOperations</h2>
        <p>Hello {safeName},</p>
        <p>Your administrator account has been created.</p>
        <p>Please confirm your email address using the link below:</p>
        <p><a href="{safeLink}">Confirm administrator email</a></p>
        <p>You can sign in to the Admin Portal after confirming your email.</p>
        """;

    try
    {
        await emailService.SendEmailAsync(
            user.Email!,
            "Confirm your StoreOperations administrator account",
            htmlBody);
    }
    catch (Exception exception)
    {
        logger.LogError(
            exception,
            "Administrator account {UserId} was created, but confirmation email delivery failed.",
            user.Id);

        return Results.Created(
            "/api/admin/first-admin",
            new
            {
                message = "Administrator account created, but the confirmation email could not be sent. Please use the resend-confirmation endpoint.",
                email = user.Email
            });
    }

    return Results.Created(
        "/api/admin/first-admin",
        new
        {
            message = "Administrator account created. Please confirm your email before signing in.",
            fullName = user.FullName,
            email = user.Email
        });
})
.RequireRateLimiting("first-admin");

// GET: List all employees (Admin only).
app.MapGet("/api/admin/employees", async (
        UserManager<ApplicationUser> userManager) =>
    {
        var admins = await userManager.GetUsersInRoleAsync("Admin");

        var adminIds = admins
            .Select(user => user.Id)
            .ToHashSet();

        var employees = await userManager.Users
            .Where(user => !adminIds.Contains(user.Id))
            .OrderBy(user => user.FullName)
            .Select(user => new
            {
                id = user.Id,
                fullName = user.FullName,
                email = user.Email,
                phoneNumber = user.PhoneNumber,
                approvalStatus = user.ApprovalStatus.ToString(),
                emailConfirmed = user.EmailConfirmed
            })
            .ToListAsync();

        return Results.Ok(employees);
    })
    .RequireAuthorization("AdminOnly");

// PUT: Approve an employee (Admin only).
app.MapPut("/api/admin/employees/{id}/approve", async (
    string id,
    UserManager<ApplicationUser> userManager) =>
{
    var employee = await userManager.FindByIdAsync(id);

    if (employee is null)
    {
        return Results.NotFound(new
        {
            message = "Employee not found."
        });
    }

    if (await userManager.IsInRoleAsync(employee, "Admin"))
    {
        return Results.BadRequest(new
        {
            message = "Administrator accounts cannot be approved through this endpoint."
        });
    }

    employee.ApprovalStatus = EmployeeApprovalStatus.Approved;

    var result = await userManager.UpdateAsync(employee);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Employee approval failed.",
            errors = result.Errors.Select(error => error.Description)
        });
    }

    return Results.Ok(new
    {
        message = "Employee approved successfully.",
        employeeId = employee.Id,
        approvalStatus = employee.ApprovalStatus.ToString()
    });
})
.RequireAuthorization("AdminOnly");


// PUT: Reject an employee (Admin only).
app.MapPut("/api/admin/employees/{id}/reject", async (
    string id,
    UserManager<ApplicationUser> userManager) =>
{
    var employee = await userManager.FindByIdAsync(id);

    if (employee is null)
    {
        return Results.NotFound(new
        {
            message = "Employee not found."
        });
    }

    if (await userManager.IsInRoleAsync(employee, "Admin"))
    {
        return Results.BadRequest(new
        {
            message = "Administrator accounts cannot be rejected through this endpoint."
        });
    }

    employee.ApprovalStatus = EmployeeApprovalStatus.Rejected;

    var result = await userManager.UpdateAsync(employee);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Employee rejection failed.",
            errors = result.Errors.Select(error => error.Description)
        });
    }

    return Results.Ok(new
    {
        message = "Employee rejected successfully.",
        employeeId = employee.Id,
        approvalStatus = employee.ApprovalStatus.ToString()
    });
})
.RequireAuthorization("AdminOnly");


// GET: List active shops for authenticated mobile users.
app.MapGet("/api/shops", async (
    StoreOperationsDbContext dbContext) =>
{
    var shops = await dbContext.Shops
        .AsNoTracking()
        .Where(shop => shop.IsActive)
        .OrderBy(shop => shop.Name)
        .Select(shop => new
        {
            id = shop.Id,
            name = shop.Name,
            code = shop.Code,
            latitude = shop.Latitude,
            longitude = shop.Longitude
        })
        .ToListAsync();

    return Results.Ok(shops);
})
.RequireAuthorization();

// GET: List all shops (Admin only).
app.MapGet("/api/admin/shops", async (
        StoreOperationsDbContext dbContext) =>
    {
        var shops = await dbContext.Shops
            .AsNoTracking()
            .OrderBy(shop => shop.Name)
            .Select(shop => new
            {
                id = shop.Id,
                name = shop.Name,
                code = shop.Code,
                physicalAddress = shop.PhysicalAddress,
                county = shop.County,
                town = shop.Town,
                latitude = shop.Latitude,
                longitude = shop.Longitude,
                managerName = shop.ManagerName,
                isActive = shop.IsActive,
                createdAtUtc = shop.CreatedAtUtc,
                updatedAtUtc = shop.UpdatedAtUtc
            })
            .ToListAsync();

        return Results.Ok(shops);
    })
    .RequireAuthorization("AdminOnly");
// POST: Create a shop (Admin only).
app.MapPost("/api/admin/shops", async (
    CreateShopRequest request,
    StoreOperationsDbContext dbContext) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Code) ||
        string.IsNullOrWhiteSpace(request.PhysicalAddress) ||
        string.IsNullOrWhiteSpace(request.County) ||
        string.IsNullOrWhiteSpace(request.Town))
    {
        return Results.BadRequest(new
        {
            message = "Name, code, physical address, county and town are required."
        });
    }

    if (request.Latitude < -90 || request.Latitude > 90)
    {
        return Results.BadRequest(new
        {
            message = "Latitude must be between -90 and 90."
        });
    }

    if (request.Longitude < -180 || request.Longitude > 180)
    {
        return Results.BadRequest(new
        {
            message = "Longitude must be between -180 and 180."
        });
    }

    var code = request.Code.Trim().ToUpperInvariant();

    var codeExists = await dbContext.Shops
        .AnyAsync(shop => shop.Code == code);

    if (codeExists)
    {
        return Results.Conflict(new
        {
            message = "A shop with this code already exists."
        });
    }

    var shop = new StoreOperations.Domain.Entities.Shop
    {
        Name = request.Name.Trim(),
        Code = code,
        PhysicalAddress = request.PhysicalAddress.Trim(),
        County = request.County.Trim(),
        Town = request.Town.Trim(),
        Latitude = request.Latitude,
        Longitude = request.Longitude,
        ManagerName = string.IsNullOrWhiteSpace(request.ManagerName)
            ? null
            : request.ManagerName.Trim(),
        IsActive = true,
        CreatedAtUtc = DateTime.UtcNow
    };

    dbContext.Shops.Add(shop);
    await dbContext.SaveChangesAsync();

    return Results.Created(
        $"/api/admin/shops/{shop.Id}",
        new
        {
            id = shop.Id,
            name = shop.Name,
            code = shop.Code,
            physicalAddress = shop.PhysicalAddress,
            county = shop.County,
            town = shop.Town,
            latitude = shop.Latitude,
            longitude = shop.Longitude,
            managerName = shop.ManagerName,
            isActive = shop.IsActive,
            createdAtUtc = shop.CreatedAtUtc
        });
})
.RequireAuthorization("AdminOnly");


// PUT: Update an existing shop (Admin only).
app.MapPut("/api/admin/shops/{id:guid}", async (
    Guid id,
    UpdateShopRequest request,
    StoreOperationsDbContext dbContext) =>
{
    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop => shop.Id == id);

    if (shop is null)
    {
        return Results.NotFound(new
        {
            message = "Shop not found."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Code) ||
        string.IsNullOrWhiteSpace(request.PhysicalAddress) ||
        string.IsNullOrWhiteSpace(request.County) ||
        string.IsNullOrWhiteSpace(request.Town))
    {
        return Results.BadRequest(new
        {
            message = "Name, code, physical address, county and town are required."
        });
    }

    if (request.Latitude < -90 || request.Latitude > 90)
    {
        return Results.BadRequest(new
        {
            message = "Latitude must be between -90 and 90."
        });
    }

    if (request.Longitude < -180 || request.Longitude > 180)
    {
        return Results.BadRequest(new
        {
            message = "Longitude must be between -180 and 180."
        });
    }

    var code = request.Code.Trim().ToUpperInvariant();

    var codeExists = await dbContext.Shops.AnyAsync(existingShop =>
        existingShop.Code == code &&
        existingShop.Id != id);

    if (codeExists)
    {
        return Results.Conflict(new
        {
            message = "Another shop already uses this code."
        });
    }

    shop.Name = request.Name.Trim();
    shop.Code = code;
    shop.PhysicalAddress = request.PhysicalAddress.Trim();
    shop.County = request.County.Trim();
    shop.Town = request.Town.Trim();
    shop.Latitude = request.Latitude;
    shop.Longitude = request.Longitude;
    shop.ManagerName = string.IsNullOrWhiteSpace(request.ManagerName)
        ? null
        : request.ManagerName.Trim();
    shop.IsActive = request.IsActive;
    shop.UpdatedAtUtc = DateTime.UtcNow;

    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Shop updated successfully.",
        id = shop.Id,
        name = shop.Name,
        code = shop.Code,
        physicalAddress = shop.PhysicalAddress,
        county = shop.County,
        town = shop.Town,
        latitude = shop.Latitude,
        longitude = shop.Longitude,
        managerName = shop.ManagerName,
        isActive = shop.IsActive,
        updatedAtUtc = shop.UpdatedAtUtc
    });
})
.RequireAuthorization("AdminOnly");

// DELETE: Deactivate a shop (Admin only).
app.MapDelete("/api/admin/shops/{id:guid}", async (
        Guid id,
        StoreOperationsDbContext dbContext) =>
    {
        var shop = await dbContext.Shops
            .FirstOrDefaultAsync(shop => shop.Id == id);

        if (shop is null)
        {
            return Results.NotFound(new
            {
                message = "Shop not found."
            });
        }

        if (!shop.IsActive)
        {
            return Results.BadRequest(new
            {
                message = "This shop is already inactive."
            });
        }

        shop.IsActive = false;
        shop.UpdatedAtUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();

        return Results.Ok(new
        {
            message = "Shop deactivated successfully.",
            id = shop.Id,
            isActive = shop.IsActive
        });
    })
    .RequireAuthorization("AdminOnly");




// DELETE: Permanently delete a shop only when it has no daily records.
app.MapDelete("/api/admin/shops/{id:guid}/permanent", async (
    Guid id,
    StoreOperationsDbContext dbContext) =>
{
    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop => shop.Id == id);

    if (shop is null)
    {
        return Results.NotFound(new
        {
            message = "Shop not found."
        });
    }

    var hasDailyRecords = await dbContext.DailyShopRecords
        .AnyAsync(record => record.ShopId == id);

    if (hasDailyRecords)
    {
        return Results.Conflict(new
        {
            message = "This shop has daily records and cannot be permanently deleted. Deactivate it instead to preserve its history."
        });
    }

    dbContext.Shops.Remove(shop);
    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Shop permanently deleted successfully.",
        id
    });
})
.RequireAuthorization("AdminOnly");


// GET: Retrieve daily shop records for the administrator.
app.MapGet("/api/admin/daily-shop-records", async (
    StoreOperationsDbContext dbContext) =>
{
    var records = await (
        from record in dbContext.DailyShopRecords
        join shop in dbContext.Shops
            on record.ShopId equals shop.Id
        join employee in dbContext.Users
            on record.SubmittedByUserId equals employee.Id
            into employeeGroup
        from employee in employeeGroup.DefaultIfEmpty()
        orderby record.BusinessDate descending,
                record.SubmittedAtUtc descending
        select new
        {
            record.Id,
            record.ShopId,
            ShopName = shop.Name,
            record.BusinessDate,
            SubmittedBy = employee == null
                ? "Unknown"
                : employee.FullName,
            record.SubmittedAtUtc,
            record.CapsQuantity,
            record.FullBottle500MlQuantity,
            record.EmptyBottle500MlQuantity,
            record.FullBottle1LitreQuantity,
            record.EmptyBottle1LitreQuantity,
            record.FullBottle5LitresQuantity,
            record.EmptyBottle5LitresQuantity,
            record.FullBottle10LitresQuantity,
            record.EmptyBottle10LitresQuantity,
            record.FullBottle20LitresQuantity,
            record.EmptyBottle20LitresQuantity,
            record.ExpenseDescription,
            record.ExpenseAmount,
            record.PaybillSales,
            record.CashSales,
            TotalSales = record.PaybillSales + record.CashSales,
            NetSales = record.PaybillSales
                + record.CashSales
                - record.ExpenseAmount
        }
    ).ToListAsync();

    return Results.Ok(records);
})
.RequireAuthorization("AdminOnly");


// POST: Create or update a shop's daily submission.
app.MapPost("/api/daily-shop-records", async (
    DailySubmissionRequest request,
    HttpContext httpContext,
    StoreOperationsDbContext dbContext,
    UserManager<ApplicationUser> userManager) =>
{
    // Validate the authenticated employee.
    var userId = httpContext.User
        .FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        return Results.Unauthorized();

    var employee = await userManager.FindByIdAsync(userId);

    if (employee is null)
        return Results.Unauthorized();

    // Validate submitted values.
    if (request.ShopId == Guid.Empty ||
        request.CapsQuantity < 0 ||
        request.FullBottle500MlQuantity < 0 ||
        request.EmptyBottle500MlQuantity < 0 ||
        request.FullBottle1LitreQuantity < 0 ||
        request.EmptyBottle1LitreQuantity < 0 ||
        request.FullBottle5LitresQuantity < 0 ||
        request.EmptyBottle5LitresQuantity < 0 ||
        request.FullBottle10LitresQuantity < 0 ||
        request.EmptyBottle10LitresQuantity < 0 ||
        request.FullBottle20LitresQuantity < 0 ||
        request.EmptyBottle20LitresQuantity < 0 ||
        request.ExpenseAmount < 0 ||
        request.PaybillSales < 0 ||
        request.CashSales < 0 ||
        string.IsNullOrWhiteSpace(request.ExpenseDescription) ||
        request.ExpenseDescription.Length > 250)
    {
        return Results.BadRequest(new
        {
            message = "Please provide valid submission details."
        });
    }

    // Confirm that the selected shop exists and is active.
    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop =>
            shop.Id == request.ShopId && shop.IsActive);

    if (shop is null)
    {
        return Results.BadRequest(new
        {
            message = "The selected shop does not exist or is inactive."
        });
    }

    // Determine today's date using Kenya local time.
    TimeZoneInfo kenyaTimeZone;

    try
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
    }
    catch (TimeZoneNotFoundException)
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
    }

    var submittedAtUtc = DateTime.UtcNow;

    var kenyaDateTime = TimeZoneInfo.ConvertTimeFromUtc(
        submittedAtUtc,
        kenyaTimeZone);

    var businessDate = DateOnly.FromDateTime(kenyaDateTime);

    // Find today's existing record for this shop.
    var record = await dbContext.DailyShopRecords
        .FirstOrDefaultAsync(record =>
            record.ShopId == request.ShopId &&
            record.BusinessDate == businessDate);

    var isNewRecord = record is null;

    if (record is null)
    {
        record = new DailyShopRecord
        {
            ShopId = request.ShopId,
            BusinessDate = businessDate
        };

        dbContext.DailyShopRecords.Add(record);
    }

    
    
    
    
    Console.WriteLine("=== DAILY SUBMISSION RECEIVED ===");
    Console.WriteLine($"ShopId: {request.ShopId}");
    Console.WriteLine($"CapsQuantity: {request.CapsQuantity}");
    Console.WriteLine($"FullBottle500MlQuantity: {request.FullBottle500MlQuantity}");
    Console.WriteLine($"EmptyBottle500MlQuantity: {request.EmptyBottle500MlQuantity}");
    Console.WriteLine($"FullBottle1LitreQuantity: {request.FullBottle1LitreQuantity}");
    Console.WriteLine($"EmptyBottle1LitreQuantity: {request.EmptyBottle1LitreQuantity}");
    Console.WriteLine($"FullBottle5LitresQuantity: {request.FullBottle5LitresQuantity}");
    Console.WriteLine($"EmptyBottle5LitresQuantity: {request.EmptyBottle5LitresQuantity}");
    Console.WriteLine($"FullBottle10LitresQuantity: {request.FullBottle10LitresQuantity}");
    Console.WriteLine($"EmptyBottle10LitresQuantity: {request.EmptyBottle10LitresQuantity}");
    Console.WriteLine($"FullBottle20LitresQuantity: {request.FullBottle20LitresQuantity}");
    Console.WriteLine($"EmptyBottle20LitresQuantity: {request.EmptyBottle20LitresQuantity}");
    Console.WriteLine($"ExpenseDescription: {request.ExpenseDescription}");
    Console.WriteLine($"ExpenseAmount: {request.ExpenseAmount}");
    Console.WriteLine($"PaybillSales: {request.PaybillSales}");
    Console.WriteLine($"CashSales: {request.CashSales}");
    Console.WriteLine("=================================");
    // Update all submitted values.
    record.SubmittedByUserId = userId;
    record.SubmittedAtUtc = submittedAtUtc;

    record.CapsQuantity = request.CapsQuantity;
    record.FullBottle500MlQuantity = request.FullBottle500MlQuantity;
    record.EmptyBottle500MlQuantity = request.EmptyBottle500MlQuantity;
    record.FullBottle1LitreQuantity = request.FullBottle1LitreQuantity;
    record.EmptyBottle1LitreQuantity = request.EmptyBottle1LitreQuantity;
    record.FullBottle5LitresQuantity = request.FullBottle5LitresQuantity;
    record.EmptyBottle5LitresQuantity = request.EmptyBottle5LitresQuantity;
    record.FullBottle10LitresQuantity = request.FullBottle10LitresQuantity;
    record.EmptyBottle10LitresQuantity = request.EmptyBottle10LitresQuantity;
    record.FullBottle20LitresQuantity = request.FullBottle20LitresQuantity;
    record.EmptyBottle20LitresQuantity = request.EmptyBottle20LitresQuantity;

    record.ExpenseDescription =
        request.ExpenseDescription.Trim();

    record.ExpenseAmount = request.ExpenseAmount;

    record.PaybillSales = request.PaybillSales;
    record.CashSales = request.CashSales;

    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = isNewRecord
            ? "Daily submission saved successfully."
            : "Daily submission updated successfully.",
        recordId = record.Id,
        shopId = record.ShopId,
        shopName = shop.Name,
        businessDate = record.BusinessDate,
        submittedBy = employee.FullName,
        submittedAtUtc = record.SubmittedAtUtc,
        totalSales = record.TotalSales,
        netSales = record.NetSales,
        isNewRecord
    });
})
.RequireAuthorization();



// GET: Retrieve the previous meter reading and today's Dispensed Water record.
app.MapGet("/api/dispensed-water/latest/{shopId:guid}", async (
    Guid shopId,
    StoreOperationsDbContext dbContext) =>
{
    if (shopId == Guid.Empty)
        return Results.BadRequest(new { message = "Invalid shop." });

    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop =>
            shop.Id == shopId && shop.IsActive);

    if (shop is null)
        return Results.BadRequest(new
        {
            message = "The selected shop does not exist or is inactive."
        });

    TimeZoneInfo kenyaTimeZone;
    try
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
    }
    catch (TimeZoneNotFoundException)
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
    }

    var kenyaNow = TimeZoneInfo.ConvertTimeFromUtc(
        DateTime.UtcNow,
        kenyaTimeZone);

    var businessDate = DateOnly.FromDateTime(kenyaNow);

    var previousRecord = await dbContext.DispensedWaterRecords
        .Where(record =>
            record.ShopId == shopId &&
            record.BusinessDate < businessDate)
        .OrderByDescending(record => record.BusinessDate)
        .FirstOrDefaultAsync();

    var todayRecord = await dbContext.DispensedWaterRecords
        .FirstOrDefaultAsync(record =>
            record.ShopId == shopId &&
            record.BusinessDate == businessDate);

    return Results.Ok(new
    {
        shopId,
        shopName = shop.Name,
        businessDate,
        previousMeterReadingLitres =
            previousRecord?.CurrentMeterReadingLitres,
        previousBusinessDate = previousRecord?.BusinessDate,
        todayRecord = todayRecord is null ? null : new
        {
            todayRecord.Id,
            todayRecord.PreviousMeterReadingLitres,
            todayRecord.CurrentMeterReadingLitres,
            todayRecord.DispensedWaterLitres,
            todayRecord.IsNewMeter,
            todayRecord.SubmittedAtUtc
        }
    });
})
.RequireAuthorization();


// POST: Submit or update today's Dispensed Water meter reading.
app.MapPost("/api/dispensed-water", async (
    DispensedWaterSubmissionRequest request,
    HttpContext httpContext,
    StoreOperationsDbContext dbContext,
    UserManager<ApplicationUser> userManager) =>
{
    var userId = httpContext.User
        .FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        return Results.Unauthorized();

    var employee = await userManager.FindByIdAsync(userId);

    if (employee is null)
        return Results.Unauthorized();

    if (request.ShopId == Guid.Empty ||
        request.CurrentMeterReadingLitres < 0 ||
        request.DispensedWaterLitres < 0)
    {
        return Results.BadRequest(new
        {
            message = "Please provide valid non-negative meter readings and dispensed quantities."
        });
    }

    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop =>
            shop.Id == request.ShopId && shop.IsActive);

    if (shop is null)
    {
        return Results.BadRequest(new
        {
            message = "The selected shop does not exist or is inactive."
        });
    }

    TimeZoneInfo kenyaTimeZone;
    try
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
    }
    catch (TimeZoneNotFoundException)
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
    }

    var submittedAtUtc = DateTime.UtcNow;

    var kenyaDateTime = TimeZoneInfo.ConvertTimeFromUtc(
        submittedAtUtc,
        kenyaTimeZone);

    var businessDate = DateOnly.FromDateTime(kenyaDateTime);

    // Always retrieve an earlier day's record.
    // Today's existing submission must not become the baseline.
    var previousRecord = await dbContext.DispensedWaterRecords
        .Where(record =>
            record.ShopId == request.ShopId &&
            record.BusinessDate < businessDate)
        .OrderByDescending(record => record.BusinessDate)
        .FirstOrDefaultAsync();

    decimal? previousReading = null;
    decimal dispensedWaterLitres;

    if (request.IsNewMeter)
    {
        // First reading or replacement meter:
        // employee supplies the dispensed quantity manually.
        dispensedWaterLitres = request.DispensedWaterLitres;
    }
    else
    {
        if (previousRecord is null)
        {
            return Results.BadRequest(new
            {
                message = "No previous meter reading exists. Please mark the meter as new or its previous reading as unknown."
            });
        }

        previousReading =
            previousRecord.CurrentMeterReadingLitres;

        if (request.CurrentMeterReadingLitres < previousReading.Value)
        {
            return Results.BadRequest(new
            {
                message = "The current meter reading cannot be lower than the previous reading. If the meter was replaced or reset, mark it as a new meter."
            });
        }

        // The server calculates the quantity.
        dispensedWaterLitres =
            request.CurrentMeterReadingLitres - previousReading.Value;
    }

    var record = await dbContext.DispensedWaterRecords
        .FirstOrDefaultAsync(existing =>
            existing.ShopId == request.ShopId &&
            existing.BusinessDate == businessDate);

    var isNewRecord = record is null;

    if (record is null)
    {
        record = new DispensedWaterRecord
        {
            ShopId = request.ShopId,
            BusinessDate = businessDate
        };

        dbContext.DispensedWaterRecords.Add(record);
    }

    record.SubmittedByUserId = userId;
    record.SubmittedAtUtc = submittedAtUtc;
    record.PreviousMeterReadingLitres = previousReading;
    record.CurrentMeterReadingLitres =
        request.CurrentMeterReadingLitres;
    record.DispensedWaterLitres = dispensedWaterLitres;
    record.IsNewMeter = request.IsNewMeter;

    await dbContext.SaveChangesAsync();

    // Update an existing financial snapshot without changing its prices.
    var financialRecord = await dbContext.DispensedWaterFinancialRecords
        .FirstOrDefaultAsync(item =>
            item.DispensedWaterRecordId == record.Id);

    if (financialRecord is not null)
    {
        financialRecord.LitresSold = record.DispensedWaterLitres;
        financialRecord.TotalCost = decimal.Round(
            financialRecord.LitresSold * financialRecord.BuyingPricePerLitre,
            2,
            MidpointRounding.AwayFromZero);
        financialRecord.TotalRevenue = decimal.Round(
            financialRecord.LitresSold * financialRecord.SellingPricePerLitre,
            2,
            MidpointRounding.AwayFromZero);
        financialRecord.GrossProfit =
            financialRecord.TotalRevenue - financialRecord.TotalCost;
        financialRecord.CalculatedAtUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();
    }
    else
    {
        var applicablePrice = await dbContext.DispensedWaterPriceSchedules
            .Where(price =>
                price.EffectiveFrom <= record.BusinessDate &&
                (price.EffectiveTo == null ||
                 record.BusinessDate < price.EffectiveTo))
            .OrderByDescending(price => price.EffectiveFrom)
            .FirstOrDefaultAsync();

        if (applicablePrice is not null)
        {
            var litres = record.DispensedWaterLitres;
            var cost = decimal.Round(
                litres * applicablePrice.BuyingPricePerLitre,
                2,
                MidpointRounding.AwayFromZero);
            var revenue = decimal.Round(
                litres * applicablePrice.SellingPricePerLitre,
                2,
                MidpointRounding.AwayFromZero);

            dbContext.DispensedWaterFinancialRecords.Add(
                new DispensedWaterFinancialRecord
                {
                    DispensedWaterRecordId = record.Id,
                    LitresSold = litres,
                    BuyingPricePerLitre = applicablePrice.BuyingPricePerLitre,
                    SellingPricePerLitre = applicablePrice.SellingPricePerLitre,
                    TotalCost = cost,
                    TotalRevenue = revenue,
                    GrossProfit = revenue - cost,
                    CalculatedAtUtc = DateTime.UtcNow
                });

            await dbContext.SaveChangesAsync();
        }
    }

    return Results.Ok(new
    {
        message = isNewRecord
            ? "Dispensed Water record saved successfully."
            : "Dispensed Water record updated successfully.",
        recordId = record.Id,
        shopId = record.ShopId,
        shopName = shop.Name,
        businessDate = record.BusinessDate,
        previousMeterReadingLitres =
            record.PreviousMeterReadingLitres,
        currentMeterReadingLitres =
            record.CurrentMeterReadingLitres,
        dispensedWaterLitres =
            record.DispensedWaterLitres,
        isNewMeter = record.IsNewMeter,
        isNewRecord
    });
})
.RequireAuthorization();


// POST: Submit or update a shop's physical stock count.
app.MapPost("/api/stock-counts", async (
    StockCountSubmissionRequest request,
    HttpContext httpContext,
    StoreOperationsDbContext dbContext,
    UserManager<ApplicationUser> userManager) =>
{
    var userId = httpContext.User
        .FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        return Results.Unauthorized();

    var employee = await userManager.FindByIdAsync(userId);

    if (employee is null)
        return Results.Unauthorized();

    if (request.ShopId == Guid.Empty ||
        request.CapsQuantity < 0 ||
        request.FullBottle500MlQuantity < 0 ||
        request.EmptyBottle500MlQuantity < 0 ||
        request.FullBottle1LitreQuantity < 0 ||
        request.EmptyBottle1LitreQuantity < 0 ||
        request.FullBottle5LitresQuantity < 0 ||
        request.EmptyBottle5LitresQuantity < 0 ||
        request.FullBottle10LitresQuantity < 0 ||
        request.EmptyBottle10LitresQuantity < 0 ||
        request.FullBottle20LitresQuantity < 0 ||
        request.EmptyBottle20LitresQuantity < 0)
    {
        return Results.BadRequest(new
        {
            message = "Please provide valid stock count quantities."
        });
    }

    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop =>
            shop.Id == request.ShopId && shop.IsActive);

    if (shop is null)
    {
        return Results.BadRequest(new
        {
            message = "The selected shop does not exist or is inactive."
        });
    }

    TimeZoneInfo kenyaTimeZone;

    try
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
    }
    catch (TimeZoneNotFoundException)
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
    }

    var submittedAtUtc = DateTime.UtcNow;

    var kenyaDateTime = TimeZoneInfo.ConvertTimeFromUtc(
        submittedAtUtc,
        kenyaTimeZone);

    var businessDate = DateOnly.FromDateTime(kenyaDateTime);

    var record = await dbContext.StockCountRecords
        .FirstOrDefaultAsync(record =>
            record.ShopId == request.ShopId &&
            record.BusinessDate == businessDate);

    var isNewRecord = record is null;

    var balances = await dbContext.ShopInventoryBalances
        .Where(balance => balance.ShopId == shop.Id)
        .ToListAsync();

    var capsBalance = balances.FirstOrDefault(
        balance => balance.Product == "Caps");
    var fullBottle500MlBalance = balances.FirstOrDefault(
        balance => balance.Product == "FullBottle500Ml");
    var emptyBottle500MlBalance = balances.FirstOrDefault(
        balance => balance.Product == "EmptyBottle500Ml");
    var fullBottle1LitreBalance = balances.FirstOrDefault(
        balance => balance.Product == "FullBottle1Litre");
    var emptyBottle1LitreBalance = balances.FirstOrDefault(
        balance => balance.Product == "EmptyBottle1Litre");
    var fullBottle5LitresBalance = balances.FirstOrDefault(
        balance => balance.Product == "FullBottle5Litres");
    var emptyBottle5LitresBalance = balances.FirstOrDefault(
        balance => balance.Product == "EmptyBottle5Litres");
    var fullBottle10LitresBalance = balances.FirstOrDefault(
        balance => balance.Product == "FullBottle10Litres");
    var emptyBottle10LitresBalance = balances.FirstOrDefault(
        balance => balance.Product == "EmptyBottle10Litres");
    var fullBottle20LitresBalance = balances.FirstOrDefault(
        balance => balance.Product == "FullBottle20Litres");
    var emptyBottle20LitresBalance = balances.FirstOrDefault(
        balance => balance.Product == "EmptyBottle20Litres");

    var availableCaps = capsBalance?.Quantity ?? 0m;
    var availableFullBottle500Ml = fullBottle500MlBalance?.Quantity ?? 0m;
    var availableEmptyBottle500Ml = emptyBottle500MlBalance?.Quantity ?? 0m;
    var availableFullBottle1Litre = fullBottle1LitreBalance?.Quantity ?? 0m;
    var availableEmptyBottle1Litre = emptyBottle1LitreBalance?.Quantity ?? 0m;
    var availableFullBottle5Litres = fullBottle5LitresBalance?.Quantity ?? 0m;
    var availableEmptyBottle5Litres = emptyBottle5LitresBalance?.Quantity ?? 0m;
    var availableFullBottle10Litres = fullBottle10LitresBalance?.Quantity ?? 0m;
    var availableEmptyBottle10Litres = emptyBottle10LitresBalance?.Quantity ?? 0m;
    var availableFullBottle20Litres = fullBottle20LitresBalance?.Quantity ?? 0m;
    var availableEmptyBottle20Litres = emptyBottle20LitresBalance?.Quantity ?? 0m;

    if (request.CapsQuantity > availableCaps)
    {
        return Results.BadRequest(new
        {
            message = $"Caps physical count ({request.CapsQuantity}) exceeds available stock ({availableCaps}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.FullBottle500MlQuantity > availableFullBottle500Ml)
    {
        return Results.BadRequest(new
        {
            message = $"Full 500ml physical count ({request.FullBottle500MlQuantity}) exceeds available stock ({availableFullBottle500Ml}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.EmptyBottle500MlQuantity > availableEmptyBottle500Ml)
    {
        return Results.BadRequest(new
        {
            message = $"Empty 500ml physical count ({request.EmptyBottle500MlQuantity}) exceeds available stock ({availableEmptyBottle500Ml}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.FullBottle1LitreQuantity > availableFullBottle1Litre)
    {
        return Results.BadRequest(new
        {
            message = $"Full 1 litre physical count ({request.FullBottle1LitreQuantity}) exceeds available stock ({availableFullBottle1Litre}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.EmptyBottle1LitreQuantity > availableEmptyBottle1Litre)
    {
        return Results.BadRequest(new
        {
            message = $"Empty 1 litre physical count ({request.EmptyBottle1LitreQuantity}) exceeds available stock ({availableEmptyBottle1Litre}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.FullBottle5LitresQuantity > availableFullBottle5Litres)
    {
        return Results.BadRequest(new
        {
            message = $"Full 5 litres physical count ({request.FullBottle5LitresQuantity}) exceeds available stock ({availableFullBottle5Litres}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.EmptyBottle5LitresQuantity > availableEmptyBottle5Litres)
    {
        return Results.BadRequest(new
        {
            message = $"Empty 5 litres physical count ({request.EmptyBottle5LitresQuantity}) exceeds available stock ({availableEmptyBottle5Litres}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.FullBottle10LitresQuantity > availableFullBottle10Litres)
    {
        return Results.BadRequest(new
        {
            message = $"Full 10 litres physical count ({request.FullBottle10LitresQuantity}) exceeds available stock ({availableFullBottle10Litres}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.EmptyBottle10LitresQuantity > availableEmptyBottle10Litres)
    {
        return Results.BadRequest(new
        {
            message = $"Empty 10 litres physical count ({request.EmptyBottle10LitresQuantity}) exceeds available stock ({availableEmptyBottle10Litres}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.FullBottle20LitresQuantity > availableFullBottle20Litres)
    {
        return Results.BadRequest(new
        {
            message = $"Full 20 litres physical count ({request.FullBottle20LitresQuantity}) exceeds available stock ({availableFullBottle20Litres}). Please verify the count or record the missing replenishment."
        });
    }
    if (request.EmptyBottle20LitresQuantity > availableEmptyBottle20Litres)
    {
        return Results.BadRequest(new
        {
            message = $"Empty 20 litres physical count ({request.EmptyBottle20LitresQuantity}) exceeds available stock ({availableEmptyBottle20Litres}). Please verify the count or record the missing replenishment."
        });
    }

    if (record is null)
    {
        record = new StockCountRecord
        {
            ShopId = shop.Id,
            BusinessDate = businessDate
        };

        dbContext.StockCountRecords.Add(record);
    }

    // Accumulate the incremental stock-out for each category.
    record.CapsStockOut += availableCaps - request.CapsQuantity;
    record.FullBottle500MlStockOut += availableFullBottle500Ml - request.FullBottle500MlQuantity;
    record.EmptyBottle500MlStockOut += availableEmptyBottle500Ml - request.EmptyBottle500MlQuantity;
    record.FullBottle1LitreStockOut += availableFullBottle1Litre - request.FullBottle1LitreQuantity;
    record.EmptyBottle1LitreStockOut += availableEmptyBottle1Litre - request.EmptyBottle1LitreQuantity;
    record.FullBottle5LitresStockOut += availableFullBottle5Litres - request.FullBottle5LitresQuantity;
    record.EmptyBottle5LitresStockOut += availableEmptyBottle5Litres - request.EmptyBottle5LitresQuantity;
    record.FullBottle10LitresStockOut += availableFullBottle10Litres - request.FullBottle10LitresQuantity;
    record.EmptyBottle10LitresStockOut += availableEmptyBottle10Litres - request.EmptyBottle10LitresQuantity;
    record.FullBottle20LitresStockOut += availableFullBottle20Litres - request.FullBottle20LitresQuantity;
    record.EmptyBottle20LitresStockOut += availableEmptyBottle20Litres - request.EmptyBottle20LitresQuantity;

    // Physical counts update existing balances only.
    if (capsBalance is not null)
    {
        capsBalance.Quantity = request.CapsQuantity;
        capsBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (fullBottle500MlBalance is not null)
    {
        fullBottle500MlBalance.Quantity = request.FullBottle500MlQuantity;
        fullBottle500MlBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (emptyBottle500MlBalance is not null)
    {
        emptyBottle500MlBalance.Quantity = request.EmptyBottle500MlQuantity;
        emptyBottle500MlBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (fullBottle1LitreBalance is not null)
    {
        fullBottle1LitreBalance.Quantity = request.FullBottle1LitreQuantity;
        fullBottle1LitreBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (emptyBottle1LitreBalance is not null)
    {
        emptyBottle1LitreBalance.Quantity = request.EmptyBottle1LitreQuantity;
        emptyBottle1LitreBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (fullBottle5LitresBalance is not null)
    {
        fullBottle5LitresBalance.Quantity = request.FullBottle5LitresQuantity;
        fullBottle5LitresBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (emptyBottle5LitresBalance is not null)
    {
        emptyBottle5LitresBalance.Quantity = request.EmptyBottle5LitresQuantity;
        emptyBottle5LitresBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (fullBottle10LitresBalance is not null)
    {
        fullBottle10LitresBalance.Quantity = request.FullBottle10LitresQuantity;
        fullBottle10LitresBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (emptyBottle10LitresBalance is not null)
    {
        emptyBottle10LitresBalance.Quantity = request.EmptyBottle10LitresQuantity;
        emptyBottle10LitresBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (fullBottle20LitresBalance is not null)
    {
        fullBottle20LitresBalance.Quantity = request.FullBottle20LitresQuantity;
        fullBottle20LitresBalance.UpdatedAtUtc = submittedAtUtc;
    }
    if (emptyBottle20LitresBalance is not null)
    {
        emptyBottle20LitresBalance.Quantity = request.EmptyBottle20LitresQuantity;
        emptyBottle20LitresBalance.UpdatedAtUtc = submittedAtUtc;
    }

    record.SubmittedByUserId = userId;
    record.SubmittedAtUtc = submittedAtUtc;

    record.CapsQuantity = request.CapsQuantity;
    record.FullBottle500MlQuantity = request.FullBottle500MlQuantity;
    record.EmptyBottle500MlQuantity = request.EmptyBottle500MlQuantity;
    record.FullBottle1LitreQuantity = request.FullBottle1LitreQuantity;
    record.EmptyBottle1LitreQuantity = request.EmptyBottle1LitreQuantity;
    record.FullBottle5LitresQuantity = request.FullBottle5LitresQuantity;
    record.EmptyBottle5LitresQuantity = request.EmptyBottle5LitresQuantity;
    record.FullBottle10LitresQuantity = request.FullBottle10LitresQuantity;
    record.EmptyBottle10LitresQuantity = request.EmptyBottle10LitresQuantity;
    record.FullBottle20LitresQuantity = request.FullBottle20LitresQuantity;
    record.EmptyBottle20LitresQuantity = request.EmptyBottle20LitresQuantity;

    // Preserve each submission's incremental stock-out for FIFO valuation.
    var stockOutEvent = new StockOutEvent
    {
        ShopId = shop.Id,
        StockCountRecord = record,
        SubmittedByUserId = userId,
        BusinessDate = businessDate,
        SubmittedAtUtc = submittedAtUtc,

        CapsQuantity = availableCaps - request.CapsQuantity,
        FullBottle500MlQuantity = availableFullBottle500Ml - request.FullBottle500MlQuantity,
        EmptyBottle500MlQuantity = availableEmptyBottle500Ml - request.EmptyBottle500MlQuantity,
        FullBottle1LitreQuantity = availableFullBottle1Litre - request.FullBottle1LitreQuantity,
        EmptyBottle1LitreQuantity = availableEmptyBottle1Litre - request.EmptyBottle1LitreQuantity,
        FullBottle5LitresQuantity = availableFullBottle5Litres - request.FullBottle5LitresQuantity,
        EmptyBottle5LitresQuantity = availableEmptyBottle5Litres - request.EmptyBottle5LitresQuantity,
        FullBottle10LitresQuantity = availableFullBottle10Litres - request.FullBottle10LitresQuantity,
        EmptyBottle10LitresQuantity = availableEmptyBottle10Litres - request.EmptyBottle10LitresQuantity,
        FullBottle20LitresQuantity = availableFullBottle20Litres - request.FullBottle20LitresQuantity,
        EmptyBottle20LitresQuantity = availableEmptyBottle20Litres - request.EmptyBottle20LitresQuantity
    };

    dbContext.StockOutEvents.Add(stockOutEvent);

    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = isNewRecord
            ? "Stock count submitted successfully."
            : "Stock count updated successfully.",
        recordId = record.Id,
        shopId = record.ShopId,
        shopName = shop.Name,
        businessDate = record.BusinessDate,
        submittedBy = employee.FullName,
        submittedAtUtc = record.SubmittedAtUtc,
        record.CapsQuantity,
        record.FullBottle500MlQuantity,
        record.EmptyBottle500MlQuantity,
        record.FullBottle1LitreQuantity,
        record.EmptyBottle1LitreQuantity,
        record.FullBottle5LitresQuantity,
        record.EmptyBottle5LitresQuantity,
        record.FullBottle10LitresQuantity,
        record.EmptyBottle10LitresQuantity,
        record.FullBottle20LitresQuantity,
        record.EmptyBottle20LitresQuantity,
        record.CapsStockOut,
        record.FullBottle500MlStockOut,
        record.EmptyBottle500MlStockOut,
        record.FullBottle1LitreStockOut,
        record.EmptyBottle1LitreStockOut,
        record.FullBottle5LitresStockOut,
        record.EmptyBottle5LitresStockOut,
        record.FullBottle10LitresStockOut,
        record.EmptyBottle10LitresStockOut,
        record.FullBottle20LitresStockOut,
        record.EmptyBottle20LitresStockOut,
        isNewRecord
    });
})
.RequireAuthorization();


// POST: Submit or update a shop's daily financial record.
app.MapPost("/api/daily-financial-records", async (
    DailyFinancialSubmissionRequest request,
    HttpContext httpContext,
    StoreOperationsDbContext dbContext,
    UserManager<ApplicationUser> userManager) =>
{
    var userId = httpContext.User
        .FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        return Results.Unauthorized();

    var employee = await userManager.FindByIdAsync(userId);

    if (employee is null)
        return Results.Unauthorized();

    if (request.ShopId == Guid.Empty ||
        string.IsNullOrWhiteSpace(request.ExpenseDescription) ||
        request.ExpenseDescription.Length > 250 ||
        request.ExpenseAmount < 0 ||
        request.PaybillSales < 0 ||
        request.CashSales < 0)
    {
        return Results.BadRequest(new
        {
            message = "Please provide valid expense and sales details."
        });
    }

    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop =>
            shop.Id == request.ShopId && shop.IsActive);

    if (shop is null)
    {
        return Results.BadRequest(new
        {
            message = "The selected shop does not exist or is inactive."
        });
    }

    TimeZoneInfo kenyaTimeZone;

    try
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
    }
    catch (TimeZoneNotFoundException)
    {
        kenyaTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
    }

    var submittedAtUtc = DateTime.UtcNow;

    var kenyaDateTime = TimeZoneInfo.ConvertTimeFromUtc(
        submittedAtUtc,
        kenyaTimeZone);

    var businessDate = DateOnly.FromDateTime(kenyaDateTime);

    var record = await dbContext.DailyFinancialRecords
        .FirstOrDefaultAsync(record =>
            record.ShopId == request.ShopId &&
            record.BusinessDate == businessDate);

    var isNewRecord = record is null;

    if (record is null)
    {
        record = new DailyFinancialRecord
        {
            ShopId = request.ShopId,
            BusinessDate = businessDate
        };

        dbContext.DailyFinancialRecords.Add(record);
    }

    record.SubmittedByUserId = userId;
    record.SubmittedAtUtc = submittedAtUtc;
    record.ExpenseDescription = request.ExpenseDescription.Trim();
    record.ExpenseAmount = request.ExpenseAmount;
    record.PaybillSales = request.PaybillSales;
    record.CashSales = request.CashSales;

    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = isNewRecord
            ? "Financial record submitted successfully."
            : "Financial record updated successfully.",
        recordId = record.Id,
        shopId = record.ShopId,
        shopName = shop.Name,
        businessDate = record.BusinessDate,
        submittedBy = employee.FullName,
        submittedAtUtc = record.SubmittedAtUtc,
        record.ExpenseDescription,
        record.ExpenseAmount,
        record.PaybillSales,
        record.CashSales,
        record.TotalSales,
        record.NetSales,
        isNewRecord
    });
})
.RequireAuthorization();

// POST: Submit a new stock replenishment delivery.
app.MapPost("/api/stock-replenishments", async (
    StockReplenishmentRequest request,
    HttpContext httpContext,
    StoreOperationsDbContext dbContext,
    UserManager<ApplicationUser> userManager) =>
{
    // Validate the authenticated employee.
    var userId = httpContext.User
        .FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        return Results.Unauthorized();

    var employee = await userManager.FindByIdAsync(userId);

    if (employee is null)
        return Results.Unauthorized();

    // Validate all 11 category quantities and shop selection.
    if (request.ShopId == Guid.Empty ||
       request.CapsQuantity < 0 ||
       request.FullBottle500MlQuantity < 0 ||
       request.EmptyBottle500MlQuantity < 0 ||
       request.FullBottle1LitreQuantity < 0 ||
       request.EmptyBottle1LitreQuantity < 0 ||
       request.FullBottle5LitresQuantity < 0 ||
       request.EmptyBottle5LitresQuantity < 0 ||
       request.FullBottle10LitresQuantity < 0 ||
       request.EmptyBottle10LitresQuantity < 0 ||
       request.FullBottle20LitresQuantity < 0 ||
       request.EmptyBottle20LitresQuantity < 0)
    {
        return Results.BadRequest(new
        {
            message = "Please provide valid replenishment details."
        });
    }

    // At least one product must be received.
    if (
       request.CapsQuantity == 0 &&
       request.FullBottle500MlQuantity == 0 &&
       request.EmptyBottle500MlQuantity == 0 &&
       request.FullBottle1LitreQuantity == 0 &&
       request.EmptyBottle1LitreQuantity == 0 &&
       request.FullBottle5LitresQuantity == 0 &&
       request.EmptyBottle5LitresQuantity == 0 &&
       request.FullBottle10LitresQuantity == 0 &&
       request.EmptyBottle10LitresQuantity == 0 &&
       request.FullBottle20LitresQuantity == 0 &&
       request.EmptyBottle20LitresQuantity == 0)
    {
        return Results.BadRequest(new
        {
            message = "Enter a positive quantity for at least one product."
        });
    }

    // Confirm that the selected shop exists and is active.
    var shop = await dbContext.Shops
        .FirstOrDefaultAsync(shop =>
            shop.Id == request.ShopId && shop.IsActive);

    if (shop is null)
    {
        return Results.BadRequest(new
        {
            message = "The selected shop does not exist or is inactive."
        });
    }

    // Generate one unique delivery ID and separate traceable batch
    // numbers for each category received in this delivery.
    var recordId = Guid.NewGuid();
    var submittedAtUtc = DateTime.UtcNow;
    var batchDate = submittedAtUtc.ToString("yyyyMMdd");

    var record = new StockReplenishmentRecord
    {
        Id = recordId,
        ShopId = shop.Id,
        SubmittedByUserId = userId,
        SubmittedAtUtc = submittedAtUtc,

        CapsQuantity = request.CapsQuantity,
        CapsBatchNumber = request.CapsQuantity > 0
            ? $"CAP-{batchDate}-{recordId:N}"
            : null,
        FullBottle500MlQuantity = request.FullBottle500MlQuantity,
        FullBottle500MlBatchNumber = request.FullBottle500MlQuantity > 0
            ? $"F500-{batchDate}-{recordId:N}"
            : null,
        EmptyBottle500MlQuantity = request.EmptyBottle500MlQuantity,
        EmptyBottle500MlBatchNumber = request.EmptyBottle500MlQuantity > 0
            ? $"E500-{batchDate}-{recordId:N}"
            : null,
        FullBottle1LitreQuantity = request.FullBottle1LitreQuantity,
        FullBottle1LitreBatchNumber = request.FullBottle1LitreQuantity > 0
            ? $"F1L-{batchDate}-{recordId:N}"
            : null,
        EmptyBottle1LitreQuantity = request.EmptyBottle1LitreQuantity,
        EmptyBottle1LitreBatchNumber = request.EmptyBottle1LitreQuantity > 0
            ? $"E1L-{batchDate}-{recordId:N}"
            : null,
        FullBottle5LitresQuantity = request.FullBottle5LitresQuantity,
        FullBottle5LitresBatchNumber = request.FullBottle5LitresQuantity > 0
            ? $"F5L-{batchDate}-{recordId:N}"
            : null,
        EmptyBottle5LitresQuantity = request.EmptyBottle5LitresQuantity,
        EmptyBottle5LitresBatchNumber = request.EmptyBottle5LitresQuantity > 0
            ? $"E5L-{batchDate}-{recordId:N}"
            : null,
        FullBottle10LitresQuantity = request.FullBottle10LitresQuantity,
        FullBottle10LitresBatchNumber = request.FullBottle10LitresQuantity > 0
            ? $"F10L-{batchDate}-{recordId:N}"
            : null,
        EmptyBottle10LitresQuantity = request.EmptyBottle10LitresQuantity,
        EmptyBottle10LitresBatchNumber = request.EmptyBottle10LitresQuantity > 0
            ? $"E10L-{batchDate}-{recordId:N}"
            : null,
        FullBottle20LitresQuantity = request.FullBottle20LitresQuantity,
        FullBottle20LitresBatchNumber = request.FullBottle20LitresQuantity > 0
            ? $"F20L-{batchDate}-{recordId:N}"
            : null,
        EmptyBottle20LitresQuantity = request.EmptyBottle20LitresQuantity,
        EmptyBottle20LitresBatchNumber = request.EmptyBottle20LitresQuantity > 0
            ? $"E20L-{batchDate}-{recordId:N}"
            : null,

        // Buying and selling prices are intentionally left null.
        // The administrator enters them separately.
    };

    // Update the shop's live inventory balances.
    // Only replenishment submissions are allowed to increase stock.
    var balances = await dbContext.ShopInventoryBalances
        .Where(balance => balance.ShopId == shop.Id)
        .ToListAsync();

    void UpdateInventoryBalance(string product, decimal receivedQuantity)
    {
        if (receivedQuantity <= 0)
            return;

        var balance = balances.FirstOrDefault(
            item => item.Product == product);

        if (balance is null)
        {
            dbContext.ShopInventoryBalances.Add(
                new ShopInventoryBalance
                {
                    ShopId = shop.Id,
                    Product = product,
                    Quantity = receivedQuantity
                });
        }
        else
        {
            balance.Quantity += receivedQuantity;
            balance.UpdatedAtUtc = submittedAtUtc;
        }
    }

    UpdateInventoryBalance("Caps", record.CapsQuantity);
    UpdateInventoryBalance("FullBottle500Ml", record.FullBottle500MlQuantity);
    UpdateInventoryBalance("EmptyBottle500Ml", record.EmptyBottle500MlQuantity);
    UpdateInventoryBalance("FullBottle1Litre", record.FullBottle1LitreQuantity);
    UpdateInventoryBalance("EmptyBottle1Litre", record.EmptyBottle1LitreQuantity);
    UpdateInventoryBalance("FullBottle5Litres", record.FullBottle5LitresQuantity);
    UpdateInventoryBalance("EmptyBottle5Litres", record.EmptyBottle5LitresQuantity);
    UpdateInventoryBalance("FullBottle10Litres", record.FullBottle10LitresQuantity);
    UpdateInventoryBalance("EmptyBottle10Litres", record.EmptyBottle10LitresQuantity);
    UpdateInventoryBalance("FullBottle20Litres", record.FullBottle20LitresQuantity);
    UpdateInventoryBalance("EmptyBottle20Litres", record.EmptyBottle20LitresQuantity);

    // Save the replenishment and its inventory changes together.
    dbContext.StockReplenishmentRecords.Add(record);

    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Stock replenishment submitted successfully.",
        recordId = record.Id,
        shopId = shop.Id,
        shopName = shop.Name,
        submittedBy = employee.FullName,
        submittedAtUtc = record.SubmittedAtUtc,

        capsQuantity = record.CapsQuantity,
        capsBatchNumber = record.CapsBatchNumber,
        fullBottle500MlQuantity = record.FullBottle500MlQuantity,
        fullBottle500MlBatchNumber = record.FullBottle500MlBatchNumber,
        emptyBottle500MlQuantity = record.EmptyBottle500MlQuantity,
        emptyBottle500MlBatchNumber = record.EmptyBottle500MlBatchNumber,
        fullBottle1LitreQuantity = record.FullBottle1LitreQuantity,
        fullBottle1LitreBatchNumber = record.FullBottle1LitreBatchNumber,
        emptyBottle1LitreQuantity = record.EmptyBottle1LitreQuantity,
        emptyBottle1LitreBatchNumber = record.EmptyBottle1LitreBatchNumber,
        fullBottle5LitresQuantity = record.FullBottle5LitresQuantity,
        fullBottle5LitresBatchNumber = record.FullBottle5LitresBatchNumber,
        emptyBottle5LitresQuantity = record.EmptyBottle5LitresQuantity,
        emptyBottle5LitresBatchNumber = record.EmptyBottle5LitresBatchNumber,
        fullBottle10LitresQuantity = record.FullBottle10LitresQuantity,
        fullBottle10LitresBatchNumber = record.FullBottle10LitresBatchNumber,
        emptyBottle10LitresQuantity = record.EmptyBottle10LitresQuantity,
        emptyBottle10LitresBatchNumber = record.EmptyBottle10LitresBatchNumber,
        fullBottle20LitresQuantity = record.FullBottle20LitresQuantity,
        fullBottle20LitresBatchNumber = record.FullBottle20LitresBatchNumber,
        emptyBottle20LitresQuantity = record.EmptyBottle20LitresQuantity,
        emptyBottle20LitresBatchNumber = record.EmptyBottle20LitresBatchNumber
    });
})
.RequireAuthorization();


// GET: List submitted stock counts and stock-out quantities (Admin only).
app.MapGet("/api/admin/stock-counts", async (
    StoreOperationsDbContext dbContext) =>
{
    var records =
        await (
            from record in dbContext.StockCountRecords.AsNoTracking()
            join shop in dbContext.Shops.AsNoTracking()
                on record.ShopId equals shop.Id
            join employee in dbContext.Users.AsNoTracking()
                on record.SubmittedByUserId equals employee.Id
            orderby record.BusinessDate descending, record.SubmittedAtUtc descending
            select new
            {
                id = record.Id,
                shopId = record.ShopId,
                shopName = shop.Name,
                businessDate = record.BusinessDate,
                submittedBy = employee.FullName,
                submittedAtUtc = record.SubmittedAtUtc,

                capsQuantity = record.CapsQuantity,
                capsStockOut = record.CapsStockOut,
                fullBottle500MlQuantity = record.FullBottle500MlQuantity,
                fullBottle500MlStockOut = record.FullBottle500MlStockOut,
                emptyBottle500MlQuantity = record.EmptyBottle500MlQuantity,
                emptyBottle500MlStockOut = record.EmptyBottle500MlStockOut,
                fullBottle1LitreQuantity = record.FullBottle1LitreQuantity,
                fullBottle1LitreStockOut = record.FullBottle1LitreStockOut,
                emptyBottle1LitreQuantity = record.EmptyBottle1LitreQuantity,
                emptyBottle1LitreStockOut = record.EmptyBottle1LitreStockOut,
                fullBottle5LitresQuantity = record.FullBottle5LitresQuantity,
                fullBottle5LitresStockOut = record.FullBottle5LitresStockOut,
                emptyBottle5LitresQuantity = record.EmptyBottle5LitresQuantity,
                emptyBottle5LitresStockOut = record.EmptyBottle5LitresStockOut,
                fullBottle10LitresQuantity = record.FullBottle10LitresQuantity,
                fullBottle10LitresStockOut = record.FullBottle10LitresStockOut,
                emptyBottle10LitresQuantity = record.EmptyBottle10LitresQuantity,
                emptyBottle10LitresStockOut = record.EmptyBottle10LitresStockOut,
                fullBottle20LitresQuantity = record.FullBottle20LitresQuantity,
                fullBottle20LitresStockOut = record.FullBottle20LitresStockOut,
                emptyBottle20LitresQuantity = record.EmptyBottle20LitresQuantity,
                emptyBottle20LitresStockOut = record.EmptyBottle20LitresStockOut
            })
        .ToListAsync();

    return Results.Ok(records);
})
.RequireAuthorization("AdminOnly");


// GET: Read-only current inventory summary for all shops (Admin only).
app.MapGet("/api/admin/reports/shop-inventory-summary", async (
    StoreOperationsDbContext dbContext) =>
{
    var shops = await dbContext.Shops
        .AsNoTracking()
        .OrderBy(shop => shop.Name)
        .Select(shop => new
        {
            shopId = shop.Id,
            shopName = shop.Name,
            isActive = shop.IsActive
        })
        .ToListAsync();

    var balances = await dbContext.ShopInventoryBalances
        .AsNoTracking()
        .ToListAsync();

    var report = shops.Select(shop =>
    {
        var shopBalances = balances
            .Where(balance => balance.ShopId == shop.shopId)
            .ToList();

        var caps = shopBalances
            .FirstOrDefault(balance => balance.Product == "Caps")?.Quantity ?? 0m;
        var fullBottle500Ml = shopBalances
            .FirstOrDefault(balance => balance.Product == "FullBottle500Ml")?.Quantity ?? 0m;
        var emptyBottle500Ml = shopBalances
            .FirstOrDefault(balance => balance.Product == "EmptyBottle500Ml")?.Quantity ?? 0m;
        var fullBottle1Litre = shopBalances
            .FirstOrDefault(balance => balance.Product == "FullBottle1Litre")?.Quantity ?? 0m;
        var emptyBottle1Litre = shopBalances
            .FirstOrDefault(balance => balance.Product == "EmptyBottle1Litre")?.Quantity ?? 0m;
        var fullBottle5Litres = shopBalances
            .FirstOrDefault(balance => balance.Product == "FullBottle5Litres")?.Quantity ?? 0m;
        var emptyBottle5Litres = shopBalances
            .FirstOrDefault(balance => balance.Product == "EmptyBottle5Litres")?.Quantity ?? 0m;
        var fullBottle10Litres = shopBalances
            .FirstOrDefault(balance => balance.Product == "FullBottle10Litres")?.Quantity ?? 0m;
        var emptyBottle10Litres = shopBalances
            .FirstOrDefault(balance => balance.Product == "EmptyBottle10Litres")?.Quantity ?? 0m;
        var fullBottle20Litres = shopBalances
            .FirstOrDefault(balance => balance.Product == "FullBottle20Litres")?.Quantity ?? 0m;
        var emptyBottle20Litres = shopBalances
            .FirstOrDefault(balance => balance.Product == "EmptyBottle20Litres")?.Quantity ?? 0m;

        return new
        {
            shop.shopId,
            shop.shopName,
            shop.isActive,
            capsQuantity = caps,
            fullBottle500MlQuantity = fullBottle500Ml,
            emptyBottle500MlQuantity = emptyBottle500Ml,
            fullBottle1LitreQuantity = fullBottle1Litre,
            emptyBottle1LitreQuantity = emptyBottle1Litre,
            fullBottle5LitresQuantity = fullBottle5Litres,
            emptyBottle5LitresQuantity = emptyBottle5Litres,
            fullBottle10LitresQuantity = fullBottle10Litres,
            emptyBottle10LitresQuantity = emptyBottle10Litres,
            fullBottle20LitresQuantity = fullBottle20Litres,
            emptyBottle20LitresQuantity = emptyBottle20Litres,
            totalUnits = caps  + fullBottle500Ml  + emptyBottle500Ml  + fullBottle1Litre  + emptyBottle1Litre  + fullBottle5Litres  + emptyBottle5Litres  + fullBottle10Litres  + emptyBottle10Litres  + fullBottle20Litres  + emptyBottle20Litres
        };
    }).ToList();

    return Results.Ok(report);
})
.RequireAuthorization("AdminOnly");



// GET: Stock movement report for all shops or one selected shop (Admin only).
app.MapGet("/api/admin/reports/stock-movement",
    async (
        DateOnly? startDate,
        DateOnly? endDate,
        Guid? shopId,
        StoreOperationsDbContext dbContext) =>
    {
        if (startDate is null || endDate is null)
        {
            return Results.BadRequest(new
            {
                message = "Both startDate and endDate are required."
            });
        }

        if (startDate.Value > endDate.Value)
        {
            return Results.BadRequest(new
            {
                message = "Start date cannot be later than end date."
            });
        }

        TimeZoneInfo kenyaTimeZone;

        try
        {
            kenyaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
        }
        catch (TimeZoneNotFoundException)
        {
            kenyaTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
                "E. Africa Standard Time");
        }

        var endExclusiveLocal = endDate.Value
            .AddDays(1)
            .ToDateTime(TimeOnly.MinValue);

        var endExclusiveUtc = TimeZoneInfo.ConvertTimeToUtc(
            endExclusiveLocal,
            kenyaTimeZone);

        var shopsQuery = dbContext.Shops.AsNoTracking();

        if (shopId.HasValue)
        {
            shopsQuery = shopsQuery.Where(s => s.Id == shopId.Value);
        }

        var shops = await shopsQuery
            .OrderBy(s => s.Name)
            .ToListAsync();

        if (shops.Count == 0)
        {
            return Results.Ok(Array.Empty<object>());
        }

        var shopIds = shops.Select(s => s.Id).ToList();

        var replenishments = await dbContext.StockReplenishmentRecords
            .AsNoTracking()
            .Where(r =>
                shopIds.Contains(r.ShopId) &&
                r.SubmittedAtUtc < endExclusiveUtc)
            .ToListAsync();

        var stockCounts = await dbContext.StockCountRecords
            .AsNoTracking()
            .Where(r =>
                shopIds.Contains(r.ShopId) &&
                r.BusinessDate <= endDate.Value)
            .ToListAsync();

        DateOnly GetKenyaBusinessDate(DateTime submittedAtUtc)
        {
            var utcDateTime = DateTime.SpecifyKind(
                submittedAtUtc,
                DateTimeKind.Utc);

            var kenyaDateTime = TimeZoneInfo.ConvertTimeFromUtc(
                utcDateTime,
                kenyaTimeZone);

            return DateOnly.FromDateTime(kenyaDateTime);
        }

        var report = shops.Select(shop =>
        {
            var shopReplenishments = replenishments
                .Where(r => r.ShopId == shop.Id)
                .ToList();

            var shopStockCounts = stockCounts
                .Where(r => r.ShopId == shop.Id)
                .ToList();

            // The first replenishment establishes the shop's inventory baseline.
            var hasInventoryBaseline = shopReplenishments.Count > 0;

            decimal GetOpeningStock(
                Func<StockReplenishmentRecord, decimal> quantity,
                Func<StockCountRecord, decimal> stockOut)
            {
                if (!hasInventoryBaseline)
                    return 0m;

                var receivedBeforePeriod = shopReplenishments
                    .Where(r => GetKenyaBusinessDate(r.SubmittedAtUtc) < startDate.Value)
                    .Sum(quantity);

                var stockOutBeforePeriod = shopStockCounts
                    .Where(r => r.BusinessDate < startDate.Value)
                    .Sum(stockOut);

                return receivedBeforePeriod - stockOutBeforePeriod;
            }

            decimal GetReceived(
                Func<StockReplenishmentRecord, decimal> quantity)
            {
                if (!hasInventoryBaseline)
                    return 0m;

                return shopReplenishments
                    .Where(r =>
                    {
                        var businessDate = GetKenyaBusinessDate(r.SubmittedAtUtc);
                        return businessDate >= startDate.Value &&
                               businessDate <= endDate.Value;
                    })
                    .Sum(quantity);
            }

            decimal GetStockOut(
                Func<StockCountRecord, decimal> stockOut)
            {
                if (!hasInventoryBaseline)
                    return 0m;

                return shopStockCounts
                    .Where(r =>
                        r.BusinessDate >= startDate.Value &&
                        r.BusinessDate <= endDate.Value)
                    .Sum(stockOut);
            }

            var capsOpening = GetOpeningStock(
                r => r.CapsQuantity,
                r => r.CapsStockOut);

            var capsReceived = GetReceived(r => r.CapsQuantity);
            var capsStockOut = GetStockOut(r => r.CapsStockOut);

            var fullBottle500MlOpening = GetOpeningStock(
                r => r.FullBottle500MlQuantity,
                r => r.FullBottle500MlStockOut);

            var fullBottle500MlReceived = GetReceived(r => r.FullBottle500MlQuantity);
            var fullBottle500MlStockOut = GetStockOut(r => r.FullBottle500MlStockOut);

            var emptyBottle500MlOpening = GetOpeningStock(
                r => r.EmptyBottle500MlQuantity,
                r => r.EmptyBottle500MlStockOut);

            var emptyBottle500MlReceived = GetReceived(r => r.EmptyBottle500MlQuantity);
            var emptyBottle500MlStockOut = GetStockOut(r => r.EmptyBottle500MlStockOut);

            var fullBottle1LitreOpening = GetOpeningStock(
                r => r.FullBottle1LitreQuantity,
                r => r.FullBottle1LitreStockOut);

            var fullBottle1LitreReceived = GetReceived(r => r.FullBottle1LitreQuantity);
            var fullBottle1LitreStockOut = GetStockOut(r => r.FullBottle1LitreStockOut);

            var emptyBottle1LitreOpening = GetOpeningStock(
                r => r.EmptyBottle1LitreQuantity,
                r => r.EmptyBottle1LitreStockOut);

            var emptyBottle1LitreReceived = GetReceived(r => r.EmptyBottle1LitreQuantity);
            var emptyBottle1LitreStockOut = GetStockOut(r => r.EmptyBottle1LitreStockOut);

            var fullBottle5LitresOpening = GetOpeningStock(
                r => r.FullBottle5LitresQuantity,
                r => r.FullBottle5LitresStockOut);

            var fullBottle5LitresReceived = GetReceived(r => r.FullBottle5LitresQuantity);
            var fullBottle5LitresStockOut = GetStockOut(r => r.FullBottle5LitresStockOut);

            var emptyBottle5LitresOpening = GetOpeningStock(
                r => r.EmptyBottle5LitresQuantity,
                r => r.EmptyBottle5LitresStockOut);

            var emptyBottle5LitresReceived = GetReceived(r => r.EmptyBottle5LitresQuantity);
            var emptyBottle5LitresStockOut = GetStockOut(r => r.EmptyBottle5LitresStockOut);

            var fullBottle10LitresOpening = GetOpeningStock(
                r => r.FullBottle10LitresQuantity,
                r => r.FullBottle10LitresStockOut);

            var fullBottle10LitresReceived = GetReceived(r => r.FullBottle10LitresQuantity);
            var fullBottle10LitresStockOut = GetStockOut(r => r.FullBottle10LitresStockOut);

            var emptyBottle10LitresOpening = GetOpeningStock(
                r => r.EmptyBottle10LitresQuantity,
                r => r.EmptyBottle10LitresStockOut);

            var emptyBottle10LitresReceived = GetReceived(r => r.EmptyBottle10LitresQuantity);
            var emptyBottle10LitresStockOut = GetStockOut(r => r.EmptyBottle10LitresStockOut);

            var fullBottle20LitresOpening = GetOpeningStock(
                r => r.FullBottle20LitresQuantity,
                r => r.FullBottle20LitresStockOut);

            var fullBottle20LitresReceived = GetReceived(r => r.FullBottle20LitresQuantity);
            var fullBottle20LitresStockOut = GetStockOut(r => r.FullBottle20LitresStockOut);

            var emptyBottle20LitresOpening = GetOpeningStock(
                r => r.EmptyBottle20LitresQuantity,
                r => r.EmptyBottle20LitresStockOut);

            var emptyBottle20LitresReceived = GetReceived(r => r.EmptyBottle20LitresQuantity);
            var emptyBottle20LitresStockOut = GetStockOut(r => r.EmptyBottle20LitresStockOut);

            return new
            {
                shopId = shop.Id,
                shopName = shop.Name,
                isActive = shop.IsActive,
                hasInventoryBaseline,

                capsOpeningStock = capsOpening,
                capsReceived,
                capsStockOut,
                capsClosingStock =
                    capsOpening + capsReceived - capsStockOut,

                fullBottle500MlOpeningStock = fullBottle500MlOpening,
                fullBottle500MlReceived,
                fullBottle500MlStockOut,
                fullBottle500MlClosingStock =
                    fullBottle500MlOpening + fullBottle500MlReceived - fullBottle500MlStockOut,

                emptyBottle500MlOpeningStock = emptyBottle500MlOpening,
                emptyBottle500MlReceived,
                emptyBottle500MlStockOut,
                emptyBottle500MlClosingStock =
                    emptyBottle500MlOpening + emptyBottle500MlReceived - emptyBottle500MlStockOut,

                fullBottle1LitreOpeningStock = fullBottle1LitreOpening,
                fullBottle1LitreReceived,
                fullBottle1LitreStockOut,
                fullBottle1LitreClosingStock =
                    fullBottle1LitreOpening + fullBottle1LitreReceived - fullBottle1LitreStockOut,

                emptyBottle1LitreOpeningStock = emptyBottle1LitreOpening,
                emptyBottle1LitreReceived,
                emptyBottle1LitreStockOut,
                emptyBottle1LitreClosingStock =
                    emptyBottle1LitreOpening + emptyBottle1LitreReceived - emptyBottle1LitreStockOut,

                fullBottle5LitresOpeningStock = fullBottle5LitresOpening,
                fullBottle5LitresReceived,
                fullBottle5LitresStockOut,
                fullBottle5LitresClosingStock =
                    fullBottle5LitresOpening + fullBottle5LitresReceived - fullBottle5LitresStockOut,

                emptyBottle5LitresOpeningStock = emptyBottle5LitresOpening,
                emptyBottle5LitresReceived,
                emptyBottle5LitresStockOut,
                emptyBottle5LitresClosingStock =
                    emptyBottle5LitresOpening + emptyBottle5LitresReceived - emptyBottle5LitresStockOut,

                fullBottle10LitresOpeningStock = fullBottle10LitresOpening,
                fullBottle10LitresReceived,
                fullBottle10LitresStockOut,
                fullBottle10LitresClosingStock =
                    fullBottle10LitresOpening + fullBottle10LitresReceived - fullBottle10LitresStockOut,

                emptyBottle10LitresOpeningStock = emptyBottle10LitresOpening,
                emptyBottle10LitresReceived,
                emptyBottle10LitresStockOut,
                emptyBottle10LitresClosingStock =
                    emptyBottle10LitresOpening + emptyBottle10LitresReceived - emptyBottle10LitresStockOut,

                fullBottle20LitresOpeningStock = fullBottle20LitresOpening,
                fullBottle20LitresReceived,
                fullBottle20LitresStockOut,
                fullBottle20LitresClosingStock =
                    fullBottle20LitresOpening + fullBottle20LitresReceived - fullBottle20LitresStockOut,

                emptyBottle20LitresOpeningStock = emptyBottle20LitresOpening,
                emptyBottle20LitresReceived,
                emptyBottle20LitresStockOut,
                emptyBottle20LitresClosingStock =
                    emptyBottle20LitresOpening + emptyBottle20LitresReceived - emptyBottle20LitresStockOut
            };
        }).ToList();

        return Results.Ok(report);
    })
    .RequireAuthorization("AdminOnly");

// GET: List submitted stock replenishments and their saved prices (Admin only).
app.MapGet("/api/admin/stock-replenishments", async (
    StoreOperationsDbContext dbContext) =>
{
    var records = await (
        from record in dbContext.StockReplenishmentRecords.AsNoTracking()
        join shop in dbContext.Shops.AsNoTracking()
            on record.ShopId equals shop.Id
        join employee in dbContext.Users.AsNoTracking()
            on record.SubmittedByUserId equals employee.Id
        orderby record.SubmittedAtUtc descending
        select new
        {
            id = record.Id,
            shopId = record.ShopId,
            shopName = shop.Name,
            submittedBy = employee.FullName,
            submittedAtUtc = record.SubmittedAtUtc,
            capsQuantity = record.CapsQuantity,
            capsBatchNumber = record.CapsBatchNumber,
            capsBuyingPrice = record.CapsBuyingPrice,
            capsSellingPrice = record.CapsSellingPrice,
            fullBottle500MlQuantity = record.FullBottle500MlQuantity,
            fullBottle500MlBatchNumber = record.FullBottle500MlBatchNumber,
            fullBottle500MlBuyingPrice = record.FullBottle500MlBuyingPrice,
            fullBottle500MlSellingPrice = record.FullBottle500MlSellingPrice,
            emptyBottle500MlQuantity = record.EmptyBottle500MlQuantity,
            emptyBottle500MlBatchNumber = record.EmptyBottle500MlBatchNumber,
            emptyBottle500MlBuyingPrice = record.EmptyBottle500MlBuyingPrice,
            emptyBottle500MlSellingPrice = record.EmptyBottle500MlSellingPrice,
            fullBottle1LitreQuantity = record.FullBottle1LitreQuantity,
            fullBottle1LitreBatchNumber = record.FullBottle1LitreBatchNumber,
            fullBottle1LitreBuyingPrice = record.FullBottle1LitreBuyingPrice,
            fullBottle1LitreSellingPrice = record.FullBottle1LitreSellingPrice,
            emptyBottle1LitreQuantity = record.EmptyBottle1LitreQuantity,
            emptyBottle1LitreBatchNumber = record.EmptyBottle1LitreBatchNumber,
            emptyBottle1LitreBuyingPrice = record.EmptyBottle1LitreBuyingPrice,
            emptyBottle1LitreSellingPrice = record.EmptyBottle1LitreSellingPrice,
            fullBottle5LitresQuantity = record.FullBottle5LitresQuantity,
            fullBottle5LitresBatchNumber = record.FullBottle5LitresBatchNumber,
            fullBottle5LitresBuyingPrice = record.FullBottle5LitresBuyingPrice,
            fullBottle5LitresSellingPrice = record.FullBottle5LitresSellingPrice,
            emptyBottle5LitresQuantity = record.EmptyBottle5LitresQuantity,
            emptyBottle5LitresBatchNumber = record.EmptyBottle5LitresBatchNumber,
            emptyBottle5LitresBuyingPrice = record.EmptyBottle5LitresBuyingPrice,
            emptyBottle5LitresSellingPrice = record.EmptyBottle5LitresSellingPrice,
            fullBottle10LitresQuantity = record.FullBottle10LitresQuantity,
            fullBottle10LitresBatchNumber = record.FullBottle10LitresBatchNumber,
            fullBottle10LitresBuyingPrice = record.FullBottle10LitresBuyingPrice,
            fullBottle10LitresSellingPrice = record.FullBottle10LitresSellingPrice,
            emptyBottle10LitresQuantity = record.EmptyBottle10LitresQuantity,
            emptyBottle10LitresBatchNumber = record.EmptyBottle10LitresBatchNumber,
            emptyBottle10LitresBuyingPrice = record.EmptyBottle10LitresBuyingPrice,
            emptyBottle10LitresSellingPrice = record.EmptyBottle10LitresSellingPrice,
            fullBottle20LitresQuantity = record.FullBottle20LitresQuantity,
            fullBottle20LitresBatchNumber = record.FullBottle20LitresBatchNumber,
            fullBottle20LitresBuyingPrice = record.FullBottle20LitresBuyingPrice,
            fullBottle20LitresSellingPrice = record.FullBottle20LitresSellingPrice,
            emptyBottle20LitresQuantity = record.EmptyBottle20LitresQuantity,
            emptyBottle20LitresBatchNumber = record.EmptyBottle20LitresBatchNumber,
            emptyBottle20LitresBuyingPrice = record.EmptyBottle20LitresBuyingPrice,
            emptyBottle20LitresSellingPrice = record.EmptyBottle20LitresSellingPrice
        })
        .ToListAsync();

    return Results.Ok(records);
})
.RequireAuthorization("AdminOnly");

// PUT: Save buying and selling prices for received products (Admin only).
app.MapPut("/api/admin/stock-replenishments/{id:guid}/prices", async (
    Guid id,
    UpdateStockReplenishmentPricesRequest request,
    StoreOperationsDbContext dbContext) =>
{
    // Each category must have both prices supplied together.
    if (
    (request.CapsBuyingPrice is null) != (request.CapsSellingPrice is null) ||
    (request.FullBottle500MlBuyingPrice is null) != (request.FullBottle500MlSellingPrice is null) ||
    (request.EmptyBottle500MlBuyingPrice is null) != (request.EmptyBottle500MlSellingPrice is null) ||
    (request.FullBottle1LitreBuyingPrice is null) != (request.FullBottle1LitreSellingPrice is null) ||
    (request.EmptyBottle1LitreBuyingPrice is null) != (request.EmptyBottle1LitreSellingPrice is null) ||
    (request.FullBottle5LitresBuyingPrice is null) != (request.FullBottle5LitresSellingPrice is null) ||
    (request.EmptyBottle5LitresBuyingPrice is null) != (request.EmptyBottle5LitresSellingPrice is null) ||
    (request.FullBottle10LitresBuyingPrice is null) != (request.FullBottle10LitresSellingPrice is null) ||
    (request.EmptyBottle10LitresBuyingPrice is null) != (request.EmptyBottle10LitresSellingPrice is null) ||
    (request.FullBottle20LitresBuyingPrice is null) != (request.FullBottle20LitresSellingPrice is null) ||
    (request.EmptyBottle20LitresBuyingPrice is null) != (request.EmptyBottle20LitresSellingPrice is null)
    )
    {
        return Results.BadRequest(new
        {
            message = "Enter both buying price and selling price for each product."
        });
    }

    var hasCapsPrices = request.CapsBuyingPrice.HasValue;
    var hasFullBottle500MlPrices = request.FullBottle500MlBuyingPrice.HasValue;
    var hasEmptyBottle500MlPrices = request.EmptyBottle500MlBuyingPrice.HasValue;
    var hasFullBottle1LitrePrices = request.FullBottle1LitreBuyingPrice.HasValue;
    var hasEmptyBottle1LitrePrices = request.EmptyBottle1LitreBuyingPrice.HasValue;
    var hasFullBottle5LitresPrices = request.FullBottle5LitresBuyingPrice.HasValue;
    var hasEmptyBottle5LitresPrices = request.EmptyBottle5LitresBuyingPrice.HasValue;
    var hasFullBottle10LitresPrices = request.FullBottle10LitresBuyingPrice.HasValue;
    var hasEmptyBottle10LitresPrices = request.EmptyBottle10LitresBuyingPrice.HasValue;
    var hasFullBottle20LitresPrices = request.FullBottle20LitresBuyingPrice.HasValue;
    var hasEmptyBottle20LitresPrices = request.EmptyBottle20LitresBuyingPrice.HasValue;

    var hasAnyPrices =
        hasCapsPrices ||
        hasFullBottle500MlPrices ||
        hasEmptyBottle500MlPrices ||
        hasFullBottle1LitrePrices ||
        hasEmptyBottle1LitrePrices ||
        hasFullBottle5LitresPrices ||
        hasEmptyBottle5LitresPrices ||
        hasFullBottle10LitresPrices ||
        hasEmptyBottle10LitresPrices ||
        hasFullBottle20LitresPrices ||
        hasEmptyBottle20LitresPrices;

    if (!hasAnyPrices)
    {
        return Results.BadRequest(new
        {
            message = "Provide prices for at least one received product."
        });
    }

    var prices = new decimal?[]
    {
        request.CapsBuyingPrice,
        request.CapsSellingPrice,
        request.FullBottle500MlBuyingPrice,
        request.FullBottle500MlSellingPrice,
        request.EmptyBottle500MlBuyingPrice,
        request.EmptyBottle500MlSellingPrice,
        request.FullBottle1LitreBuyingPrice,
        request.FullBottle1LitreSellingPrice,
        request.EmptyBottle1LitreBuyingPrice,
        request.EmptyBottle1LitreSellingPrice,
        request.FullBottle5LitresBuyingPrice,
        request.FullBottle5LitresSellingPrice,
        request.EmptyBottle5LitresBuyingPrice,
        request.EmptyBottle5LitresSellingPrice,
        request.FullBottle10LitresBuyingPrice,
        request.FullBottle10LitresSellingPrice,
        request.EmptyBottle10LitresBuyingPrice,
        request.EmptyBottle10LitresSellingPrice,
        request.FullBottle20LitresBuyingPrice,
        request.FullBottle20LitresSellingPrice,
        request.EmptyBottle20LitresBuyingPrice,
        request.EmptyBottle20LitresSellingPrice
    };

    if (prices.Any(price => price.HasValue && price.Value < 0))
    {
        return Results.BadRequest(new
        {
            message = "Prices cannot be negative."
        });
    }

    var record = await dbContext.StockReplenishmentRecords
        .FirstOrDefaultAsync(item => item.Id == id);

    if (record is null)
    {
        return Results.NotFound(new
        {
            message = "Stock replenishment record not found."
        });
    }

    if (hasCapsPrices && record.CapsQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Caps was not received in this replenishment."
        });
    }

    if (hasFullBottle500MlPrices && record.FullBottle500MlQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Full 500ml was not received in this replenishment."
        });
    }

    if (hasEmptyBottle500MlPrices && record.EmptyBottle500MlQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Empty 500ml was not received in this replenishment."
        });
    }

    if (hasFullBottle1LitrePrices && record.FullBottle1LitreQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Full 1 litre was not received in this replenishment."
        });
    }

    if (hasEmptyBottle1LitrePrices && record.EmptyBottle1LitreQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Empty 1 litre was not received in this replenishment."
        });
    }

    if (hasFullBottle5LitresPrices && record.FullBottle5LitresQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Full 5 litres was not received in this replenishment."
        });
    }

    if (hasEmptyBottle5LitresPrices && record.EmptyBottle5LitresQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Empty 5 litres was not received in this replenishment."
        });
    }

    if (hasFullBottle10LitresPrices && record.FullBottle10LitresQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Full 10 litres was not received in this replenishment."
        });
    }

    if (hasEmptyBottle10LitresPrices && record.EmptyBottle10LitresQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Empty 10 litres was not received in this replenishment."
        });
    }

    if (hasFullBottle20LitresPrices && record.FullBottle20LitresQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Full 20 litres was not received in this replenishment."
        });
    }

    if (hasEmptyBottle20LitresPrices && record.EmptyBottle20LitresQuantity <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Empty 20 litres was not received in this replenishment."
        });
    }

    // Update prices only. Quantities and batch numbers remain unchanged.
    if (hasCapsPrices)
    {
        record.CapsBuyingPrice = request.CapsBuyingPrice;
        record.CapsSellingPrice = request.CapsSellingPrice;
    }

    if (hasFullBottle500MlPrices)
    {
        record.FullBottle500MlBuyingPrice = request.FullBottle500MlBuyingPrice;
        record.FullBottle500MlSellingPrice = request.FullBottle500MlSellingPrice;
    }

    if (hasEmptyBottle500MlPrices)
    {
        record.EmptyBottle500MlBuyingPrice = request.EmptyBottle500MlBuyingPrice;
        record.EmptyBottle500MlSellingPrice = request.EmptyBottle500MlSellingPrice;
    }

    if (hasFullBottle1LitrePrices)
    {
        record.FullBottle1LitreBuyingPrice = request.FullBottle1LitreBuyingPrice;
        record.FullBottle1LitreSellingPrice = request.FullBottle1LitreSellingPrice;
    }

    if (hasEmptyBottle1LitrePrices)
    {
        record.EmptyBottle1LitreBuyingPrice = request.EmptyBottle1LitreBuyingPrice;
        record.EmptyBottle1LitreSellingPrice = request.EmptyBottle1LitreSellingPrice;
    }

    if (hasFullBottle5LitresPrices)
    {
        record.FullBottle5LitresBuyingPrice = request.FullBottle5LitresBuyingPrice;
        record.FullBottle5LitresSellingPrice = request.FullBottle5LitresSellingPrice;
    }

    if (hasEmptyBottle5LitresPrices)
    {
        record.EmptyBottle5LitresBuyingPrice = request.EmptyBottle5LitresBuyingPrice;
        record.EmptyBottle5LitresSellingPrice = request.EmptyBottle5LitresSellingPrice;
    }

    if (hasFullBottle10LitresPrices)
    {
        record.FullBottle10LitresBuyingPrice = request.FullBottle10LitresBuyingPrice;
        record.FullBottle10LitresSellingPrice = request.FullBottle10LitresSellingPrice;
    }

    if (hasEmptyBottle10LitresPrices)
    {
        record.EmptyBottle10LitresBuyingPrice = request.EmptyBottle10LitresBuyingPrice;
        record.EmptyBottle10LitresSellingPrice = request.EmptyBottle10LitresSellingPrice;
    }

    if (hasFullBottle20LitresPrices)
    {
        record.FullBottle20LitresBuyingPrice = request.FullBottle20LitresBuyingPrice;
        record.FullBottle20LitresSellingPrice = request.FullBottle20LitresSellingPrice;
    }

    if (hasEmptyBottle20LitresPrices)
    {
        record.EmptyBottle20LitresBuyingPrice = request.EmptyBottle20LitresBuyingPrice;
        record.EmptyBottle20LitresSellingPrice = request.EmptyBottle20LitresSellingPrice;
    }

    await dbContext.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Product prices saved successfully.",
        recordId = record.Id
    });
})
.RequireAuthorization("AdminOnly");

// GET: Product sales versus Cash and Paybill, valued using FIFO batch selling prices.
app.MapGet("/api/admin/reports/product-sales-vs-cash-paybill",
    async (
        DateOnly? startDate,
        DateOnly? endDate,
        Guid? shopId,
        StoreOperationsDbContext dbContext) =>
    {
        if (startDate is null || endDate is null)
        {
            return Results.BadRequest(new
            {
                message = "Please provide both startDate and endDate."
            });
        }

        if (startDate.Value > endDate.Value)
        {
            return Results.BadRequest(new
            {
                message = "Start date cannot be after end date."
            });
        }

        TimeZoneInfo kenyaTimeZone;

        try
        {
            kenyaTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Africa/Nairobi");
        }
        catch (TimeZoneNotFoundException)
        {
            kenyaTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        }

        DateOnly GetKenyaBusinessDate(DateTime submittedAtUtc)
        {
            var kenyaDateTime = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(submittedAtUtc, DateTimeKind.Utc),
                kenyaTimeZone);

            return DateOnly.FromDateTime(kenyaDateTime);
        }

        var endExclusiveLocal = endDate.Value
            .AddDays(1)
            .ToDateTime(TimeOnly.MinValue);

        var endExclusiveUtc = TimeZoneInfo.ConvertTimeToUtc(
            endExclusiveLocal,
            kenyaTimeZone);

        var shopsQuery = dbContext.Shops.AsNoTracking();

        if (shopId.HasValue)
        {
            shopsQuery = shopsQuery.Where(s => s.Id == shopId.Value);
        }

        var shops = await shopsQuery
            .OrderBy(s => s.Name)
            .ToListAsync();

        var shopIds = shops.Select(s => s.Id).ToList();

        // Load all replenishments up to the report end date.
        // Earlier batches are required to calculate FIFO correctly.
        var replenishments = await dbContext.StockReplenishmentRecords
            .AsNoTracking()
            .Where(r =>
                shopIds.Contains(r.ShopId) &&
                r.SubmittedAtUtc < endExclusiveUtc)
            .ToListAsync();

        // Load timestamped stock-out events up to the report end date.
        var stockOutEvents = await dbContext.StockOutEvents
            .AsNoTracking()
            .Where(e =>
                shopIds.Contains(e.ShopId) &&
                e.BusinessDate <= endDate.Value)
            .ToListAsync();

        // Load daily stock-count totals for legacy stock-out reconstruction.
        var stockCounts = await dbContext.StockCountRecords
            .AsNoTracking()
            .Where(r =>
                shopIds.Contains(r.ShopId) &&
                r.BusinessDate <= endDate.Value)
            .ToListAsync();

        // Financial figures come only from DailyFinancialRecords.
        var financialRecords = await dbContext.DailyFinancialRecords
            .AsNoTracking()
            .Where(r =>
                shopIds.Contains(r.ShopId) &&
                r.BusinessDate >= startDate.Value &&
                r.BusinessDate <= endDate.Value)
            .ToListAsync();

        (
            decimal StockOutQuantity,
            decimal ValuedSalesAmount,
            decimal? ExpectedSalesValue,
            decimal MissingPriceQuantity,
            decimal UnallocatedStockOutQuantity,
            decimal ReconstructedStockOutQuantity,
            bool IsValuationComplete
        ) BuildProductReport(
            Guid currentShopId,
            Func<StockReplenishmentRecord, decimal> getReceived,
            Func<StockReplenishmentRecord, decimal?> getSellingPrice,
            Func<StockOutEvent, decimal> getEventQuantity,
            Func<StockCountRecord, decimal> getDailyStockOut)
        {
            var shopReplenishments = replenishments
                .Where(r => r.ShopId == currentShopId)
                .ToList();

            var shopEvents = stockOutEvents
                .Where(e => e.ShopId == currentShopId)
                .ToList();

            var shopCounts = stockCounts
                .Where(r => r.ShopId == currentShopId)
                .ToList();

            // Timestamp, priority, business date, quantity, selling price,
            // is replenishment, is reconstructed historical stock-out.
            var ledger = new List<(
                DateTime TimestampUtc,
                int Priority,
                DateOnly BusinessDate,
                decimal Quantity,
                decimal? SellingPrice,
                bool IsReplenishment,
                bool IsReconstructed
            )>();

            foreach (var replenishment in shopReplenishments)
            {
                var quantity = getReceived(replenishment);

                if (quantity <= 0)
                    continue;

                ledger.Add((
                    replenishment.SubmittedAtUtc,
                    0,
                    GetKenyaBusinessDate(replenishment.SubmittedAtUtc),
                    quantity,
                    getSellingPrice(replenishment),
                    true,
                    false
                ));
            }

            foreach (var stockEvent in shopEvents)
            {
                var quantity = getEventQuantity(stockEvent);

                if (quantity <= 0)
                    continue;

                ledger.Add((
                    stockEvent.SubmittedAtUtc,
                    2,
                    stockEvent.BusinessDate,
                    quantity,
                    null,
                    false,
                    false
                ));
            }

            // Reconstruct any part of the old daily stock-out total that
            // is not represented by individual StockOutEvent rows.
            foreach (var count in shopCounts)
            {
                var relatedEvents = shopEvents
                    .Where(e => e.StockCountRecordId == count.Id)
                    .ToList();

                var recordedEventQuantity = relatedEvents
                    .Sum(getEventQuantity);

                var legacyResidual =
                    getDailyStockOut(count) - recordedEventQuantity;

                if (legacyResidual <= 0)
                    continue;

                // If events exist, place the legacy residual immediately
                // before the earliest event. Its exact historical time
                // is unknown, so the report flags it as reconstructed.
                var reconstructedTimestamp = relatedEvents.Count > 0
                    ? relatedEvents.Min(e => e.SubmittedAtUtc)
                    : count.SubmittedAtUtc;

                ledger.Add((
                    reconstructedTimestamp,
                    1,
                    count.BusinessDate,
                    legacyResidual,
                    null,
                    false,
                    true
                ));
            }

            ledger = ledger
                .Where(entry => entry.BusinessDate <= endDate.Value)
                .OrderBy(entry => entry.TimestampUtc)
                .ThenBy(entry => entry.Priority)
                .ToList();

            // Each replenishment is a separate FIFO batch.
            var batches = new List<(
                decimal RemainingQuantity,
                decimal? SellingPrice
            )>();

            decimal stockOutInPeriod = 0m;
            decimal valuedSalesAmount = 0m;
            decimal missingPriceQuantity = 0m;
            decimal unallocatedQuantity = 0m;
            decimal reconstructedQuantity = 0m;

            foreach (var entry in ledger)
            {
                if (entry.IsReplenishment)
                {
                    batches.Add((
                        entry.Quantity,
                        entry.SellingPrice
                    ));

                    continue;
                }

                var isInPeriod =
                    entry.BusinessDate >= startDate.Value &&
                    entry.BusinessDate <= endDate.Value;

                if (isInPeriod)
                {
                    stockOutInPeriod += entry.Quantity;

                    if (entry.IsReconstructed)
                    {
                        reconstructedQuantity += entry.Quantity;
                    }
                }

                var quantityToAllocate = entry.Quantity;

                // Consume the oldest batch quantities first.
                for (var i = 0;
                     i < batches.Count && quantityToAllocate > 0;
                     i++)
                {
                    var batch = batches[i];

                    if (batch.RemainingQuantity <= 0)
                        continue;

                    var consumed = Math.Min(
                        batch.RemainingQuantity,
                        quantityToAllocate);

                    if (isInPeriod)
                    {
                        if (batch.SellingPrice.HasValue)
                        {
                            valuedSalesAmount +=
                                consumed * batch.SellingPrice.Value;
                        }
                        else
                        {
                            missingPriceQuantity += consumed;
                        }
                    }

                    batches[i] = (
                        batch.RemainingQuantity - consumed,
                        batch.SellingPrice
                    );

                    quantityToAllocate -= consumed;
                }

                if (isInPeriod && quantityToAllocate > 0)
                {
                    unallocatedQuantity += quantityToAllocate;
                }
            }

            var isComplete =
                missingPriceQuantity == 0m &&
                unallocatedQuantity == 0m;

            return (
                stockOutInPeriod,
                valuedSalesAmount,
                isComplete ? valuedSalesAmount : null,
                missingPriceQuantity,
                unallocatedQuantity,
                reconstructedQuantity,
                isComplete
            );
        }

        var report = shops.Select(shop =>
        {
            var caps = BuildProductReport(
                shop.Id,
                r => r.CapsQuantity,
                r => r.CapsSellingPrice,
                e => e.CapsQuantity,
                r => r.CapsStockOut);

            var fullBottle500Ml = BuildProductReport(
                shop.Id,
                r => r.FullBottle500MlQuantity,
                r => r.FullBottle500MlSellingPrice,
                e => e.FullBottle500MlQuantity,
                r => r.FullBottle500MlStockOut);

            var emptyBottle500Ml = BuildProductReport(
                shop.Id,
                r => r.EmptyBottle500MlQuantity,
                r => r.EmptyBottle500MlSellingPrice,
                e => e.EmptyBottle500MlQuantity,
                r => r.EmptyBottle500MlStockOut);

            var fullBottle1Litre = BuildProductReport(
                shop.Id,
                r => r.FullBottle1LitreQuantity,
                r => r.FullBottle1LitreSellingPrice,
                e => e.FullBottle1LitreQuantity,
                r => r.FullBottle1LitreStockOut);

            var emptyBottle1Litre = BuildProductReport(
                shop.Id,
                r => r.EmptyBottle1LitreQuantity,
                r => r.EmptyBottle1LitreSellingPrice,
                e => e.EmptyBottle1LitreQuantity,
                r => r.EmptyBottle1LitreStockOut);

            var fullBottle5Litres = BuildProductReport(
                shop.Id,
                r => r.FullBottle5LitresQuantity,
                r => r.FullBottle5LitresSellingPrice,
                e => e.FullBottle5LitresQuantity,
                r => r.FullBottle5LitresStockOut);

            var emptyBottle5Litres = BuildProductReport(
                shop.Id,
                r => r.EmptyBottle5LitresQuantity,
                r => r.EmptyBottle5LitresSellingPrice,
                e => e.EmptyBottle5LitresQuantity,
                r => r.EmptyBottle5LitresStockOut);

            var fullBottle10Litres = BuildProductReport(
                shop.Id,
                r => r.FullBottle10LitresQuantity,
                r => r.FullBottle10LitresSellingPrice,
                e => e.FullBottle10LitresQuantity,
                r => r.FullBottle10LitresStockOut);

            var emptyBottle10Litres = BuildProductReport(
                shop.Id,
                r => r.EmptyBottle10LitresQuantity,
                r => r.EmptyBottle10LitresSellingPrice,
                e => e.EmptyBottle10LitresQuantity,
                r => r.EmptyBottle10LitresStockOut);

            var fullBottle20Litres = BuildProductReport(
                shop.Id,
                r => r.FullBottle20LitresQuantity,
                r => r.FullBottle20LitresSellingPrice,
                e => e.FullBottle20LitresQuantity,
                r => r.FullBottle20LitresStockOut);

            var emptyBottle20Litres = BuildProductReport(
                shop.Id,
                r => r.EmptyBottle20LitresQuantity,
                r => r.EmptyBottle20LitresSellingPrice,
                e => e.EmptyBottle20LitresQuantity,
                r => r.EmptyBottle20LitresStockOut);

            var shopFinancials = financialRecords
                .Where(r => r.ShopId == shop.Id)
                .ToList();

            var cashReceived = shopFinancials.Sum(r => r.CashSales);
            var paybillReceived = shopFinancials.Sum(r => r.PaybillSales);
            var totalReceived = cashReceived + paybillReceived;
            var financialSubmissionCount = shopFinancials.Count;
            var financialSubmissionStatus = financialSubmissionCount > 0
                ? "Submitted"
                : "Not Submitted";

            var isValuationComplete =
                caps.IsValuationComplete &&
                fullBottle500Ml.IsValuationComplete &&
                emptyBottle500Ml.IsValuationComplete &&
                fullBottle1Litre.IsValuationComplete &&
                emptyBottle1Litre.IsValuationComplete &&
                fullBottle5Litres.IsValuationComplete &&
                emptyBottle5Litres.IsValuationComplete &&
                fullBottle10Litres.IsValuationComplete &&
                emptyBottle10Litres.IsValuationComplete &&
                fullBottle20Litres.IsValuationComplete &&
                emptyBottle20Litres.IsValuationComplete;

            decimal? expectedProductSales = isValuationComplete
                ?
                    caps.ValuedSalesAmount +
                    fullBottle500Ml.ValuedSalesAmount +
                    emptyBottle500Ml.ValuedSalesAmount +
                    fullBottle1Litre.ValuedSalesAmount +
                    emptyBottle1Litre.ValuedSalesAmount +
                    fullBottle5Litres.ValuedSalesAmount +
                    emptyBottle5Litres.ValuedSalesAmount +
                    fullBottle10Litres.ValuedSalesAmount +
                    emptyBottle10Litres.ValuedSalesAmount +
                    fullBottle20Litres.ValuedSalesAmount +
                    emptyBottle20Litres.ValuedSalesAmount
                : null;

            decimal? difference =
                financialSubmissionCount > 0 && expectedProductSales.HasValue
                    ? totalReceived - expectedProductSales.Value
                    : null;

            return new
            {
                shopId = shop.Id,
                shopName = shop.Name,
                isActive = shop.IsActive,
                cashReceived,
                paybillReceived,
                totalReceived,
                financialSubmissionCount,
                financialSubmissionStatus,
                expectedProductSales,
                difference,
                isValuationComplete,
                missingPriceQuantity =
                    caps.MissingPriceQuantity +
                    fullBottle500Ml.MissingPriceQuantity +
                    emptyBottle500Ml.MissingPriceQuantity +
                    fullBottle1Litre.MissingPriceQuantity +
                    emptyBottle1Litre.MissingPriceQuantity +
                    fullBottle5Litres.MissingPriceQuantity +
                    emptyBottle5Litres.MissingPriceQuantity +
                    fullBottle10Litres.MissingPriceQuantity +
                    emptyBottle10Litres.MissingPriceQuantity +
                    fullBottle20Litres.MissingPriceQuantity +
                    emptyBottle20Litres.MissingPriceQuantity,

                unallocatedStockOutQuantity =
                    caps.UnallocatedStockOutQuantity +
                    fullBottle500Ml.UnallocatedStockOutQuantity +
                    emptyBottle500Ml.UnallocatedStockOutQuantity +
                    fullBottle1Litre.UnallocatedStockOutQuantity +
                    emptyBottle1Litre.UnallocatedStockOutQuantity +
                    fullBottle5Litres.UnallocatedStockOutQuantity +
                    emptyBottle5Litres.UnallocatedStockOutQuantity +
                    fullBottle10Litres.UnallocatedStockOutQuantity +
                    emptyBottle10Litres.UnallocatedStockOutQuantity +
                    fullBottle20Litres.UnallocatedStockOutQuantity +
                    emptyBottle20Litres.UnallocatedStockOutQuantity,

                reconstructedStockOutQuantity =
                    caps.ReconstructedStockOutQuantity +
                    fullBottle500Ml.ReconstructedStockOutQuantity +
                    emptyBottle500Ml.ReconstructedStockOutQuantity +
                    fullBottle1Litre.ReconstructedStockOutQuantity +
                    emptyBottle1Litre.ReconstructedStockOutQuantity +
                    fullBottle5Litres.ReconstructedStockOutQuantity +
                    emptyBottle5Litres.ReconstructedStockOutQuantity +
                    fullBottle10Litres.ReconstructedStockOutQuantity +
                    emptyBottle10Litres.ReconstructedStockOutQuantity +
                    fullBottle20Litres.ReconstructedStockOutQuantity +
                    emptyBottle20Litres.ReconstructedStockOutQuantity,

                products = new
                {
                    caps = new
                    {
                        stockOutQuantity = caps.StockOutQuantity,
                        valuedSalesAmount = caps.ValuedSalesAmount,
                        expectedSalesValue = caps.ExpectedSalesValue,
                        missingPriceQuantity = caps.MissingPriceQuantity,
                        unallocatedStockOutQuantity = caps.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = caps.ReconstructedStockOutQuantity,
                        isValuationComplete = caps.IsValuationComplete
                    },

                    fullBottle500Ml = new
                    {
                        stockOutQuantity = fullBottle500Ml.StockOutQuantity,
                        valuedSalesAmount = fullBottle500Ml.ValuedSalesAmount,
                        expectedSalesValue = fullBottle500Ml.ExpectedSalesValue,
                        missingPriceQuantity = fullBottle500Ml.MissingPriceQuantity,
                        unallocatedStockOutQuantity = fullBottle500Ml.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = fullBottle500Ml.ReconstructedStockOutQuantity,
                        isValuationComplete = fullBottle500Ml.IsValuationComplete
                    },

                    emptyBottle500Ml = new
                    {
                        stockOutQuantity = emptyBottle500Ml.StockOutQuantity,
                        valuedSalesAmount = emptyBottle500Ml.ValuedSalesAmount,
                        expectedSalesValue = emptyBottle500Ml.ExpectedSalesValue,
                        missingPriceQuantity = emptyBottle500Ml.MissingPriceQuantity,
                        unallocatedStockOutQuantity = emptyBottle500Ml.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = emptyBottle500Ml.ReconstructedStockOutQuantity,
                        isValuationComplete = emptyBottle500Ml.IsValuationComplete
                    },

                    fullBottle1Litre = new
                    {
                        stockOutQuantity = fullBottle1Litre.StockOutQuantity,
                        valuedSalesAmount = fullBottle1Litre.ValuedSalesAmount,
                        expectedSalesValue = fullBottle1Litre.ExpectedSalesValue,
                        missingPriceQuantity = fullBottle1Litre.MissingPriceQuantity,
                        unallocatedStockOutQuantity = fullBottle1Litre.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = fullBottle1Litre.ReconstructedStockOutQuantity,
                        isValuationComplete = fullBottle1Litre.IsValuationComplete
                    },

                    emptyBottle1Litre = new
                    {
                        stockOutQuantity = emptyBottle1Litre.StockOutQuantity,
                        valuedSalesAmount = emptyBottle1Litre.ValuedSalesAmount,
                        expectedSalesValue = emptyBottle1Litre.ExpectedSalesValue,
                        missingPriceQuantity = emptyBottle1Litre.MissingPriceQuantity,
                        unallocatedStockOutQuantity = emptyBottle1Litre.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = emptyBottle1Litre.ReconstructedStockOutQuantity,
                        isValuationComplete = emptyBottle1Litre.IsValuationComplete
                    },

                    fullBottle5Litres = new
                    {
                        stockOutQuantity = fullBottle5Litres.StockOutQuantity,
                        valuedSalesAmount = fullBottle5Litres.ValuedSalesAmount,
                        expectedSalesValue = fullBottle5Litres.ExpectedSalesValue,
                        missingPriceQuantity = fullBottle5Litres.MissingPriceQuantity,
                        unallocatedStockOutQuantity = fullBottle5Litres.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = fullBottle5Litres.ReconstructedStockOutQuantity,
                        isValuationComplete = fullBottle5Litres.IsValuationComplete
                    },

                    emptyBottle5Litres = new
                    {
                        stockOutQuantity = emptyBottle5Litres.StockOutQuantity,
                        valuedSalesAmount = emptyBottle5Litres.ValuedSalesAmount,
                        expectedSalesValue = emptyBottle5Litres.ExpectedSalesValue,
                        missingPriceQuantity = emptyBottle5Litres.MissingPriceQuantity,
                        unallocatedStockOutQuantity = emptyBottle5Litres.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = emptyBottle5Litres.ReconstructedStockOutQuantity,
                        isValuationComplete = emptyBottle5Litres.IsValuationComplete
                    },

                    fullBottle10Litres = new
                    {
                        stockOutQuantity = fullBottle10Litres.StockOutQuantity,
                        valuedSalesAmount = fullBottle10Litres.ValuedSalesAmount,
                        expectedSalesValue = fullBottle10Litres.ExpectedSalesValue,
                        missingPriceQuantity = fullBottle10Litres.MissingPriceQuantity,
                        unallocatedStockOutQuantity = fullBottle10Litres.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = fullBottle10Litres.ReconstructedStockOutQuantity,
                        isValuationComplete = fullBottle10Litres.IsValuationComplete
                    },

                    emptyBottle10Litres = new
                    {
                        stockOutQuantity = emptyBottle10Litres.StockOutQuantity,
                        valuedSalesAmount = emptyBottle10Litres.ValuedSalesAmount,
                        expectedSalesValue = emptyBottle10Litres.ExpectedSalesValue,
                        missingPriceQuantity = emptyBottle10Litres.MissingPriceQuantity,
                        unallocatedStockOutQuantity = emptyBottle10Litres.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = emptyBottle10Litres.ReconstructedStockOutQuantity,
                        isValuationComplete = emptyBottle10Litres.IsValuationComplete
                    },

                    fullBottle20Litres = new
                    {
                        stockOutQuantity = fullBottle20Litres.StockOutQuantity,
                        valuedSalesAmount = fullBottle20Litres.ValuedSalesAmount,
                        expectedSalesValue = fullBottle20Litres.ExpectedSalesValue,
                        missingPriceQuantity = fullBottle20Litres.MissingPriceQuantity,
                        unallocatedStockOutQuantity = fullBottle20Litres.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = fullBottle20Litres.ReconstructedStockOutQuantity,
                        isValuationComplete = fullBottle20Litres.IsValuationComplete
                    },

                    emptyBottle20Litres = new
                    {
                        stockOutQuantity = emptyBottle20Litres.StockOutQuantity,
                        valuedSalesAmount = emptyBottle20Litres.ValuedSalesAmount,
                        expectedSalesValue = emptyBottle20Litres.ExpectedSalesValue,
                        missingPriceQuantity = emptyBottle20Litres.MissingPriceQuantity,
                        unallocatedStockOutQuantity = emptyBottle20Litres.UnallocatedStockOutQuantity,
                        reconstructedStockOutQuantity = emptyBottle20Litres.ReconstructedStockOutQuantity,
                        isValuationComplete = emptyBottle20Litres.IsValuationComplete
                    }

                }
            };
        }).ToList();

        return Results.Ok(new
        {
            startDate = startDate.Value,
            endDate = endDate.Value,
            note = "Stock out represents products sold or otherwise used. " +
                   "The comparison with Cash and Paybill is indicative, " +
                   "not proof that every stock-out unit was sold.",
            shops = report
        });
    })
    .RequireAuthorization("AdminOnly");



app.MapGet("/api/admin/reports/graphical-sales", async (
    DateOnly? startDate,
    DateOnly? endDate,
    Guid? shopId,
    StoreOperationsDbContext dbContext) =>
{
    if (startDate is null || endDate is null)
    {
        return Results.BadRequest(new
        {
            message = "Please provide both startDate and endDate."
        });
    }

    if (startDate.Value > endDate.Value)
    {
        return Results.BadRequest(new
        {
            message = "Start date cannot be after end date."
        });
    }

    var shopsQuery = dbContext.Shops.AsNoTracking();

    if (shopId.HasValue)
    {
        shopsQuery = shopsQuery.Where(s => s.Id == shopId.Value);
    }

    var shops = await shopsQuery
        .OrderBy(s => s.Name)
        .Select(s => new
        {
            s.Id,
            s.Name,
            s.IsActive
        })
        .ToListAsync();

    var shopIds = shops.Select(s => s.Id).ToList();

    var records = await dbContext.DailyFinancialRecords
        .AsNoTracking()
        .Where(r =>
            shopIds.Contains(r.ShopId) &&
            r.BusinessDate >= startDate.Value &&
            r.BusinessDate <= endDate.Value)
        .ToListAsync();

    var dailySales = records
        .GroupBy(r => r.BusinessDate)
        .OrderBy(g => g.Key)
        .Select(g => new
        {
            businessDate = g.Key,
            cashSales = g.Sum(r => r.CashSales),
            paybillSales = g.Sum(r => r.PaybillSales),
            totalSales = g.Sum(r => r.CashSales + r.PaybillSales)
        })
        .ToList();

    var waterDailySales = await (
        from financial in dbContext.DispensedWaterFinancialRecords.AsNoTracking()
        join meter in dbContext.DispensedWaterRecords.AsNoTracking()
            on financial.DispensedWaterRecordId equals meter.Id
        where shopIds.Contains(meter.ShopId) &&
              meter.BusinessDate >= startDate.Value &&
              meter.BusinessDate <= endDate.Value
        group financial by meter.BusinessDate into daily
        orderby daily.Key
        select new
        {
            businessDate = daily.Key,
            litresSold = daily.Sum(record => record.LitresSold)
        })
        .ToListAsync();

    var totalWaterLitresSold = waterDailySales.Sum(day => day.litresSold);

    var shopSales = shops.Select(shop =>
    {
        var shopRecords = records
            .Where(r => r.ShopId == shop.Id)
            .ToList();

        var cash = shopRecords.Sum(r => r.CashSales);
        var paybill = shopRecords.Sum(r => r.PaybillSales);

        return new
        {
            shopId = shop.Id,
            shopName = shop.Name,
            isActive = shop.IsActive,
            cashSales = cash,
            paybillSales = paybill,
            totalSales = cash + paybill,
            submissionCount = shopRecords.Count
        };
    }).ToList();

    var totalCash = records.Sum(r => r.CashSales);
    var totalPaybill = records.Sum(r => r.PaybillSales);

    return Results.Ok(new
    {
        startDate = startDate.Value,
        endDate = endDate.Value,
        totalCashSales = totalCash,
        totalPaybillSales = totalPaybill,
        totalSales = totalCash + totalPaybill,
        financialSubmissionCount = records.Count,
        dailySales,
        shopSales,
        totalWaterLitresSold,
        waterDailySales
    });
})
.RequireAuthorization("AdminOnly");


// ============================================================
// DISPENSED WATER ADMIN PRICING AND FINANCIAL REPORTING
// ============================================================

// POST: Create a global dispensed-water price schedule.
// Existing financial records retain their original price snapshots.
app.MapPost("/api/admin/dispensed-water/prices", async (
    DispensedWaterPriceScheduleRequest request,
    HttpContext httpContext,
    StoreOperationsDbContext dbContext) =>
{
    var userId = httpContext.User
        .FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        return Results.Unauthorized();

    if (request.BuyingPricePerLitre <= 0 ||
        request.SellingPricePerLitre <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Buying and selling prices must be greater than zero."
        });
    }

    var sameDateExists = await dbContext.DispensedWaterPriceSchedules
        .AnyAsync(price => price.EffectiveFrom == request.EffectiveFrom);

    if (sameDateExists)
    {
        return Results.Conflict(new
        {
            message = "A price schedule already exists for that effective date."
        });
    }

    var previousSchedule = await dbContext.DispensedWaterPriceSchedules
        .Where(price => price.EffectiveFrom < request.EffectiveFrom)
        .OrderByDescending(price => price.EffectiveFrom)
        .FirstOrDefaultAsync();

    var nextSchedule = await dbContext.DispensedWaterPriceSchedules
        .Where(price => price.EffectiveFrom > request.EffectiveFrom)
        .OrderBy(price => price.EffectiveFrom)
        .FirstOrDefaultAsync();

    await using var transaction =
        await dbContext.Database.BeginTransactionAsync();

    if (previousSchedule is not null)
        previousSchedule.EffectiveTo = request.EffectiveFrom;

    var schedule = new DispensedWaterPriceSchedule
    {
        BuyingPricePerLitre = request.BuyingPricePerLitre,
        SellingPricePerLitre = request.SellingPricePerLitre,
        EffectiveFrom = request.EffectiveFrom,
        EffectiveTo = nextSchedule?.EffectiveFrom,
        CreatedByUserId = userId,
        CreatedAtUtc = DateTime.UtcNow
    };

    dbContext.DispensedWaterPriceSchedules.Add(schedule);

    await dbContext.SaveChangesAsync();

    // Backfill only meter submissions that do not already have
    // a financial record. Existing price snapshots are never changed.
    var uncalculatedRecords = await dbContext.DispensedWaterRecords
        .Where(record =>
            !dbContext.DispensedWaterFinancialRecords.Any(financial =>
                financial.DispensedWaterRecordId == record.Id))
        .ToListAsync();

    var backfilledCount = 0;

    foreach (var meterRecord in uncalculatedRecords)
    {
        var applicablePrice = await dbContext.DispensedWaterPriceSchedules
            .Where(price =>
                price.EffectiveFrom <= meterRecord.BusinessDate &&
                (price.EffectiveTo == null ||
                 meterRecord.BusinessDate < price.EffectiveTo))
            .OrderByDescending(price => price.EffectiveFrom)
            .FirstOrDefaultAsync();

        if (applicablePrice is null)
            continue;

        var litres = meterRecord.DispensedWaterLitres;

        var cost = decimal.Round(
            litres * applicablePrice.BuyingPricePerLitre,
            2,
            MidpointRounding.AwayFromZero);

        var revenue = decimal.Round(
            litres * applicablePrice.SellingPricePerLitre,
            2,
            MidpointRounding.AwayFromZero);

        dbContext.DispensedWaterFinancialRecords.Add(
            new DispensedWaterFinancialRecord
            {
                DispensedWaterRecordId = meterRecord.Id,
                LitresSold = litres,
                BuyingPricePerLitre = applicablePrice.BuyingPricePerLitre,
                SellingPricePerLitre = applicablePrice.SellingPricePerLitre,
                TotalCost = cost,
                TotalRevenue = revenue,
                GrossProfit = revenue - cost,
                CalculatedAtUtc = DateTime.UtcNow
            });

        backfilledCount++;
    }

    await dbContext.SaveChangesAsync();
    await transaction.CommitAsync();

    return Results.Ok(new
    {
        message = "Dispensed Water prices saved successfully.",
        schedule.Id,
        schedule.BuyingPricePerLitre,
        schedule.SellingPricePerLitre,
        schedule.EffectiveFrom,
        schedule.EffectiveTo,
        backfilledCount
    });
})
.RequireAuthorization("AdminOnly");

// GET: Retrieve global dispensed-water price history.
app.MapGet("/api/admin/dispensed-water/prices", async (
    StoreOperationsDbContext dbContext) =>
{
    var schedules = await dbContext.DispensedWaterPriceSchedules
        .AsNoTracking()
        .OrderByDescending(price => price.EffectiveFrom)
        .Select(price => new
        {
            price.Id,
            price.BuyingPricePerLitre,
            price.SellingPricePerLitre,
            price.EffectiveFrom,
            price.EffectiveTo,
            price.CreatedAtUtc
        })
        .ToListAsync();

    return Results.Ok(schedules);
})
.RequireAuthorization("AdminOnly");

// GET: Dispensed Water profitability report.
// This is separate from DailyFinancialRecord sales and expenses.
app.MapGet("/api/admin/dispensed-water/financial-records", async (
    StoreOperationsDbContext dbContext,
    Guid? shopId,
    DateOnly? fromDate,
    DateOnly? toDate) =>
{
    if (fromDate.HasValue &&
        toDate.HasValue &&
        fromDate.Value > toDate.Value)
    {
        return Results.BadRequest(new
        {
            message = "The start date cannot be after the end date."
        });
    }

    var query =
        from financial in dbContext.DispensedWaterFinancialRecords.AsNoTracking()
        join meter in dbContext.DispensedWaterRecords.AsNoTracking()
            on financial.DispensedWaterRecordId equals meter.Id
        join shop in dbContext.Shops.AsNoTracking()
            on meter.ShopId equals shop.Id
        select new
        {
            financial.Id,
            DispensedWaterRecordId = meter.Id,
            meter.ShopId,
            ShopName = shop.Name,
            meter.BusinessDate,
            financial.LitresSold,
            financial.BuyingPricePerLitre,
            financial.SellingPricePerLitre,
            financial.TotalCost,
            financial.TotalRevenue,
            financial.GrossProfit,
            financial.CalculatedAtUtc
        };

    if (shopId.HasValue)
        query = query.Where(record => record.ShopId == shopId.Value);

    if (fromDate.HasValue)
        query = query.Where(record => record.BusinessDate >= fromDate.Value);

    if (toDate.HasValue)
        query = query.Where(record => record.BusinessDate <= toDate.Value);

    var records = await query
        .OrderByDescending(record => record.BusinessDate)
        .ThenBy(record => record.ShopName)
        .ToListAsync();

    return Results.Ok(new
    {
        records,
        totals = new
        {
            TotalLitresSold = records.Sum(record => record.LitresSold),
            TotalCost = records.Sum(record => record.TotalCost),
            TotalRevenue = records.Sum(record => record.TotalRevenue),
            GrossProfit = records.Sum(record => record.GrossProfit)
        }
    });
})
.RequireAuthorization("AdminOnly");

app.Run();

public record FirstAdminRegistrationRequest(
    string FullName,
    string Email,
    string? PhoneNumber,
    string Password,
    string SetupCode);

public record CreateShopRequest(
    string Name,
    string Code,
    string PhysicalAddress,
    string County,
    string Town,
    decimal Latitude,
    decimal Longitude,
    string? ManagerName
);
public record UpdateShopRequest(
    string Name,
    string Code,
    string PhysicalAddress,
    string County,
    string Town,
    decimal Latitude,
    decimal Longitude,
    string? ManagerName,
    bool IsActive
);

public record DispensedWaterPriceScheduleRequest(
    decimal BuyingPricePerLitre,
    decimal SellingPricePerLitre,
    DateOnly EffectiveFrom);

public record UpdateStockReplenishmentPricesRequest(
    decimal? CapsBuyingPrice,
    decimal? CapsSellingPrice,
    decimal? FullBottle500MlBuyingPrice,
    decimal? FullBottle500MlSellingPrice,
    decimal? EmptyBottle500MlBuyingPrice,
    decimal? EmptyBottle500MlSellingPrice,
    decimal? FullBottle1LitreBuyingPrice,
    decimal? FullBottle1LitreSellingPrice,
    decimal? EmptyBottle1LitreBuyingPrice,
    decimal? EmptyBottle1LitreSellingPrice,
    decimal? FullBottle5LitresBuyingPrice,
    decimal? FullBottle5LitresSellingPrice,
    decimal? EmptyBottle5LitresBuyingPrice,
    decimal? EmptyBottle5LitresSellingPrice,
    decimal? FullBottle10LitresBuyingPrice,
    decimal? FullBottle10LitresSellingPrice,
    decimal? EmptyBottle10LitresBuyingPrice,
    decimal? EmptyBottle10LitresSellingPrice,
    decimal? FullBottle20LitresBuyingPrice,
    decimal? FullBottle20LitresSellingPrice,
    decimal? EmptyBottle20LitresBuyingPrice,
    decimal? EmptyBottle20LitresSellingPrice
);

