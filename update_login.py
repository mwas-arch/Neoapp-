from pathlib import Path

path = Path("StoreOperations.Api/Program.cs")
source = path.read_text(encoding="utf-8")

start_marker = "// Employee login"
end_marker = '.RequireRateLimiting("login");'

start = source.find(start_marker)
if start == -1:
    raise SystemExit("ERROR: Login endpoint not found.")

end = source.find(end_marker, start)
if end == -1:
    raise SystemExit("ERROR: Login endpoint ending not found.")

end += len(end_marker)

replacement = r'''// Employee login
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

        return Results.Problem(
            title: "Login failed",
            detail: "An unexpected server error occurred. Please try again later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
})
.RequireRateLimiting("login");'''

backup = path.with_suffix(".cs.bak")
backup.write_text(source, encoding="utf-8")

path.write_text(source[:start] + replacement + source[end:],
                encoding="utf-8")

print("SUCCESS: Login endpoint updated.")
print(f"Backup: {backup}")
