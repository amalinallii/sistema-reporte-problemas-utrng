using Api.Common;
using Api.DTOs.Auth;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, IConfiguration config) : ControllerBase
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
        return Redirect($"{WebUrl}/login");
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        CurrentUserDto user = authService.GetCurrentUser(User);
        return Ok(user);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthSchemes.Session);
        return NoContent();
    }
}
