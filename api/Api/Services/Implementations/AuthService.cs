using System.Security.Claims;
using Api.Common;
using Api.Data;
using Api.DTOs.Auth;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Identity;

namespace Api.Services.Implementations;

public class AuthService(UserManager<ApplicationUser> userManager, IConfiguration config) : IAuthService
{
    public async Task<GoogleLoginResult> SignInWithGoogleAsync(ClaimsPrincipal googlePrincipal)
    {
        string? email = googlePrincipal.FindFirstValue(ClaimTypes.Email);
        string allowedDomain = config["Auth:AllowedEmailDomain"] ?? "utrng.edu.mx";

        if (string.IsNullOrWhiteSpace(email)
            || !email.EndsWith("@" + allowedDomain, StringComparison.OrdinalIgnoreCase))
        {
            return new GoogleLoginResult(null, AuthErrors.Domain);
        }
        bool isNewUser = false;
        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Name = googlePrincipal.FindFirstValue(ClaimTypes.GivenName) ?? email,
                LastName = googlePrincipal.FindFirstValue(ClaimTypes.Surname) ?? "",
                Active = true,
                CreatedAt = DateTime.UtcNow
            };

            IdentityResult created = await userManager.CreateAsync(user);
            if (!created.Succeeded)
            {
                return new GoogleLoginResult(null, AuthErrors.Failed);
            }

            IdentityResult roleAdded = await userManager.AddToRoleAsync(user, Roles.User);
            if (!roleAdded.Succeeded)
            {
               
                return new GoogleLoginResult(null, AuthErrors.Failed);
            }
            isNewUser = true;
        }

        // Asegura el rol base de usuario para todos los usuarios.
        if (!await userManager.IsInRoleAsync(user, Roles.User))
        {
            await userManager.AddToRoleAsync(user, Roles.User);
        }

        // Promociona a administrador a los correos configurados en Auth:AdminEmails.
        if (IsAdminEmail(email) && !await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            await userManager.AddToRoleAsync(user, Roles.Admin);
        }

        if (!user.Active)
        {
            return new GoogleLoginResult(null, AuthErrors.Inactive);
        }

        IList<string> roles = await userManager.GetRolesAsync(user);

        List<Claim> claims = new()
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, $"{user.Name} {user.LastName}".Trim())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        ClaimsIdentity identity = new(claims, AuthSchemes.Session);
        return new GoogleLoginResult(new ClaimsPrincipal(identity), null, isNewUser); ;
    }

    public async Task<CurrentUserDto?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        string? userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        ApplicationUser? user = userId is null ? null : await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        return new CurrentUserDto(
            $"{user.Name} {user.LastName}".Trim(),
            user.Email ?? "",
            principal.FindFirstValue(ClaimTypes.Role) ?? "",
            user.PhoneNumber,
            user.CreatedAt);
    }
    public async Task<bool> UpdatePhoneAsync(ClaimsPrincipal principal, string? phoneNumber)
    {
        string? userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        ApplicationUser? user = userId is null ? null : await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return false;
        }

        user.PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        IdentityResult result = await userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    private bool IsAdminEmail(string email)
    {
        string[] adminEmails = config.GetSection("Auth:AdminEmails").Get<string[]>()
            ?? (config["Auth:AdminEmails"]?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                ?? Array.Empty<string>());

        return adminEmails.Any(adminEmail =>
            string.Equals(adminEmail.Trim(), email, StringComparison.OrdinalIgnoreCase));
    }
}
