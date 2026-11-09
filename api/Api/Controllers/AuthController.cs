using Api.Common;
using Api.Data;
using Api.DTOs.Auth;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IAuthService authService,
    IConfiguration config,
    IHostEnvironment env,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    private string WebUrl => (config["Web:BaseUrl"] ?? "").TrimEnd('/');

    [HttpGet("google/login")]
    [AllowAnonymous]
    public IActionResult GoogleLogin()
    {
        AuthenticationProperties properties = new()
        {
            RedirectUri = Url.Action(nameof(GoogleCallback))
        };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("google/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleCallback()
    {
        AuthenticateResult external = await HttpContext.AuthenticateAsync(AuthSchemes.External);
        if (!external.Succeeded || external.Principal is null)
        {
            return Redirect($"{WebUrl}/login?error={AuthErrors.Google}");
        }

        GoogleLoginResult result = await authService.SignInWithGoogleAsync(external.Principal);
        await HttpContext.SignOutAsync(AuthSchemes.External);

        if (result.Principal is null)
        {
            return Redirect($"{WebUrl}/login?error={result.ErrorCode}");
        }

        await HttpContext.SignInAsync(AuthSchemes.Session, result.Principal);

        string destination = result.IsNewUser ? $"{WebUrl}/login?nuevo=1" : $"{WebUrl}/login";
        return Redirect(destination);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        CurrentUserDto? user = await authService.GetCurrentUserAsync(User);
        return user is null ? Unauthorized() : Ok(user);
    }

    [HttpGet("dev-login")]
    [AllowAnonymous]
    public Task<IActionResult> DevLoginAdmin() => DevLoginAsync("admin@utrng.edu.mx", new[] { Roles.User, Roles.Admin });

    [HttpGet("dev-login-user")]
    [AllowAnonymous]
    public Task<IActionResult> DevLoginUser() => DevLoginAsync("usuario@utrng.edu.mx", new[] { Roles.User });

    [HttpGet("dev-login-maintainer")]
    [AllowAnonymous]
    public Task<IActionResult> DevLoginMaintainer() => DevLoginAsync("mantenimiento@utrng.edu.mx", new[] { Roles.User, Roles.Maintainer });

    private async Task<IActionResult> DevLoginAsync(string email, string[] rolesToEnsure)
    {
        if (!env.IsDevelopment())
        {
            return NotFound();
        }

        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Name = email.Split('@')[0],
                LastName = "UTRNG",
                Active = true,
                CreatedAt = DateTime.UtcNow
            };

            IdentityResult created = await userManager.CreateAsync(user);
            if (!created.Succeeded)
            {
                return BadRequest(new { message = "No se pudo crear el usuario." });
            }
        }

        if (!user.Active)
        {
            user.Active = true;
            await userManager.UpdateAsync(user);
        }

        foreach (string role in rolesToEnsure)
        {
            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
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
        await HttpContext.SignInAsync(AuthSchemes.Session, new ClaimsPrincipal(identity));

        return Redirect($"{WebUrl}/login");
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthSchemes.Session);
        return NoContent();
    }

    [HttpPut("me/phone")]
    [Authorize]
    public async Task<IActionResult> UpdatePhone(UpdatePhoneDto request)
    {
        bool updated = await authService.UpdatePhoneAsync(User, request.PhoneNumber);
        return updated ? NoContent() : BadRequest(new { message = "No se pudo guardar el teléfono." });
    }
}
