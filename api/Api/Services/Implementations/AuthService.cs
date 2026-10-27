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

            IdentityResult roleAdded = await userManager.AddToRoleAsync(user, Roles.Reporter);
            if (!roleAdded.Succeeded)
            {
                return new GoogleLoginResult(null, AuthErrors.Failed);
            }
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
        return new GoogleLoginResult(new ClaimsPrincipal(identity), null);
    }

    public CurrentUserDto GetCurrentUser(ClaimsPrincipal principal)
    {
        return new CurrentUserDto(
            principal.FindFirstValue(ClaimTypes.Name) ?? "",
            principal.FindFirstValue(ClaimTypes.Email) ?? "",
            principal.FindFirstValue(ClaimTypes.Role) ?? "");
    }
}
